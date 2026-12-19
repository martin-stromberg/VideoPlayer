# Detail: Tests und Test-Ausgangszustand

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt der Läufe: 2026-12-19, ca. 08:55–09:20 UTC
- Branch und Commit-ID: `task/issue-410-f7dae0c1593a4c3b99b9fdfd055aac44-woechentliche-nuget-paketpruef`, `59dee0aa375185748bb2166a32f4cb472b2926f6` (= `origin/staging`-Spitze)
- Uncommittete Änderungen im getesteten Stand: keine an Code, Projekten oder Tests; einzig das untracked Verzeichnis `docs/features/task/issue-410-.../` (Auftrags-/Inventory-Artefakte) lag im Arbeitsverzeichnis. Der getestete Code-Stand entspricht damit exakt dem Commit.
- Testumgebung: Windows (lokale Entwicklungsmaschine), .NET SDK `11.0.101`, Runtimes .NET 10 (`net10.0`-Ziele). **Abweichung zur CI:** die CI pinnt `10.0.x`-SDK und läuft auf `ubuntu-latest` in Release-Konfiguration; die Baseline hier lief lokal in Debug auf einem neueren SDK.
- Ermittelte Testsuiten und Quellen der Testbefehle:
  - `VideoWebPlayer.Tests` — README.md Zeile 120: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`; CI-Lanes in `pr-staging-ci.yml`/`staging-ci.yml`: blockierend `--filter "Category!=E2E&Category!=OsInterface"`, best-effort `--filter "Category=OsInterface"`.
  - `tools/MarkdownLinkCheck.Tests` — README.md Zeile 121: `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`.
  - `tools/MarkdownLinkCheck` und `tools/SecretScan` haben keine eigenen Testprojekte (SecretScan ohne Testprojekt in der Solution).

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|----------|
| 1 | `dotnet test VideoPlayer.sln` (ungefiltert, entspricht implizit dem README-Volllauf über alle Projekte) | Projektwurzel | **abgebrochen** (kein Exit-Code) | unbekannt | unbekannt (mindestens 11 E2E-Fehlschläge beobachtet, siehe unten) | unbekannt | [Log](test-results/dotnet-test-sln-UNVOLLSTAENDIG-abgebrochen.log) |
| 2 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug --filter "Category!=E2E&Category!=OsInterface" --logger "trx;LogFileName=baseline-deterministisch.trx"` | Projektwurzel | 0 | **2581** | **0** | 0 | [Log](test-results/dotnet-test-deterministische-lane.log), [TRX](test-results/baseline-deterministisch.trx) |
| 3 | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj --logger "trx;LogFileName=baseline-mlc.trx"` | Projektwurzel | 0 | **6** | **0** | 0 | [Log](test-results/dotnet-test-markdownlinkcheck.log), [TRX](test-results/baseline-mlc.trx) |

Ergänzend ausgeführte lesende Paketabfragen (keine Testläufe, aber Bestandsnachweise): [dotnet-list-vulnerable.log](test-results/dotnet-list-vulnerable.log), [dotnet-list-deprecated.log](test-results/dotnet-list-deprecated.log), [dotnet-list-outdated.log](test-results/dotnet-list-outdated.log), [dotnet-list-outdated-projektweise.log](test-results/dotnet-list-outdated-projektweise.log) — Auswertung in [pakete.md](pakete.md).

### Nachgewiesene bestehende Testfehler

**Keine.** In den vollständig abgeschlossenen Läufen 2 und 3 gab es keinen einzigen Fehlschlag (0 von 2581 bzw. 0 von 6). Für die nicht ausgeführte OS-Lane liegt **kein** vollständiger Ausgangsnachweis vor — über deren Zustand wird keine Aussage getroffen (siehe nächster Abschnitt).

### Testlücken und Ausführungsprobleme

1. **Lauf 1 (ungefilterter Volllauf) abgebrochen** nach ca. 13 Minuten: Die Solution-weite ungefilterte Ausführung schließt die gesamte OS-/E2E-Lane (Playwright-Browser-E2E, ffmpeg/ffprobe-Prozesse, Ports, SQLite-Dateibanken) mit ein, die lokal nicht in vertretbarer Zeit abgeschlossen werden konnte. Der Abbruch erfolgte vor jeder Änderung an Code und ohne dass ein Gesamtergebnis entstand; die Teilergebnisse sind **kein** Ausgangsnachweis im Sinne der Nachweisregel. Bis zum Abbruch wurden mindestens 11 Fehlschläge ausschließlich in `*E2ETests`-Klassen beobachtet (u. a. `LiveTvE2ETests.LiveTv_ProgramGap_ShowsFriendlyHintAndUpcoming`, `ProgramSettingsE2ETests.*` (4 Fälle), `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume`, `PlaylistPlaybackE2ETests.PlaylistSkipCollectionEntriesE2ETest`, `MediaSourceSwitchE2ETests.User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles`, `TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`, `UnlockedSourceE2ETests.Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown`, `UpdatesPageE2ETests.Updates_Page_Remains_Usable_On_Mobile_Viewport`). Die Fehlerbilder sind Playwright-Assertions mit Zeit-/Inhaltsabweichungen (Beispiel: `Locator expected to contain text 'Später-Film' But was: 'Aktuell läuft keine Sendung.'`) — konsistent mit der in AGENTS.md beschriebenen Lastabhängigkeit der Browser-E2E-Tests beim Volllauf (die CI führt diese Lane genau deshalb separat und nicht-blockierend). **Diese Beobachtungen belegen keine preexisting Fehler** — sie stammen aus einem abgebrochenen Volllauf unter Volllast, nicht aus einem standardkonformen OS-Lane-Lauf.
2. **OS-Lane (`Category=OsInterface`) lokal nicht als Lane ausgeführt.** Ihr CI-Lauf ist per `continue-on-error` ohnehin nicht blockierend; Playwright-Browser sind lokal grundsätzlich lauffähig (die E2E-Tests im Volllauf führten echte Browser-Assertions aus). Für die Umsetzungsphase bedeutet das: OS-Lane-Ergebnisse können nur best-effort oder über die CI herangezogen werden.
3. **Konfigurationsabweichung:** Lauf 2 lief in Debug (README/CI verwenden teils Release mit `--no-build` nach explizitem Release-Build); die CI baut vor dem Test `-c Release -p:NoWarn=NU1903`. Ein Release-Baseline-Lauf wurde lokal nicht ausgeführt.
4. **Build-Warnungen beim Testlauf:** Der Build im Vorfeld zeigte die bekannten, in der CI per `WarningsNotAsErrors` ausgenommenen Warnungen (u. a. BL0008 in den scaffolded Identity-Seiten, NU1902/NU1903 zu den vulnerablen Paketen) — keine Buildfehler.

## Testklassen (für die Anforderung relevante Auswahl)

Die Suite umfasst 204 Dateien im Testprojekt; eine vollständige Auflistung aller Testklassen ist für diese Paketprüfungs-Anforderung nicht sachdienlich. Relevante Gruppen:

### Paket-/Abhängigkeitsnahe Testklassen
- `ApplicationDbContextTests` — EF-Core-/SQLite-Verhalten des zentralen DbContext (u. a. `lower_invariant`-Funktion, Unique-Indizes/Löschverhalten teils gegen echtes SQLite — AGENTS.md-Anforderung)
- `BackupSettingsServiceTests`, `BackupUploadE2ETests`, `BackupsControllerAuthorizationTests` — Backup-Funktion (`msTools.Backup`-Integration)
- `ClientLibrary/VideoWebPlayerClientTests_*` (12 Dateien) — Client-Bibliothek inkl. Token-/Session-Renewal (berührt `System.IdentityModel.Tokens.Jwt`/Identity)
- `ApiTokenScopeTests`, `ApiTokenConfigurationTests`, `DeviceTokenServiceTests` — JWT/Token-Infrastruktur
- `FlakyConventionTests` — Konventionstest, der `E2E ⊆ OsInterface` erzwingt (Trait-Konsistenz)
- `MdnsAdvertiserWorker`-nahe Tests (`Discovery*Tests` u. a.) — mDNS/`Makaretu.Dns`-Bereich
- `DemoMediaImageGeneratorTests` u. a. — SkiaSharp-Bildverarbeitung
- `FfmpegToolDownloadService`-nahe Tests — SharpCompress-Archiventpackung

### Hilfsmethoden
- `TempDirectoryCleanup` (im Testprojekt) — gehärtetes Aufräumen von Temp-Verzeichnissen inkl. Kindprozess-Kill und Retry bei gesperrten Dateien (laut RELEASE_NOTES-Eintrag zu Issue #368)
- `scripts/Retry-FlakyTests.ps1` — einmaliger Wiederholungslauf geflakter Tests (TRX-gefiltert), CI-only genutzt
- `scripts/Analyze-FlakyTestResults.ps1` — TRX-Flake-Statistik (Quarantäne-/Re-Entry-Kandidaten), immer Exit 0
- WebApplicationFactory-/bUnit-Infrastruktur über `Microsoft.AspNetCore.Mvc.Testing` bzw. `bunit`; Moq für Mocks
