# Interfaces

## Projekt-eigene Interfaces

### `IBackgroundProcessingGate`
Datei: `VideoWebPlayer/Services/Backups/IBackgroundProcessingGate.cs`

| Methode | Parameter | Rückgabewert | Zweck |
|---------|-----------|--------------|-------|
| `EnterOperationAsync` | `string name, CancellationToken` | `Task<IAsyncDisposable>` | Hintergrundoperation anmelden (blockiert Restore-Pause) |
| `PauseForRestoreAsync` | `CancellationToken` | `Task<IAsyncDisposable>` | Hintergrundarbeit für die Dauer eines Restores pausieren |

### `IPlaylistBackfillSignal`
Datei: `VideoWebPlayer/Services/PlaylistBackfillSignal.cs`

| Methode | Parameter | Rückgabewert | Zweck |
|---------|-----------|--------------|-------|
| `NotifyMarkersWritten` | – | `void` | Weckt den Playlist-Backfill-Worker nach geschriebenen `PlaylistBackfillMarkers` |

### `IProgramScheduleSignal`
Datei: `VideoWebPlayer/Services/ProgramScheduleSignal.cs`

| Methode | Parameter | Rückgabewert | Zweck |
|---------|-----------|--------------|-------|
| `NotifyScheduleChanged` | – | `void` | Weckt den Sendeplan-Worker nach planrelevanten Änderungen |
| `NotifyScheduleChangedNow` | – | `void` | Sofortige Variante |

## Externe Interfaces aus `msTools.Backup` (NuGet `1.1.0-RC.4`)

Vom Projekt implementiert bzw. konsumiert (Signaturen aus den Verwendungsstellen abgeleitet;
die Paketquelle liegt außerhalb des Repos):

| Interface | Implementiert von | Zentrale Member |
|-----------|-------------------|-----------------|
| `IBackupData` | `VideoWebPlayerBackupData` | `Name`, `ContentType`, `WriteToAsync(Stream, CancellationToken)`, `ReadFromAsync(Stream, CancellationToken)` |
| `IBackupDataSource` | `VideoWebPlayerBackupDataSource` | `GetBackupDataAsync(CancellationToken)` → `IReadOnlyList<IBackupData>` |
| `IBackupDataFactory` | `VideoWebPlayerBackupDataFactory` | `Create(string contentType, string name)` → `IBackupData` |
| `IBackupRestoreGuard` | `VideoWebPlayerBackupRestoreGuard` | `EnterRestoreAsync(CancellationToken)` → `Task<IAsyncDisposable>` |
| `IAutomaticBackupRunner` | `VideoWebPlayerAutomaticBackupRunner` | `RunAutomaticBackupAsync(BackupGeneration, CancellationToken)` → `Task<BackupOperationResult>` |
| `IBackupService` | (msTools-intern; konsumiert von `VideoWebPlayerBackupFacade`) | `RestoreAsync(fileName, factory, ct)` u. a. |
| `IBackupOptionsProvider` | `BackupSettingsService` | Backup-Konfiguration (`Backups`-Sektion: `Path` = `Data/Backups`, Retention-Zähler) |
| `IBackupOperationHistory` | `InMemoryBackupOperationHistory` (msTools) | Backup-/Restore-Verlauf (speicherintern) |

Registrierung: `ServiceCollectionExtensions.cs` Zeilen 288–302; Middleware `app.UseBackups()`
(msTools) in `WebApplicationExtensions.UseVideoWebPlayer` Zeile 118.
