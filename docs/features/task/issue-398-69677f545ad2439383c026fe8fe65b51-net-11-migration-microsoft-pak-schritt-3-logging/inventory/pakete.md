# Bestandsaufnahme: Serilog-Paketverweise und transitiver Graph

Stand der Messung: 2026-12-16, Branch `task/issue-398-...-schritt-3-logging`, Commit `7378cc8`, SDK 11.0.101 (`global.json`: `version 11.0.101`, `rollForward: latestFeature`, `allowPrerelease: false`).

## Direkte Verweise in `VideoWebPlayer/VideoWebPlayer.csproj` (Zeilen 58–61)

| Paket | Version |
|-------|---------|
| `Serilog.AspNetCore` | 10.0.0 |
| `Serilog.Settings.Configuration` | 10.0.1 |
| `Serilog.Sinks.Console` | 6.1.1 |
| `Serilog.Sinks.File` | 7.0.0 |

Zielframework des Projekts: `net11.0` (`VideoWebPlayer.csproj:3`). Die Microsoft-Paketlinie steht durchgehend auf `11.0.1` (Schritt 2 abgeschlossen).

## Transitiver Serilog-Graph

Aus `dotnet list VideoWebPlayer/VideoWebPlayer.csproj package --include-transitive` (gefiltert auf `serilog`):

| Paket | Aufgelöste Version | Art |
|-------|--------------------|-----|
| `Serilog.AspNetCore` | 10.0.0 | direkt |
| `Serilog.Settings.Configuration` | 10.0.1 | direkt |
| `Serilog.Sinks.Console` | 6.1.1 | direkt |
| `Serilog.Sinks.File` | 7.0.0 | direkt |
| `Serilog` | 4.3.0 | transitiv |
| `Serilog.Extensions.Hosting` | 10.0.0 | transitiv |
| `Serilog.Extensions.Logging` | 10.0.0 | transitiv |
| `Serilog.Formatting.Compact` | 3.0.0 | transitiv |
| `Serilog.Sinks.Debug` | 3.0.0 | transitiv |

Auffällig: Der Serilog-Kern liegt bereits auf `4.3.0` und die Extensions auf `10.0.0`, obwohl die direkt referenzierten Pakete die 10er-Linie tragen. `Serilog.Formatting.Compact` und `Serilog.Sinks.Debug` werden transitiv mitgezogen (über `Serilog.AspNetCore`), obwohl die Konfiguration sie nicht in `Using`/`WriteTo` nutzt.

## Testprojekt

`VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` referenziert **kein** Serilog-Paket direkt — Zugriff auf Serilog-Typen ist dort nur transitiv über den `ProjectReference` auf `VideoWebPlayer` möglich. Direkte Testpakete u. a.: `Microsoft.NET.Test.Sdk` 18.12.0, `xunit.v3` 3.2.2, `xunit.runner.visualstudio` 3.1.5, `Microsoft.AspNetCore.Mvc.Testing` 11.0.1 (WebApplicationFactory), `Microsoft.Playwright` 1.65.1, `bunit` 2.15.2, `Moq` 4.21.0, `coverlet.collector` 10.1.1. Ein Kommentar in der csproj belegt, dass `Microsoft.Extensions.Logging.Abstractions` bewusst entfernt wurde, weil es ab `net11.0` Teil des Shared Frameworks ist (NU1510).

## Verwandte Nachweise außerhalb der Paketdateien

- `docs/RELEASE_NOTES.md` (Zeilen 68/249 und 71/252): Die `Serilog.*`-11.x-Welle wurde im wöchentlichen NuGet-Review bewusst aufgeschoben, weil sie die `net11.0`-Migration voraussetzt — dieser Schritt ist genau dieser Folgepunkt.
- `.github/workflows/pr-staging-ci.yml`: CI nutzt SDK `11.0.x`; statische Analyse mit `TreatWarningsAsErrors=true` und einer festen `WarningsNotAsErrors`-Ausnahmeliste (NU1903, CS8601–CS8629, CS0436, CS0414, BL0008). Reguläre Tests laufen in Release mit Filter `Category!=E2E&Category!=OsInterface` plus Coverage, OS-Schnittstellentests separat mit Filter `Category=OsInterface`.
