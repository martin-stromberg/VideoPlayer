# Tests und Test-Ausgangszustand vor der Umsetzung

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt (mit Zeitzone): 2026-12-13, Testläufe zwischen ca. 21:48 und 22:00 (UTC+01:00). Genaue Startzeiten je Lauf siehe Protokolldatei (Änderungszeit der Logs).
- Branch und Commit-ID: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete`, Commit `7132dbd72a20a929c9f7e7e48b0bf8d7efe2500f`.
- Uncommittete Änderungen im getesteten Stand: Keine Änderungen an getrackten Dateien. Untracked sind die Anforderungsordner `docs/features/task/issue-398-…-schritt-1-sdk-festlegen/` und `…-schritt-2-tfm-und-pakete/` (dieser Ordner enthält nun auch `inventory/`). Build-Ausgaben (`bin/`, `obj/`, `TestResults/`) entstanden durch die Läufe.
- Testumgebung und Runtime-/SDK-Versionen:
  - Betriebssystem: Windows 11 Pro, Build 10.0.26300 (Git Bash / PowerShell).
  - .NET SDK: `11.0.101` (aus `global.json` gepinnt; installiert unter `C:\Program Files\dotnet\sdk`).
  - Test-Runtime: `net10.0` (Test-Adapter `xUnit.net VSTest Adapter v3.1.5`, `.NET 10.0.16`).
  - Browser für Oberflächentests: Playwright-Browser unter `%LOCALAPPDATA%\ms-playwright` (Chromium 1200–1259, Firefox, WebKit vorhanden); Installation nicht in diesem Lauf erfolgt.
  - Keine Linux-Umgebung (laut Anforderung nicht Teil der Abnahme).
- Ermittelte Testsuiten und Quellen der Testbefehle:
  - Quelle: CI-Workflows `.github/workflows/staging-ci.yml` und `pr-staging-ci.yml` (Filter, Trx-Logger, Abdeckungsschwelle), Dokumentation `README.md` (Zeilen 118–121) und `docs/GUIDE_Installation.md` (Zeilen 215–222).
  - Suiten: `VideoWebPlayer.Tests` (xunit.v3, 2.578 + 433 Tests), `tools/MarkdownLinkCheck.Tests` (6 Tests). `tools/SecretScan` hat kein Testprojekt.

## Testläufe

Alle Läufe mit `dotnet` aus dem Repository-Wurzelverzeichnis `D:\Repositories\softwareschmiede\69677f54-5ad2-4393-83c0-26fe8fe65b51`. Vorher: `dotnet restore VideoPlayer.sln` (Exit 0) und Build.

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| Build Debug (CI-Static-Check) | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true` | Wurzel | 0 | – | – | – | [build-debug.log](test-results/build-debug.log) (0 Warnungen, 0 Fehler) |
| Build Release | `dotnet build VideoPlayer.sln -c Release --no-restore` | Wurzel | 0 | – | – | – | [build-release.log](test-results/build-release.log) (139 Warnungen, 0 Fehler) |
| Regulär (CI-Lane mit Abdeckung) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results-regular.trx"` | Wurzel | 0 | 2578 | 0 | 0 | [test-regular.log](test-results/test-regular.log), [test-results-regular.trx](test-results/test-results-regular.trx); Abdeckung 94,39 % (Cobertura-Datei im Projektordner `VideoWebPlayer.Tests/TestResults/…/coverage.cobertura.xml`, nicht kopiert) |
| OS-Schnittstelle / Oberflächentests (Category=OsInterface) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx"` | Wurzel | 0 | 431 | 0 | 2 | [test-os-interface.log](test-results/test-os-interface.log), [test-results-os-interface.trx](test-results/test-results-os-interface.trx) |
| Category=E2E ohne OsInterface | `dotnet test … --no-build -c Release --filter "Category=E2E&Category!=OsInterface"` | Wurzel | 0 | 0 (keine Tests gefunden) | 0 | 0 | [test-e2e-only.log](test-results/test-e2e-only.log). Die Meldung „Kein Test entspricht dem angegebenen Testfallfilter“ bedeutet: alle E2E-Tests sind zugleich `OsInterface`. |
| Instabile Tests, Wiederholung 1 | `dotnet test … --no-build -c Release --filter "FullyQualifiedName~Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage\|FullyQualifiedName~LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail\|FullyQualifiedName~Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay"` | Wurzel | 0 | 3 | 0 | 0 | [test-flaky-run1.log](test-results/test-flaky-run1.log) |
| Instabile Tests, Wiederholung 2 | gleicher Filter | Wurzel | 0 | 3 | 0 | 0 | [test-flaky-run2.log](test-results/test-flaky-run2.log) |
| Instabile Tests, Wiederholung 3 | gleicher Filter | Wurzel | 0 | 3 | 0 | 0 | [test-flaky-run3.log](test-results/test-flaky-run3.log) |
| Linkprüfer-Tests | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Debug --logger "trx;LogFileName=test-results-markdownlinkcheck.trx"` | Wurzel | 0 | 6 | 0 | 0 | [test-markdownlinkcheck.log](test-results/test-markdownlinkcheck.log) |
| SecretScan Build | `dotnet build tools/SecretScan/SecretScan.csproj -c Debug` | Wurzel | 0 | – | – | – | [build-secretscan.log](test-results/build-secretscan.log); kein Testlauf, da kein Testprojekt |
| Format-Prüfung | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | Wurzel | 0 | – | – | – | [format-check.log](test-results/format-check.log) |
| Sicherheitsprüfung | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` | Wurzel | 0 | – | – | – | [vulnerable-packages.txt](test-results/vulnerable-packages.txt): keine anfälligen Pakete |
| Veraltungsprüfung | `dotnet list VideoPlayer.sln package --outdated` | Wurzel | 0 | – | – | – | [outdated-packages.txt](test-results/outdated-packages.txt) |
| Modellvergleich EF Core | `dotnet ef migrations has-pending-model-changes` | `VideoWebPlayer` | 0 | – | – | – | [ef-pending-model-changes.log](test-results/ef-pending-model-changes.log): keine Änderungen |

