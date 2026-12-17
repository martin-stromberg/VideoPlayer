# Querschnitt: repoweite EF-Core-/SQLite-Nutzungsmuster

Die Anforderung prüft das Verhalten des EF-Core-11-SQLite-Providers projektweit (Abfrageübersetzung,
Standardwerte, Löschverhalten, Indizes, benutzerdefinierte Funktionen). Damit hängt der Befund nicht
nur an den namentlich genannten Klassen, sondern an allen Stellen, die provider-spezifische
Übersetzung oder DDL-/DML-Generierung nutzen. Fundstellen repoweit (Produktivcode, ohne
`Migrations/`; Stand Commit `50087739c29730fb225495721f21c75b034335d0`).

## Massen-DML ohne ChangeTracker (`ExecuteDeleteAsync`/`ExecuteUpdateAsync`)

40 Aufrufe in 10 Dateien — übersetzen LINQ-Filter in `DELETE`/`UPDATE`-SQL. Je Datei:

| Datei | Aufrufe | Funktion |
|-------|---------|----------|
| `VideoWebPlayer/Data/ApplicationDbContext.cs` | 21 | `DeleteMediaSourceAsync` (20× Delete + 1× `ExecuteUpdateAsync` für `Pictures.EpisodeId = null`) |
| `VideoWebPlayer/Services/ProgramScheduleService.cs` | 4 | Sendeplan-Bereinigung |
| `VideoWebPlayer/Services/RefreshTokenService.cs` | 4 | Token-Bereinigung |
| `VideoWebPlayer/Services/MediaDurationProbeService.cs` | 2 | Probe-Ergebnisse |
| `VideoWebPlayer/Services/PlaylistEntryReorderService.cs` | 2 | SortOrder-Umnummerierung |
| `VideoWebPlayer/Services/DataUpgradeManager.cs` | 1 | Daten-Upgrade |
| `VideoWebPlayer/Services/PairingBootstrapService.cs` | 1 | Pairing-Bereinigung |
| `VideoWebPlayer/Services/PairingService.cs` | 1 | Pairing-Bereinigung |
| `VideoWebPlayer/Services/PlaylistBackfillCoordinator.cs` | 1 | Marker-Verarbeitung |
| `VideoWebPlayer/Services/PlaylistBackfillService.cs` | 1 | Backfill-Bereinigung |

## Rohes SQL

| Fundstelle | Umsetzung |
|------------|-----------|
| `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs:316,325` | `Database.ExecuteSqlRaw(Async)`: selbst gebautes `INSERT ... ON CONFLICT(...) DO UPDATE` (SQLite-Upsert) für `PlaylistBackfillMarkers`, Parameter per `SqliteParameter`, Tabellenname aus `Model.FindEntityType(...).GetTableName()` |
| `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` | Direkte `DbCommand`-Statements (kein EF-SQL): `PRAGMA foreign_keys OFF/ON` (Zeilen ~338/400), `PRAGMA foreign_key_check` (~1119), `DELETE FROM`, `INSERT INTO`, `SELECT`, `UPDATE` für Restore; SQLite-Erkennung per Typname (`IsSqliteConnection`, ~1139) |
| `VideoWebPlayer/Migrations/*.cs` | `migrationBuilder.Sql(...)` in 6 Daten-Migrationen (Dedup-Merges, Normalisierungen); `migrationBuilder.InsertData` in `20261025112747_AddProgramClipGroups` |

## `EF.Functions.*` (provider-übersetzte Funktionen)

| Fundstelle | Umsetzung |
|------------|-----------|
| `VideoWebPlayer/Controllers/ItemsController.cs:233` | `EF.Functions.Like(AppDbFunctions.LowerInvariant(e.Name), $"%{escaped}%", "\\")` — LIKE über der benutzerdefinierten Funktion `lower_invariant`; Escape-Char `"\\"` |
| `VideoWebPlayer/Services/ProgramClipGroupService.cs:133` | `EF.Functions.Like(mi.Name, $"%{escaped}%", "\\")` — LIKE direkt auf der Spalte |

## Gefilterte Indizes (`HasFilter`) und Check-Constraint

| Fundstelle | Index / Constraint |
|------------|--------------------|
| `ContinueWatchingEntryConfiguration.cs:14–35` | 4 gefilterte Unique-Indizes (`[MovieId] IS NOT NULL`, `[TVShowEpisodeId] IS NOT NULL`, jeweils ± `AND [PlaylistId] IS NULL` für die NoPlaylist-Varianten `IX_ContinueWatchingEntries_UserId_MovieId_NoPlaylist` / `IX_ContinueWatchingEntries_UserId_TVShowEpisodeId_NoPlaylist`) |
| `ProgramRuleCursorConfiguration.cs:32–35` | Composite-Unique `(ProgramRuleId,StrandKey)` + gefilterter Unique `IX_ProgramRuleCursors_ProgramRuleId_NullStrandKey` (`[StrandKey] IS NULL`) — NULL-Semantik-Umgehung |
| `WatchedEntryConfiguration.cs:14–25` | `HasCheckConstraint CK_WatchedEntries_ExactlyOneTitle` (XOR über zwei nullable FKs) + 2 gefilterte Unique-Indizes |

Hintergrund: SQLite behandelt NULLs in Unique-Indizes als paarweise verschieden; die gefilterten
Indizes sind die projektweite Konvention, Eindeutigkeit trotz NULL-Spalten zu erzwingen.

## Spalten-Collation `NOCASE`

`UseCollation("NOCASE")` auf den `Name`-Spalten von `Playlist`, `ProgramClipGroup`, `ProgramRule`
und `TVChannel` (je Konfigurationsdatei Zeile ~19) — case-insensitive Vergleiche/Unique-Indizes
auf SQLite-Ebene.

