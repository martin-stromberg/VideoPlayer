# Tests: Infrastruktur und Test-Ausgangszustand

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt: 2026-12-21, ca. 13:00–13:30 UTC+1 (lokale Zeit, Windows)
- Branch und Commit-ID: `task/issue-419-0c94b56cbdbf436fa3d0f72d0a3e075a-woechentliche-nuget-paketpruef`, Commit `35a6fd66fbdcdf6570e63e6e3621cf3058281528` — identisch mit `origin/staging` (0 Commits Abstand in beide Richtungen)
- Uncommittete Änderungen im getesteten Stand: nur die untracked Lifecycle-Arbeitsdateien dieses Auftrags unter `docs/features/task/issue-419-.../` sowie die Scan-/Test-Logs in der Projektwurzel (`scan-*.log`, `inventory-test-run.log`) — keinerlei Änderung an Produktivcode, Tests oder Konfiguration
- Testumgebung: Windows, .NET SDK 11.0.101, lokale Ausführung (Debug-Build, da `dotnet test` ohne `-c` standardmäßig Debug baut); Playwright/Chromium lokal installiert
- Ermittelte Testsuiten und Quellen der Testbefehle:
  - Zentrale Suite `VideoWebPlayer.Tests` — vollständiger ungefilterter Lauf `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ist der von AGENTS.md (Definition of Done) geforderte Nachweis; CI-Filter: blockierende Lane `--filter "Category!=E2E&Category!=OsInterface"`, nicht-blockierende OS-Lane `--filter "Category=OsInterface"` (siehe [ci.md](ci.md))
  - `tools/MarkdownLinkCheck.Tests` — kleine xunit-Suite (im Vorzyklus 6/6 grün)

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| 1 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (ungefiltert, Debug) | Projektwurzel | 1 | 3097 | 1 | 2 | [testrun1.log](test-results/testrun1.txt) |
| 2 (Wiederholung) | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter "FullyQualifiedName~TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule"` | Projektwurzel | 0 | 1 | 0 | 0 | [retry1.log](test-results/retry1.txt) |
| 3 (Wiederholung) | dto. mit `--no-build` | Projektwurzel | 0 | 1 | 0 | 0 | [retry2.log](test-results/retry2.txt) |
| 4 (Wiederholung) | dto. mit `--no-build` | Projektwurzel | 0 | 1 | 0 | 0 | [retry3.log](test-results/retry3.txt) |
| 5 | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (ungefiltert, Debug) | Projektwurzel | 0 | 6 | 0 | 0 | [mdlc-test.log](test-results/mdlc-test.txt) |

Lauf 1 dauerte 8 min 33 s. Die Wiederholungsläufe 2–4 liefen jeweils isoliert (ca. 17–18 s Testdauer) und bestanden alle — der ursprüngliche Fehlschlag in Lauf 1 bleibt hiermit dokumentiert und wird durch die erfolgreichen Wiederholungen nicht verdeckt.

### Nachgewiesene bestehende Testfehler

