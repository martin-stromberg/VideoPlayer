# Paketbestand aller Projekte der VideoPlayer.sln

Stand: Commit `35a6fd66` (Branch `task/issue-419-...`, identisch mit `origin/staging`, 0 Commits Abstand in beide Richtungen). Alle sechs Projekte zielen auf `net11.0` (SDK `11.0.101` laut `global.json`).

## `VideoWebPlayer/VideoWebPlayer.csproj`

Zentrale MSBuild-Eigenschaft: `<IdentityModelVersion>8.25.0</IdentityModelVersion>` — hält `System.IdentityModel.Tokens.Jwt` und `Microsoft.IdentityModel.Protocols.OpenIdConnect` versionsgleich. Kommentar in der Projektdatei: entfernbar, sobald `Microsoft.AspNetCore.Authentication.JwtBearer` selbst dieselbe Version verlangt wie transitiv gezogen.

| Paket | Version | Bemerkung / Kommentar im csproj |
|-------|---------|----------------------------------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 11.0.1 | Microsoft-11.0.x-Zuglinie |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 11.0.1 | |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 11.0.1 | |
| `Microsoft.EntityFrameworkCore.Design` | 11.0.1 | PrivateAssets all |
| `Microsoft.EntityFrameworkCore.Sqlite` | 11.0.1 | |
| `Microsoft.EntityFrameworkCore.Tools` | 11.0.1 | PrivateAssets all |
| `Makaretu.Dns.Multicast.New` | 0.38.0 | |
| `Nito.AsyncEx` | 5.1.2 | |
| `QRCoder` | 1.9.0 | Rückstellkandidat 1.10.0 aus Vorzyklus (2026-12-19 veröffentlicht, zu frisch) |
| `SharpCompress` | 0.50.12 | 1.0.0 ist deprecated/unlisted fehlerhafter Stand; 0.50.12 neueste gelistete stabile Version (Stand Vorzyklus) |
| `SkiaSharp` | 4.159.0 | Versionsgleiches Paar mit NativeAssets (Konsistenzgebot) |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.159.0 | |
| `SSH.NET` | 2026.0.1 | |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | Rückstellung: 3.53.4.1-pre1 nur Pre-release |
| `Serilog.AspNetCore` | 11.0.1 | |
| `Serilog.Settings.Configuration` | 11.0.1 | |
| `Serilog.Sinks.Console` | 6.1.2 | kleinster kohärenter Patch (Serilog.AspNetCore 11.0.1 verlangt >= 6.1.2) |
| `Serilog.Sinks.File` | 7.0.0 | 8.x zurückgestellt (ungeprüfter Major) |
| `System.IdentityModel.Tokens.Jwt` | `$(IdentityModelVersion)` = 8.25.0 | Versionsgleiche Familie |
| `Microsoft.IdentityModel.Protocols.OpenIdConnect` | `$(IdentityModelVersion)` = 8.25.0 | Transitive Festlegung: JwtBearer 11.0.1 verlangt nur >= 8.19.2; gemischte Versionen können MissingMethodException/TypeLoadException auslösen, weil Tokens/Logging InternalsVisibleTo gewähren. Pin zieht `Microsoft.IdentityModel.Protocols` auf gleiche Version mit. |
| `Microsoft.Bcl.Cryptography` | 11.0.1 | Transitive Festlegung wegen GHSA-jhxf-6qff-p2jg: nuspec von IdentityModel.Tokens 8.25.0 verlangt nur >= 10.0.2; betroffen 10.0.0–10.0.15 und = 11.0.0. Pin verhindert Auflösung der verwundbaren 10.0.2. Entfernbar sobald Elternabhaengigkeit selbst >= 11.0.1 verlangt. |
| `msTools.Backup` | 1.1.0-RC.4 | Internes Paket, lokaler Feed `lib/packages` — Scope-Ausschluss |
| `msTools.Updater` | 1.0.0-rc.1 | Internes Paket, lokaler Feed — Scope-Ausschluss |