## Standardwerte (`HasDefaultValue`, 8 Stellen)

`MovieActorConfiguration`/`TVShowEpisodeActorConfiguration` (`Order` = 0), `PlaylistConfiguration`
(`SortMode` = `ByReleaseDate`), `ProgramClipGroupConfiguration` (`IsSystem` = false),
`ProgramRuleConfiguration` (`Priority` = 0, `PlaceholderGrace` = `DefaultPlaceholderGrace`,
`IsActive` = true, `ValidityMode` = `Unrestricted`).

## Wertkonverter / UTC-Konvention

| Fundstelle | Umsetzung |
|------------|-----------|
| `ApplicationDbContext.ConfigureConventions` (~Zeile 700) | Globale `HaveConversion` für `DateTime`/`DateTime?` (`UtcDateTimeConverter`, `UtcNullableDateTimeConverter` in `Data/UtcDateTimeConverters.cs`) |
| Opt-outs in 6 Konfigurationen | `HasConversion((ValueConverter?)null)` auf 18 Spalten: `Genre.StartDate/EndDate`, `MovieCollection.ReleaseDate/PremieredAt/EndedAt`, `Movie.ReleaseDate/PremieredAt/EndedAt`, `TVShow.*` (3), `TVShowSeason.*` (3), `TVShowEpisode.*` (3), `RecentEntry.PublishedAt` — abgesichert durch `DateTimeKindUtcTests` (18 auditierte Nicht-UTC-Spalten) |

## Benutzerdefinierte Datenbankfunktion

| Fundstelle | Umsetzung |
|------------|-----------|
| `AppDbFunctions.LowerInvariant` (`Data/AppDbFunctions.cs:16`) | `[DbFunction("lower_invariant")]`-Methode |
| `ApplicationDbContext.OnModelCreating` (~Zeile 761) | `modelBuilder.HasDbFunction(...)` — Modell-Registrierung für die Übersetzung |
| `ApplicationDbContext`-Konstruktor (~Zeile 36) | `sqliteConnection.CreateFunction<string?, string?>("lower_invariant", AppDbFunctions.LowerInvariant)` wenn `Database.IsRelational()` und `SqliteConnection` — Laufzeit-Registrierung auf der Verbindung (SQLite hat die Funktion nicht von sich aus) |

## Gemappte CLR-Typen jenseits von DateTime

`TimeOnly` (`Setup.ProgramScheduleAgeWindow*Local` 4×, `ProgramRule.TimeOfDay`),
`DateOnly` (`ProgramRule.SingleDate`, `ValidFrom`, `ValidTo`), `TimeSpan`
(`MediaItem.Duration`, `ProgramRule.SlotDuration`, `PlaceholderGrace`) — SQLite-Provider-Typzuordnung;
in `VideoWebPlayerBackupData.ToDbValue` für den Restore teilweise über den
`JsonSerializer`-Fallback abgedeckt (kein expliziter `TimeOnly`/`DateOnly`/`TimeSpan`-Zweig).

## Provider-Fallbacks / Provider-Erkennung

| Fundstelle | Umsetzung |
|------------|-----------|
| `ApplicationDbContext.PlaylistBackfillMarking.cs:67,111` | `Database.IsRelational()`-Zweig: relationales SQL-Upsert vs. getrackter InMemory-Fallback (nur Tests) |
| `ApplicationDbContext`-Konstruktor | `Database.IsRelational() && GetDbConnection() is SqliteConnection` |
| `VideoWebPlayerBackupData.IsSqliteConnection` (~Zeile 1139) | Typname-Prüfung `Contains("Sqlite")` statt `is SqliteConnection` (Paketunabhängigkeit) |

## Migration-Ausführung in Tests

`db.Database.GetService<IMigrator>()` in `SetupsSingleRowMigrationTests.cs` (2×) und
`ProgramRuleCursorNullStrandKeyMigrationTests.cs` (2×) — Migrationen werden bis zu einem
benannten Vorgängerstand (`PredecessorMigration`) gefahren, Alt-Daten geseedet, dann bis
`latest` migriert; verifiziert echte Migration-SQL statt `EnsureCreated`.

## EF-InMemory-Tests (erzwingen weder Unique-Indizes noch FKs noch Löschverhalten)

17 Dateien nutzen `UseInMemoryDatabase`: `BackupSettingsServiceTests`, `Components/LiveTvTests`,
`Controllers/PicturesControllerPlaylistCoverTests`, `Helpers/ContinueWatchingServiceTestBase`,
`Helpers/NavMenuTestContext`, `ItemsControllerMetadataTests`, `RestoreBackupJobServiceTests`,
`RestoreInProgressMiddlewareTests`, `Services/Backups/VideoWebPlayerBackupFacadeTests`,
`Services/MediaMetadataEditorServiceTests`, `Services/PlaylistBackfillMarkerHookTests` (enthält
zusätzlich SQLite-Fälle), `Services/UpdateBackupCoordinatorTests`, `Services/UpdateBackupEventBinderTests`,
`Services/UpdateSettingsServiceTests`, `Services/UpdateSettingsServiceTests_Iis`,
`Services/VideoWebPlayerUpdateBackupServiceTests`, `VideoWebPlayerAutomaticBackupRunnerTests`.

Die constraint-relevanten Tests laufen dagegen über `ProgramScheduleTestDb`, `PairingTestDb`,
`PlaylistServiceTestBase`, `ItemsControllerTestFactory` oder direkt über `SqliteConnection`
(`file:...?mode=memory&cache=shared`) gegen echtes SQLite — siehe `tests.md`.
