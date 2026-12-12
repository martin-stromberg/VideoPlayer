# Serilog-Konfiguration

Stand: HEAD `e13c1560f08c81aa684cd9118bf76c70996b24ef`.

## Paketreferenzen (Datei `VideoWebPlayer/VideoWebPlayer.csproj`)

| Paket | Version | Zeile |
|---|---|---|
| Serilog.AspNetCore | 10.0.0 | 38 |
| Serilog.Settings.Configuration | 10.0.1 | 39 |
| Serilog.Sinks.Console | 6.1.1 | 40 |
| Serilog.Sinks.File | 7.0.0 | 41 |

Projektweit gibt es keine weiteren Serilog-Referenzen (`git grep` Projektdateien).

## Initialisierung

- `VideoWebPlayer/Program.cs:26-29`: `builder.Host.UseSerilog((ctx, services, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).ReadFrom.Services(services).Enrich.FromLogContext());`

## Konfigurationsdateien mit Serilog-Abschnitt

| Datei | Serilog-Schlüssel (Fundstelle) |
|---|---|
| `VideoWebPlayer/appsettings.json` | `"Serilog"` (Zeile 75), `"Using"` (76, Sinks Console und File), `"MinimumLevel"` (80, Default `Warning`, Overrides u. a. `VideoWebPlayer.Services: Debug`), `"WriteTo"` (88; Console und File mit `path` `Logs/web-.log` in Zeile 95, `rollingInterval` Day, `retainedFileCountLimit` 3), `"Enrich"` (102, `FromLogContext`) |
| `VideoWebPlayer/appsettings.Development.json` | `"Serilog"` (Zeile 2), `"MinimumLevel"` (Zeile 3); kein `Using`, `WriteTo`, `Enrich` |
| `VideoWebPlayer/appsettings.Production.json` | `"Serilog"` (Zeile 2), `"MinimumLevel"` (Zeile 3); kein `Using`, `WriteTo`, `Enrich` |
| `VideoWebPlayer/appsettings.Testing.json` | kein Serilog-Abschnitt (per Grep) |

Hinweis: `appsettings.json` enthält zusätzlich einen `"Logging"`-Abschnitt (`LogLevel`), der nicht Serilog-spezifisch ist.

Die Anforderung nennt die Schlüssel `Using`, `MinimumLevel`, `WriteTo`, `Enrich`. In dieser Form sind sie im Repository nur in `appsettings.json` vorhanden. Die Development- und Production-Dateien überschreiben nur `MinimumLevel`.

## Tests zu Logging

Keine Tests, die Serilog konfigurieren, wurden gefunden (Grep auf `UseSerilog`, `ReadFrom.Configuration`, `CreateLogger`, `LoggerConfiguration` über `*.cs`). Grep-Ergebnis: Treffer nur in `Program.cs` und nicht-Serilog-Logger-Erzeugung.
