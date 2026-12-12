# EF-Core-Migrationen, Datenkontext und Backup-Datenstruktur

Stand: HEAD `e13c1560f08c81aa684cd9118bf76c70996b24ef`.

## Datenkontext und Provider

- `VideoWebPlayer/Data/ApplicationDbContext.cs`: Hauptkontext (`ApplicationDbContext`).
- `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs`: partielle Klasse.
- `VideoWebPlayer/Data/AppDbFunctions.cs`: vorhanden (Anforderung nennt sie).
- `VideoWebPlayer/Data/Configurations/`: 43 Konfigurationsdateien (`IEntityTypeConfiguration`-Klassen, `git ls-files`).
- Provider: SQLite. `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:162`: `services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));`
- Identity: `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:165`: `services.AddIdentityCore<ApplicationUser>(...)`.
- Auth-Registrierung: `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:84` (`AddAuthentication`), `:90` (`AddIdentityCookies`), `:92` (`AddJwtBearer`).

## EF-Core-Migrationen

- Verzeichnis: `VideoWebPlayer/Migrations/`.
- Anzahl: 87 Migrationsdateien (`*.cs`, ohne Designer und Snapshot) und 87 `*.Designer.cs`.
- Letzte Migration (lexikografisch/zeitlich): `VideoWebPlayer/Migrations/20261108204836_AddSetupTvSenderOnAir.cs`.
- Model-Snapshot: `VideoWebPlayer/Migrations/ApplicationDbContextModelSnapshot.cs`. Dort steht die Annotation `ProductVersion` = `10.0.12` (Zeile 18).
- Designer-Annotationen `ProductVersion`: 59 Designer-Dateien mit `10.0.x` (Details in `net10-fundstellen.md`, Abschnitt B).
- Eine Migration für die Anforderung ist derzeit nicht vorhanden. Ob eine neue Migration nötig wird, ist nicht Bestandteil dieser Bestandsaufnahme.

## Backup-Datenstruktur `VideoWebPlayerBackupData`

Datei: `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`

| Fundstelle | Inhalt |
|---|---|
| Zeile 19 | `public sealed class VideoWebPlayerBackupData : IBackupData` |
| Zeile 21 | `CurrentSchemaVersion = 1` |
| Zeilen 23-49 | `OptionalRestoreTables` (`HashSet<string>`, `OrdinalIgnoreCase`). Einträge u. a. `UpdateSettings`, `UnlockedMediaEntries`, `WatchedEntries`, `Actors`, `MovieActors`, `TVShowEpisodeActors`, `ProgramRuleClipGroups` (Zeilen 25-31 gesehen) |
| Zeilen 51-127 | `OptionalRestoreColumns` (`HashSet<string>`, Schlüssel `Tabelle.Spalte`). Einträge beginnen mit `Setups.ApplicationTitle` (Zeile 53) und enthalten u. a. `TVShowEpisodes`, `Pictures`, `ContinueWatchingEntries`, `Movies`, `MovieActors.Role` (Zeile 70) |
| Zeile 601 | Verwendung: `if (OptionalRestoreTables.Contains(expected.Name))` |
| Zeile 1152 | Verwendung: `=> OptionalRestoreColumns.Contains($"{tableName}.{columnName}");` |

Weitere Dateien im Backup-Bereich (Namen laut `git ls-files`): `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataFactory.cs`, `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupDataSource.cs`.

Die Anforderung nennt genau diese beiden Sets (`OptionalRestoreTables`, `OptionalRestoreColumns`). Der Code enthält sie in dieser Form.

## Backup- und Restore-Tests

Ob die Tests gegen SQLite oder EF InMemory laufen (`git show HEAD:<Datei>` geprüft):

| Testdatei | Provider | Hinweis |
|---|---|---|
| `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests.cs` | SQLite (indirekt) | nutzt `LegacyBackupArchiveBuilder` |
| `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_*.cs` (15 Dateien: AgeRatings, AgeWindows, ClipGroups, DevicePairing, HiddenInMenu, LiveStreamStandbyMediaItem, ProgramRuleLinks, ProgramRuleValidity, ProgramScheduleContentScope, ProgramSlotIsClipFill, StrandKey, Trailer, TvSenderEnabled, TvSenderOnAir, TvSenderUserAccess) | SQLite (indirekt) | Legacy-Backup-Regressionen, über `LegacyBackupArchiveBuilder` |
| `VideoWebPlayer.Tests/Services/Backups/LegacyBackupArchiveBuilder.cs` | SQLite | `UseSqlite(connection)` (Zeile 40); Hilfsklasse für Alt-Backups |
| `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupFacadeTests.cs` | EF InMemory | `UseInMemoryDatabase` |
| `VideoWebPlayer.Tests/RestoreBackupJobServiceTests.cs` | EF InMemory | `UseInMemoryDatabase` (Zeile 55) |
| `VideoWebPlayer.Tests/RestoreInProgressMiddlewareTests.cs` | EF InMemory | `UseInMemoryDatabase` |
| `VideoWebPlayer.Tests/BackupSettingsServiceTests.cs` | EF InMemory | `UseInMemoryDatabase` |
| `VideoWebPlayer.Tests/Services/UpdateBackupCoordinatorTests.cs` | EF InMemory | `UseInMemoryDatabase` |
| `VideoWebPlayer.Tests/Services/UpdateBackupEventBinderTests.cs` | EF InMemory | `UseInMemoryDatabase` |
| `VideoWebPlayer.Tests/Services/VideoWebPlayerUpdateBackupServiceTests.cs` | EF InMemory | `UseInMemoryDatabase` |
| `VideoWebPlayer.Tests/VideoWebPlayerAutomaticBackupRunnerTests.cs` | EF InMemory | `UseInMemoryDatabase` |
| `VideoWebPlayer.Tests/Services/Backups/BackupUploadSessionServiceTests_*.cs` (5 Dateien) | kein Datenbankprovider | Upload-Sitzung, Mock/Helfer |
| `VideoWebPlayer.Tests/BackupUploadE2ETests.cs`, `VideoWebPlayer.Tests/BackupsControllerAuthorizationTests.cs` | kein direkter Provider | Controller-/E2E-Bezug |

