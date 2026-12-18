# Bestandsaufnahme: Interfaces und Verträge

## `msTools.Updater.IAutoUpdateSource`
Quelle: `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`

| Methode | Parameter | Rückgabewert | Zweck |
|---------|-----------|--------------|-------|
| `CheckAsync` | `CancellationToken` | `Task<AutoUpdateCheckResult>` | prüft die konfigurierte Quelle auf eine verfügbare Release |
| `DownloadAsync` | `AutoUpdatePackageDescriptor`, `targetPath`, `maxBytes`, `CancellationToken` | `Task` | lädt das ausgewählte Paket unter Berücksichtigung eines Größenlimits |

Implementierungen im Bestand: `AutoUpdateGithubSource` (produktiv verwendet) und `AutoUpdateLocalFolderSource` (offline/lokal; verwendet das interne kanonische Manifestmodell).

## `msTools.Updater.IAutoUpdatePlatformResolver`
Quelle: `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`

| Methode/Eigenschaft | Parameter | Rückgabewert | Zweck |
|---------------------|-----------|--------------|-------|
| `CurrentRuntimeIdentifier` | – | string | aktuelle RID, auf Windows/Linux fest `win-x64`/`linux-x64` |
| `CurrentPlatform` | – | string | aktuelle Plattform (`windows`/`linux`) |
| `SelectPackage` | `AutoUpdateReleaseInfo` | `AutoUpdatePackageDescriptor?` | wählt das zur aktuellen Plattform passende Paket |

## `msTools.Updater.IInstalledVersionProvider`
Quelle: `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`

| Methode | Parameter | Rückgabewert | Zweck |
|---------|-----------|--------------|-------|
| `GetAsync` | `CancellationToken` | `Task<InstalledReleaseInfo?>` | liefert die Version der aktuell installierten Instanz; Standardimplementierung liest `release-metadata.json` |

## `msTools.Backup`-Vertrag für die Update-Datensicherung
Quelle: `msTools.Backup` und `VideoWebPlayer/Services/Backups`

Der Updatepfad erzeugt keine neue Backup-Technologie. `msTools.Backup` liefert Export/Import der Anwendungsdaten als `.bak`-ZIP mit `manifest.json` und datenbankspezifischen Einträgen. Die Admin-Oberfläche erzeugt manuelle Backups und startet Restore-Jobs; `UpdateBackupCoordinator`/`UpdateBackupEventBinder` binden dieselbe Sicherung an den automatischen Updatepfad.

## GitHub-/CI-Verträge

| Vertrag | Aktuelle Erwartung |
|---------|-------------------|
| Release-Asset-Namen | exakt `release-win-x64.zip`, `release-linux-x64.zip`, `update.json` |
| Reparaturpfad | bei vorhandenem, unvollständigem stabilem Release wird das Tag ausgecheckt und nur das Tooling aus dem Trigger-Commit ergänzt |
| Coverage | Cobertura-XML aus `XPlat Code Coverage`, aggregiert mit ReportGenerator `5.6.3`; Schwellenwert 70 % Zeilenabdeckung |
| Vulnerability-Scan | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`; Befundmarker `has the following vulnerable packages` oder `Severity` führen zu Exit 1 |