| Test-ID inkl. Testfall | Suite / Dateipfad | Fehlerbild / Fehlermeldung | Lauf und Nachweis |
|-----------------------|------------------|---------------------------|-------------------|
| `VideoWebPlayer.Tests.TVSenderAdminE2ETests.Admin_CreateEditDeactivateDeleteRule` | `VideoWebPlayer.Tests/TVSenderAdminE2ETests.cs` (Zeile 327), Kategorie E2E/OsInterface | `Microsoft.Playwright.PlaywrightException`: strict mode violation — `Locator(".tvsender-slot-row.tvsender-slot-displaced")` resolved to 2 elements (zwei verdrängte Sendeplatz-Karten, datiert „22.12. 12:00–13:00" und „22.12. 13:00–14:00"), obwohl der Test nur einen verdrängten Sendeplatz seedet (`TVSenderAdminE2ETests.cs` um Zeile 304: ein Slot mit `ProgramSlotStatus.Displaced`). Die im Hintergrund laufende Re-Bewertung des Sendeplans hatte nachweislich weitere Sendeplätze verdrängt (Logzeilen „Re-Bewertung: 1 Sendeplaetze verdrängt" im selben Lauf). | Lauf 1, [testrun1.log](test-results/testrun1.txt); danach dreimal einzeln wiederholt (Läufe 2–4), jeweils bestanden. Test nicht verändert. |

Der Fehlschlag ist als last-/zeitabhängiger Flake einzustufen (Tatsachenbericht ohne Bewertung: das Fehlerbild — ein zweiter, vom Hintergrund-Worker erzeugter verdrängter Sendeplatz — ist reproduzierbar vom Testlaufkontext abhängig; im isolierten Einzellauf trat er dreimal nicht auf). Ob der Ausgangslauf-Fehlschlag „preexisting" im Sinne der Nachweisregel ist: ja, er ist mit diesem Nachweis dokumentiert.

Die 2 übersprungenen Tests in Lauf 1:

| Test | Grund des Skip |
|------|----------------|
| `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` | Dauerhaft übersprungen per `[Fact(Skip = "...")]`: dokumentierter Befund — `api/continue-watching` antwortet mit HTTP 500, wenn ein Film zu keiner Filmsammlung gehört; laut Kommentar in diesem Lauf bewusst nicht behoben |
| `Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` | `Assert.SkipWhen(OperatingSystem.IsWindows(), ...)` — plattformbedingt auf Windows übersprungen |

### Testlücken und Ausführungsprobleme

- Keine Build-, Setup- oder Infrastrukturfehler in den Läufen 1–5.
- Lauf 1 wurde lokal unter Windows in Debug ausgeführt (nicht die CI-Lane-Aufteilung in Release); die CI-Filter-Aufteilung (`Category!=E2E&Category!=OsInterface` / `Category=OsInterface`) wurde für die Bestandsaufnahme nicht separat gefahren — der ungefilterte Volllauf ist die strengere Variante und der von AGENTS.md geforderte Nachweis.
- Coverage wurde im Ausgangslauf nicht erhoben (kein `--collect`); die CI erhebt die Coverage in der blockierenden Lane mit 70-%-Schwelle.
- `tools/SecretScan` hat keine eigene Testsuite (reines Tool-Projekt ohne Testprojekt).

## Testinfrastruktur

### Kategorien und Lane-Modell

Quelle: `docs/help/stabilitaet/os-interface-tests.md` und `VideoWebPlayer.Tests/Infrastructure/Testing/`.

- Zwei Kategorie-Achsen: `E2E` (Browser-Tests via Playwright) und `OsInterface` (Tests mit echten OS-Schnittstellen: Browser, Prozessstarts, gebundene Ports/Sockets, Junctions/Symlinks, OS-Dateirechte, SQLite-Dateibanken). `E2E ⊆ OsInterface` wird durch `FlakyConventionTests` erzwungen.
- `[Flaky]` ist nur in Kombination mit `OsInterface` erlaubt — nie in der regulären Lane.
- Zentrale Attribute/Konstanten in `VideoWebPlayer.Tests/Infrastructure/Testing/`: `TestCategories.cs` (`E2E`, `OsInterface`, `Flaky`), `OsInterfaceAttribute.cs`, `OsInterfaceFactAttribute.cs`, `OsInterfaceTheoryAttribute.cs`, `FlakyAttribute.cs`, `FlakyConventionTests.cs`.
- CI: reguläre Lane blockierend mit Coverage-Gate 70 % Zeilenabdeckung; OS-Lane best-effort (`continue-on-error`) mit einmaligem Flaky-Retry über `scripts/Retry-FlakyTests.ps1` und Auswertung über `scripts/Analyze-FlakyTestResults.ps1`.

### Testframework-Bestand

- xunit.v3-4.x-Linie im VSTest-Weg: `xunit.v3.mtp-off` 4.0.4 + `xunit.runner.visualstudio` 4.0.2 + `Microsoft.NET.Test.Sdk` 18.13.0 (Migration 2026-12-09, siehe `changes.log`).
- Weitere Testbibliotheken: `bunit` 2.15.2, `Moq` 4.21.0, `Microsoft.Playwright` 1.65.2, `Microsoft.AspNetCore.Mvc.Testing` 11.0.1, `Microsoft.EntityFrameworkCore.InMemory` 11.0.1, `Microsoft.EntityFrameworkCore.Sqlite` 11.0.1 (echtes SQLite für DB-Verhaltenstests), `coverlet.collector` 10.1.1.
- Umfang: ca. 200 Testdateien in `VideoWebPlayer.Tests` (Unit-, Service-, bUnit-Komponenten-, HTTP-Integrations- und Playwright-E2E-Tests); im Vorzyklus-Volllauf 3074 Tests gesamt (3071 bestanden, 2 übersprungen, 1 Flake-Fehlschlag).

### Hilfsklassen (Auszug aus `VideoWebPlayer.Tests/Helpers/`)

`ChromiumTestLauncher` (zentraler Chromium-Start, u. a. `--disable-custom-jumplist` seit Issue #411), `E2EBinaryLocator`, `ControllableTimeProvider`, `CapturingLogger`/`CapturingSerilogSink`, `FfmpegPackageServer`, `FakeAuthService`, `FakeBackgroundProcessingGate`, diverse `Fake*`-Implementierungen und `*TestBase`-Basisklassen (`DeviceClientTestBase`, `ContinueWatchingServiceTestBase` u. a.).

### Bekannte Flakes

Laut AGENTS.md flackern einzelne Playwright-Tests gelegentlich unter Last. Konkret im Vorzyklus dokumentiert: `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail` (5s-Locator-Timeout unter paralleler Browserlast, dreimal einzeln wiederholt und bestanden). Regel: einmalige Ausfälle einzeln mehrfach wiederholen und ehrlich ausweisen; kein Deaktivieren/Abschwächen.
