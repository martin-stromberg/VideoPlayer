# Tests: Ausgangszustand vor der Umsetzung

Dieser Nachweis gehört zur Bestandsaufnahme der Anforderung [Build-Umgebung auf das .NET-11-SDK festlegen](../inventory.md). Er wurde vor jeder Änderung an Code, Tests oder Konfiguration erstellt. Die Logs liegen unter [test-results/](test-results/).

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt (mit Zeitzone): Lauf von 2026-12-12 22:01 bis 22:13 (+01:00). Wiederholungsläufe der Builds um 22:15 (Release-Solution) und 22:17 (`rerun-2-*.log`, +01:00).
- Branch und Commit-ID: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen`, HEAD `47a4a4e83015c835510bc2e254789f917f80e4c5`.
- Uncommittete Änderungen im getesteten Stand (`git status --short`, Stand 22:01): geändert `docs/features/task/…schritt-1-sdk-festlegen/todo.md`; untracked `.claude/`, `docs/features/task/…schritt-1-sdk-festlegen/requirement.md` und dieser Ordner `inventory/`. Keine Änderung an Code, Projektdateien, Workflows oder Testkonfiguration. Die Inhalte von `.claude/` sind nicht Teil des Testlaufs und wurden nicht verändert.
- Testumgebung und Runtime-/SDK-Versionen: Windows 11 Pro (10.0.26300), Git-Bash als Shell. `dotnet --version` = `11.0.101`, einzige SDK-Version. Laufzeiten vorhanden: `Microsoft.NETCore.App` 8.0.34, 9.0.23, 10.0.16, 11.0.1 (Details in [sdk-pinning.md](sdk-pinning.md)). Tests zielen auf `net10.0` und laufen gegen Runtime 10.0.16. Playwright-Browser lokal vorhanden (aus dem früheren Ausgangslauf dokumentiert; für diesen Lauf nicht neu geprüft).
- Ermittelte Testsuiten und Quellen der Testbefehle:
  - Restore und Build: `.github/workflows/staging-ci.yml` (Zeilen 75, 91, 110, 113, 187, 190) und `pr-staging-ci.yml` (Zeilen 81, 111, 130, 133, 210, 213). Build-Befehl Gate 3 mit `WarningsNotAsErrors` aus denselben Dateien.
  - Suite ohne E2E und OsInterface: `staging-ci.yml:123` und `pr-staging-ci.yml:144`; Pre-Push-Hook `.githooks/pre-push:64` (dort ohne Trennung von OsInterface, Filter `Category!=E2E`).
  - E2E: Filter `Category=E2E` (Ableitung analog zur CI-Logik, kein eigener CI-Schritt).
  - OsInterface: `staging-ci.yml:196` und `pr-staging-ci.yml:219`.
  - Tool-Tests `tools/MarkdownLinkCheck.Tests`: kein eigener CI-Schritt gefunden; per `dotnet test` ausgeführt.
  - `tools/SecretScan` besitzt kein Testprojekt.
  - Weitere Testläufe im Repository: `scripts/Retry-FlakyTests.ps1` (nicht ausgeführt).

## Wichtige Einschränkung dieses Ausgangslaufs

Die Build-Schritte sind in diesem Lauf alle mit Exit 1 fehlgeschlagen (siehe unten). Die vier Testläufe wurden mit `--no-build` gestartet und haben deshalb die Release-Binaries verwendet, die **nicht** in diesem Lauf erzeugt wurden. Die Binaries in `VideoWebPlayer.Tests/bin/Release/net10.0/` stammen von einem früheren Build. Die Test-Ergebnisse gelten daher nur für diesen vorhandenen Build-Stand. Der Build selbst ist im Ausgangszustand nicht sauber (siehe Abschnitt „Build-Läufe“).

## Build-Läufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Ergebnis | Nachweis |
|---|---|---|---|---|---|
| Restore | `dotnet restore VideoPlayer.sln` | Repo-Wurzel | 0 | Erfolgreich, NU1902/NU1903 als Warnungen | [restore-baseline.log](test-results/restore-baseline.log) |
| Debug, wörtlich | `dotnet build VideoPlayer.sln -c Debug -p:TreatWarningsAsErrors=true` | Repo-Wurzel | 1 | Fehlgeschlagen, 7 Fehler (NU1902/NU1903 „Warnung als Fehler“) | [build-debug-baseline.log](test-results/build-debug-baseline.log) |
| Debug, CI-äquivalent | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3BCS8601%3B…%3BBL0008"` | Repo-Wurzel | 1 | Fehlgeschlagen, 7 Fehler (NU1902 und NU1903, auch NU1903 trotz Ausnahmeliste) | [build-debug-ci-equivalent-baseline.log](test-results/build-debug-ci-equivalent-baseline.log) |
| Release | `dotnet build VideoPlayer.sln -c Release --no-restore` | Repo-Wurzel | 1 | Fehlgeschlagen, 7 Fehler (NU1902/NU1903 „Warnung als Fehler“, keine Compiler-Fehler) | [build-release-baseline.log](test-results/build-release-baseline.log) |
| Testprojekt | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` | Repo-Wurzel | 1 | Fehlgeschlagen, 5 Fehler (NU1902/NU1903) | [build-test-project-baseline.log](test-results/build-test-project-baseline.log) |

Wiederholungen (gleicher Befehl, 22:15 bis 22:17):

| Lauf | Befehl | Exit-Code | Ergebnis | Nachweis |
|---|---|---|---|---|
| Debug, wörtlich (Wiederholung) | wie oben | 1 | 7 Fehler, NU1902/NU1903 | [rerun-2-build-debug-literal.log](test-results/rerun-2-build-debug-literal.log) |
| Debug, CI-äquivalent (Wiederholung) | wie oben | 1 | 7 Fehler, NU1902/NU1903 | [rerun-2-build-debug-ci.log](test-results/rerun-2-build-debug-ci.log) |
| Testprojekt (Wiederholung) | wie oben | 1 | 5 Fehler, NU1902/NU1903 | [rerun-2-build-test-project.log](test-results/rerun-2-build-test-project.log) |
| Release (Wiederholung) | `dotnet build VideoPlayer.sln -c Release --no-restore` | 0 | 0 Fehler, 7 Warnungen | [rerun-2-build-release.log](test-results/rerun-2-build-release.log) |
| Release, ausführlich (Diagnose) | `dotnet build VideoWebPlayer/VideoWebPlayer.csproj -c Release --no-restore -v:d` | 0 | Erfolgreich; Ausgabe enthält Eigenschaftszuweisungen von `WarningsAsErrors` (`1591;SYSLIB0011`) | [diag-build-release-verbose.log](test-results/diag-build-release-verbose.log) |

Befunde zu den Build-Läufen (rein beschreibend, nicht bewertet):
- Der Release-Build ist im ersten Lauf (22:01) und in der Wiederholung (22:15) mit identischem Befehl unterschiedlich ausgegangen. Die Ursache für den Unterschied ist nicht ermittelt. Der Release-Build der Solution ist seit der Wiederholung grün, das Testprojekt bleibt rot.
- Das Testprojekt-Build (`-p:NoWarn=NU1903`) meldet NU1902-Fehler, obwohl NU1903 per `NoWarn` unterdrückt wird. Die Fehlermeldungen lauten „Warnung als Fehler“. Die Projekte setzen `TreatWarningsAsErrors` nicht (siehe [sdk-pinning.md](sdk-pinning.md)). Die Quelle der Fehlerbehandlung ist nicht ermittelt.
- Der CI-äquivalente Debug-Build meldet NU1903 als Fehler, obwohl NU1903 in `WarningsNotAsErrors` steht. Ob die Liste im Ergebnis wirkt, ist mit diesem Lauf nicht belegt.
- Der Ausgangslauf vom 2026-12-12 20:32 (Projektordner `docs/projects/task/issue-398-…/inventory/test-results/`) hatte für denselben CI-äquivalenten Debug-Build und den Release-Build 0 Fehler notiert. Das weicht von diesem Lauf ab. Der frühere Lauf liegt nicht in diesem Ordner und ist hier nur als Vergleich genannt.

## Testläufe

Alle Läufe von 22:02 bis 22:13, mit `--no-build` (siehe Einschränkung oben).

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|---|---|---|---|---|---|---|---|
| Suite ohne E2E und OsInterface | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface"` | Repo-Wurzel | 0 | 2578 | 0 | 0 | [test-nonE2E-baseline.log](test-results/test-nonE2E-baseline.log), [nonE2E.trx](test-results/nonE2E.trx) |
| E2E | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=E2E"` | Repo-Wurzel | 0 | 297 | 0 | 1 | [test-e2e-baseline.log](test-results/test-e2e-baseline.log), [e2e.trx](test-results/e2e.trx) |
| OsInterface | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface"` | Repo-Wurzel | 0 | 431 | 0 | 2 | [test-osinterface-baseline.log](test-results/test-osinterface-baseline.log), [osinterface.trx](test-results/osinterface.trx) |
| Tool-Tests MarkdownLinkCheck | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release` | Repo-Wurzel | 0 | 6 | 0 | 0 | [test-markdownlinkcheck-baseline.log](test-results/test-markdownlinkcheck-baseline.log) |

Gesamt je Lauf (Zählung aus den Log-Zusammenfassungen): 2578 / 298 / 433 / 6 Tests.

## Nachgewiesene bestehende Testfehler

Keine. In diesem Ausgangslauf ist kein Testfall fehlgeschlagen.

Die im Vorlauf (20:32, Projektordner) gemeldeten Fehlschläge treten in diesem Lauf nicht auf:
- `VideoWebPlayer.Tests.TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` (dort E2E-Fehlschlag, Meldung „Das Off-Air-Bild wurde nicht wirklich ausgeliefert.“): in diesem Lauf bestanden.
- `VideoWebPlayer.Tests.LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` und `VideoWebPlayer.Tests.TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` (dort OsInterface-Fehlschläge ohne ausgewertete Meldung): in diesem Lauf bestanden.

Damit gilt für diesen Ausgangslauf: keine nachgewiesenen Testfehler. Die Instabilität aus dem Vorlauf ist nicht reproduziert, aber auch nicht ausgeschlossen. Nach der Nachweisregel der Bestandsaufnahme ist ein Fehler nur dann „vorhanden“, wenn derselbe Testfall mit demselben Fehlerbild in diesem Ausgangslauf fehlschlägt. Das ist hier für keinen Fall gegeben.

## Testlücken und Ausführungsprobleme

### Übersprungene Tests (mit Grund)

- `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads`: im Code explizit deaktiviert, `[Fact(Skip = "Befund: api/continue-watching antwortet mit 500, wenn ein Film zu keiner Filmsammlung gehoert …")]` in `VideoWebPlayer.Tests/DevicePlaylistE2ETests_Playback.cs:78`. Im E2E-Lauf und im OsInterface-Lauf übersprungen.
- `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit`: nur im OsInterface-Lauf übersprungen. Grund im Code: `Assert.SkipWhen(OperatingSystem.IsWindows(), "Unix-Dateirechte lassen sich nur unter Unix prüfen.")` (`VideoWebPlayer.Tests/Services/FfmpegToolDownloadServiceTests_Install.cs:81`). Unter Windows gewollt übersprungen. Auf Linux-Runnern (CI) läuft der Test, das ist in diesem Lauf nicht geprüft.

### Ausführungsprobleme (Build, Setup, Infrastruktur)

- Build-Fehler NU1902/NU1903 in Debug, Release und Testprojekt (siehe Tabelle „Build-Läufe“). Keine Testfehler, sondern Build-Befunde.
- Die Testläufe liefen gegen Binaries aus einem früheren Build (siehe Einschränkung oben). Ein sauberer Test-Ausgangslauf auf einem frisch gebauten Stand ist aufgrund des Testprojekt-Build-Fehlers nicht möglich.
- Playwright-Browserinstallation (`playwright.ps1 install --with-deps chromium`) wurde nicht ausgeführt. Der OS-Schnittstellen-Job der CI läuft unter Linux; lokal unter Windows nur ohne Systempakete möglich (Anforderungs-Frage 4).
- Die Testsuite enthält kein Testprojekt für `tools/SecretScan`.
- `TempDirectoryCleanup`-Warnungen aus dem Vorlauf: in diesem Lauf nicht gezielt geprüft.

### Testlücken zur Anforderung

- Die Anforderung verlangt keine neuen fachlichen Tests. Die Abnahme erfolgt über Build-, Test- und Befehlsläufe (Anforderung, Abschnitt „Implementierungsansatz“).
- Es gibt keine automatisierte Prüfung, ob die CI-Workflow-Dateien (YAML) syntaktisch korrekt sind. Das Werkzeug ist laut Anforderung offen.
- Es gibt keinen Test, der die SDK-Festlegung (`global.json`, Rollforward) prüft. Die Datei existiert nicht.

## Testklassen

Keine fachlichen Testklassen sind von der Anforderung betroffen. Die Anforderung ändert keine Anwendungslogik.

## Hilfsmethoden

Keine.
