# Bestandsaufnahme: Logging auf der 11er-Linie absichern (Schritt 3)

Analysiert wurde die Serilog-Logging-Pipeline der `VideoWebPlayer`-Anwendung (Startcode, Konfigurationsdateien, Paketverweise) sowie die Testinfrastruktur des Projekts, bezogen auf die Anforderung in `requirement.md` — verhaltenerhaltende Absicherung und ggf. Anhebung der Serilog-Pakete unter `net11.0` samt neuer Logging-Tests.

## Zusammenfassung

- Die gesamte Serilog-Einrichtung liegt an **einer** Stelle: `Program.cs:26–29` (`builder.Host.UseSerilog` mit `ReadFrom.Configuration`, `ReadFrom.Services`, `Enrich.FromLogContext`). Es gibt keinerlei weitere Serilog-Verwendung im Produktivcode; die Anwendung protokolliert durchgehend über `ILogger<T>` (Microsoft.Extensions.Logging), Serilog hängt dahinter als Provider. `Program.cs:23` erzeugt das Verzeichnis `Logs` unter dem Inhaltsverzeichnis beim Start.
- Die Konfiguration ist vollständig in den appsettings-Dateien beschrieben: Basis `appsettings.json` (Konsole + Datei `Logs/web-.log`, tägliche Rotation, `retainedFileCountLimit: 3`, `shared: true`, `Default: Warning` mit drei Overrides), umgebungsweise Anhebung auf `Information` in Development/Production. `appsettings.Testing.json` enthält **keine** Serilog-Überschreibung — in Tests läuft die Produktivpipeline mit Datei-Sink in das Projektverzeichnis (reale, gitignorierte `Logs/web-*.log` mit exakt drei Rotationsdateien belegen das wirksame Verhalten). Parallel existieren deckungsgleiche `Logging:LogLevel`-Werte.
- Paketstand: `Serilog.AspNetCore` 10.0.0, `Serilog.Settings.Configuration` 10.0.1, `Serilog.Sinks.Console` 6.1.1, `Serilog.Sinks.File` 7.0.0; transitiv `Serilog` 4.3.0, `Serilog.Extensions.Hosting`/`Logging` 10.0.0, `Serilog.Formatting.Compact` 3.0.0, `Serilog.Sinks.Debug` 3.0.0. Zielframework bereits `net11.0`, Microsoft-Linie 11.0.1 (Schritt 2 abgeschlossen).
- Es existieren **keine Tests für das Logging** — keine einzige Serilog-Fundstelle im Testprojekt. Wiederverwendbare Infrastruktur ist jedoch vorhanden: `TempDirectoryCleanup`, das `WebApplication.CreateBuilder`-Muster mit isoliertem temporärem Inhaltsverzeichnis aus `LocalConfigurationTests`, das `WebApplicationFactory<global::Program>`-Muster mit `UseSetting`-Überlagerung aus `PairingWebApplicationFactory` sowie `ILogger`-Testdoubles (`CapturingLogger`, `ListLogger`). Eine Infrastruktur zum Abfangen von Konsolenausgabe existiert **nicht** (kein `Console.SetOut` o. ä. im Testprojekt, keine Parallelitäts-Konfiguration für xunit).
- Datenmodellklassen, Enums und fachliche Interfaces sind von der Anforderung nicht betroffen; es gibt in diesen Bereichen nichts zu inventarisieren.

**Test-Ausgangszustand:** Beide Suites grün — `VideoWebPlayer.Tests` ungefiltert in Debug: **3009/3011 bestanden, 0 fehlgeschlagen, 2 übersprungen** (beide Skip-Gründe dokumentiert: ein vorbestehender Produktivbefund, ein Unix-only-Test auf Windows), Exit 0, 7 min 47 s; `MarkdownLinkCheck.Tests`: **6/6**, Exit 0. Die drei als instabil bekannten Tests liefen im Gesamtlauf beim ersten Versuch grün, keine Einzelwiederholung nötig. Nachweis: [inventory/tests.md](inventory/tests.md).

**Querschnittsdokument:** nicht erforderlich. Die Anforderung ändert keine projektweite Konvention: Das Logging-Verhalten soll ausdrücklich verhaltenerhaltend bleiben, der Konfigurationszugriff und die Konsumweise über `ILogger<T>` werden nicht verändert, und die einzige Einrichtungsstelle ist `Program.cs`. Es gibt kein Muster mit verteilten Verwendungsstellen, das umgestellt werden müsste — allenfalls die Paketversionen und die Absicherung der einen bestehenden Pipeline sind Gegenstand.

## Details

- [Serilog-Einrichtung und Konfiguration](inventory/konfiguration.md) — `Program.cs`, `LocalConfigurationExtensions`, alle appsettings-Dateien, beobachtetes Rotationsverhalten
- [Paketverweise und transitiver Graph](inventory/pakete.md) — direkte und transitive Serilog-Versionen, Testprojektpakete, CI-Bezüge
- [Testinfrastruktur](inventory/testinfrastruktur.md) — wiederverwendbare Hilfsmethoden, WebApplicationFactory-/Builder-Muster, fehlende Konsolen-Capture-Infrastruktur, Testkategorien
- [Tests und Test-Ausgangszustand](inventory/tests.md) — Läufe, Exit-Codes, übersprungene Tests, vorhandene Testklassen und Hilfsmethoden
