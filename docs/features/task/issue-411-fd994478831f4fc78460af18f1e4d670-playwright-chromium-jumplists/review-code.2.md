# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

Unabhängige Nachprüfung von `bacf7981` gegen `ece633e3`, eigener Worktree `C:/Users/Martin/AppData/Local/Temp/ci411-reviewcode2`. Keine Browser gestartet, keine volle Suite und kein eigener Lifecycle. UI-Review nicht anwendbar (keine UI-Änderung).

## Befunde

### ChromiumLaunchConventionTests.cs (ChromiumLaunchConventionTests)

- **P2 – Interpolationskorrektur bei inneren Stringliteralen unvollständig** — `FindStarts`, Zeile 46: Der Regex behandelt das erste nicht escapte Anführungszeichen innerhalb eines ausführbaren Interpolationsausdrucks als Ende des äußeren Strings. Dadurch wird nachfolgender ausführbarer Code wiederum als gewöhnlicher String ausgeblendet. Konkretes Gegenbeispiel: `var text = $"{string.Join("x", await p.Chromium.LaunchAsync(new()))}";`. `FindStarts` liefert hierfür keine Fundstelle. Die bisherige einfache Interpolationsprobe ist grün; sie deckt diesen üblichen C#-Ausdruck nicht ab. Der Befund aus Runde 1 ist damit nur teilweise behoben.

  Empfehlung: Interpolationsausdrücke einschließlich darin zulässiger Stringliterale korrekt erhalten (sprachgerechte Tokenisierung oder konservatives Verfahren), und das genannte Beispiel browserfrei als Regression absichern.

## Selbst ausgeführte Prüfungen

Gemeinsamer Befehl für die folgenden Läufe:

```powershell
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~ChromiumLaunchConventionTests|FullyQualifiedName~ChromiumTestLauncherTests" --logger "console;verbosity=minimal"
```

- Baseline mit Restore und Debug-Kompilation: **24 bestanden, 0 fehlgeschlagen, 0 übersprungen**.
- Eigenes Gegenbeispiel temporär als weitere InlineData in `Guard_RejectsDirectAndAliasedLaunches` ergänzt; gleicher Befehl mit `--no-restore`: **24 bestanden, 1 fehlgeschlagen**. Fehler ausschließlich für obigen Ausdruck, `Assert.NotEmpty() Failure: Collection was empty`, Testzeile 85. Log außerhalb des Repositorys: `%TEMP%/ci411-reviewcode2-counterexample.log`.
- Gegenbeispiel bytegenau zurückgenommen; anschließend im Launcher `--disable-custom-jumplist` temporär durch `--wrong-switch` ersetzt. Gleicher Befehl mit `--no-restore`: **21 bestanden, 3 fehlgeschlagen** (beide Headless-Modi sowie unabhängige Optionen). Die Tests erkennen den fehlenden Schutzschalter. Log: `%TEMP%/ci411-reviewcode2-mutation.log`.
- Launcher ebenfalls aus bytegenauer Sicherung zurückgenommen. Abschließender Lauf mit `--no-restore`: **24 bestanden, 0 fehlgeschlagen, 0 übersprungen**. Log: `%TEMP%/ci411-reviewcode2-final.log`. Keine dauerhafte Quelltextänderung und kein Commit.

## Hinweise

- `playwright.ps1`-Befund aus Runde 1 behoben: CLI-Muster erfasst Skript-Endungen und abschließendes Pfad-Anführungszeichen. Die drei positiven `.ps1`-Fälle und das negative Installationsbeispiel wurden im eigenen 24er-Lauf ausgeführt.
- Launcher erzeugt pro Aufruf frische Optionen mit Schutzargument und bewahrt Headless-Standard. Die 19 Migrationsdiffs ersetzen ausschließlich den bisherigen Start mit `Headless = true`. Gezielte Suche `LaunchAsync|LaunchPersistent|\.launch\(|launch_async` in `VideoWebPlayer.Tests`, `scripts`, `.github` zeigt keine weitere reale ungeschützte Startstelle außerhalb des zentralen Launchers; Scanner-Beispiele sind Testdaten.
- Windows-Test vollständig gelesen; Browser-PID wird per CDP ermittelt, Kommandozeile genau dazu abgefragt und Args inklusive temporärem Profil geprüft. Archivierter Lauf `evidence/windows-20261220T191633520`: Schutzargument vorhanden, kein Headless-Schalter, PID 47848 stimmt mit CDP-Browserprozess überein, Profilbereinigung bestätigt. Vorher und alle drei Nachher-Manifeste bytegleich (196 Dateien). Dies ist eigene Artefaktprüfung, kein eigener Windows-Testlauf.
- Keine Produktionsänderungen oder neuen Abhängigkeiten. Compiler-/Analyzerwarnungen im Debug-Testbuild vorhanden; kein Buildfehler. Release und volle Suite folgen separat.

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

Zusätzlich herangezogen: vorheriger Reviewbericht, Git-Log und Windows-Laufartefakte. Die obige Migrationsliste bezeichnet die geprüften Diffs, keine Vollprüfung unveränderter Testkörper.
