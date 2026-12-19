# Detail: Projekte, Paketreferenzen und Paketquellen

Stand der Erhebung: 2026-12-19 (UTC), Branch `task/issue-410-f7dae0c1593a4c3b99b9fdfd055aac44-woechentliche-nuget-paketpruef`, Commit `59dee0aa375185748bb2166a32f4cb472b2926f6` (= `origin/staging`-Spitze).

## Ziel-Frameworks und SDK

| Projekt | TargetFramework | Besonderheiten |
|---------|-----------------|----------------|
| `VideoWebPlayer/VideoWebPlayer.csproj` | `net10.0` | Web-SDK, `AspNetCoreHostingModel` OutOfProcess |
| `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` | `net10.0` | Bibliothek |
| `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | `net10.0` | Testprojekt |
| `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` | `net10.0` | Exe, keine Paketreferenzen |
| `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` | `net10.0` | Testprojekt |
| `tools/SecretScan/SecretScan.csproj` | `net10.0` | Exe, keine Paketreferenzen |

- Lokale SDK-Version: `11.0.101` (`dotnet --version`).
- CI pinnt auf `10.0.x` (`actions/setup-dotnet` in allen Workflows). **Auffälligkeit:** Lokal installiertes SDK (11.x) ist neuer als das CI-SDK (10.0.x); das Projekt zielt auf `net10.0`. Keine `global.json` im Repository gefunden.
- Es gibt keine zentrale Paketversionsverwaltung (kein `Directory.Packages.props`); alle Versionen stehen direkt in den `.csproj`-Dateien.

## Paketquellen und interne Pakete

`NuGet.config` (Projektwurzel):

```xml
<packageSources>
  <clear />
  <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  <add key="local" value="lib/packages" />
