# Bestandsaufnahme: Testinfrastruktur rund um Logging und Konfiguration

## Bestehende Tests für Logging: keine

Eine Suche nach `Serilog` in allen `*.cs` unter `VideoWebPlayer.Tests/` findet **keine einzige Datei**. Es gibt keinen Test, der die Serilog-Pipeline, die Sinks, die Mindestlevel, die Rotation oder die Konfigurationswerte `Serilog:*` absichert. Auch die parallel vorhandenen `Logging:LogLevel`-Werte werden von keinem Test geprüft. Eine Klasse `SerilogConfigurationTests` o. ä. existiert nicht.

## Wiederverwendbare Hilfsmethoden und Muster

### Temporäre Verzeichnisse

- `VideoWebPlayer.Tests/Helpers/TempDirectoryCleanup.cs` — `internal static class TempDirectoryCleanup`
  - `DeleteBestEffort(string root, IEnumerable<Process>? processesToKill = null, bool normalizeAttributes = false)` — best-effort-Löschung mit Retry/Backoff (5 Versuche, `Thread.Sleep(100 * attempt)`), optional vorheriges Killen registrierter Prozesse (`Kill(entireProcessTree: true)`), wirft nie, Restfehler nur nach `Console.Error`.
  - `DeleteFileBestEffort(string path, bool normalizeAttributes = false)` — dasselbe Protokoll für einzelne Dateien.
  - Eigene Tests in `VideoWebPlayer.Tests/Helpers/TempDirectoryCleanupTests.cs`.

### Konfigurationsüberlagerung / WebApplicationBuilder im Test

- `VideoWebPlayer.Tests/Extensions/LocalConfigurationTests.cs` — direkt übertragbares Muster für isolierte Konfigurationstests:
  - Pro Test ein frisches Verzeichnis `Path.Combine(Path.GetTempPath(), $"vwp-local-config-{Guid.NewGuid():N}")`, Aufräumen in `Dispose()` über `TempDirectoryCleanup.DeleteBestEffort`.
  - `WebApplication.CreateBuilder(new WebApplicationOptions { ContentRootPath = testRoot, EnvironmentName = "Testing", Args = [] })` — erzeugt einen echten Builder mit eigenem Inhaltsverzeichnis, in das per `WriteJson(fileName, content)` beliebige `appsettings*.json` geschrieben werden.
  - Tests belegen die Einfügeposition und Überlagerungsreihenfolge von `appsettings.Local.json` (gewinnt über paketierte Werte, verliert gegen User Secrets und Umgebungsvariablen; prozessweite Test-Umgebungsvariablen werden mit eigenem Präfix `VwpLocalConfigTest__Key` gesetzt und im `finally` entfernt, um parallele Tests nicht zu beeinflussen).

### WebApplicationFactory / Testserver

- `VideoWebPlayer.Tests/Helpers/PairingWebApplicationFactory.cs` — `WebApplicationFactory<global::Program>` mit `WithWebHostBuilder`: Umgebung `Testing` per `builder.UseSetting(WebHostDefaults.EnvironmentKey, "Testing")`, Überschreibung beliebiger Konfigurationsschlüssel per `builder.UseSetting(...)` (z. B. `ConnectionStrings:DefaultConnection` auf eine temporäre SQLite-Datei via `CreateTempDbPath`), `ConfigureServices`-Eingriff möglich. Temporäre Datenbankpfade: `Path.Combine(Path.GetTempPath(), $"{prefix}-{Guid.NewGuid()}.db")`.
- Zahlreiche E2E-Testklassen (u. a. `AboutPageE2ETests.cs`, `AgeRatingE2ETests.cs`) verwenden dasselbe `WebApplicationFactory<global::Program>`-Muster. Zugriff auf die implizit interne `Program`-Klasse ist über `InternalsVisibleTo` möglich (`VideoWebPlayer.csproj:35`).
- Wegen `appsettings.Testing.json` (keine Serilog-Überschreibung) läuft in diesen Tests die produktive Serilog-Pipeline mit Konsole + Datei mit; die Datei-Sinks schreiben relativ zum Inhaltsverzeichnis — in der Factory ist das das App-Projektverzeichnis, weshalb dort reale `Logs/web-*.log`-Dateien entstehen (siehe `konfiguration.md`).

### Logger-Testdoubles (Microsoft.Extensions.Logging, nicht Serilog)

- `VideoWebPlayer.Tests/Helpers/CapturingLogger.cs` — `CapturingLogger<T> : ILogger<T>`, präsenzbasierter Error-Nachweis (`ErrorLogged`, `LastError`).
- `VideoWebPlayer.Tests/Helpers/ListLogger.cs` — `ListLogger<T> : ILogger<T>`, sammelt formatierte Nachrichten in einer `ConcurrentQueue<string>` sowie Level/Nachricht/Ausnahme in `Entries` — geeignet für Assertions auf Level und mitgeloggte Ausnahmen.
- Beide sind `ILogger`-Implementierungen für Komponententests, sie prüfen **nicht** die Serilog-Pipeline selbst.

### Konsolenzugriff in Tests: nicht vorhanden

Keine Verwendung von `Console.SetOut`/`Console.SetError` oder eines Console-Capture-Helpers in `VideoWebPlayer.Tests`. Es existiert keine Infrastruktur, die Konsolenausgabe parallelisierungssicher abfängt. xUnit v3 (3.2.2) läuft ohne parallelitätsbegrenzende Konfiguration — keine `xunit.runner.json`, keine `CollectionBehavior`-Deklaration gefunden.

### Testkategorien und Stabilitätskonventionen

- `VideoWebPlayer.Tests/Infrastructure/Testing/TestCategories.cs` — Kategorien `E2E`, `OsInterface`, `Flaky`.
- `OsInterfaceFactAttribute`/`OsInterfaceTheoryAttribute`/`OsInterfaceAttribute` markieren Tests mit echter Betriebssystem-Berührung (werden in der CI separat als best-effort-Lane ausgeführt).
- `FlakyAttribute` (einmaliger automatischer Retry in der best-effort-Lane) darf laut `FlakyConventionTests` nur in Kombination mit `OsInterface` vergeben werden; aktuell trägt es genau ein Test: `VideoWebPlayer.Tests/TvSenderOnAirE2ETests.cs:67` (`Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`).
- Die drei im Projekt als bekannt instabil geführten Tests (laut `handover.md`): `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`, `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` — je 5× einzeln in Release wiederholt 15/15 grün (Stand handover.md, 2026-12-16).
- Skripte `scripts/Retry-FlakyTests.ps1` und `scripts/Analyze-FlakyTestResults.ps1` existieren zur Einzelwiederholung/Analyse.

### Sonstige relevante Helfer

- `TestWebHostEnvironment` (`Helpers/TestWebHostEnvironment.cs`) — minimaler `IWebHostEnvironment`-Stub mit `ContentRootPath = AppContext.BaseDirectory`.
- `E2EBinaryLocator` — PATH-Suche für externe Binaries, ohne Logging-Bezug.
- `KestrelLimitsTests` — Beispiel dafür, wie `Program.cs`-nahe Logik (hier `KestrelLimits.ParseMaxRequestBodySize`) bereits testbar in eine statische Erweiterungsklasse (`VideoWebPlayer/Extensions/KestrelLimits.cs`) ausgelagert ist.