Weitere csproj-Besonderheiten: `<EnableHotReloadInRuntimeConfigDevFile>`-Festlegung (Issue #398) schaltet Hot-Reload-Browser-Tools-Assets des .NET-11-SDK im Debug-Build ab; Kommentarblock dokumentiert Design-Time-Ausnahme für `dotnet watch`.

## `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj`

| Paket | Version | Bemerkung |
|-------|---------|-----------|
| `Microsoft.Extensions.Http` | 11.0.1 | Einziges Paket. Kommentar: `Microsoft.Extensions.Logging.Abstractions` und `Microsoft.Extensions.Configuration.Abstractions` wurden entfernt (NU1510), da ab net11.0 Teil des Shared Framework; eigene PackageReference löst NU1510 aus. |

## `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`

| Paket | Version | Bemerkung |
|-------|---------|-----------|
| `bunit` | 2.15.2 | |
| `Microsoft.Extensions.Validation` | 11.0.1 | Versionskonsistenz-Pin: bunit 2.15.2 zieht über Microsoft.AspNetCore.Components.Forms transitiv 11.0.0; GHSA-rqwp-67g9-2w53 betrifft nur 10.0.0–10.0.15, nicht 11.0.0 — Pin dient nur Versionskonsistenz, keiner Sicherheitslücke. |
| `Microsoft.AspNetCore.Authorization` | 11.0.1 | Einer von elf Konsistenz-Pins (Kommentar: bunit zieht diese elf Pakete transitiv auf 11.0.0; keine der bei der .NET-11-Migration geprüften Advisories — GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg, GHSA-fq9x-gv3c-8fxr, GHSA-rqwp-67g9-2w53 — nennt eines dieser Pakete auf 11.0.0; entfernbar sobald bunit selbst >= 11.0.1 verlangt) |
| `Microsoft.AspNetCore.Components` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Components.Analyzers` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Components.Authorization` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Components.Forms` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Components.Web` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Components.WebAssembly` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Components.WebAssembly.Authentication` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Metadata` | 11.0.1 | dto. |
| `Microsoft.JSInterop` | 11.0.1 | dto. |
| `Microsoft.JSInterop.WebAssembly` | 11.0.1 | dto. |
| `Microsoft.AspNetCore.Mvc.Testing` | 11.0.1 | |
| `Microsoft.EntityFrameworkCore.InMemory` | 11.0.1 | |
| `Microsoft.EntityFrameworkCore.Sqlite` | 11.0.1 | SQLite-Tests laufen gegen echtes SQLite (Regel) |
| `Microsoft.NET.Test.Sdk` | 18.13.0 | im Vorzyklus von 18.12.0 erhöht |
| `Microsoft.Playwright` | 1.65.2 | im Vorzyklus von 1.65.1 erhöht; 1.66-Linie zurückgestellt (Breaking Changes, Patch 1.66.1 zu frisch) |
| `Moq` | 4.21.0 | |
| `xunit.v3.mtp-off` | 4.0.4 | xunit.v3-4.x-Linie, VSTest-Weg ohne Microsoft.Testing.Platform |
| `xunit.runner.visualstudio` | 4.0.2 | |
| `msTools.Updater` | 1.0.0-rc.1 | intern, lokaler Feed |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | |
| `coverlet.collector` | 10.1.1 | PrivateAssets all |

Kommentar: `Microsoft.Extensions.Logging.Abstractions` entfernt (NU1510, Shared Framework).

## `tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`

Keine PackageReferences (nur Framework).

## `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`

| Paket | Version |
|-------|---------|
| `Microsoft.NET.Test.Sdk` | 18.13.0 |
| `xunit.v3.mtp-off` | 4.0.4 |
| `xunit.runner.visualstudio` | 4.0.2 |

## `tools/SecretScan/SecretScan.csproj`

Keine PackageReferences (nur Framework).

## Versionsgleiche Paketfamilien (Konsistenzgebot)

- IdentityModel-Familie über `$(IdentityModelVersion)` (8.25.0): `System.IdentityModel.Tokens.Jwt` + `Microsoft.IdentityModel.Protocols.OpenIdConnect` (+ transitiv mitgezogenes `Microsoft.IdentityModel.Protocols`).
- SkiaSharp-Paar: `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies` (4.159.0).
- Microsoft-`11.0.x`-Zuglinie quer über Haupt-, Client- und Testprojekt inkl. der elf bunit-Konsistenz-Pins und `Microsoft.Bcl.Cryptography`.
- Testzug: `Microsoft.NET.Test.Sdk` 18.13.0, `xunit.v3.mtp-off` 4.0.4, `xunit.runner.visualstudio` 4.0.2 in beiden Testprojekten versionsgleich.
- `SQLitePCLRaw.lib.e_sqlite3` 3.53.3 versionsgleich in Haupt- und Testprojekt.