</packageSources>
```

Lokaler Feed `lib/packages` enthält genau zwei `.nupkg`-Dateien:

- `msTools.Backup.1.1.0-RC.4.nupkg`
- `msTools.Updater.0.11.0-rc.6.nupkg`

Beide sind **Pre-release**-Versionen und nur lokal vorhanden. `dotnet list --outdated` meldet für beide „Nicht in den Quellen gefunden" — eine Versionsbewertung über nuget.org ist damit faktisch unmöglich (deckt sich mit der Anforderung, dass der lokale Feed maßgeblich ist). Verwendung im Code:

- `msTools.Backup`: `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs` (u. a. `services.AddBackups(...)`, `IBackupDataSource`/`VideoWebPlayerBackupDataSource`, `VideoWebPlayerBackupDataFactory`), `VideoWebPlayer/Services/Backups/VideoWebPlayerBackupData.cs`, `VideoWebPlayer/Controllers/BackupsController.cs`
- `msTools.Updater`: `VideoWebPlayer/Extensions/AutoUpdateExtensions.cs` (`using msTools.Updater;` — Auto-Update-Subsystem)
- `msTools.Updater` ist zusätzlich direkt in `VideoWebPlayer.Tests` referenziert (0.11.0-rc.6)

## Direkte Paketreferenzen je Projekt

### `VideoWebPlayer/VideoWebPlayer.csproj`

| Paket | Version |
|-------|---------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.15 |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 10.0.15 |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.15 |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.15 |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.15 |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.15 |
| `Makaretu.Dns.Multicast.New` | 0.38.0 |
| `Nito.AsyncEx` | 5.1.2 |
| `QRCoder` | 1.9.0 |
| `SharpCompress` | 0.50.12 |
| `SkiaSharp` | 4.158.0 |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.158.0 |
| `SSH.NET` | 2026.0.1 |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 |
| `Serilog.AspNetCore` | 10.0.0 |
| `Serilog.Settings.Configuration` | 10.0.1 |
| `Serilog.Sinks.Console` | 6.1.1 |
| `Serilog.Sinks.File` | 7.0.0 |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 |
| `msTools.Backup` | 1.1.0-RC.4 (lokaler Feed) |
| `msTools.Updater` | 0.11.0-rc.6 (lokaler Feed) |

Projektreferenz: `VideoWebPlayer.Client`.

### `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`

| Paket | Version |
|-------|---------|
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.15 |
| `Microsoft.Extensions.Http` | 10.0.15 |
| `Microsoft.Extensions.Configuration.Abstractions` | 10.0.15 |

### `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`

| Paket | Version |
|-------|---------|
| `bunit` | 2.15.2 |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0.15 |
| `Microsoft.EntityFrameworkCore.InMemory` | 10.0.15 |
| `Microsoft.NET.Test.Sdk` | 18.12.0 |
| `Microsoft.Playwright` | 1.65.1 |
| `Moq` | 4.21.0 |
| `xunit.v3.mtp-off` | 4.0.4 |
| `xunit.runner.visualstudio` | 4.0.2 |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.15 |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.15 |
| `msTools.Updater` | 0.11.0-rc.6 (lokaler Feed) |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 |
| `coverlet.collector` | 10.1.1 |

### `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`

| Paket | Version |
|-------|---------|
| `Microsoft.NET.Test.Sdk` | 18.12.0 |
| `xunit.v3.mtp-off` | 4.0.4 |
| `xunit.runner.visualstudio` | 4.0.2 |

### `tools/MarkdownLinkCheck` und `tools/SecretScan`

Keine Paketreferenzen.

## Ergebnis der Paketscans auf dem Prüfstand

Befehle und vollständige Rohausgaben: siehe [tests.md](tests.md) bzw. die Logs unter `test-results/`.

### Vulnerability-Scan (`dotnet list VideoPlayer.sln package --vulnerable --include-transitive`, Exit 0 im Sinne des Befehls, aber mit Befunden)

Nachweis: [test-results/dotnet-list-vulnerable.log](test-results/dotnet-list-vulnerable.log)

| Paket | Aufgelöste Version | Ebene | Schweregrad | Advisory | betroffene Projekte |
|-------|--------------------|-------|-------------|----------|---------------------|
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.15 | direkt (VideoWebPlayer) / transitiv (Tests) | Moderate | [GHSA-47j5-f64q-w7xc](https://github.com/advisories/GHSA-47j5-f64q-w7xc) | VideoWebPlayer, VideoWebPlayer.Tests |
| `Microsoft.Bcl.Cryptography` | 10.0.2 | transitiv | **High** | [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) | VideoWebPlayer, VideoWebPlayer.Tests |
| `Microsoft.Extensions.Identity.Core` | 10.0.15 | transitiv | Moderate + High | [GHSA-47j5-f64q-w7xc](https://github.com/advisories/GHSA-47j5-f64q-w7xc), [GHSA-fq9x-gv3c-8fxr](https://github.com/advisories/GHSA-fq9x-gv3c-8fxr) | VideoWebPlayer.Tests |
| `Microsoft.Extensions.Validation` | 10.0.13 | transitiv | High | [GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53) | VideoWebPlayer.Tests |

`VideoWebPlayer.Client`, `MarkdownLinkCheck`, `MarkdownLinkCheck.Tests`, `SecretScan`: keine anfälligen Pakete.

**Konsistenz mit dem wöchentlichen CI-Scan:** Der letzte Lauf von `security-scan.yml` auf `main` (2026-12-14T20:38 UTC, Run `49387169507`, schedule) ist **fehlgeschlagen** (`completed/failure`) mit denselben Befunden (NU1902/NU1903-Warnungen im Log). Die beiden vorherigen Wochenläufe (2026-12-07, 2026-11-30) waren grün — die Befunde sind also innerhalb der letzten Woche neu aufgetreten bzw. publik geworden. Das Artefakt `vulnerable-packages-scan` des fehlgeschlagenen Laufs existiert (Retention 14 Tage), bezieht sich aber auf den `main`-Stand, nicht auf den hier geprüften `staging`-Stand — die lokale Ausführung oben ist daher der maßgebliche Nachweis.

### Deprecated-Scan (`dotnet list VideoPlayer.sln package --deprecated --include-transitive`, Exit 0)

Nachweis: [test-results/dotnet-list-deprecated.log](test-results/dotnet-list-deprecated.log). Ergebnis: **keine** als deprecated gemeldeten Pakete in allen sechs Projekten.

### Outdated-Scan — Infrastrukturproblem

- `dotnet list VideoPlayer.sln package --outdated --include-transitive` **bricht mit `error: Sequence contains no matching element` ab (Exit 1)** — ein bekannter SDK-Fehler. Nachweis: [test-results/dotnet-list-outdated.log](test-results/dotnet-list-outdated.log)
- Projektweise Ausführung funktioniert teilweise: `VideoWebPlayer`, `VideoWebPlayer.Client`, `MarkdownLinkCheck.Tests` liefern Ergebnisse; **`VideoWebPlayer.Tests` schlägt ebenfalls mit `Sequence contains no matching element` fehl** (vermutlich wegen der lokalen `msTools.*`-Referenz, die nuget.org nicht kennt). Nachweis: [test-results/dotnet-list-outdated-projektweise.log](test-results/dotnet-list-outdated-projektweise.log)
- Konsequenz für die Bestandsaufnahme: Für `VideoWebPlayer.Tests` liegt **kein vollständiger Outdated-Befund** vor; die untenstehende Tabelle ist daher ohne Gewähr für dieses Projekt.

### Veraltete direkte Pakete (Auszug aus den lauffähigen projektweisen Scans; keine Update-Entscheidung)

`VideoWebPlayer` (Auswahl, vollständige Liste im Log):

| Paket | Installiert | Neueste | Anmerkung |
|-------|-------------|---------|-----------|
| Microsoft.AspNetCore.*/EF-Core-Pakete (Gruppe) | 10.0.15 | 11.0.1 | Microsoft-Zugpaket; Major-Sprung auf .NET-11-Linie |
| `QRCoder` | 1.9.0 | 1.10.0 | Minor |
| `Serilog.AspNetCore` | 10.0.0 | 11.0.1 | Major |
| `Serilog.Settings.Configuration` | 10.0.1 | 11.0.1 | Major |
| `Serilog.Sinks.Console` | 6.1.1 | 6.1.2 | Patch |
| `Serilog.Sinks.File` | 7.0.0 | 8.0.0 | Major |
| `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.158.0 | 4.159.0 | Minor, Paar versionsgleich zu behandeln; AGENTS.md nennt hier einen früheren Release-Build-Bruch (4.x) |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | 8.25.0 | Minor |
| `msTools.Backup` / `msTools.Updater` | 1.1.0-RC.4 / 0.11.0-rc.6 | „Nicht in den Quellen gefunden" | nur lokaler Feed |

