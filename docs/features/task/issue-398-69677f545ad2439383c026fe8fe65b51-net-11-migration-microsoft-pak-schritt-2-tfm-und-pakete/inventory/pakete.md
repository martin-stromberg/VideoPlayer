# Projekte, Zielframeworks und Paketreferenzen

Stand: Commit `7132dbd`, Branch `task/issue-398-…-schritt-2-tfm-und-pakete`. Alle Projekte targeten `net10.0`; `Nullable` ist überall `enable`.

## Projekte

| Projekt | Datei | TargetFramework | Anmerkungen |
|---------|-------|-----------------|-------------|
| `VideoWebPlayer` | `VideoWebPlayer/VideoWebPlayer.csproj` | `net10.0` | SDK `Microsoft.NET.Sdk.Web`; `WarningsAsErrors=1591`; `InternalsVisibleTo VideoWebPlayer.Tests`; Hot-Reload-Ausnahme für Debug (`EnableHotReloadInRuntimeConfigDevFile=false`, Zeile 24); ProjectReference auf `VideoWebPlayer.Client` |
| `VideoWebPlayer.Client` | `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` | `net10.0` | `WarningsAsErrors=CS1591` |
| `VideoWebPlayer.Tests` | `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | `net10.0` | `IsTestProject=true`; ProjectReference auf `VideoWebPlayer` |
| `MarkdownLinkCheck` | `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj` | `net10.0` | keine Paketreferenzen |
| `MarkdownLinkCheck.Tests` | `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` | `net10.0` | `Using Include="Xunit"`; ProjectReference auf `MarkdownLinkCheck` |
| `SecretScan` | `tools/SecretScan/SecretScan.csproj` | `net10.0` | keine Paketreferenzen, kein Testprojekt |

## Direkte PackageReference-Einträge

### VideoWebPlayer

| Paket | Version | Microsoft-Paket | Anmerkung |
|-------|---------|-----------------|-----------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.16 | ja | NuGet neueste: 11.0.1 |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 10.0.16 | ja | |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.16 | ja | |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.16 | ja | `PrivateAssets` gesetzt |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.16 | ja | |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.16 | ja | `PrivateAssets` gesetzt |
| `Microsoft.Bcl.Cryptography` | 10.0.16 | ja | Explizit gepinnt (vorher transitiv); NuGet neueste: 11.0.1 |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | nein | NuGet neueste: 8.25.0 |
| `Makaretu.Dns.Multicast.New` | 0.38.0 | nein | |
| `Nito.AsyncEx` | 5.1.2 | nein | |
| `QRCoder` | 1.9.0 | nein | |
| `SharpCompress` | 0.50.12 | nein | |
| `SkiaSharp` | 4.158.0 | nein | NuGet neueste: 4.159.0 |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.158.0 | nein | NuGet neueste: 4.159.0 |
| `SSH.NET` | 2026.0.1 | nein | |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | nein | |
| `Serilog.AspNetCore` | 10.0.0 | nein | NuGet neueste: 11.0.1; Schritt-Anforderung: Ausschluss, außer Build scheitert |
| `Serilog.Settings.Configuration` | 10.0.1 | nein | NuGet neueste: 11.0.1; Ausschluss |
| `Serilog.Sinks.Console` | 6.1.1 | nein | NuGet neueste: 6.1.2; Ausschluss |
| `Serilog.Sinks.File` | 7.0.0 | nein | NuGet neueste: 8.0.0; Ausschluss |
| `msTools.Backup` | 1.1.0-RC.4 | nein | Quelle `lib/packages`; Quelle außerhalb nicht erreichbar |
| `msTools.Updater` | 0.11.0-rc.6 | nein | Quelle `lib/packages`; Quelle außerhalb nicht erreichbar |

Die Versionsangaben „NuGet neueste“ stammen aus `dotnet list package --outdated` (Ausgabe in [test-results/outdated-packages.txt](test-results/outdated-packages.txt)).

### VideoWebPlayer.Client

| Paket | Version | NuGet neueste |
|-------|---------|---------------|
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.16 | 11.0.1 |
| `Microsoft.Extensions.Http` | 10.0.16 | 11.0.1 |
| `Microsoft.Extensions.Configuration.Abstractions` | 10.0.16 | 11.0.1 |

### VideoWebPlayer.Tests

| Paket | Version | NuGet neueste | Anmerkung |
|-------|---------|---------------|-----------|
| `bunit` | 2.15.2 | nicht in der Veraltungsliste | Kommentar: transitiv Festlegung für `Microsoft.Extensions.Validation` (GHSA-rqwp-67g9-2w53) |
| `Microsoft.Extensions.Validation` | 10.0.16 | 11.0.1 | explizit gepinnt (transitiv erreicht) |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0.16 | 11.0.1 | |
| `Microsoft.EntityFrameworkCore.InMemory` | 10.0.16 | 11.0.1 | |
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.16 | 11.0.1 | |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.16 | 11.0.1 | |
| `Microsoft.NET.Test.Sdk` | 18.12.0 | 18.13.0 | |
| `Microsoft.Playwright` | 1.65.1 | 1.66.0 | |
| `Moq` | 4.21.0 | nicht in der Veraltungsliste | |
| `xunit.v3` | 3.2.2 | 4.0.4 | Hauptversion 4 verfügbar |
| `xunit.runner.visualstudio` | 3.1.5 | 4.0.2 | Hauptversion 4 verfügbar |
| `coverlet.collector` | 10.1.1 | nicht in der Veraltungsliste | `PrivateAssets=all` |
| `msTools.Updater` | 0.11.0-rc.6 | nicht gefunden | lokale Quelle |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | nicht in der Veraltungsliste | |

### MarkdownLinkCheck.Tests

| Paket | Version | Anmerkung |
|-------|---------|-----------|
| `Microsoft.NET.Test.Sdk` | 18.12.0 | neueste: 18.13.0 |
| `xunit.v3` | 3.2.2 | neueste: 4.0.4 |
| `xunit.runner.visualstudio` | 3.1.5 | neueste: 4.0.2 |

## Microsoft-Paket-Übersicht (für die Frage nach den „13 Paketen“)

Distinkte `Microsoft.*`-IDs mit direkter Referenz: 14.

`Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.Bcl.Cryptography`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` (zweimal referenziert), `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.Extensions.Configuration.Abstractions`, `Microsoft.Extensions.Http`, `Microsoft.Extensions.Logging.Abstractions` (zweimal referenziert), `Microsoft.Extensions.Validation`, `Microsoft.NET.Test.Sdk`.