Gesamtzahl je Lauf: Regulär 2.578 + OS-Schnittstelle 433 = 3.011 Tests in `VideoWebPlayer.Tests`. Die Lanes sind disjunkt (Filter), ein Test aus beiden Lanes ist nicht möglich.

Die Ergebnisse der Wiederholungsläufe (3/3 je Lauf, 9 Testdurchläufe) sind getrennt aufgeführt; alle grün.

## Nachgewiesene bestehende Testfehler

Keine. Im Ausgangszustand ist kein Testfall fehlgeschlagen. Ein Nachweis für „bereits vorhandene Fehler“ im Sinne der Nachweisregel existiert somit nicht.

## Testlücken und Ausführungsprobleme

- **Übersprungen (2 Tests im OS-Schnittstellenlauf):**
  - `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` (`Skip` im Attribut, Zeile 78): dokumentierter Befund, `api/continue-watching` antwortet mit 500, wenn ein Film zu keiner Filmsammlung gehört (`ContinueWatchingService.Create` ohne Null-Prüfung). Laut Quelle absichtlich nicht behoben in diesem Lauf. Bestehender Befund, kein Nachweis über Zustand nach der Umstellung.
  - `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` (`Assert.SkipWhen(OperatingSystem.IsWindows(), …)`, Zeile 81): auf Windows erwartungsgemäß übersprungen. Die Unix-Variante wurde nicht ausgeführt.
- **Nicht ausgeführt:** Linux-Läufe (laut Anforderung nicht Teil der Abnahme), CI-Läufe auf GitHub (nicht ausgelöst).
- **Kein Testprojekt:** `tools/SecretScan` (Secret-Scanner-Lauf ist nur als Build geprüft; der Aufruf des Scanners selbst ist nicht dokumentiert und wurde nicht ausgeführt).
- **Keine Build-, Setup- oder Infrastrukturfehler** in den Läufen.
- **Playwright-Browser:** Die Installation wurde nicht in diesem Lauf ausgeführt; die vorhandenen Browser wurden verwendet.

## Bekannt instabile Tests (Ausgangszustand)