`VideoWebPlayer.Client`: `Microsoft.Extensions.*` 10.0.15 → 11.0.1 (Major-Linie).

`MarkdownLinkCheck.Tests`: `Microsoft.NET.Test.Sdk` 18.12.0 → 18.13.0 (Patch/Minor).

Transitive Ausreißer (Auswahl aus dem Log): `SQLitePCLRaw.bundle_e_sqlite3` 2.1.13 → 3.0.5, `Humanizer.Core` 2.14.1 → 3.0.10, `Microsoft.IdentityModel.Protocols` 8.19.2 → 8.25.0 (Versionsmix innerhalb der IdentityModel-Familie: Tokens.Jwt zieht 8.23.0, Protocols liegt bei 8.19.2), `System.Drawing.Common` 6.0.0 (alt, transitiv), `Microsoft.Win32.SystemEvents` 6.0.0 (alt, transitiv).

## Verwendungsorte nicht trivialer Pakete (Kurzüberblick, ohne Bewertung)

- `SkiaSharp`: Bildverarbeitung in `VideoWebPlayer/Services/DemoData/DemoMediaImageGenerator.cs`, `EpisodeBackgroundImage/EpisodeBackgroundImageGenerator.cs`, `HomeBackgroundImage/HomeBackgroundImageGenerator.cs`, `PlaylistCover/JpegIntegrityChecker.cs`, `PlaylistCover/PlaylistCoverValidator.cs`, `Configuration/MediaProbeOptions.cs` u. a.
- `SSH.NET`: SFTP-Medienquellen — `Services/SftpMediaSourceReader.cs`, `Services/SftpStreamWrapper.cs`, verwendet in `MediaSourceClassifier.cs`, `MediaSourceScanner.cs`
- `Makaretu.Dns.Multicast.New`: mDNS/DNS-SD-Ankündigung in `Services/MdnsAdvertiserWorker.cs`
- `SharpCompress`: Archiv-Entpackung u. a. in `Services/FfmpegToolDownloadService.cs` (ffmpeg/ffprobe-Download)
- `QRCoder`: QR-Codes für Gerätekopplung (Bootstrap/Pairing)
- `Nito.AsyncEx`: Async-Primitives
- `SQLitePCLRaw.lib.e_sqlite3` 3.53.3: native SQLite-Bibliothek, direkt in `VideoWebPlayer` und `VideoWebPlayer.Tests` referenziert (native Asset, plattformabhängig)
