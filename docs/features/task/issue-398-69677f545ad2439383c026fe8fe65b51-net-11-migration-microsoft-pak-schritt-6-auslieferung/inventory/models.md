# Bestandsaufnahme: Datenmodell und Manifeststrukturen

## `release-metadata.json` (Build-Artefakt)
Erzeugt in: `.github/actions/build-and-package/action.yml`

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `version` | string | Release-Version ohne führendes `v` |
| `publishedAt` | ISO-8601-UTC-String | Erzeugungszeitpunkt der Metadaten |
| `commitSha` | string | Commit, der tatsächlich gebaut wurde (`git rev-parse HEAD`) |
| `repository` | string | GitHub-Repository im Format `owner/name` |
| `runtimeIdentifier` | string | `win-x64` oder `linux-x64` |

Die Datei liegt jeweils im RID-spezifischen ZIP und wird von `ReleaseMetadataInstalledVersionProvider` gelesen.

## `update.json` (GitHub-Release-Manifest im Rezepte-Format)
Erzeugt in: `.github/actions/build-and-package/action.yml`; konsumiert von `msTools.Updater.AutoUpdateGithubSource`

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `version` | string | verfügbare Release-Version |
| `releaseNotes` | string | kurze Release-Notiz |
| `publishedAt` | ISO-8601-UTC-String | Veröffentlichungs-/Erzeugungszeitpunkt |
| `assets` | Array | plattformspezifische Pakete |
| `assets[].platform` | string | `windows` oder `linux` |
| `assets[].runtimeIdentifier` | string | `win-x64` oder `linux-x64` |
| `assets[].assetName` | string | Dateiname des Release-Assets |
| `assets[].assetUrl` | string/URI | Download-URL des Release-Assets |
| `assets[].sha256` | string | erwartete SHA-256-Prüfsumme in Kleinbuchstaben |
| `assets[].sizeBytes` | number | erwartete Dateigröße in Bytes |

`AutoUpdateGithubSource` besitzt dafür interne DTOs `GithubReleaseManifest` und `GithubReleaseAsset` und bildet sie auf `AutoUpdateReleaseInfo`/`AutoUpdatePackageDescriptor` ab.

## `msTools.Updater.AutoUpdateReleaseInfo`
Quelle: `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`, Dekompilat/Dokumentations-XML unter `artifacts/schritt6/updater-schema/` (nicht versionskontrolliert)

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `Version` | string | semantische Version der Release |
| `ReleaseNotes` | string? | Release-Notes |
| `PublishedAt` | DateTimeOffset? | Veröffentlichungszeitpunkt |
| `Packages` | IReadOnlyList&lt;AutoUpdatePackageDescriptor&gt; | verfügbare Pakete |
| `IsPrerelease` | bool | Prerelease-Markierung |

## `msTools.Updater.AutoUpdatePackageDescriptor`
Quelle: `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `Version` | string | Paketversion |
| `Platform` | string | `windows`/`linux` |
| `RuntimeIdentifier` | string | .NET-RID |
| `FileName` | string | Paketdateiname ohne Pfad |
| `Uri` | Uri | Downloadort |
| `Sha256` | string | erwartete SHA-256-Prüfsumme |
| `SizeBytes` | long | erwartete Paketgröße |

## `BackupOperationHistories` / `BackupSettings`
Dateien: Entity-Modelle unter `VideoWebPlayer.Data` bzw. Backup-Dienste; Tabellen in der SQLite-Datenbank

Für den Update-Nachweis relevant:

- `BackupSettings` speichert u. a. Speicherpfad, GVS-Aufbewahrung und Upload-Limit.
- `BackupOperationHistories` protokolliert Backup-, Upload- und Restore-Aktionen inklusive Erfolg und Nachricht.
- Der Datenbestand selbst wird nicht durch die Auslieferungsumstellung geändert; Schritt 6 erzeugt keine neue EF-Migration.

## Native Paketbestandteile

| Datei je RID | Zweck |
|--------------|-------|
| `e_sqlite3.dll` / `libe_sqlite3.so` | native SQLite-Bibliothek aus `SQLitePCLRaw.lib.e_sqlite3` |
| `libSkiaSharp.dll` / `libSkiaSharp.so` | native SkiaSharp-Bibliothek für Bilderzeugung |
| `Microsoft.Data.Sqlite.dll`, `SQLitePCLRaw.*` | verwaltete SQLite-Bindings |
| `release-metadata.json` | eigene Versionserkennung des installierten Pakets |
