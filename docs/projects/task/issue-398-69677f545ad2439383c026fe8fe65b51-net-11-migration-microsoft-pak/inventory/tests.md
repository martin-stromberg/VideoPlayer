# Tests: Ausgangszustand vor der Umsetzung

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt (mit Zeitzone): Bestandsaufnahme gestartet 2026-12-12 20:27 +01:00 (Test-Läufe ca. 20:32 bis 20:46 +01:00, siehe Logs).
- Branch und Commit-ID: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak`, HEAD `e13c1560f08c81aa684cd9118bf76c70996b24ef`.
- Uncommittete Änderungen im getesteten Stand: keine Änderungen an getrackten Dateien (`git status`). Untracked sind `.claude/` und der Projektordner `docs/projects/task/issue-398-.../` (nicht vom Testlauf verändert). Die Bestandsaufnahme selbst hat keinen Produktiv-Code und keine Tests verändert. Neu entstanden durch die Läufe: `bin/`- und `obj/`-Ausgaben (gitignoriert) und TRX-/Logdateien unter `inventory/test-results/`.
- Testumgebung und Runtime-/SDK-Versionen: Windows 11 Pro (10.0.26300), .NET SDK `11.0.101` (einzige installierte Version). Projekte zielen auf `net10.0`; Testlauf auf Runtime `.NET 10.0.16` (laut xUnit-Adapter-Ausgabe). Playwright-Browser lokal vorhanden (`~/AppData/Local/ms-playwright`: `chromium-1200`, `chromium-1228`, `chromium-1234`). Keine `global.json`, daher kein SDK-Pinning lokal.
- Ermittelte Testsuiten und Quellen der Testbefehle:
  - Build-Befehl laut CI (`.github/workflows/staging-ci.yml:91`) und Restore laut CI (`staging-ci.yml:75`, `dotnet restore VideoPlayer.sln`).
  - Suite ohne E2E und OsInterface laut Pre-Push-Hook (`.githooks/pre-push:64-66`) und CI-Testschritt (`staging-ci.yml:123`).
  - E2E-Suite (`Category=E2E`) und OsInterface (`Category=OsInterface`) laut CI (`staging-ci.yml:196`, Filter `Category=OsInterface`; E2E-Filter analog zur Pre-Push-Logik).
  - Tool-Tests `tools/MarkdownLinkCheck.Tests` (Projekt, kein CI-Schritt eigens gefunden in diesem Lauf; per `dotnet test` ausgeführt).
  - `tools/SecretScan` besitzt kein Testprojekt.

## Build- und Restore-Läufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Ergebnis | Nachweis |
|---|---|---|---|---|---|
| Restore | `dotnet restore VideoPlayer.sln` | Repo-Wurzel | 0 | Erfolgreich, 7 NU1902/NU1903-Warnungen (Sicherheitshinweise, siehe unten) | `restore-baseline.log` (Rohprotokoll nicht dauerhaft aufbewahrt) |
| Debug, wörtlich wie im Auftrag | `dotnet build VideoPlayer.sln -c Debug -p:TreatWarningsAsErrors=true` | Repo-Wurzel | 1 | Fehlgeschlagen: NU1902/NU1903 als Fehler (Restore-Phase, Projekte `VideoWebPlayer`, `VideoWebPlayer.Tests`) | `build-debug-baseline.log` (Rohprotokoll nicht dauerhaft aufbewahrt) |
| Debug, CI-äquivalent | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903;CS8601;CS8602;CS8603;CS8604;CS8618;CS8620;CS8629;CS0436;CS0414;BL0008"` (Semikolons als `%3B` kodiert, wie in CI) | Repo-Wurzel | 0 | Erfolgreich, 0 Fehler, 7 Warnungen | `build-debug-ci-equivalent-baseline.log` (Rohprotokoll nicht dauerhaft aufbewahrt) |
| Release | `dotnet build VideoPlayer.sln -c Release --no-restore` | Repo-Wurzel | 0 | Erfolgreich, 0 Fehler, 146 Warnungen | `build-release-baseline.log` (Rohprotokoll nicht dauerhaft aufbewahrt) |

Bewertung der Befunde (rein beschreibend): Der wörtliche Build-Befehl mit `TreatWarningsAsErrors=true` schlägt im Ausgangszustand fehl, weil NuGet-Audit-Warnungen (NU1902/NU1903) als Fehler gewertet werden. Die CI umgeht das über `WarningsNotAsErrors` für NU1903 und den Restore-Schritt. Die Ausnahme ist kein Test-Ergebnis, sondern ein Build-Befund; er ist in der Tabelle getrennt geführt.