| Test | Datei | Status im Ausgangslauf |
|------|-------|------------------------|
| `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` (Off-Air-Bild bei Live-TV, `[Flaky]`) | `VideoWebPlayer.Tests/TvSenderOnAirE2ETests.cs` (Zeile 59) | 3/3 grün in Wiederholungsläufen; ein Lauf im OS-Schnittstellenlauf ebenfalls grün |
| `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` (Live-TV-Clipblock-Zeile) | `VideoWebPlayer.Tests/LiveTvClipBlocksE2ETests.cs` (Zeile 24) | 3/3 grün |
| `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` (Sendeplan-Clipfüllblock) | `VideoWebPlayer.Tests/TVSenderAdminClipBlocksE2ETests.cs` (Zeile 102) | 3/3 grün |

Die Flaky-Konvention (`FlakyConventionTests`) verlangt, dass `[Flaky]` nur zusammen mit `OsInterface` vergeben wird.

## Testklassen (Bereich der Anforderung)

### Oberflächen- und E2E-Tests (Playwright, `Category=OsInterface`)
- Rund 45 Testdateien nutzen `Microsoft.Playwright`; alle E2E-Tests laufen im `OsInterface`-Lauf.
- `TvSenderOnAirE2ETests` — Live-TV-Sendebetrieb (On-Air-Schalter, Off-Air-Bild).
- `LiveTvClipBlocksE2ETests` — Clip-Blöcke in der Live-TV-Programmübersicht; Basisklasse `TVSenderAdminE2ETestBase`.
- `TVSenderAdminClipBlocksE2ETests` — Sendeplan-Clip-Blöcke in der Senderverwaltung; Basisklasse `TVSenderAdminE2ETestBase`.
- `DevicePlaylistE2ETests_Playback` — enthält den übersprungenen Test (siehe oben).

### Komponenten-Tests (bunit, regulärer Lauf)
- `VideoWebPlayer.Tests/Components/LiveTvTests.cs`, `…/Components/TVSenderAdminTests_ClipBlocks.cs` (`TVSenderAdminTests_ClipBlocks`).

### Backup-Tests (regulärer Lauf)
- `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_DevicePairing.cs` — sechs Tests mit Alt-Backups ohne Pairing-Tabellen und Vollbackup-Roundtrip (siehe [models.md](models.md)).
- `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_TvSenderOnAir.cs` — Alt-Backup ohne `Setups.TvSenderOnAir`.
- `VideoWebPlayer.Tests/Services/Backups/VideoWebPlayerBackupDataTests_ProgramSlotIsClipFill.cs` — Alt-Backup ohne `ProgramSlots.IsClipFill`.

### Konventionstests
- `VideoWebPlayer.Tests/Infrastructure/Testing/FlakyConventionTests.cs` — `FlakyMarkedTests_AlwaysCarryOsInterface` und weitere Prüfungen der Lane-Matrix.

### Linkprüfer (`tools/MarkdownLinkCheck.Tests`)
- 6 Tests, alle grün (Testnamen in [test-results/test-markdownlinkcheck.log](test-results/test-markdownlinkcheck.log)).

## Hilfsmethoden und Hilfsklassen

- `VideoWebPlayer.Tests/Infrastructure/Testing/FlakyAttribute.cs` — `[Flaky]`-Attribut; liefert den Trait `Category=Flaky`.
- `VideoWebPlayer.Tests/Infrastructure/Testing/TestCategories.cs` — Kategorienamen (`E2E`, `OsInterface`, `Flaky`).
- `TVSenderAdminE2ETestBase` — gemeinsame Basisklasse der TV-Sender-E2E-Tests (Browser- und Serverstart).
- `scripts/Retry-FlakyTests.ps1` und `scripts/Analyze-FlakyTestResults.ps1` — Wiederholung flakiger Tests und Auswertung der TRX-Dateien (CI).

## Erfasste Nachweise

Verzeichnis: [test-results/](test-results/). Enthält Build- und Testprotokolle, TRX-Berichte, Vulnerabilitäts- und Veraltungsausgabe, Format- und EF-Modellvergleich sowie `env.txt` (Umgebungsdaten, keine Zugangsdaten). Der ursprüngliche Ausgangslauf bleibt unverändert; spätere Läufe sind separat zu ergänzen.
