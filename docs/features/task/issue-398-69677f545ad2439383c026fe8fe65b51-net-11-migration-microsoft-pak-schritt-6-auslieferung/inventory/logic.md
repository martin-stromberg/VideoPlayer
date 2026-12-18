# Bestandsaufnahme: CI-, Release- und Update-Logik

## `.github/actions/build-and-package/action.yml`
Datei: `.github/actions/build-and-package/action.yml`

| Schritt | Aktuelle Umsetzung |
|---------|-------------------|
| Setup .NET 11 SDK | `actions/setup-dotnet@v6` mit `dotnet-version: 11.0.x` |
| Publish win-x64 | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o publish/win-x64 -p:Version=<release-version> -p:NoWarn=NU1903` |
| Publish linux-x64 | analog mit `-r linux-x64` und `publish/linux-x64` |
| Verify publish output | prüft nur, ob beide Publish-Verzeichnisse nicht leer sind; native Bibliotheken werden nicht explizit geprüft |
| Write release metadata | erzeugt je RID `release-metadata.json` mit `version`, `publishedAt`, `commitSha`, `repository`, `runtimeIdentifier` per `jq` |
| Create release ZIPs | `release-win-x64.zip` und `release-linux-x64.zip` aus dem jeweiligen Publish-Verzeichnis |
| Create update manifest | erzeugt `update.json` im Rezepte-/GitHub-Format mit `version`, `releaseNotes`, `publishedAt`, `assets[]` und je Asset `platform`, `runtimeIdentifier`, `assetName`, `assetUrl`, `sha256`, `sizeBytes` |

## `.github/workflows/release.yml`
Datei: `.github/workflows/release.yml`

| Methode/Schritt | Kurzbeschreibung |
|-----------------|------------------|
| `Resolve release version` | ruft `node scripts/resolve-release-version.mjs` auf und erhält u. a. `released`, `release_action`, `tag`, `version`, `release_kind` |
| `Check out release tag for asset repair` | bei `upload-existing` wird exakt das Release-Tag detached ausgecheckt und der Commit verifiziert |
| `Restore workflow tooling from trigger commit` | stellt nur `.github/actions` aus `${{ github.sha }}` wieder her; invariant: `build-and-package/action.yml` muss danach existieren |
| Release-Gate | bei Neuauslieferung werden Restore, Release-Testbuild und deterministische Tests ausgeführt; im Reparaturpfad entfällt das bewusst |
| `Build and package` | nutzt die lokale Composite-Action `.github/actions/build-and-package` |
| Release-Erzeugung/Reparatur | automatisch über semantic-release bzw. manuell/ergänzend über `gh` |

## `scripts/resolve-release-version.mjs`
Datei: `scripts/resolve-release-version.mjs`

| Funktion | Sichtbarkeit | Kurzbeschreibung |
|----------|-------------|------------------|
| `parseManualTag(tagName)` | exportiert | validiert `vX.Y.Z` inklusive optionaler Prerelease und liefert die Version ohne `v` |
| `parseNextReleaseVersion(output)` | exportiert | extrahiert die nächste Version aus einer semantic-release-Dry-Run-Ausgabe |
| `classifyWorkflowRef({ refType, refName })` | exportiert | unterscheidet manuellen Tag-Lauf und automatischen Branch-Lauf auf `main` |
| `expectedReleaseAssetNames()` | exportiert | erwartet `release-win-x64.zip`, `release-linux-x64.zip`, `update.json` |
| `releaseHasExpectedAsset(release)` | exportiert | prüft, ob alle erwarteten Assets hochgeladen und nicht leer sind |
| `runSemanticReleaseDryRun()` | intern | führt semantic-release mit `RESOLVE_DRY_RUN=true` aus |
| `remoteTagExists(tag)` | intern | prüft per `git ls-remote` ein entferntes Tag |
| `getGitHubRelease(...)` / `listGitHubReleases(...)` | intern/exportiert | GitHub-API-Zugriffe für vorhandene Releases |
| `incompleteReleases(releases)` | intern | filtert stabile Releases mit fehlenden Assets; Prereleases werden ausdrücklich nicht repariert |

## `VideoWebPlayer/Extensions/AutoUpdateExtensions.cs`
Datei: `VideoWebPlayer/Extensions/AutoUpdateExtensions.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `AddVideoWebPlayerAutoUpdate(WebApplicationBuilder)` | öffentlich statisch | registriert Update-Backup-Optionen, `UpdateBackupCoordinator`, `UpdateSettingsInitializer`, msTools.Updater mit konfigurierter Quelle und Update-Unit `VideoWebPlayer-AutoUpdate` sowie `UpdateBackupEventBinder` |

