# Bestandsaufnahme: Serilog-Einrichtung und Konfiguration

## Startcode in `Program.cs`

Datei: `VideoWebPlayer/Program.cs`

| Zeile | Bestand |
|-------|---------|
| 8 | `using Serilog;` — einzige Serilog-Verwendung im Produktivcode (siehe unten) |
| 20 | `builder.AddLocalJsonConfiguration();` — fügt optionale `appsettings.Local.json` ein |
| 23 | `Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "Logs"));` — Logverzeichnis wird beim Anwendungsstart unterhalb des Inhaltsverzeichnisses erzeugt |
| 26–29 | `builder.Host.UseSerilog((ctx, services, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).ReadFrom.Services(services).Enrich.FromLogContext());` — die gesamte Serilog-Einrichtung liegt direkt in `Program.cs`, nicht ausgelagert |

Weitere Serilog-Verwendungen im Produktivcode: keine. Eine Suche nach `Serilog` in `VideoWebPlayer/**/*.cs` (ohne `obj/`) findet nur die obigen Stellen in `Program.cs`. Die Anwendung protokolliert ausschließlich über `Microsoft.Extensions.Logging.ILogger<T>` (z. B. `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:230`, weitergereicht an `VideoWebPlayerClient`; `Program.cs:60` für `UdpDiscoveryListener`) — die Serilog-Pipeline sitzt dahinter als Provider.

Die Klasse `Program` ist nicht explizit deklariert (Top-Level-Statements, implizit `internal`). Der Zugriff aus dem Testprojekt läuft über `<InternalsVisibleTo Include="VideoWebPlayer.Tests" />` in `VideoWebPlayer/VideoWebPlayer.csproj:35` — bestehende Tests verwenden bereits `WebApplicationFactory<global::Program>`.

## `LocalConfigurationExtensions`

Datei: `VideoWebPlayer/Extensions/LocalConfigurationExtensions.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `AddLocalJsonConfiguration(this WebApplicationBuilder)` | public static | Fügt `appsettings.Local.json` als optionale JSON-Quelle mit `ReloadOnChange = true` direkt nach der letzten `appsettings*.json`-Quelle ein (damit über User Secrets, Umgebungsvariablen, Kommandozeile; unter den paketierten appsettings-Dateien in der Ladereihenfolge gewinnend). Fallback: vor erster `EnvironmentVariablesConfigurationSource`, sonst angehängt. |
| `IsAppSettingsFileName(string?)` | private static | Erkennt `appsettings*.json` case-insensitiv anhand des Dateinamens. |

## Konfigurationsdateien

### `VideoWebPlayer/appsettings.json` (Basis, Zeilen 75–113)

```
Serilog:Using            = [ "Serilog.Sinks.Console", "Serilog.Sinks.File" ]
Serilog:MinimumLevel:Default = "Warning"
Serilog:MinimumLevel:Override:
  Microsoft.AspNetCore          = "Warning"
  Microsoft.EntityFrameworkCore = "Warning"
  VideoWebPlayer.Services       = "Debug"
Serilog:WriteTo:
  - { "Name": "Console" }                                        (keine Args)
  - { "Name": "File", "Args": { "path": "Logs/web-.log",
      "rollingInterval": "Day", "retainedFileCountLimit": 3,
      "shared": true } }
Serilog:Enrich = [ "FromLogContext" ]
```

Parallel vorhanden, Zeilen 106–113: `Logging:LogLevel` mit denselben vier Werten (`Default: Warning`, `Microsoft.AspNetCore: Warning`, `Microsoft.EntityFrameworkCore: Warning`, `VideoWebPlayer.Services: Debug`).

Weitere Bezüge im selben File:
- `AutoUpdate:ProtectedFiles[1].JsonKeys` enthält `Serilog:MinimumLevel:Default` und `Logging:LogLevel:Default` (Zeilen 194–195) — der Update-Prozess mergt diese beiden Schlüssel aus paketierten appsettings in installierte Dateien.
- `EpisodeBackgroundImage:EnableLogging: true` (Zeile 40) ist ein fachlicher Schalter, kein Serilog-Bezug.

### `VideoWebPlayer/appsettings.Development.json`

`Serilog:MinimumLevel:Default = "Information"`, Override `Microsoft.AspNetCore: Warning` (überschreibt in der Überlagerung nur diesen einen Schlüssel; `Microsoft.EntityFrameworkCore` und `VideoWebPlayer.Services` bleiben aus der Basis wirksam). Parallel `Logging:LogLevel` mit `Default: Information`, `Microsoft.AspNetCore: Warning`. Keine Sink- oder WriteTo-Überschreibung.

### `VideoWebPlayer/appsettings.Production.json`

`Serilog:MinimumLevel:Default = "Information"`, Overrides `Microsoft.AspNetCore: Warning`, `Microsoft.EntityFrameworkCore: Warning` (`VideoWebPlayer.Services: Debug` bleibt aus der Basis erhalten). Parallel dieselben Werte unter `Logging:LogLevel`. Zusätzlich Kestrel-Endpunkt `http://*:5002`, kein Logging-Bezug.

### `VideoWebPlayer/appsettings.Testing.json`

Enthält nur `Mdns:Enabled = false` und den Kestrel-Endpunkt `http://127.0.0.1:0`. **Keine eigene Serilog- oder Logging-Überschreibung** — in der Testumgebung gilt damit die Basis: `Default: Warning`, beide Sinks (Konsole + Datei) aktiv, Dateipfad `Logs/web-.log` relativ zum Inhaltsverzeichnis.

### `appsettings.Local.json`

Nicht im Repository vorhanden (optional, wird nie paketiert — `VideoWebPlayer.csproj:99–102` setzt `CopyToOutputDirectory`/`CopyToPublishDirectory` auf `Never`).

## Beobachtetes Laufzeitverhalten im Arbeitsverzeichnis

Unter `VideoWebPlayer/Logs/` existieren reale, gitignorierte (`*.log` in `.gitignore:93`) Rotationsdateien: `web-20261214.log`, `web-20261215.log`, `web-20261216.log` — exakt drei Dateien, konsistent mit `retainedFileCountLimit: 3` und täglichem Datums-Muster `web-yyyyMMdd.log`. Die Dateien entstehen durch lokale Anwendungs- bzw. Testläufe, weil `WebApplicationFactory`-Tests als Inhaltsverzeichnis das Projektverzeichnis nutzen und `appsettings.Testing.json` den Datei-Sink nicht abstellt.

## Hilfswerte neben Serilog

`VideoWebPlayer/Extensions/KestrelLimits.cs` und `WebApplicationExtensions.cs` enthalten keine Logging-Konfiguration. `Program.cs:36–43` bindet Kestrel-Limits manuell — ohne Bezug zum Logging.
