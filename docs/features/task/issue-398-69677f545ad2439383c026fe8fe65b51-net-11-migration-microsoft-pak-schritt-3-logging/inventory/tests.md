# Test-Ausgangszustand und bestehende Tests

## Test-Ausgangszustand vor der Umsetzung

- **Zeitpunkt der Läufe:** 2026-12-16, ca. 20:04–20:13 Uhr (+01:00, „W. Europe Standard Time"), Windows 11 (Microsoft Windows NT 10.0.26300.0), x64
- **Branch:** `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-3-logging`
- **Commit-ID:** `7378cc8` („step: Entwicklungsschritt 3 (Logging) auf In Arbeit gesetzt")
- **Uncommittete Änderungen im getesteten Stand:**
  - `M docs/projects/task/.../handover.md` (4 Zeilen geändert: dokumentiert die ausdrückliche Subagenten-Freigabe des Anwenders — kein Produktiv- oder Testcode)
  - Untracked: `docs/features/task/...-schritt-3-logging/` (Lifecycle-Artefakte dieses Schritts: `requirement.md`, `todo.md` und die hier entstehende Bestandsaufnahme)
  - Untracked: `docs/features/task/...-schritt-1-sdk-festlegen/` (fremde Dateien, wurden nicht gelesen/verändert)
  - Keine uncommitteten Änderungen an Produktiv- oder Testcode.
- **SDK/Runtime:** .NET SDK `11.0.101` (einzige installierte SDK-Version, gepinnt über `global.json`: `11.0.101`, `rollForward: latestFeature`, `allowPrerelease: false`); Zielframework aller Projekte `net11.0`; xunit.v3 `3.2.2`, `Microsoft.NET.Test.Sdk` `18.12.0`, Playwright `1.65.1` (Browser bereits installiert — die OsInterface-/E2E-Tests liefen im ungefilterten Gesamtlauf mit).
- **Ermittelte Testsuiten und Quellen der Testbefehle:** Zwei Testprojekte im Repository: `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` und `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (keine weiteren `*.Tests.csproj` vorhanden). Die Befehlsform (ungefilterter Gesamtlauf in Debug aus dem Repository-Wurzelverzeichnis) folgt der Definition of Done in `AGENTS.md` §7; die CI-Lane-Aufteilung (`Category!=E2E&Category!=OsInterface` regulär, `Category=OsInterface` separat) steht in `.github/workflows/pr-staging-ci.yml` — für die Bestandsaufnahme wurde bewusst der **ungefilterte** Gesamtlauf gefahren.

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Gesamt | Dauer | Nachweis |
|------|--------------------|--------------------|-----------|-------------|----------------|--------------|--------|-------|----------|
| 1 | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug --logger "trx;LogFileName=videowebplayer-tests-debug.trx" --results-directory <test-results>` (kein Filter) | Repository-Wurzel | 0 | 3009 | 0 | 2 | 3011 | 7 min 47 s | [TRX](test-results/videowebplayer-tests-debug.trx), [Konsolenlog](test-results/videowebplayer-tests-debug-console.log), [Exit-Code](test-results/videowebplayer-tests-debug-exitcode.txt) |
| 2 | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Debug --logger "trx;LogFileName=markdownlinkcheck-tests-debug.trx" --results-directory <test-results>` (kein Filter) | Repository-Wurzel | 0 | 6 | 0 | 0 | 6 | 191 ms | [TRX](test-results/markdownlinkcheck-tests-debug.trx), [Konsolenlog](test-results/markdownlinkcheck-tests-debug-console.log), [Exit-Code](test-results/markdownlinkcheck-tests-debug-exitcode.txt) |

### Nachgewiesene bestehende Testfehler

**Keine.** Im Ausgangslauf ist kein einziger Test fehlgeschlagen (3009/3009 ausgeführte Tests grün). Die drei projektweit als instabil bekannten Tests (`Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`, `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`) liefen im Gesamtlauf unter voller Parallelität beim ersten Versuch grün; eine Einzelwiederholung war deshalb nicht erforderlich.

### Übersprungene Tests (2 von 3011)

| Test | Grund (aus dem Skip-Hinweis im TRX) |
|------|-------------------------------------|
| `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` | „Befund: api/continue-watching antwortet mit 500, wenn ein Film zu keiner Filmsammlung gehoert (ContinueWatchingService.Create ohne Null-Pruefung). Wird laut Auftrag in diesem Lauf nicht behoben." — vorbestehender, dokumentierter Produktivbefund, der Test ist absichtlich übersprungen |
| `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` | „Unix-Dateirechte lassen sich nur unter Unix prüfen." — plattformbedingt auf Windows nicht ausführbar |

Ein übersprungener Test ist weder Erfolg noch Fehlschlag-Nachweis; beide Tests wurden auf diesem Stand nicht ausgeführt.

### Testlücken und Ausführungsprobleme

- Keine Build-, Setup- oder Infrastrukturfehler; beide Läufe liefen vollständig durch.
- Es existieren **keine Tests für das Serilog-Logging** (keine Fundstelle für `Serilog` im gesamten Testprojekt) — die in der Anforderung geforderte Absicherung von Konsolen-/Dateiausgabe und Mindestleveln ist vollständig neu zu schaffen. Details zur vorhandenen Infrastruktur: [testinfrastruktur.md](testinfrastruktur.md).
- Die CI-Lanes (Release, gefiltert, mit Coverage) wurden für die Bestandsaufnahme nicht separat wiederholt; der verpflichtende ungefilterte Debug-Gesamtlauf laut Definition of Done ist vollständig und grün. Die zuletzt im Projekt-Handover belegten Zahlen (3009/3011 Debug-Gesamtlauf, 2578/2578 reguläre Release-Lane vom 2026-12-16) werden durch den eigenen Lauf im Debug-Gesamtumfang bestätigt; die Release-Lane wurde nicht eigenständig nachgemessen.

## Testklassen

Für den Bereich Logging existieren **keine** Testklassen. Thematisch benachbart:

### `LocalConfigurationTests` (`VideoWebPlayer.Tests/Extensions/LocalConfigurationTests.cs`)
- `LocalFile_IsInsertedBeforeUserSecretsAndEnvironmentVariables` — Einfügeposition der `appsettings.Local.json`-Quelle in der Quellenliste
- `LocalFile_OverridesPackagedValues_WhenPresent` — lokale Datei gewinnt über paketierte Werte
- `LocalFile_Missing_IsIgnored` — fehlende lokale Datei ist harmlos
- `LocalFile_LosesAgainstUserSecrets` — User Secrets gewinnen über die lokale Datei
- `LocalFile_LosesAgainstEnvironmentVariable` — Umgebungsvariable gewinnt über die lokale Datei (mit sauberem Setzen/Entfernen der prozessweiten Variable)
- Weitere Methoden in der Datei (vollständig gelesen): der Testaufbau mit eigenem temporären Inhaltsverzeichnis pro Test und echtem `WebApplication.CreateBuilder` ist das direkt übertragbare Muster für isolierte Konfigurationstests.

### `KestrelLimitsTests` (`VideoWebPlayer.Tests/KestrelLimitsTests.cs`)
- `ParseMaxRequestBodySize_WithPositiveValue_ReturnsLimit` u. a. — Beispiel für das Testen von `Program.cs`-naher Logik, die in eine statische Erweiterungsklasse ausgelagert wurde

### `TempDirectoryCleanupTests` (`VideoWebPlayer.Tests/Helpers/TempDirectoryCleanupTests.cs`)
- Tests des Cleanup-Helfers selbst

### `FlakyConventionTests` (`VideoWebPlayer.Tests/Infrastructure/Testing/FlakyConventionTests.cs`)
- Sichert die Konvention ab, dass `[Flaky]` nur zusammen mit `[OsInterface]` vergeben wird

## Hilfsmethoden

### `TempDirectoryCleanup` (`VideoWebPlayer.Tests/Helpers/TempDirectoryCleanup.cs`, internal)
- `DeleteBestEffort(root, processesToKill, normalizeAttributes)` — best-effort-Löschung temporärer Testverzeichnisse mit Retry/Backoff und optionalem vorherigem Prozess-Kill; wirft nie
- `DeleteFileBestEffort(path, normalizeAttributes)` — dasselbe für einzelne Dateien

### `PairingWebApplicationFactory` (`VideoWebPlayer.Tests/Helpers/PairingWebApplicationFactory.cs`, internal)
- `Create(dbPath, configure)` — baut eine `WebApplicationFactory<global::Program>` mit Umgebung `Testing`, temporärer SQLite-Datenbank, JWT-Testwerten und optionaler weiterer `IWebHostBuilder`-Anpassung; zeigt das projekteigene Muster für Konfigurationsüberlagerung per `builder.UseSetting(...)`
- `CreateTempDbPath(filePrefix)` — eindeutige temporäre Datenbankpfade unter `Path.GetTempPath()`

### `CapturingLogger<T>` / `ListLogger<T>` (`VideoWebPlayer.Tests/Helpers/`)
- `ILogger<T>`-Testdoubles für Komponententests (Fehler-Präsenz bzw. vollständige Einträge inklusive Level und Ausnahme) — sie prüfen nicht die Serilog-Pipeline

### `TestWebHostEnvironment` (`VideoWebPlayer.Tests/Helpers/TestWebHostEnvironment.cs`)
- Minimaler `IWebHostEnvironment`-Stub für Tests, die nur gültige Inhalts-/Webwurzeln brauchen