Hinweis: Die Anforderung verlangt einen Regressionstest mit Alt-Backup. Die Tests `VideoWebPlayerBackupDataTests_*` mit `LegacyBackupArchiveBuilder` erfüllen dieses Muster bereits für die 15 aufgeführten Dateien.

## Unique-Index-, Fremdschlüssel- und Löschverhaltens-Tests

| Testdatei | Provider | Was abgesichert wird (laut Dateiname/Kommentar) |
|---|---|---|
| `VideoWebPlayer.Tests/ProgramRuleCursorUniquenessTests.cs` | SQLite über `ProgramScheduleTestDb` (`UseSqlite(connection)`, Hilfsklasse Zeile 33) | Unique-Index auf `ProgramRuleCursors` (Kommentar: EF InMemory erzwingt den Index nicht). Test wirft `DbUpdateException` |
| `VideoWebPlayer.Tests/ProgramRuleCursorNullStrandKeyMigrationTests.cs` | SQLite | Migrationsverhalten NULL-StrandKey |
| `VideoWebPlayer.Tests/SetupsSingleRowMigrationTests.cs` | SQLite | Single-Row-Index `Setups` |
| `VideoWebPlayer.Tests/ApplicationDbContextTests.cs` | SQLite (`DeleteTestContext`) | Löschverhalten im DbContext |
| `VideoWebPlayer.Tests/Services/PlaylistServiceTests_DeleteWithConflictResolution.cs` | SQLite über `PlaylistServiceTestBase` | Löschen mit Konfliktauflösung |
| `VideoWebPlayer.Tests/Services/PlaylistServiceTests_Exclusion.cs`, `PlaylistServiceTests_AddMedia.cs`, `PlaylistServiceTests_GetEntries.cs`, `PlaylistServiceTests_PublicContinueWatching.cs`, `PlaylistServiceTests_RemoveMediaWithContinueWatching.cs` | Basisklasse bzw. Provider nicht per Grep eindeutig zugeordnet | Fremdschlüssel-/Löschbezug (Namen laut `git grep`) |
| `VideoWebPlayer.Tests/ProgramClipGroupTests.cs`, `VideoWebPlayer.Tests/TvSenderUserAccessTests.cs` | SQLite über `ProgramScheduleTestDb` | Fremdschlüssel-/Löschbezug (Dateinamen-Hinweis) |
| `VideoWebPlayer.Tests/ProgramRuleServiceTests_Channel.cs` | SQLite über `PairingTestDb` | Kanal-/Regelbezug |
| `VideoWebPlayer.Tests/Services/WatchedStatusServiceTests.cs` | SQLite | `UseSqlite` |
| `VideoWebPlayer.Tests/Services/LiveStreamStandbyProviderTests.cs`, `VideoWebPlayer.Tests/Services/ContinueWatchingPlaylistBindingTests.cs` | Provider nicht per Grep eindeutig | Fremdschlüssel-/Löschbezug laut `git grep` |

Gesamtzahl: Die Testsuite nutzt in 17 Dateien `UseInMemoryDatabase` und in 45 Dateien `UseSqlite` (direkt oder über Helfer, `git grep -l`). Dateien, deren Provider nur über eine Basisklasse oder Helfer läuft, sind in der Tabelle mit dem Helfer genannt.

## Testlücke (rein beschreibend)

- Die Tests `ProgramRuleCursorUniquenessTests` und `SetupsSingleRowMigrationTests` nutzen SQLite und sichern Unique-Verhalten ab.
- Restore-Tests mit EF InMemory: `VideoWebPlayerBackupFacadeTests`, `RestoreBackupJobServiceTests`, `RestoreInProgressMiddlewareTests`. EF InMemory erzwingt Fremdschlüssel und Unique-Indizes nicht (Kommentar in `ProgramRuleCursorUniquenessTests.cs`). Die Legacy-Backup-Tests `VideoWebPlayerBackupDataTests_*` laufen über `LegacyBackupArchiveBuilder` gegen SQLite. Ob ein Restore-Test mit Fremdschlüsselprüfung existiert, wurde nicht vollständig geprüft.
