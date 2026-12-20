# Bestandsaufnahme: Playwright-Chromium-Sprunglisten

Stand: 20.12.2026, Basis cd5ffaab; Quellcodeanalyse; Baseline-Testversuch scheitert im Restore (siehe Tests).

## Suchumfang und reproduzierbare Befehle

Im Repository-Root ausgeführt:

```powershell
git grep -n -i -E 'chromium|BrowserTypeLaunchOptions' -- '*.cs' '*.ps1' '*.sh' '*.yml' '*.yaml' '*.json' '*.js' '*.ts'
git grep -n -i -E 'chromium|LaunchAsync|launch_persistent|\.launch\(|playwright' -- '*.py' '*.csx' '*.mjs' '*.cjs' '*.ps1' '*.sh'
git ls-files '*Convention*' '*Architecture*' '*Guard*' '*Fixture*' '*playwright*' '*screenshot*'
git ls-files '*.py' '*.ps1' '*.js' '*.ts' '*.sh'
git grep -n -E 'ReadAllText|EnumerateFiles|GetFiles|FindRepository|SourceRoot' -- VideoWebPlayer.Tests
git grep -n -i -E 'chromium|launchpersistentcontext|puppeteer|disable-custom-jumplist' -- ':!docs/projects/*' ':!docs/features/*'
git grep -n -E 'dotnet test|Category.*OsInterface' -- .github/workflows/pr-staging-ci.yml .github/workflows/staging-ci.yml
```

`rg --no-ignore -n -i 'chromium|launchpersistentcontext|puppeteer|disable-custom-jumplist' -g '!**/.git/**' -g '!**/bin/**' -g '!**/obj/**' -g '!**/node_modules/**' -g '!**/inventory.md'` lieferte hier unerwartet keine Treffer; deshalb ist die belastbare Grundlage `git grep` auf versionierten Dateien. Die breite Suche traf zusätzlich Bootstrap-Source-Maps (Fremdcode, kein Start). Nicht versionierte lokale Hilfsskripte im ursprünglichen Arbeitsverzeichnis sind damit nicht automatisch erfasst.

## Direkte Starts

19 Startstellen, alle in `VideoWebPlayer.Tests`, alle `Chromium.LaunchAsync` mit ausschließlich `Headless = true`, ohne Args und ohne gemeinsamen Launcher. Pfade relativ zu diesem Testprojekt:

| Datei | Zeile |
|---|---:|
| AccountRegisterPageE2ETests.cs | 49 |
| AgeRatingE2ETests.cs | 100 |
| BackupUploadE2ETests.cs | 87 |
| DevicePairingE2ETests.cs | 67 |
| Helpers/MediaBoxContextMenuE2ETestBase.cs | 74 |
| Helpers/PlaylistsE2ETestBase.cs | 97 |
| MediaSourceAdminFullScanE2ETests.cs | 84 |
| MediaSourceDeleteE2ETests.cs | 75 |
| MediaSourceExplorerRescanE2ETests.cs | 93 |
| MediaSourceHiddenInMenuE2ETests.cs | 84 |
| MediaSourceLocalDirectoryE2ETests.cs | 75 |
| MediaSourceSwitchE2ETests.cs | 79 |
| MovieCollectionEditE2ETests.cs | 74 |
| PairingBootstrapE2ETests.cs | 67 |
| ProgramSettingsE2ETests.cs | 76 |
| SeasonalGenresE2ETests.cs | 69 |
| UnlockedMediaE2ETests.cs | 75 |
| UnlockedSourceE2ETests.cs | 77 |
| UpdatesPageE2ETests.cs | 85 |

Die zwei Basisklassen versorgen abgeleitete E2E-Tests. Browserkontexte, Seiten, Testserver und Cleanup sind jeweils lokal organisiert; diese Lebenszyklen müssen beim Ersetzen des Startaufrufs erhalten bleiben. `SeasonalGenresE2ETests` verwendet target-typed `new()` und lässt fehlende Browser ausdrücklich fehlschlagen. Die Playlist-Basis fängt dagegen `PlaywrightException` und setzt `SkipBrowser`; ein neuer Nachweistest darf dadurch keinen scheinbar erfolgreichen Lauf erhalten.

Keine weiteren versionierten Chromium-Starts in Screenshot-/Diagnose-/Installationsskripten gefunden. `scripts/` enthält Test-Retry und TRX-Auswertung; vorhandene Screenshots unter `pages/assets/screenshots` sind Bilddateien. CI installiert Chromium über das generierte `playwright.ps1` (`pr-staging-ci.yml:215`, `staging-ci.yml:193`), startet es jedoch über die Tests. Kein Fund für persistenten Start, Puppeteer oder bestehendes Jumplist-Argument im ausführbaren Repositorycode.

## Infrastruktur und Ansatzpunkte

- Testprojekt: net11.0, Microsoft.Playwright 1.65.1, xUnit v3. Browsertests nutzen überwiegend IAsyncLifetime, echten Kestrel und Browserkontexte.
- `ProgramScheduleConventionTests.cs:67` bietet das Vorbild einer Quelltext-Konventionsprüfung mit wenigen expliziten Ausnahmen. `PathBaseUrlConventionTests.cs:132–176` zeigt Repository-Root-Suche über `VideoPlayer.sln`, Zeilenangaben und Ausschluss von bin/obj. `Infrastructure/Testing/FlakyConventionTests.cs` prüft E2E/OsInterface-Traits via Reflection.
- CI trennt reguläre Tests (`Category!=E2E&Category!=OsInterface`) und Browser-/OS-Lane (`Category=OsInterface`). Eine reine Launcher-Konfigurations- und Guard-Prüfung kann regulär laufen; der echte Windows-Nachweis gehört in die OS-Lane beziehungsweise einen dokumentierten kontrollierten Lauf.

## Details

- [Querschnitt](inventory/querschnitt.md)
- [Test-Ausgangszustand](inventory/tests.md)

