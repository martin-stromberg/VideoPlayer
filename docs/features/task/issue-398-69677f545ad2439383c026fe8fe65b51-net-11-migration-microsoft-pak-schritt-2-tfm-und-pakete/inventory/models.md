# Datenmodell, Migrationen und Backup-Datenstruktur

Die Anforderung betrifft das EF-Core-Modell nur indirekt: Nach der Anhebung auf `net11.0` und die Microsoft-Paketlinie muss der Modellvergleich gegen die letzte Migration laufen. Hier ist der Ausgangsbestand festgehalten.

## `ApplicationDbContext`

Datei: `VideoWebPlayer/Data/ApplicationDbContext.cs`

- Basisklasse: `IdentityDbContext<ApplicationUser>` (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`), `partial class`.
- 47 `DbSet<…>`-Eigenschaften (u. a. `MediaSources`, `MediaSourceUsers`, `MediaCollections`, `MediaItems`).
- Konsumenten: zahlreiche Controller (u. a. `ActorsController`, `AuthController`, `EpisodesController`, `ItemsController`, `SourcesController`), Dienste und Backup-Klasse.

## Migrationen

Verzeichnis: `VideoWebPlayer/Migrations/`

- 87 Migrationen (je `.cs` und `.Designer.cs`; zusammen mit dem Snapshot 175 Dateien).
- Letzte Migration: `20261108204836_AddSetupTvSenderOnAir` (Spalte `Setups.TvSenderOnAir`, nicht null, Standard `true`; laut Release Notes).
- Snapshot: `ApplicationDbContextModelSnapshot.cs` (Klasse `ApplicationDbContextModelSnapshot`, Methode `BuildModel`).

### Modellvergleich (Ausgangszustand)

Befehl: `dotnet ef migrations has-pending-model-changes` im Verzeichnis `VideoWebPlayer` (dotnet-ef 11.0.0, global installiert).

Ergebnis: `No changes have been made to the model since the last migration.` Exit 0.
Protokoll: `test-results/ef-pending-model-changes.log` (lokale Rohausgabe, durch `*.log` in `.gitignore` nicht versioniert, daher kein Link).

Konsequenz für die Anforderung: Ohne Modelländerung durch die Paketanhebung ist keine neue Migration und kein neuer Eintrag in `VideoWebPlayerBackupData` nötig. Ob die Anhebung von EF Core 11 das Modell verändert (z. B. Standardwerte, Konventionen), zeigt erst der erneute Lauf nach der Umstellung.

## Identity-Schema

- `ApplicationUser` ist die Identity-Benutzerklasse (Basis für `IdentityDbContext<ApplicationUser>`).
- Das Identity-Schema entsteht über die Migrationen; es gibt keine separate Identity-Migration.
- Relevant für Schritt 2: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` und `Microsoft.AspNetCore.Authentication.JwtBearer` (beide `10.0.16`).

## `VideoWebPlayerBackupData` (Backup-Datenstruktur)

Datei: `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`

Konstruktor (Zeile 221) erhält `ApplicationDbContext`, `IWebHostEnvironment`, `ILogger<VideoWebPlayerBackupData>` und optional `VideoWebPlayerBackupDataFactory`. Öffentliche Methoden: `WriteToAsync` (Zeile 242) und `ReadFromAsync` (Zeile 286).

Statische Felder für optionale Wiederherstellung (Alt-Backups ohne diese Tabellen/Spalten):

| Feld | Zeile | Inhalt |
|------|-------|--------|
| `OptionalRestoreTables` (`HashSet<string>`) | 23 | Tabellen, die in Alt-Backups fehlen dürfen, z. B. `UpdateSettings`, `UnlockedMediaEntries`, `WatchedEntries`, `Actors`, `Playlists`, `PlaylistEntries` usw. |
| `OptionalRestoreColumns` (`HashSet<string>`) | 51 | Spalten im Format `Tabelle.Spalte`, z. B. `Setups.ApplicationTitle`, `Setups.ContinueWatchingEndThresholdSeconds`, `TVShowEpisodes.GeneratedBackgroundPictureId`, `Movies.IsManuallyEdited` |
| `OptionalRestoreBoolDefaults` | 137 | Standardwerte für fehlende bool-Spalten |
| `OptionalRestoreLongDefaults` | 157 | Standardwerte für `long`-Spalten (`ContinueWatchingEntries.ListOrder`) |
| `OptionalRestoreIntDefaults` | 162 | Standardwerte für `int`-Spalten (u. a. `Setups.ProgramScheduleHorizonHours`, `Setups.ProgramScheduleContentScope`, `MediaSources.SourceType`) |
| `OptionalRestoreTimeSpanDefaults` | 179 | `ProgramRules.PlaceholderGrace` |
| `OptionalRestoreTimeOnlyDefaults` | 184 | Jugendschutzfenster der `Setups` (`ProgramScheduleAgeWindow*`) |

Die jüngste Spalte `Setups.TvSenderOnAir` ist ebenfalls eingetragen (Spalten-Set Zeile 126, Bool-Standard `true` Zeile 152). Ein eigener Regressionstest liegt in `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_TvSenderOnAir.cs`.

### Tests zur Backup-Datenstruktur

Datei: `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_DevicePairing.cs`

- `ReadFromAsync_LegacyBackupWithoutPairedDevices_RestoresSuccessfully`
- `ReadFromAsync_LegacyBackupWithoutPairingCodes_RestoresSuccessfully`
- `ReadFromAsync_LegacyBackupWithoutRefreshTokens_RestoresSuccessfully`
- `ReadFromAsync_LegacyBackupWithoutAllDevicePairingTables_RestoresSuccessfully`
- `ReadFromAsync_LegacyBackupWithoutPairingCodeBootstrapColumns_RestoresWithAdminCodeKind`
- `WriteToAndReadFromAsync_CurrentBackup_RestoresAllDevicePairingTablesCompletely`

Weitere Backup-Tests (z. B. `VideoWebPlayerBackupDataTests_ProgramSlotIsClipFill`) liegen im selben Verzeichnis. Alle Backup-Tests liefen im regulären Lauf grün (siehe [tests.md](tests.md)).

## Nicht relevant für diese Anforderung

- Enums und Interfaces des Datenmodells: keine Änderung durch die Anforderung; nicht dokumentiert.