Die Anforderung nennt 13. Im Release-Notes-Nachtrag aus Schritt 1 sind 13 direkte Referenzen auf `10.0.15` genannt, dazu `Microsoft.Bcl.Cryptography` und `Microsoft.Extensions.Validation` als Transitive. Diese Zählung passt nicht zur aktuellen Datei (siehe offene Frage 1 in [../inventory.md](../inventory.md)).

## Native und sonstige Pakete

- `SQLitePCLRaw.lib.e_sqlite3` (3.53.3) in `VideoWebPlayer` und `VideoWebPlayer.Tests`.
- `SkiaSharp` (4.158.0) und `SkiaSharp.NativeAssets.Linux.NoDependencies` (4.158.0) nur in `VideoWebPlayer`.

## NuGet-Konfiguration und lokale Paketquellen

Datei `NuGet.config` (Repository-Wurzel):

- `<clear />`
- `nuget` → `https://api.nuget.org/v3/index.json`
- `local` → `lib/packages`

Inhalt von `lib/packages`:

- `msTools.Backup.1.1.0-RC.4.nupkg`
- `msTools.Updater.0.11.0-rc.6.nupkg`

`dotnet list package --outdated` meldet beide msTools-Pakete als „Nicht in den Quellen gefunden“. Ein neueres Paket ist im Repository nicht hinterlegt.

## global.json

```json
{
  "sdk": {
    "version": "11.0.101",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
```

Installiertes SDK: `11.0.101` (`dotnet --list-sdks`). Die Pin-Angabe bleibt damit unverändert gegenüber der Anforderung.

## Directory.Build.* / Directory.Packages.props

Nicht vorhanden. Versionen stehen direkt in den `.csproj`-Dateien.

## Sicherheits- und Veraltungsprüfung (Ausgangszustand)

- `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`: für alle sechs Projekte „keine anfälligen Pakete“ (Ausgabe: [test-results/vulnerable-packages.txt](test-results/vulnerable-packages.txt)).
- `dotnet list VideoPlayer.sln package --outdated`: 57 Zeilen; Details in [test-results/outdated-packages.txt](test-results/outdated-packages.txt).

## Warnungen im Build (Ausgangszustand)

| Build | Ergebnis | Warnungen | Fehler |
|-------|----------|-----------|--------|
| Debug, `-p:TreatWarningsAsErrors=true` (CI-Static-Check) | Exit 0 | 0 | 0 |
| Release, ohne Zusatzoption | Exit 0 | 139 | 0 |

Warnungen Release nach Code: `CS8602` (108), `CS8604` (48), `CS0436` (38), `CS8618` (32), `BL0008` (24), `CS8601` (18), `CS8620` (4), `CS8603` (4), `CS0414` (2). Die Protokolle liegen unter `test-results/build-release.log` und `test-results/build-debug.log` (lokale Rohausgaben, durch `*.log` in `.gitignore` nicht versioniert, daher keine Links).

Im Release-Build gibt es keine Veraltungswarnungen (`CS0618`/`CS0619`) und keine `CA`-Analysatorwarnungen (0 Treffer). Die Anforderung verlangt nach Umstellung auf `net11.0` die Prüfung auf solche Warnungen erneut.
