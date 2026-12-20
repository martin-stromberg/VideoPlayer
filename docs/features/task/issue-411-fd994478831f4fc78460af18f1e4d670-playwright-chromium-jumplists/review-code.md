# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

Unabhängige Leseprüfung des Standes `7aeb9427` gegen `ece633e3`. Keine Implementierung, keine Commits und keine Browser-/Lasttests in dieser Phase. Nachfolgende Korrekturen sind hier noch nicht geprüft.

## Befunde

### ChromiumLaunchConventionTests.cs (ChromiumLaunchConventionTests)

- **P2 – Ausführbare Interpolationen werden ausgeblendet** — `FindStarts`, Zeile 47, entfernt C#-Stringliterale einschließlich darin ausgeführter Interpolationsausdrücke. Ein ungeschützter Start in `$"{await p.Chromium.LaunchAsync(new())}"` bleibt deshalb unsichtbar. Dieser Befund war bei Beginn der Prüfung bereits bekannt; der Implementierer bearbeitet ihn test-first. Er wird einmal gezählt.

  Empfehlung: Ausführbare Interpolationsausdrücke beim Bereinigen erhalten und mit einem browserfreien Gegenbeispiel absichern.

- **P2 – Übliche Playwright-.NET-CLI wird nicht erkannt** — `FindStarts`, Zeilen 52–54: Das CLI-Muster verlangt nach `playwright` unmittelbar Leerraum. `pwsh VideoWebPlayer.Tests/bin/Debug/net11.0/playwright.ps1 screenshot https://example.test out.png` enthält weder diesen CLI-Treffer noch einen der Methodenaufruf-Sinks und passiert den Guard. Der Befehl startet einen Browser. Die `.ps1`-CLI ist die bereits in `.github/workflows/pr-staging-ci.yml:215` und `staging-ci.yml:193` verwendete .NET-Aufrufform (dort korrekt nur zur Installation); zukünftige Screenshot-/Diagnoseskripte gehören ausdrücklich zum Schutzumfang.

  Empfehlung: Die ausführbaren Playwright-CLI-Formen einschließlich `playwright.ps1` vor `screenshot`, `pdf`, `open` und `codegen` erkennen. Positives Gegenbeispiel für einen solchen Browserstart und negatives für `playwright.ps1 install chromium` ergänzen. Keine Browserausführung für dieses Gegenbeispiel erforderlich.

## Hinweise

- Launcher verwendet frische Optionen und erhält den bisherigen Headless-Standard. Die 19 Migrationsdiffs ersetzen jeweils ausschließlich den Browserstart; keine verlorenen Args/sonstigen Startoptionen sichtbar. Keine weitere reale Startstelle in der gezielten Suche nach `LaunchAsync`, `LaunchPersistent`, `.launch(` und `launch_async` in Tests/Skripten/Workflows gefunden; Treffer in Scanner-Beispielen sind keine ausführbaren Starts.
- Windows-Nachweis verwendet den Browser-PID aus CDP und liest genau dessen Kommandozeile. Gespeicherter Lauf enthält `--disable-custom-jumplist`, temporären Profilpfad und keinen Headless-Schalter; Cleanup meldet gelöschtes Profil. Alle drei gespeicherten Nachher-Manifeste sind mit dem Vorher-Manifest identisch (je 196 Dateien). Das ist eine Artefaktprüfung, kein eigener Windows-Lauf.
- `[OsInterface]` entspricht der bestehenden Trait-Implementierung. Die Linux-CI trennt diese Lane und der Windows-Test überspringt dort explizit. Keine neuen Abhängigkeiten oder Produktionsänderungen. Kein UI-Review erforderlich.
- Eigenständige Builds, Tests und Mutationen folgen getrennt nach den Implementierungsnachtests; aus dieser Leseprüfung ergibt sich keine Testfreigabe.

## Geprüfte Dateien

Vollständig gelesene neue Quelldateien:

- `VideoWebPlayer.Tests/Helpers/ChromiumTestLauncher.cs`
- `VideoWebPlayer.Tests/ChromiumTestLauncherTests.cs`
- `VideoWebPlayer.Tests/ChromiumLaunchConventionTests.cs`
- `VideoWebPlayer.Tests/ChromiumJumpListWindowsTests.cs`

Geprüfte Migrationsdiffs (jeweils Launch-Ersetzung; umfangreiche unveränderte Testkörper waren nicht vollständig Gegenstand dieser Prüfung):

- `VideoWebPlayer.Tests/AccountRegisterPageE2ETests.cs`
- `VideoWebPlayer.Tests/AgeRatingE2ETests.cs`
- `VideoWebPlayer.Tests/BackupUploadE2ETests.cs`
- `VideoWebPlayer.Tests/DevicePairingE2ETests.cs`
- `VideoWebPlayer.Tests/Helpers/MediaBoxContextMenuE2ETestBase.cs`
- `VideoWebPlayer.Tests/Helpers/PlaylistsE2ETestBase.cs`
- `VideoWebPlayer.Tests/MediaSourceAdminFullScanE2ETests.cs`
- `VideoWebPlayer.Tests/MediaSourceDeleteE2ETests.cs`
- `VideoWebPlayer.Tests/MediaSourceExplorerRescanE2ETests.cs`
- `VideoWebPlayer.Tests/MediaSourceHiddenInMenuE2ETests.cs`
- `VideoWebPlayer.Tests/MediaSourceLocalDirectoryE2ETests.cs`
- `VideoWebPlayer.Tests/MediaSourceSwitchE2ETests.cs`
- `VideoWebPlayer.Tests/MovieCollectionEditE2ETests.cs`
- `VideoWebPlayer.Tests/PairingBootstrapE2ETests.cs`
- `VideoWebPlayer.Tests/ProgramSettingsE2ETests.cs`
- `VideoWebPlayer.Tests/SeasonalGenresE2ETests.cs`
- `VideoWebPlayer.Tests/UnlockedMediaE2ETests.cs`
- `VideoWebPlayer.Tests/UnlockedSourceE2ETests.cs`
- `VideoWebPlayer.Tests/UpdatesPageE2ETests.cs`
- `docs/RELEASE_NOTES.md`

Zusätzlich herangezogen: AGENTS.md, Projekt-handover.md, Git-Log, requirement.md, plan.md, implementation.md, Windows-Laufartefakte sowie CI-Testfilter und OsInterfaceAttribute.
