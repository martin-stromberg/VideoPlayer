# Paketinventar je Projekt

Stand: HEAD `e13c1560f08c81aa684cd9118bf76c70996b24ef`, Branch `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak`.
Quelle: `git grep` über alle `*.csproj` der Solution `VideoPlayer.sln`. Es gibt keine `Directory.Build.props`, keine `Directory.Packages.props` (zentrale Versionsverwaltung) und keine `Directory.Build.targets`.

## Zusammenfassung

- Die 13 direkten Microsoft-Paketreferenzen der Anforderung sind alle in `10.0.15` (Stand `10.x`) gepinnt: 6 in `VideoWebPlayer`, 3 in `VideoWebPlayer.Client`, 4 in `VideoWebPlayer.Tests`.
- Serilog: `Serilog.AspNetCore` `10.0.0`, `Serilog.Settings.Configuration` `10.0.1` (nur in `VideoWebPlayer`).
- Die Microsoft-Testpakete `Microsoft.NET.Test.Sdk` `18.12.0` stehen nicht in der 13er-Liste der Anforderung (Namensraum `Microsoft.`, aber nicht Teil der genannten Gruppe). Sie sind hier vollständig aufgeführt.
- Die Tools `MarkdownLinkCheck` und `SecretScan` haben keine `PackageReference`-Einträge.

## `VideoWebPlayer/VideoWebPlayer.csproj`

Datei: `VideoWebPlayer/VideoWebPlayer.csproj`. TFM: `net10.0` (Zeile 3).

| Paket | Version | Zeile | Hinweis |
|---|---|---|---|
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.15 | 18 | Microsoft-Liste (13) |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 10.0.15 | 19 | Microsoft-Liste (13) |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.15 | 20 | Microsoft-Liste (13) |
| Microsoft.EntityFrameworkCore.Design | 10.0.15 | 21-24 | Microsoft-Liste (13), Block mit Unterelementen |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.15 | 25 | Microsoft-Liste (13) |
| Microsoft.EntityFrameworkCore.Tools | 10.0.15 | 26-29 | Microsoft-Liste (13), Block mit Unterelementen |
| Makaretu.Dns.Multicast.New | 0.38.0 | 30 | Drittpaket |
| Nito.AsyncEx | 5.1.2 | 31 | Drittpaket |
| QRCoder | 1.9.0 | 32 | Drittpaket |
| SharpCompress | 0.50.12 | 33 | Drittpaket |
| SkiaSharp | 4.158.0 | 34 | SkiaSharp (nativ) |
| SkiaSharp.NativeAssets.Linux.NoDependencies | 4.158.0 | 35 | SkiaSharp (nativ, Linux) |
| SSH.NET | 2026.0.1 | 36 | Drittpaket |
| SQLitePCLRaw.lib.e_sqlite3 | 3.53.3 | 37 | SQLitePCLRaw (nativ) |
| Serilog.AspNetCore | 10.0.0 | 38 | Serilog, Anforderung nennt es ausdrücklich |
| Serilog.Settings.Configuration | 10.0.1 | 39 | Serilog, Anforderung nennt es ausdrücklich |
| Serilog.Sinks.Console | 6.1.1 | 40 | Serilog-Sink |
| Serilog.Sinks.File | 7.0.0 | 41 | Serilog-Sink |
| System.IdentityModel.Tokens.Jwt | 8.23.0 | 42 | Drittpaket (System.*) |
| msTools.Backup | 1.1.0-RC.4 | 58 | msTools (Lokal: `lib/packages/msTools.Backup.1.1.0-RC.4.nupkg`) |
| msTools.Updater | 0.11.0-rc.6 | 59 | msTools (Lokal: `lib/packages/msTools.Updater.0.11.0-rc.6.nupkg`) |

Projektreferenz: `..\VideoWebPlayer.Client\VideoWebPlayer.Client.csproj` (Zeile 60).

## `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`

Datei: `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`. TFM: `net10.0` (Zeile 3). Keine Blazor-Projektsdk-Besonderheit im Kopf; `WarningsAsErrors` = `CS1591` (Zeile 9).

| Paket | Version | Zeile | Hinweis |
|---|---|---|---|
| Microsoft.Extensions.Logging.Abstractions | 10.0.15 | 13 | Microsoft-Liste (13) |
| Microsoft.Extensions.Http | 10.0.15 | 14 | Microsoft-Liste (13) |
| Microsoft.Extensions.Configuration.Abstractions | 10.0.15 | 15 | Microsoft-Liste (13) |

Projektreferenzen: keine.

## `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`

Datei: `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`. TFM: `net10.0` (Zeile 3).

| Paket | Version | Zeile | Hinweis |
|---|---|---|---|
| bunit | 2.15.2 | 12 | Blazor-Komponententests |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 | 13 | Microsoft-Liste (13) |
| Microsoft.EntityFrameworkCore.InMemory | 10.0.15 | 14 | Microsoft-Liste (13) |
| Microsoft.NET.Test.Sdk | 18.12.0 | 15 | Testhost, nicht in der 13er-Liste |
| Microsoft.Playwright | 1.65.1 | 16 | E2E-Browsersteuerung |
| Moq | 4.21.0 | 17 | Mocking |
| xunit.v3 | 3.2.2 | 18 | xUnit v3 |
| xunit.runner.visualstudio | 3.1.5 | 19 | xUnit v3 Runner |
| Microsoft.Extensions.Logging.Abstractions | 10.0.15 | 20 | Microsoft-Liste (13) |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.15 | 21 | Microsoft-Liste (13) |
| msTools.Updater | 0.11.0-rc.6 | 22 | msTools |
| SQLitePCLRaw.lib.e_sqlite3 | 3.53.3 | 23 | SQLitePCLRaw (nativ) |
| coverlet.collector | 10.1.1 | 24-27 | Coverage, Block mit Unterelementen |

Projektreferenzen: `..\VideoWebPlayer\VideoWebPlayer.csproj` (Zeile 30).

## `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`

Datei: `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`. TFM: `net10.0` (Zeile 4). Keine `PackageReference`-Einträge.

## `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`

Datei: `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`. TFM: `net10.0` (Zeile 3).

| Paket | Version | Zeile |
|---|---|---|
| Microsoft.NET.Test.Sdk | 18.12.0 | 10 |
| xunit.v3 | 3.2.2 | 11 |
| xunit.runner.visualstudio | 3.1.5 | 12 |

Projektreferenz: `..\MarkdownLinkCheck\MarkdownLinkCheck.csproj` (Zeile 18).

## `tools/SecretScan/SecretScan.csproj`

Datei: `tools/SecretScan/SecretScan.csproj`. TFM: `net10.0` (Zeile 4). Keine `PackageReference`-Einträge.

## Paketquellen

Datei: `NuGet.config`. Quellen: `nuget` (`https://api.nuget.org/v3/index.json`) und `local` (`lib/packages`). Das lokale Verzeichnis enthält `msTools.Backup.1.1.0-RC.4.nupkg` und `msTools.Updater.0.11.0-rc.6.nupkg`.

## Nicht gefunden

- Keine `Directory.Build.props`, `Directory.Build.targets` und keine `Directory.Packages.props` (zentrale Paketversionen).
- Keine `global.json` (siehe `sdk-pinning.md`).
