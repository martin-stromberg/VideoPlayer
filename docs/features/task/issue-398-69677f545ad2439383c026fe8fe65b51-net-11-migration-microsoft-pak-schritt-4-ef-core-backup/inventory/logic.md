# Logik: Datenbankkontext, Backup/Restore und Startpfad

Analysiert für die Anforderung „Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11
verifizieren (Schritt 4)". Stand: Commit `50087739c29730fb225495721f21c75b034335d0`.

## `ApplicationDbContext` (Datenzugriffsmethoden)

Datei: `VideoWebPlayer/Data/ApplicationDbContext.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `AddMediaSourceAsync` | public | Fügt `MediaSource` hinzu, speichert, publiziert `MediaSourceCreatedEvent` |
| `UpdateMediaSourceAsync` | public | Aktualisiert via `existingSource.Update(source)`, publiziert `MediaSourceUpdatedEvent` |
| `DeleteMediaSourceAsync` | public | Transaktionale Bulk-Löschung: **21× `ExecuteDeleteAsync` + 1× `ExecuteUpdateAsync`** über alle abhängigen Tabellen (WatchedEntries, ContinueWatchingEntries, FavoriteEntries, RecentEntries, MovieMediaItems, TVShowEpisodeMediaItems, TVShowGenres, MovieGenres, MovieActors, TVShowEpisodeActors, TVShowEpisodes, Movies, TVShowSeasons, TVShows, MovieCollections, Pictures, MediaCollections (getrackt children-first via `DeleteMediaCollectionsForSourceAsync`), GenreNames, Genres, MediaSourceUsers, MediaSources); `Pictures.EpisodeId` wird per `ExecuteUpdateAsync` auf `null` gesetzt; optionaler Hook `beforeContinueWatchingCleanupAsync` innerhalb der Transaktion; publiziert `MediaSourceDeletedEvent` + `NotifyScheduleChanged` |
| `DeleteMediaCollectionsForSourceAsync` | private | Iterative Post-Order-Traversierung (stack-sicher), löscht Collections children-first getrackt |
| `EnsureMediaCollectionExistsAsync` | public | Find-or-create `MediaCollection` per `(MediaSourceId, Path)` |
| `EnsureMovieCollectionExistsAsync` | public | Find-or-create per `(Name, MediaSourceId)` |
| `EnsureMovieExistsAsync` | public | Find-or-create per `(Name, MediaSourceId)` |
| `EnsureTVShowExistsAsync` / `EnsureTVShowSeasonExistsAsync` / `EnsureTVShowEpisodeExistsAsync` | public | Find-or-create pro Ebene |
| `GetRelationsForMediaItemAsync` | public | Lädt Beziehungskette eines `MediaItem` (Collection, Movie+MovieCollection oder Episode→Season→Show) in `MediaItemRelationResult` |
| `MediaItemRelationResult` | public class | Ergebnis-DTO der Relationsabfrage |

Publizierte Events: `MediaSourceCreatedEvent`, `MediaSourceUpdatedEvent`, `MediaSourceDeletedEvent`
(über `EventManager`), plus `_backfillSignal?.NotifyMarkersWritten()` und
`_programScheduleSignal?.NotifyScheduleChanged()` nach Backfill-Mark-Schreiben bzw. Quellenlöschung.

## `VideoWebPlayerBackupData` (Export + Wiederherstellung)

Datei: `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs` (1252 Zeilen), `sealed`,
implementiert `IBackupData` (msTools.Backup 1.1.0-RC.4).

| Element | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `CurrentSchemaVersion` | private const = 1 | Schemaversion des Archiv-`index.json`; Abweichung bricht Restore mit Fehler ab |
| `OptionalRestoreTables` | private static HashSet | 25 Tabellen (OrdinalIgnoreCase), deren Fehlen im Alt-Backup toleriert wird — u. a. `UpdateSettings`, alle Playlist-/TV-Sender-/Pairing-Tabellen |
| `OptionalRestoreColumns` | private static HashSet | 74 `Tabelle.Spalte`-Einträge, deren Fehlen toleriert wird |
| `IgnoredRestoreColumns` | private static HashSet | 4 Alt-Spalten (`MediaItems.MovieId`, `MediaItems.TVShowEpisodeId`, `MovieMediaItems.MovieId1`, `TVShowEpisodeMediaItems.TVShowEpisodeId1`), die im Archiv geduldet, aber nicht gelesen werden |
| `OptionalRestoreBoolDefaults` (16), `OptionalRestoreLongDefaults` (1), `OptionalRestoreIntDefaults` (13), `OptionalRestoreTimeSpanDefaults` (1), `OptionalRestoreTimeOnlyDefaults` (4) | private static Arrays | Ersatzwerte für fehlende Alt-Backup-Spalten beim Insert (z. B. `Setups.TvSenderOnAir`=true, `ProgramSlots.Status`=`Scheduled`) |
| `Name` / `ContentType` | public | `videowebplayer/database` bzw. `VideoWebPlayer:Database` |
| `WriteToAsync` | public | Schreibt ZIP-Archiv: pro Modelltabelle ein `entities/{Tabelle}.json` (`{"rows":[...]}` via `Utf8JsonWriter`) + `index.json` (ProviderId `VideoWebPlayer.ApplicationDbContext`, SchemaVersion, `CreatedAtUtc`, `Generation`, Tabellenliste mit Spaltennamen); `Pictures` nur mit `IsGeneratedBackground = 0`; Spezial-Selects: `TVShowEpisodes.GeneratedBackgroundPictureId`→NULL, `BackgroundImageRequiresUpdate`→1, `Playlists.CoverPictureId`→CASE nur für nutzer-hochgeladene Cover |
| `ReadFromAsync` | public | Liest ZIP, validiert (`ValidatePayloadAsync`), dann: `PRAGMA foreign_keys = OFF` (nur SQLite, Erkennung per Typname `Contains("Sqlite")`), Transaktionsbeginn, `DELETE FROM` aller Tabellen in umgekehrter Reihenfolge, tabellenweise Zeilen-Insert über `index.json`-Spaltenliste + `AddOptionalRestoreDefaults`, `DeduplicateNullStrandKeyCursorRows` für `ProgramRuleCursors` (NULL-StrandKey-Duplikate aus Alt-Backups: jüngste Zeile per `UpdatedAt`/`Id` gewinnt — selbe Regel wie die Datenmigration), `EnsureAdminAccountAsync` (wiederherstellender Admin bleibt/anonymisiert-entkonfliktet), `PRAGMA foreign_key_check` vor Commit, `PRAGMA foreign_keys = ON` im `finally` |
| `ValidatePayloadAsync` | private | ProviderId, SchemaVersion, Tabellen-/Spaltenabgleich gegen `GetTables()` (fehlende Tabelle nur ok wenn in `OptionalRestoreTables`; fehlende Spalte nur ok wenn in `OptionalRestoreColumns`; unbekannte Tabellen/Spalten sind Fehler; `IgnoredRestoreColumns` werden aus der Payload-Liste entfernt); Entry-Namen- und Pfad-Sicherheitsprüfungen |
| `GetTables` | private | Listet `_db.Model.GetEntityTypes()` mit `GetTableName()`, gruppiert nach `(Name, Schema)`, Spalten über `GetColumnName(StoreObjectIdentifier.Table)` samt `ClrType`, sortiert — **die Tabellen-/Spaltenliste folgt dem EF-Modell, nicht dem Datenbankschema** |
| `ToDbValue` | private static | `JsonElement`→CLR-Typ: string, int, long, short, byte, bool (auch numerisch), `DateTime`/`DateTimeOffset` (RoundtripKind-Parse), `Guid`, decimal, double, float, `byte[]` (Base64), Enums (String- oder Int-Form), Fallback `JsonSerializer.Deserialize` |
| `CreateRestoreUserIdMapAsync` / `ApplyRestoreUserIdMap` / `EnsureAdminAccountAsync` / `DeleteConflictingUsersAsync` | private | User-Id-Mapping des wiederherstellenden Admins auf die Backup-User-Id (NormalizedUserName/-Email-Match), Konflikt-User-Löschung über alle `UserId`-Tabellen, `IsAdmin=true` |
| `ReportRestoreProgress` | private | Fortschritt über `_factory?.Progress` (`IProgress<BackupRestoreProgress>`) |

## Weitere Backup-Klassen (`VideoWebPlayer/Services/Backups/`)

| Klasse | Rolle | Wesentliche Member |
|--------|-------|--------------------|
| `VideoWebPlayerBackupDataSource` | `IBackupDataSource` | `GetBackupDataAsync` → ein `VideoWebPlayerBackupData`-Objekt |
| `VideoWebPlayerBackupDataFactory` | `IBackupDataFactory` | `Create(contentType, name)`; `UserId` (beizubehaltender Admin) und `Progress` als Eigenschaften |
| `VideoWebPlayerBackupFacade` | Fassade über msTools `IBackupService` | `RestoreAsync(fileName, userId, confirmRestore, progress, ct)` → `_backupService.RestoreAsync(fileName, _factory, ct)`; legt Storage-Verzeichnis an |
| `RestoreBackupJobService` | Singleton, Job-Verwaltung außerhalb der Request-Lifetime | `StartRestore(fileName, userId, confirmRestore)` → `Task.Run(RunRestoreAsync)` → `VideoWebPlayerBackupFacade.RestoreAsync`; `GetSnapshot`/`RestoreBackupJobSnapshot` (Queued/Running/Succeeded/Failed) |
| `ManualBackupJobService` | Singleton | analog für manuelle Backups |
| `RestoreInProgressMiddleware` | Middleware | blockiert während eines aktiven Restore-Jobs alle Routen außer `/admin/backups*` mit 503 + `RetryAfter: 5` (JSON für API, HTML sonst) |
| `VideoWebPlayerBackupRestoreGuard` | `IBackupRestoreGuard` | `EnterRestoreAsync` → `IBackgroundProcessingGate.PauseForRestoreAsync` (pausiert Hintergrundarbeit während Restore) |
| `VideoWebPlayerAutomaticBackupRunner` | `IAutomaticBackupRunner` | `RunAutomaticBackupAsync(generation, ct)` |
| `BackupUploadSessionService` | Singleton | Chunk-Upload-Sitzungen für Backup-Restore via UI |
| `BackgroundProcessingGate` | `IBackgroundProcessingGate` | `EnterOperationAsync` / `PauseForRestoreAsync` |

DI-Registrierung: `ServiceCollectionExtensions.cs` Zeilen 288–302 (`AddBackups(configuration.GetSection("Backups"))`,
`IBackupDataSource`, `VideoWebPlayerBackupDataFactory`+`IBackupDataFactory`, `IBackgroundProcessingGate`,
`IBackupRestoreGuard`, `BackupSettingsService`+`IBackupOptionsProvider`, `IBackupOperationHistory` = `InMemoryBackupOperationHistory`,
`IAutomaticBackupRunner`, `VideoWebPlayerBackupFacade`, `ManualBackupJobService`, `RestoreBackupJobService`,
`BackupUploadSessionService`). `app.UseBackups()` (msTools-Middleware) in
`WebApplicationExtensions.UseVideoWebPlayer` Zeile 118, gefolgt von `RestoreInProgressMiddleware`.

## Anwendungsstart / Datenbankpfad

| Datei / Element | Beschreibung |
|-----------------|--------------|
| `VideoWebPlayer/Program.cs:43` | `app.MigrateDatabase()` nach `builder.Build()`, vor `app.UseVideoWebPlayer()` |
| `WebApplicationExtensions.MigrateDatabase` (Zeile 24–33) | `scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()` + `db.Database.Migrate()` — wendet ausstehende EF-Migrationen an; **keine** explizite Modell-Drift-Prüfung (EF-Core-interne `PendingModelChangesWarning` greift im `Migrate()`-Pfad) |
| `ServiceCollectionExtensions.cs:161–162` | `connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"`; `AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString))` |
| `appsettings.json:3` | `"DefaultConnection": "Data Source=Data/WebVideoPlayer.db"` — relativer Pfad unter dem Content-Root; das `Data/`-Verzeichnis wird vom Betreiber angelegt (`docs/INSTALL_Server.md`), nicht vom Code |
| `DataUpgradeManager.EnsureUpToDateAsync` | Anwendungs-Datenupgrades `Upgrade_1`–`Upgrade_9` über `Setup.DataVersion`; aufgerufen aus `MediaSourceScanService` (Zeile ~72), nicht beim Start |
| `ServiceCollectionExtensions` | `AddDatabaseDeveloperPageExceptionFilter()`; Identity über `AddIdentityCore<ApplicationUser>().AddEntityFrameworkStores<ApplicationDbContext>()` |

## `ItemsController` — `lower_invariant`-Aufrufstelle

Datei: `VideoWebPlayer/Controllers/ItemsController.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `ApplySearchFilter<T>` (Zeile ~228–234) | private static | Case-insensitive Substringsuche über `MediaBaseEntry.Name`: `search.ToLowerInvariant()`, LIKE-Escaping (`\`, `%`, `_`), dann `query.Where(e => EF.Functions.Like(AppDbFunctions.LowerInvariant(e.Name), $"%{escaped}%", "\\"))` — einzige Aufrufstelle der benutzerdefinierten DB-Funktion im Produktivcode |
| `Get*EntriesAsync` (5 Helper) | private | `GetMovieCollectionEntriesAsync`, `GetTVShowEntriesAsync`, `GetTVShowSeasonEntriesAsync`, `GetTVShowEpisodeEntriesAsync`, `GetMovieEntriesAsync` — alle rufen `ApplySearchFilter` auf |

Weitere `EF.Functions.Like`-Stelle ohne `lower_invariant`: `ProgramClipGroupService` Zeile 133
(`EF.Functions.Like(mi.Name, ...)` — Provider-LIKE, case-Sensitivität folgt SQLite-Default).
