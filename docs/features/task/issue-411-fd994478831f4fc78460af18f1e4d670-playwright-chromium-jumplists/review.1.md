# Plan-Review

## Ergebnis

**Status:** Offene Aufgaben vorhanden

## Umgesetzte Planelemente

- [x] Zentraler statischer `ChromiumTestLauncher`, `LaunchAsync(IPlaywright, bool = true)` und `CreateLaunchOptions(bool = true)` mit frischen Optionen und Pflichtargument: `VideoWebPlayer.Tests/Helpers/ChromiumTestLauncher.cs:6-20`.
- [x] Optionsprüfungen für beide Modi, Standard und unabhängige Instanzen: `ChromiumTestLauncherTests.cs:15-33`, Methoden `CreateLaunchOptions_ContainsRequiredArgumentAndHeadless` und `CreateLaunchOptions_ReturnsIndependentOptions`.
- [x] Alle 19 bestehenden Starts migriert, jeweils nur der Launch-Ausdruck geändert (Diff `ece633e3..7aeb9427`); keine Änderungen an Kontexten, Assertions oder Cleanup. Fundstellen relativ zu `VideoWebPlayer.Tests`: `AccountRegisterPageE2ETests.cs:49`, `AgeRatingE2ETests.cs:100`, `BackupUploadE2ETests.cs:87`, `DevicePairingE2ETests.cs:67`, `Helpers/MediaBoxContextMenuE2ETestBase.cs:74`, `Helpers/PlaylistsE2ETestBase.cs:97`, `MediaSourceAdminFullScanE2ETests.cs:84`, `MediaSourceDeleteE2ETests.cs:75`, `MediaSourceExplorerRescanE2ETests.cs:93`, `MediaSourceHiddenInMenuE2ETests.cs:84`, `MediaSourceLocalDirectoryE2ETests.cs:75`, `MediaSourceSwitchE2ETests.cs:79`, `MovieCollectionEditE2ETests.cs:74`, `PairingBootstrapE2ETests.cs:67`, `ProgramSettingsE2ETests.cs:76`, `SeasonalGenresE2ETests.cs:69`, `UnlockedMediaE2ETests.cs:75`, `UnlockedSourceE2ETests.cs:77`, `UpdatesPageE2ETests.cs:85`. Das unterschiedliche Fehlerverhalten der Playlist-Basis und SeasonalGenres bleibt erhalten.
- [x] Repository-Root-Suche mit Fehler bei fehlender Solution, rekursive Quellen-/Skriptprüfung einschließlich Workflow-/Projektdateien, package.json und Shebang: `ChromiumLaunchConventionTests.FindRoot/Scan`, Zeilen 11-36. Begrenzte Ausschlüsse und Ausnahme nur für den genauen Launcherpfad vorhanden.
- [x] Scanner-Gegenbeispiele für Receiver-Aliase, mehrzeilige Aufrufe, persistente Starts, Python/JS/TS, PowerShell, dynamischen Zugriff und CLI; saubere Beispiele für Kommentare, Literale und Installation: `ChromiumLaunchConventionTests.cs:64-89`. Neuer Quellbaum und falscher Launcherpfad: `Guard_RejectsNewFilesAndAllowsOnlyCentralLauncher`, Zeilen 93-108. Teilweise Guard-Lücke siehe unten.
- [x] Windows-/OsInterface-Test mit nicht parallelisierter Collection: `ChromiumJumpListWindowsTests.cs:11-18`. Echter headed Start über gemeinsamen Launcher, Browser-PID aus CDP und CIM-Kommandozeile, Pflichtargument und Profilprüfung: Zeilen 30-51. Seitenaufruf und reguläres Cleanup: Zeilen 52-63. Drei zeitversetzte Manifeste und konservatives Fehlschlagen bei jeder Differenz: Zeilen 65-72; Snapshot mit Existenz, Pfad, Zeit, Größe, Hash: Zeilen 77-79.
- [x] Nachweisartefakte vorhanden: `evidence/windows-20261220T190718229/` mit before/after-0/after-1/after-2, difference.json, run.json, page.txt und cleanup.json. Gelesene run.json belegt PID 29232, Pflichtargument, headed Modus, Playwright-/Browser-/Windows-Version und Profil OGWa8Y; cleanup.json meldet dessen Entfernung. Dies ist ein vorhandener Implementierernachweis, keine unabhängige Testausführung dieses Reviews.
- [x] Release Notes ergänzt: `docs/RELEASE_NOTES.md:3`. Diff enthält keine Abhängigkeits-, Datenbank- oder Backup-Vertragsänderung.

## Offene Aufgaben

- [ ] Guard teilweise umgesetzt: `ChromiumLaunchConventionTests.FindStarts`, Zeilen 45-46, blendet interpolierte C#-Strings wie gewöhnliche Literale vollständig aus. Dabei sind deren Interpolationsausdrücke ausführbarer Code. Konkretes Gegenbeispiel: `var alias = p.Chromium; var text = $"{await alias.LaunchAsync(new())}";`. Nach dem ersten Regex bleibt nur `$` und Leerraum; der nachfolgende Launch-Regex sieht den ungeschützten Start nicht. Auch direkte Starts in Interpolation sind betroffen. Das widerspricht dem geplanten konservativen Erkennen von ausführbarem Startcode und Alias-Aufrufen beim Behandeln von Strings. Interpolationsausdrücke erkennen oder interpolierte Strings konservativ melden und ein entsprechendes In-Memory-Gegenbeispiel ergänzen. Befund durch Lesen des Regex und des konkreten Quelltextes; kein Test wurde hierfür gestartet.

## Hinweise

Geprüfter Stand: `7aeb9427`, Diff-Basis `ece633e3`. Reine Plan-/Codeprüfung ohne Browser, Tests oder Last parallel zur laufenden Suite; keine Implementierung oder Mutation vorgenommen. Vollständige Suite und abschließender erweiterter Guard-Lauf laufen separat beim Implementierer und sind nachgelagert unabhängig zu prüfen. Ihr derzeit fehlendes Abschlussresultat wird hier nicht als fehlendes Implementierungsplanelement gewertet. Vorhandene Logs ersetzen diese Prüfung nicht.

Eine zugehörige `*-tasks.md` wurde unter docs/features mit Dateinamensmuster `*411*tasks*` nicht gefunden. Es wurde ausschließlich dieser Reviewbericht erstellt, entsprechend dem expliziten Auftrag; todo.md blieb unverändert. Kein eigener Lifecycle und kein Commit.
