# Projektdateien: Zielframework und Paketversionen

Die Anforderung ändert weder `TargetFramework` noch `PackageReference` (Scope-Ausschluss). Die Stände werden hier festgehalten, damit ein späterer Build-Vergleich zuordenbar bleibt. Quelle: `git grep` auf `*.csproj`, HEAD `47a4a4e83015c835510bc2e254789f917f80e4c5`.

## Zielframework

| Projekt | Datei:Zeile | `TargetFramework` |
|---|---|---|
| `VideoWebPlayer` | `VideoWebPlayer/VideoWebPlayer.csproj:3` | `net10.0` |
| `VideoWebPlayer.Client` | `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj:3` | `net10.0` |
| `VideoWebPlayer.Tests` | `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj:3` | `net10.0` |
| `MarkdownLinkCheck` | `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj:4` | `net10.0` |
| `MarkdownLinkCheck.Tests` | `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj:3` | `net10.0` |
| `SecretScan` | `tools/SecretScan/SecretScan.csproj:4` | `net10.0` |

Kein Projekt nutzt `<TargetFrameworks>` (Plural). Alle Projekte nutzen ein einziges Zielframework.

## Paketreferenzen mit Microsoft-Bezug (Auszug, Versionen unverändert)

Die Anforderung nennt 13 direkte Microsoft-Paketreferenzen auf `10.0.15`. Die vollständige Liste mit Zeilen steht in `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/inventory/packages.md` (Vorarbeit im Projektordner). Hier die im Repository gefundenen Referenzen:

`VideoWebPlayer/VideoWebPlayer.csproj`:
- `Microsoft.AspNetCore.Authentication.JwtBearer` `10.0.15` (Zeile 18)
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` `10.0.15` (Zeile 19)
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `10.0.15` (Zeile 20; NU1902 im Ausgangslauf)
- `Microsoft.EntityFrameworkCore.Design` `10.0.15` (Zeile 21)
- `Microsoft.EntityFrameworkCore.Sqlite` `10.0.15` (Zeile 25)
- `Microsoft.EntityFrameworkCore.Tools` `10.0.15` (Zeile 26)
- `Serilog.AspNetCore` `10.0.0` (Zeile 38), `Serilog.Settings.Configuration` `10.0.1` (Zeile 39), `Serilog.Sinks.Console` `6.1.1` (Zeile 40), `Serilog.Sinks.File` `7.0.0` (Zeile 41)
- `msTools.Backup` `1.1.0-RC.4` (Zeile 58), `msTools.Updater` `0.11.0-rc.6` (Zeile 59)
- Weitere Drittanbieter-Referenzen (u. a. `SkiaSharp` `4.158.0`, `SSH.NET` `2026.0.1`, `SharpCompress` `0.50.12`, `System.IdentityModel.Tokens.Jwt` `8.23.0`) sind in den Zeilen 30–37 aufgeführt.

`VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`:
- `Microsoft.Extensions.Logging.Abstractions` `10.0.15` (Zeile 13), `Microsoft.Extensions.Http` `10.0.15` (Zeile 14), `Microsoft.Extensions.Configuration.Abstractions` `10.0.15` (Zeile 15)

`VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`:
- `Microsoft.AspNetCore.Mvc.Testing` `10.0.15` (Zeile 13), `Microsoft.EntityFrameworkCore.InMemory` `10.0.15` (Zeile 14), `Microsoft.Extensions.Logging.Abstractions` `10.0.15` (Zeile 20), `Microsoft.EntityFrameworkCore.Sqlite` `10.0.15` (Zeile 21)
- `Microsoft.Playwright` `1.65.1` (Zeile 16), `msTools.Updater` `0.11.0-rc.6` (Zeile 22), `bunit` `2.15.2` (Zeile 12), `Moq` `4.21.0` (Zeile 17), `xunit.v3` `3.2.2` (Zeile 18), `coverlet.collector` `10.1.1` (Zeile 24)

`tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`: `xunit.v3` `3.2.2`, `xunit.runner.visualstudio` `3.1.5`, `Microsoft.NET.Test.Sdk` `18.12.0` (Zeilen 10–12).

## Hinweise

- Die Anforderung nennt NuGet-Hauptversionen als Scope-Ausschluss. Die genannten Versionen werden nicht verändert.
- `NuGet.config` (Wurzel) enthält die Quellen `https://api.nuget.org/v3/index.json` und den lokalen Ordner `lib/packages` (Zeile 5–6). Das lokale Paket `msTools.Updater` und `msTools.Backup` liegen als `.nupkg` in `lib/packages/`.
