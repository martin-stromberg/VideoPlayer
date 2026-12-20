# Chromium-Startkonvention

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


