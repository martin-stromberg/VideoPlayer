# Paketreferenzen (Stand 2026-12-01, Commit `0f6f470`)

Alle `PackageReference`-Einträge der `VideoPlayer.sln` mit exakten Versionen. Keine
zentralisierte Versionsverwaltung (`Directory.Packages.props` existiert **nicht**,
ebenso wenig `Directory.Build.props`/`Directory.Build.targets`) — jede Version steht
direkt im `Version`-Attribut der `.csproj`. Keine `packages.lock.json`, keine
`.config/dotnet-tools.json`.

## `VideoWebPlayer/VideoWebPlayer.csproj` (SDK `Microsoft.NET.Sdk.Web`, `net10.0`)

| Paket | Version | Bemerkung |
|-------|---------|-----------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.15 | |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 10.0.15 | |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.15 | |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.15 | `PrivateAssets=all` |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.15 | |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.15 | `PrivateAssets=all` |
| `Makaretu.Dns.Multicast.New` | 0.38.0 | Fork-Nachfolger von `Makaretu.Dns.Multicast` |
| `Nito.AsyncEx` | 5.1.2 | |
| `QRCoder` | 1.9.0 | |
| `Serilog.AspNetCore` | 10.0.0 | |
| `Serilog.Settings.Configuration` | 10.0.1 | |
| `Serilog.Sinks.Console` | 6.1.1 | |
| `Serilog.Sinks.File` | 7.0.0 | |
| `SharpCompress` | 0.50.11 | |
| `SkiaSharp` | 4.157.0 | Ersatz für `SixLabors.ImageSharp` (siehe unten) |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.157.0 | muss versionsgleich zu `SkiaSharp` bleiben |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | |
| `SSH.NET` | 2026.0.1 | |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | |
| `msTools.Backup` | 1.1.0-RC.4 | **Prerelease, nur lokaler Feed** `lib/packages` |
| `msTools.Updater` | 0.11.0-rc.6 | **Prerelease, nur lokaler Feed** `lib/packages` |

`dotnet list package` (aufgelöst) bestätigt alle Versionen identisch angefordert =
aufgelöst; zusätzlich automatisch referenziert:
`Microsoft.AspNetCore.App.Internal.Assets [10.0.15, )` (Framework-Referenz, kein
direkter `PackageReference`).

## `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` (SDK `Microsoft.NET.Sdk`, `net10.0`)

| Paket | Version |
|-------|---------|
| `Microsoft.Extensions.Configuration.Abstractions` | 10.0.15 |
| `Microsoft.Extensions.Http` | 10.0.15 |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.15 |

## `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (`net10.0`, `IsTestProject`)

| Paket | Version | Bemerkung |
|-------|---------|-----------|
| `bunit` | 2.15.2 | |
| `coverlet.collector` | 10.1.1 | `PrivateAssets=all` |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0.15 | |
| `Microsoft.EntityFrameworkCore.InMemory` | 10.0.15 | |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.15 | |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.15 | |
| `Microsoft.NET.Test.Sdk` | 18.12.0 | |
| `Microsoft.Playwright` | 1.65.1 | Browser-E2E (OsInterface-Lane) |
| `Moq` | 4.21.0 | |
| `msTools.Updater` | 0.11.0-rc.6 | lokaler Feed |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | |
| `xunit.runner.visualstudio` | 3.1.5 | |
| `xunit.v3` | 3.2.2 | |

## `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (`net10.0`)

| Paket | Version |
|-------|---------|
| `Microsoft.NET.Test.Sdk` | 18.12.0 |
| `xunit.runner.visualstudio` | 3.1.5 |
| `xunit.v3` | 3.2.2 |

## Projekte ohne Paketreferenzen

- `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` (`net10.0`, Exe) — keine `PackageReference`
- `tools/SecretScan/SecretScan.csproj` (`net10.0`, Exe) — keine `PackageReference`

## Weitere NuGet-relevante Pakete außerhalb der .csproj

- CI-Tool: `dotnet-reportgenerator-globaltool` wird in `pr-staging-ci.yml`/`staging-ci.yml`
  mit fixer Version `5.5.11` per `dotnet tool install -g` installiert (kein
  Repo-Artefakt, aber versionspinend für die Coverage-Auswertung).
- npm-Pakete (`package.json`, `package-lock.json`, semantic-release) sind per
  Scope-Ausschluss **nicht** Teil dieser Anforderung.

## Transitive Pin-Kandidaten

`msTools.Updater 0.11.0-rc.6` deklariert in seinem nuspec Abhängigkeiten auf
`Microsoft.Extensions.* 10.0.7` und `System.Management 10.0.11` (net10.0) — diese
werden transitiv aufgelöst und bei Schwachstellen-Prüfung relevant. Direkte
Referenzen auf 10.0.15 übersteuern die Microsoft.Extensions-Transitiven bereits.
