# Bestandsaufnahme: Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11 verifizieren (Schritt 4)

Bestandsaufnahme der EF-Core-/SQLite-Datenhaltung (`ApplicationDbContext`, Konfigurationen,
Migrationen, benutzerdefinierte Funktion), des Backup-/Restore-Pfads (`VideoWebPlayerBackupData`
über `msTools.Backup`), des Startpfads (`MigrateDatabase`) und der SQLite-Testabdeckung —
bezogen auf `requirement.md` dieses Feature-Ordners.

## Zusammenfassung

- **Provider und Kontext:** Einziger Provider ist SQLite (`UseSqlite`, `Microsoft.EntityFrameworkCore.Sqlite` 11.0.1, TFM `net11.0`, SDK `11.0.101` via `global.json`). `ApplicationDbContext` : `IdentityDbContext<ApplicationUser>`, 48 eigene `DbSet`s plus Identity-Tabellen; Datei ist cp1252-kodiert (Lesetools brauchen Umkodierung).
- **Modellkonfiguration:** 43 `IEntityTypeConfiguration`-Klassen unter `Data/Configurations/` via `ApplyConfigurationsFromAssembly` (Anforderungsangabe „43" bestätigt). Charakteristik für die EF-11-Prüfung: 7 gefilterte Unique-Indizes (NULL-Semantik-Umgehungen), 1 Check-Constraint (`WatchedEntries`), 8 `HasDefaultValue`, explizite `DeleteBehavior` (Cascade als Standard, `Restrict` bei `MediaCollection.ParentMediaCollection`, `SetNull` bei `ContinueWatchingEntry.Playlist`), globale UTC-`DateTime`-Konvention über `ConfigureConventions` mit 18 Opt-out-Spalten in 7 Konfigurationen, gemappte `TimeOnly`/`DateOnly`/`TimeSpan`-Eigenschaften.
- **`lower_invariant`:** doppelt registriert — `HasDbFunction` im Modell (`OnModelCreating` ~Zeile 761) plus `SqliteConnection.CreateFunction` im Kontext-Konstruktor. Einzige Aufrufstelle `ItemsController.ApplySearchFilter` (Zeile 233) innerhalb `EF.Functions.Like` mit Escape-Zeichen; zweite LIKE-Stelle ohne UDF in `ProgramClipGroupService:133`.
- **Massen-DML:** 38 `ExecuteDeleteAsync`/`ExecuteUpdateAsync`-Aufrufe in 10 Dateien; rohes SQL nur im Backfill-Marker-Upsert (`INSERT ... ON CONFLICT`) und im Restore-Pfad (direkte `DbCommand`s + `PRAGMA foreign_keys`/`foreign_key_check`).
- **Migrationen:** 87 Migrationen, letzte `20261108204836_AddSetupTvSenderOnAir`; Snapshot-`ProductVersion` `10.0.12` (aus EF-10-Zeit, kein Modell-Drift laut Schritt 2 `has-pending-model-changes` = „no pending model changes"). Datenmigrationen per `migrationBuilder.Sql` vorhanden (Dedup-Merges mit eigener Gewinnerregel).
- **Backup/Restore:** `VideoWebPlayerBackupData` (1252 Zeilen) serialisiert alle Modelltabellen in ein ZIP (`entities/*.json` + `index.json`, `SchemaVersion = 1`, ProviderId `VideoWebPlayer.ApplicationDbContext`). Alt-Backup-Toleranz über `OptionalRestoreTables` (25), `OptionalRestoreColumns` (74), `IgnoredRestoreColumns` (4) und typisierte Restore-Defaults; Tabellen-/Spaltenliste folgt dem **EF-Modell** (`_db.Model`), nicht dem DB-Schema. Restore: `PRAGMA foreign_keys = OFF` → volles `DELETE`/`INSERT` in einer Transaktion → `foreign_key_check` vor Commit; NULL-StrandKey-Cursor-Dedup repliziert die Migrations-Gewinnerregel.
- **Startpfad:** `Program.cs:43` → `MigrateDatabase()` → `db.Database.Migrate()`; Datenbankdatei `Data/WebVideoPlayer.db` (relativ zum Content-Root, Verzeichnis betreiberseitig). Anwendungs-Datenupgrades (`DataUpgradeManager`, `CurrentVersion = 9`) laufen aus `MediaSourceScanService`, nicht beim Start.
- **Testabdeckung (Ist):** Alt-Backup-Muster `LegacyBackupArchiveBuilder` + `VideoWebPlayerBackupDataTests*` (16 Dateien, 54 Tests) gegen echtes SQLite; Unique-Index-/FK-/Löschverhalten-Tests gegen echtes SQLite u. a. `ProgramRuleCursorUniquenessTests`, `ProgramClipGroupTests`, `SetupsSingleRowMigrationTests`/`ProgramRuleCursorNullStrandKeyMigrationTests` (echte `IMigrator`-Läufe Vorgänger→latest), `ApplicationDbContextTests`, `PlaylistServiceTests_*` (233); `lower_invariant`-Pfad durch `ItemsControllerTests_Search` (31) abgedeckt; UTC-Konvention durch `DateTimeKindUtcTests` (7). 17 Testdateien laufen gegen EF InMemory und sichern Constraints **nicht** ab.
- **Testlücken (beschreibend):** kein automatisierter Test, der eine Datenbank auf Alt-Migrationsstand unter `Migrate()`/`MigrateDatabase()` hochfährt und den Datenbestand danach prüft (die Migrationstests fahren gezielt Vorgänger→latest und prüfen Migrationswirkung, nicht den Startpfad); kein Test eines realen Alt-Archivs aus einer `net10.0`-Installation (bestehende Tests bauen Alt-Stände archivseitig aus dem aktuellen Schema).

**Test-Ausgangszustand:** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`
(Debug, ungefiltert) → **Exit 0, 3029 erfolgreich, 0 fehlgeschlagen, 2 übersprungen
(gesamt 3031), 6 m 51 s**. Keine nachgewiesenen Fehler; die drei bekannt instabilen Tests
sind im Ausgangslauf grün. Details und Nachweis: [Tests](inventory/tests.md).

## Details

- [Datenmodell und EF-Konfiguration](inventory/models.md)
- [Logik: Kontext, Backup/Restore, Startpfad](inventory/logic.md)
- [Enums](inventory/enums.md)
- [Interfaces](inventory/interfaces.md)
- [Querschnitt: repoweite EF-Core-/SQLite-Nutzungsmuster](inventory/querschnitt.md)
- [Tests: Ausgangszustand und bestehende Abdeckung](inventory/tests.md)
