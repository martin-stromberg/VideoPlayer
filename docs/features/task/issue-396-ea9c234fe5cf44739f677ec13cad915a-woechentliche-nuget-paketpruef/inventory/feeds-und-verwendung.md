# Feeds, Konfiguration und Paket-Verwendung im Code

## `NuGet.config` (Repo-Stamm)

```xml
<packageSources>
  <clear />
  <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  <add key="local" value="lib/packages" />
</packageSources>
```

- Nur zwei Quellen: nuget.org v3 und der **relative lokale Feed** `lib/packages`.
- `<clear />` verhindert geerbte Quellen — Maschinen- oder Benutzer-Feeds spielen
  keine Rolle; alles muss über diese zwei Quellen auflösbar sein.
- Kein `packageSourceMapping`, keine `disabledPackageSources`, keine
  `trustedSigners`-Konfiguration.
- Keine NuGet-Audit-Settings im Repo (kein `NuGetAudit`, `NuGetAuditMode`,
  `NuGetAuditSuppress` in `.csproj`/props). Audit läuft mit SDK-Defaults; die CI
  unterdrückt bei Warnungen-als-Fehler nur `NU1903`
  (`WarningsNotAsErrors`/`NoWarn` in den Workflows, siehe `ci.md`).

## Lokaler Feed `lib/packages/` — tatsächlicher Inhalt

| Datei | Größe | Inhalt |
|-------|-------|--------|
| `msTools.Backup.1.1.0-RC.4.nupkg` | ~38 KB | `lib/net10.0/msTools.Backup.dll` (+ XML-Doku); keine deklarierten Abhängigkeiten |
| `msTools.Updater.0.11.0-rc.6.nupkg` | ~131 KB | `lib/net10.0/msTools.Updater.dll` (+ XML-Doku); Abhängigkeiten: `Microsoft.Extensions.{Configuration.Binder,DependencyInjection.Abstractions,Hosting.Abstractions,Http,Logging.Abstractions,Options}` je `10.0.7`, `System.Management 10.0.11` |

- Beide Pakete sind **Prereleases** und existieren ausschließlich im lokalen Feed
  (kein Vorkommen auf nuget.org zu erwarten — Updates nur per neu abgelegtem
  `.nupkg` möglich, siehe Anforderung).
- `dotnet restore VideoPlayer.sln` läuft lokal fehlerfrei durch (Nachweis:
  Restore vom 2026-12-01, alle 6 Projekte wiederhergestellt).

## Erreichbarkeit externer Quellen

- `https://api.nuget.org/v3/index.json` antwortet mit HTTP 200 (geprüft
  2026-12-01) → `dotnet list package --outdated`/`--vulnerable`/`--deprecated`
  sind netzseitig nutzbar.
- `dotnet list VideoPlayer.sln package` lief erfolgreich (Nachweis in
  `test-results/` nicht nötig, direkt reproduzierbar). SDK 11.0.100 stellt alle
  drei Flags bereit.

## Paket-Verwendung im Code (Breaking-Change-Relevanz)

Kompakte Zuordnung, wo die Nicht-Microsoft-Pakete tatsächlich benutzt werden:

| Paket | Verwendung | Dateien |
|-------|-----------|---------|
| `Makaretu.Dns.Multicast.New` | mDNS-Werbung (`MdnsAdvertiserWorker`) | `VideoWebPlayer/Services/MdnsAdvertiserWorker.cs` (einzige Verwendung) |
| `Nito.AsyncEx` | `AsyncLock` pro Episode (`ConcurrentDictionary<long, Lazy<AsyncLock>>`) | `VideoWebPlayer/Services/EpisodeBackgroundImage/EpisodeBackgroundImageService.cs` |
| `QRCoder` | QR-Code für Geräte-Pairing in der Verwaltungsseite | `VideoWebPlayer/Components/Account/Pages/Manage/Devices.razor` |
| `SharpCompress` | Entpacken des ffmpeg-Tool-Downloads | `VideoWebPlayer/Services/FfmpegToolDownloadService.cs` |
| `SkiaSharp` | Bildgenerierung + JPEG/PNG-Integritätsprüfung für Playlist-Cover und Hintergrundbilder | `Services/DemoData/DemoMediaImageGenerator.cs`, `Services/EpisodeBackgroundImage/EpisodeBackgroundImageGenerator.cs`, `Services/HomeBackgroundImage/HomeBackgroundImageGenerator.cs`, `Services/PlaylistCover/{PlaylistCoverValidator,JpegIntegrityChecker,PngIntegrityChecker}.cs` + ~15 Testdateien |
| `SSH.NET` (`Renci.SshNet`) | SFTP-Medienquellen (Reader, Stream-Wrapper, Klassifizierung) | `Services/{SftpMediaSourceReader,SftpStreamWrapper,MediaSourceScanner,MediaSourceClassifier,RecentEntryService}.cs` |
| `Serilog.*` | `builder.Host.UseSerilog(...)` in `Program.cs`; Konfiguration aus `appsettings.json` (`Serilog`-Abschnitt, Sinks Console + File) | `Program.cs`, `appsettings.json` |
| `System.IdentityModel.Tokens.Jwt` | JWT-Erzeugung/-Validierung für API-Token, Bearer-Attribute, AuthController | `Controllers/{AuthController,Attributes/*}.cs`, `Services/Authentication/*`, `Program.cs` |
| `msTools.Backup` / `msTools.Updater` | Backup- und Update-Subsystem (Services `Services/Backups/*`, `Services/Updates/*`, `Extensions/{AutoUpdate,ServiceCollection,WebApplication}Extensions.cs`, Admin-Seiten `Components/Pages/Admin/{Backups,Updates}.razor`, `Controllers/BackupsController.cs`) | breit gestreut, ~20 Dateien |
| `Microsoft.Playwright` | Browser-E2E-Tests (Kategorie `OsInterface`/`E2E`) | `VideoWebPlayer.Tests/*E2ETests.cs`, `Infrastructure/Testing/*` |
| `bunit` | Blazor-Komponententests | `VideoWebPlayer.Tests/Components/*` |
| `Moq` | Mocking in Service-Tests | verteilt in `VideoWebPlayer.Tests` |
| `EF Core (Sqlite/InMemory/Design/Tools)` | `ApplicationDbContext`, Migrationen; InMemory nur in Tests (AGENTS.md §7 verlangt SQLite für Constraint-Tests) | `VideoWebPlayer/Data/*`, `Migrations/*` |

## Historischer Kontext: SixLabors.ImageSharp → SkiaSharp

`SixLabors.ImageSharp` ist **aktuell nicht referenziert**. Vorgeschichte
(`docs/features/task/issue-226-...md` K8 und
`docs/projects/task/issue-207-.../acceptance-korrektur-nuget-aktualisierung.md`):

- `ImageSharp 3.1.11` trug 5 Advisories (NU190x, u. a. 2× High); einzige gepatchte
  Version `4.1.2` bricht jedoch **Release-Builds** ohne kommerzielle
  Six-Labors-Lizenz (`SixLabors_ValidateLicense`-Target mit hartem Fehler bei
  Nicht-Debug-Konfiguration).
- Lösung damals: kompletter Tausch auf `SkiaSharp` (MIT) +
  `SkiaSharp.NativeAssets.Linux.NoDependencies`, alle bildbezogenen Klassen und
  Test-Helfer umgeschrieben.
- Konsequenz für diesen Lauf: der AGENTS.md-§7-Hinweis „SixLabors.ImageSharp 4.x
  brach den Release-Build" bezieht sich auf diesen Vorfall; ein Major-Update von
  `SkiaSharp` (4.x → 5.x) wäre analog kritisch zu prüfen (Lizenz, Release-Build,
  `NativeAssets`-Paket-Versionsgleichheit).
