# Unabhängige gezielte CI-Nachprüfung

Prüfer: Codex CI-Nachabnahme, 2026-12-21. Eigener Worktree C:/Users/Martin/AppData/Local/Temp/ci411-ci-verify, Stand 12111dec, Diffbasis e2b9407b. Keine Codeänderungen oder Commits durch den Prüfer.

## Befund

Den tatsächlichen Diff selbst gelesen: einzige Codeänderung ist ChromiumJumpListWindowsTests.cs. Neun bisher tokenlose Async-Aufrufe erhalten explizite Token; normale Testarbeit nutzt TestContext.Current.CancellationToken, begrenzte Cleanup-Wartephase und Cleanup-Manifest ausdrücklich CancellationToken.None. Zwei Assert.Single-Aufrufe verwenden den äquivalenten Prädikat-Overload und verlangen weiterhin genau einen Treffer. Launcher, Guard, Produktcode und Assertionstärke bleiben unverändert. Keine Analyzer-Unterdrückung.

## Selbst ausgeführte Befehle

```powershell
dotnet restore VideoPlayer.sln
dotnet build VideoPlayer.sln -t:Rebuild -c Debug --no-restore -p:TreatWarningsAsErrors=true '-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414'
dotnet build VideoPlayer.sln -c Release --no-restore
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --filter 'FullyQualifiedName~ChromiumTestLauncherTests|FullyQualifiedName~ChromiumLaunchConventionTests'
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --no-restore --filter 'FullyQualifiedName~ChromiumJumpListWindowsTests'
```

Restore Exit 0. Frischer strenger Debug-Rebuild (kein inkrementeller Nullbuild): Exit 0, 127 erlaubte Bestandswarnungen, 0 Fehler, 7,97 s. Release: Exit 0, 127 Bestandswarnungen, 0 Fehler, 6,42 s. Schutztests: 25 gesamt, 25 bestanden, 0 Fehler, 0 Skips. Headed Windows-Test: 1 gesamt, 1 bestanden, 0 Fehler, 0 Skips, 40 s. Zusammen 26/26 bestanden.

Eigene vollständige Logs: ci-verification-logs/restore.log, debug-rebuild.log, release.log, guard-tests.log, windows-test.log. Eigene Manifeste: ci-verification-logs/windows-20261221T025354952. Eigene zusätzliche Auswertung: ci-verification-logs/manifest-evaluation.json.

## Windows-Evidenz selbst ausgewertet

Windows 10.0.26300, Playwright 1.65.1.0, Chromium 159.0.8154.6. Tatsächlicher Browserprozess PID 4284 wurde über CDP identifiziert und dessen CIM-Kommandozeile dokumentiert: --disable-custom-jumplist vorhanden; kein --headless-Argument. Seite mit Titel protected-launch geladen. Eigenes Profil playwright_chromiumdev_profile-MbanWn laut Cleanup entfernt und zusätzlich vom Prüfer als nicht mehr existent bestätigt. Alle drei Nachmanifeste sind mit ReadAllText und case-sensitivem exaktem Stringvergleich identisch zum Vormanfest: 204 Dateien einschließlich Pfad, Zeit, Länge und SHA256 unverändert. Keine Shellambiguität, kein Wiederholungslauf erforderlich. Fremde Prozesse, Profile und Sprunglisten wurden nicht verändert.

## Historisch übernommene Prüfung

Die frühere unabhängige Vollsuite (3100 gesamt, 3096 bestanden, 2 Ausfälle, 2 Skips; beide Ausfälle anschließend jeweils dreimal grün) und drei erfolgreiche Windows-Läufe sind aus versionierter Übergabe/Abnahme übernommen, hier ausdrücklich nicht selbst erneut ausgeführt. Die eng begrenzte Analyzerkorrektur rechtfertigt diese selektive Nachprüfung. Frühere Guard-/Optionsmutationen und Repro des Analyzerfehlers sind historische Belege; in diesem Lauf keine Mutation oder neue Vollsuite.

Ergebnis: Erfüllt. Keine offenen Abweichungen, keine auftragsfremden Änderungen.