## `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs`
Datei: `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `Create(bool includePrereleases)` | öffentlich | erzeugt immer eine GitHub-Updatequelle für `martin-stromberg/VideoPlayer`; optional mit `AutoUpdate:GitHubToken` und eigenem `HttpClient` |

## `VideoWebPlayer/Components/Pages/Admin/Backups.razor`
Datei: `VideoWebPlayer/Components/Pages/Admin/Backups.razor`

| Methode/Element | Kurzbeschreibung |
|-----------------|------------------|
| Upload-Abschnitt | Dateiupload mit Chunking, Fortschritt und Wiederaufnahmehinweis |
| `SelectRestore(string)` | wählt ein Backup für Restore aus und setzt `confirmRestore` zurück |
| `RestoreAsync()` | startet `RestoreJobs.StartRestore(fileName, userId, confirmRestore)` im Hintergrund |
| `SelectDelete(string)` / `DeleteAsync()` | entsprechender Bestätigungsfluss für das Löschen |
| Restore-Bestätigungsmarkup | `InputCheckbox` außerhalb eines `EditForm`; das zugehörige Label hat kein `for`-Attribut und ist kein umschließendes Label. Das Control selbst wird dennoch gerendert und ist per Direktklick bedienbar. |
| Polling | aktualisiert manuelle Backup- und Restore-Jobs und lädt bei Terminalstatus Liste/Historie neu |

## `tools/SecretScan/Program.cs`
Datei: `tools/SecretScan/Program.cs`

| Methode | Kurzbeschreibung |
|---------|------------------|
| `SecretScanner.Run()` | aggregiert Befunde aus Remotes und Index; Exit 0 ohne Befund, sonst 1 |
| `ScanRemotes()` | prüft `git remote -v` auf GitHub-Tokenmuster |
| `ScanStagedFiles()` | prüft nur staged Dateien (`git diff --cached`) auf GitHub-Tokenmuster |

## `dotnet-reportgenerator-globaltool`
Datei/Quelle: `.github/workflows/pr-staging-ci.yml`, `.github/workflows/staging-ci.yml`

- Installation: `dotnet tool install -g dotnet-reportgenerator-globaltool --version 5.6.3`
- Aufruf: `reportgenerator "-reports:VideoWebPlayer.Tests/TestResults/**/coverage.cobertura.xml" "-targetdir:coverage-report" "-reporttypes:TextSummary"`
- In der CI werden Cobertura-Dateien durch `dotnet test ... --collect:"XPlat Code Coverage"` erzeugt.

## Wöchentliche Paketprüfung
Datei: `.github/workflows/review-nuget-weekly.yml`

Der Workflow selbst führt keine Paketbefehle aus, sondern erstellt über `.github/actions/create-review-issue` ein wöchentliches Analyse-Issue mit den Prüfpunkten verfügbare Updates, Security-Updates, Schwachstellen, veraltete Pakete, Nachfolger und Breaking Changes. Die konkrete lokale Nachstellung verwendet daher `dotnet list package`, `dotnet list package --outdated` und den Vulnerability-Scan.