Gemeldete Sicherheitswarnungen im Restore (Auszug, Quelle `restore-baseline.log`): `Microsoft.Bcl.Cryptography` 10.0.2 (NU1903, hoch), `Microsoft.Extensions.Identity.Core` 10.0.15 (NU1902 moderat, NU1903 hoch), `Microsoft.Extensions.Validation` 10.0.13 (NU1903, hoch), `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15 (NU1902 moderat).

## Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|---|---|---|---|---|---|---|---|
| Suite ohne E2E und OsInterface | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface"` | Repo-Wurzel | 0 | 2578 | 0 | 0 | `test-nonE2E-baseline.log` (nicht aufbewahrt), [nonE2E.trx](test-results/nonE2E.trx) |
| E2E | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=E2E"` | Repo-Wurzel | 1 | 296 | 1 | 1 | `test-e2e-baseline.log` (nicht aufbewahrt), [e2e.trx](test-results/e2e.trx) |
| OsInterface | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface"` | Repo-Wurzel | 1 | 429 | 2 | 2 | `test-osinterface-baseline.log` (nicht aufbewahrt), [osinterface.trx](test-results/osinterface.trx) |
| Tool-Tests MarkdownLinkCheck | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release` | Repo-Wurzel | 0 | 6 | 0 | 0 | `test-markdownlinkcheck-baseline.log` (Rohprotokoll nicht dauerhaft aufbewahrt) |

Die Zahlen stammen aus den Zusammenfassungen der Logs (`Bestanden!`/`Fehler!`-Zeilen). Gesamt je Lauf: 2578, 298, 433, 6.

### Einzelwiederholungen der Fehlschläge aus E2E und OsInterface (getrennt dokumentiert)

Jeder im Ausgangslauf fehlgeschlagene Test wurde einzeln mit `--filter "FullyQualifiedName=<Testname>"` wiederholt (Logs: `test-results/rerun-single-*.log`, TRX: `test-results/single-*.trx`).

| Test | Ausgangslauf | Einzelwiederholung | Nachweis |
|---|---|---|---|
| `VideoWebPlayer.Tests.TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` | E2E: fehlgeschlagen (Meldung `Das Off-Air-Bild wurde nicht wirklich ausgeliefert.`, `TvSenderOnAirE2ETests.cs:line 92`) | bestanden (1/1) | `rerun-single-....log` (nicht aufbewahrt), [single-Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage.trx](test-results/single-Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage.trx) |
| `VideoWebPlayer.Tests.LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` | OsInterface: fehlgeschlagen (34 s) | bestanden (1/1) | `rerun-single-....log` (nicht aufbewahrt), [single-LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail.trx](test-results/single-LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail.trx) |
| `VideoWebPlayer.Tests.TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` | OsInterface: fehlgeschlagen (1 m 9 s) | bestanden (1/1) | `rerun-single-....log` (nicht aufbewahrt), [single-Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay.trx](test-results/single-Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay.trx) |

Einordnung: Alle drei sind im Gesamtlauf instabil und im Einzellauf grün. Die Ursache wurde nicht untersucht. Die Log-Ausgaben zeigen während des Laufs wiederholt `TempDirectoryCleanup`-Meldungen (SQLite-Datei gesperrt, nicht löschbar), was auf Ressourcen- oder Parallelitätseffekte hindeutet. Das ist nur ein Hinweis aus den Logs, keine Ursachenfeststellung.

## Nachgewiesene bestehende Testfehler

Gemessen im Ausgangslauf (Gesamtlauf), ohne Einzelwiederholung:

| Test-ID inkl. Testfall | Suite / Dateipfad | Fehlerbild / Fehlermeldung | Lauf und Nachweis |
|---|---|---|---|
| `VideoWebPlayer.Tests.TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` | `VideoWebPlayer.Tests/TvSenderOnAirE2ETests.cs:92` | `Das Off-Air-Bild wurde nicht wirklich ausgeliefert.` | E2E-Lauf, [e2e.trx](test-results/e2e.trx) |
| `VideoWebPlayer.Tests.LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` | `VideoWebPlayer.Tests/LiveTvClipBlocksE2ETests.cs` | Fehlschlag im Gesamtlauf, Fehlermeldung im Log nicht ausgelesen | OsInterface-Lauf, [osinterface.trx](test-results/osinterface.trx) |
| `VideoWebPlayer.Tests.TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` | `VideoWebPlayer.Tests/TVSenderAdminClipBlocksE2ETests.cs` | Fehlschlag im Gesamtlauf, Fehlermeldung im Log nicht ausgelesen | OsInterface-Lauf, [osinterface.trx](test-results/osinterface.trx) |

Hinweis zu Nachweisregel: Alle drei gelten als im Ausgangslauf fehlgeschlagen und im Einzellauf bestanden. Eine spätere Regression ist anhand dieser Nachweise nur für denselben Testfall mit demselben Fehlerbild eindeutig zuzuordnen.

## Testlücken und Ausführungsprobleme

### Übersprungene Tests (Grund je Test)

- `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads`: explizit deaktiviert mit `[Fact(Skip = "Befund: api/continue-watching antwortet mit 500, wenn ein Film zu keiner Filmsammlung gehoert (ContinueWatchingService.Create ohne Null-Pruefung)...")]` in `VideoWebPlayer.Tests/DevicePlaylistE2ETests_Playback.cs:78`. Dieser Test wurde in E2E- und OsInterface-Lauf übersprungen. Das ist ein bekannter Befund im Code, kein Laufzeitfehler.
- `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit`: im OsInterface-Lauf übersprungen. Der Name weist auf eine Unix-Bedingung hin; der Skip-Mechanismus im Code wurde nicht geprüft. Plattformbedingung ist eine Vermutung.
- Suite ohne E2E und OsInterface: 0 übersprungen.

### Ausführungsprobleme (Build/Setup/Infrastruktur, getrennt von Testfehlern)

- Wörtlicher Build mit `TreatWarningsAsErrors=true` schlägt im Restore durch NU1902/NU1903 fehl (siehe Build-Tabelle). Kein Testfehler.
- E2E- und OsInterface-Läufe: `TempDirectoryCleanup`-Warnungen (SQLite-Testdateien in `%TEMP%` konnten nicht gelöscht werden, Datei gesperrt). Keine Testfehler, aber Umgebungsrauschen.
- Die Testsuite enthält keinen eigenständigen Testlauf für `SecretScan` (kein Testprojekt).
- Aus dem Lauf wurde kein Fehler für die Auslieferung oder Publish-Schritte gemessen. Publish-Läufe (`win-x64`, `linux-x64`) wurden nicht ausgeführt und sind nicht Teil dieser Bestandsaufnahme.

### Testlücken (Anforderung betreffend)

- Backup-Restore mit Fremdschlüsselprüfung: Die Restore-Tests mit EF InMemory (siehe `ef-core-und-backup.md`) können Fremdschlüssel nicht prüfen. Die Legacy-Backup-Tests laufen gegen SQLite. Eine vollständige Liste der Restore-Tests mit Fremdschlüsselprüfung wurde nicht erstellt.
- Keine Tests zur Serilog-Konfiguration gefunden (siehe `serilog.md`).
- Auf Tests zur Publish-Ausgabe (`release-metadata.json`, `update.json`) wurde nicht gezielt geprüft.

## Testklassen

Die Testsuite umfasst 445 `.cs`-Dateien unter `VideoWebPlayer.Tests/` (`git ls-files`). Die Testklassen sind nicht einzeln aufgelistet, da die Anforderung keine Domänenmodell-Bestandsaufnahme verlangt. Relevante Klassen für Backup/Restore und Constraints stehen in `ef-core-und-backup.md`.

## Hilfsmethoden

- `VideoWebPlayer.Tests/Services/Backups/LegacyBackupArchiveBuilder.cs` (`internal static class LegacyBackupArchiveBuilder`): erzeugt Alt-Backups (`CreateSeededBackupAsync`, `RemoveTablesAsync`) auf SQLite.
- `VideoWebPlayer.Tests/Helpers/ProgramScheduleTestDb.cs`: SQLite-Testdatenbank für Programm-Regeln und Unique-Index-Tests.
- `VideoWebPlayer.Tests/Helpers/PairingTestDb.cs`: SQLite-Testdatenbank für Pairing.
- `VideoWebPlayer.Tests/Helpers/PlaylistServiceTestBase.cs`: SQLite-Basisklasse für Playlist-Service-Tests.
- `VideoWebPlayer.Tests/Helpers/TestHelpers.cs`: gemeinsame Hilfsfunktionen (Provider nicht per Grep eindeutig).
