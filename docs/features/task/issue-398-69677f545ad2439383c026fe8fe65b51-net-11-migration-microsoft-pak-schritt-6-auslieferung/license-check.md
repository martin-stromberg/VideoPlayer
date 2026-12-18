# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

## Projektlizenz und Vertriebsmodell

- Projektlizenz: PolyForm Noncommercial License 1.0.0 (Quelle: `LICENSE`).
- Vertriebsmodell: Open-Source-Release / Weitergabe des Quellcodes und vorgefertigter Windows-/Linux-Binärpakete (Quelle: `docs/RELEASE_NOTES.md`, `.github/workflows/release.yml`).
- In diesem Schritt wurde keine Produktivabhängigkeit geändert. Geprüft wurde der vollständige Endstand der Solution nach der Migration auf .NET 11, einschließlich direkter und transitiver NuGet-Pakete. CI-Werkzeuge ohne Auslieferung im Produkt sind nicht Teil der 152 NuGet-Produkt-/Testabhängigkeiten; ReportGenerator wurde zusätzlich manuell bewertet.

## Vorgehen

1. Paketinventar aus den `project.assets.json`-Dateien aller sechs Projektdateien erstellt (`VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck`, `tools/MarkdownLinkCheck.Tests`, `tools/SecretScan`).
2. 152 eindeutige Pakete erfasst. Metadaten wurden aus den lokalen `.nuspec`-Dateien im NuGet-Cache bzw. bei privaten Paketen aus `lib/packages/` gelesen.
3. Dateibasierte und fehlende Lizenzangaben wurden einzeln geprüft. Nachweisdaten: `artifacts/schritt6/license/package-licenses.psv` und die erzeugte Tabelle `artifacts/schritt6/license/license-table.md` (lokale Nachweisartefakte, nicht versionskontrolliert).
4. Lizenzverteilung: 122 × MIT, 24 × Apache-2.0, 1 × BSD-3-Clause, 2 × SQLite Public Domain, 1 × PolyForm Noncommercial 1.0.0 (`msTools.Backup`), 2 × Common.Logging/Core mit fehlendem nuspec-Lizenztag aber Apache-2.0 laut Projektquelle.

## Bewertung besonderer Pakete

| Paket | Version | Feststellung | Bewertung |
|-------|---------|--------------|-----------|
| `msTools.Backup` | 1.1.0-RC.4 | Paket enthält eine Lizenzdatei; Lizenz ist PolyForm Noncommercial License 1.0.0. | Deckungsgleich mit der Projektlizenz. Weitergabe des nichtkommerziellen Produkts ist daher kohärent; keine kommerzielle Nutzung ohne gesonderte Lizenz. |
| `msTools.Updater` | 1.0.0-rc.1 | `.nuspec` im lokalen Paket nennt MIT. | Permissiv und mit Weitergabe vereinbar. |
| `SQLite` / `SQLitePCLRaw.lib.e_sqlite3` | 3.53.4 / 3.53.3 | Lizenzdatei verweist auf sqlite.org/copyright.html; SQLite ist Public Domain. | Unauffällig. |
| `Common.Logging` / `Common.Logging.Core` | 3.4.1 | `.nuspec` enthält keine Lizenzexpression und `requireLicenseAcceptance=false`; Projektquelle/Projektseite geben Apache-2.0 an. | Permissiv; keine Unstimmigkeit, aber Metadatenlücke dokumentiert. |
| `ReportGenerator` (`dotnet-reportgenerator-globaltool`) | 5.6.3 | Apache-2.0; reines CI-/Berichtswerkzeug, nicht im Produktpaket enthalten. | Unauffällig; Version in diesem Schritt erfolgreich unter erzwungener .NET-11-Laufzeit ausgeführt. |

## Vollständiges Paketinventar

| Paket | Version | Lizenz | Kategorie | Bewertung |
|-------|---------|--------|-----------|-----------|
| `AngleSharp` | 1.10.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `AngleSharp.Css` | 1.4.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `AngleSharp.Diffing` | 1.1.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `BouncyCastle.Cryptography` | 2.7.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Castle.Core` | 5.2.1 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Common.Logging` | 3.4.1 | Apache-2.0 | Permissiv | Unauffällig; keine Lizenzexpression im nuspec; Lizenz aus dem Common.Logging-Projekt (Apache-2.0); requireLicenseAcceptance=false |
| `Common.Logging.Core` | 3.4.1 | Apache-2.0 | Permissiv | Unauffällig; keine Lizenzexpression im nuspec; Lizenz aus dem Common.Logging-Projekt (Apache-2.0); requireLicenseAcceptance=false |
| `Humanizer.Core` | 3.0.10 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Makaretu.Dns.Multicast.New` | 0.38.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Makaretu.Dns.New` | 3.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.ApplicationInsights` | 2.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.App.Internal.Assets` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Authorization` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Components` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Components.Analyzers` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Components.Authorization` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Components.Forms` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Components.Web` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Components.WebAssembly` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Components.WebAssembly.Authentication` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Cryptography.Internal` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Cryptography.KeyDerivation` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Metadata` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.Mvc.Testing` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.AspNetCore.TestHost` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Bcl.AsyncInterfaces` | 6.0.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Bcl.Cryptography` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Build.Framework` | 18.9.6 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.CodeAnalysis.Analyzers` | 5.9.0-1.26328.17 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.CodeAnalysis.CSharp` | 5.9.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.CodeAnalysis.CSharp.Workspaces` | 5.9.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.CodeAnalysis.Common` | 5.9.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.CodeAnalysis.Workspaces.Common` | 5.9.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.CodeAnalysis.Workspaces.MSBuild` | 5.9.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.CodeCoverage` | 18.12.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Data.Sqlite.Core` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.Abstractions` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.Analyzers` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.Design` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.InMemory` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.Relational` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.Sqlite` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.Sqlite.Core` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.EntityFrameworkCore.Tools` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Caching.Memory` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Configuration` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Configuration.Binder` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Configuration.CommandLine` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Configuration.EnvironmentVariables` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Configuration.FileExtensions` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Configuration.Json` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Configuration.UserSecrets` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.DependencyInjection` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.DependencyModel` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Diagnostics` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.FileProviders.Physical` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.FileSystemGlobbing` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Hosting` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Http` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Identity.Core` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Identity.Stores` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Localization.Abstractions` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Logging` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Logging.Configuration` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Logging.Console` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Logging.Debug` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Logging.EventLog` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Logging.EventSource` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Options.ConfigurationExtensions` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Extensions.Validation` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.IdentityModel.Abstractions` | 8.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.IdentityModel.JsonWebTokens` | 8.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.IdentityModel.Logging` | 8.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.IdentityModel.Protocols` | 8.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.IdentityModel.Protocols.OpenIdConnect` | 8.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.IdentityModel.Tokens` | 8.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.JSInterop` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.JSInterop.WebAssembly` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.NET.StringTools` | 18.9.6 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.NET.Test.Sdk` | 18.12.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Playwright` | 1.65.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.TestPlatform.ObjectModel` | 18.12.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.TestPlatform.TestHost` | 18.12.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Testing.Extensions.Telemetry` | 1.9.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Testing.Extensions.TrxReport.Abstractions` | 1.9.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Testing.Platform` | 1.9.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Testing.Platform.MSBuild` | 1.9.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.VisualStudio.SolutionPersistence` | 1.0.52 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Win32.Registry` | 5.0.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Microsoft.Win32.SystemEvents` | 6.0.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Mono.TextTemplating` | 3.0.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Moq` | 4.21.0 | BSD-3-Clause | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.AsyncEx` | 5.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.AsyncEx.Context` | 5.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.AsyncEx.Coordination` | 5.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.AsyncEx.Interop.WaitHandles` | 5.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.AsyncEx.Oop` | 5.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.AsyncEx.Tasks` | 5.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.Cancellation` | 1.1.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.Collections.Deque` | 1.1.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Nito.Disposables` | 2.2.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `QRCoder` | 1.9.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SQLite` | 3.53.4 | SQLite Public Domain | Public Domain | Unauffällig; LICENSE.txt verweist auf sqlite.org/copyright.html (Public Domain) |
| `SQLitePCLRaw.bundle_e_sqlite3` | 3.0.5 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SQLitePCLRaw.config.e_sqlite3` | 3.0.5 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SQLitePCLRaw.core` | 3.0.5 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SQLitePCLRaw.lib.e_sqlite3` | 3.53.3 | SQLite Public Domain | Public Domain | Unauffällig; LICENSE.txt verweist auf sqlite.org/copyright.html (Public Domain) |
| `SQLitePCLRaw.provider.e_sqlite3` | 3.0.5 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SSH.NET` | 2026.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog` | 4.4.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.AspNetCore` | 11.0.1 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.Extensions.Hosting` | 11.0.1 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.Extensions.Logging` | 11.0.1 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.Formatting.Compact` | 3.1.0 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.Settings.Configuration` | 11.0.1 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.Sinks.Console` | 6.1.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.Sinks.Debug` | 3.0.1 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `Serilog.Sinks.File` | 7.0.0 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SharpCompress` | 0.50.12 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SkiaSharp` | 4.158.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.158.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SkiaSharp.NativeAssets.Win32` | 4.158.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `SkiaSharp.NativeAssets.macOS` | 4.158.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.CodeDom` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Composition` | 10.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Composition.AttributedModel` | 10.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Composition.Convention` | 10.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Composition.Hosting` | 10.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Composition.Runtime` | 10.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Composition.TypedParts` | 10.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Diagnostics.EventLog` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Drawing.Common` | 6.0.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `System.Management` | 11.0.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `bunit` | 2.15.2 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `coverlet.collector` | 10.1.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `msTools.Backup` | 1.1.0-RC.4 | PolyForm Noncommercial 1.0.0 | Noncommercial | Unauffällig im nichtkommerziellen Vertriebsmodell; Lizenzdatei im Paket; deckungsgleich mit Projektlizenz |
| `msTools.Updater` | 1.0.0-rc.1 | MIT | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.analyzers` | 1.27.0 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.runner.visualstudio` | 3.1.5 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3.assert` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3.common` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3.core.mtp-v1` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3.extensibility.core` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3.mtp-v1` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3.runner.common` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |
| `xunit.v3.runner.inproc.console` | 3.2.2 | Apache-2.0 | Permissiv | Unauffällig; nuspec-Lizenzexpression |

## Unstimmigkeiten

Entfällt — Status „Keine Unstimmigkeiten".

## Einschränkungen der Prüfung

- Die Prüfung bewertet NuGet-Pakete der Solution und das gebundene CI-Werkzeug ReportGenerator. Im Produktpaket enthaltene Laufzeitdateien stammen aus denselben NuGet-/SDK-Quellen; separate Betriebssystembibliotheken wurden nicht inventarisiert.
- `dotnet list package --outdated --include-transitive` scheitert unter SDK `11.0.101` an einem bekannten NuGet-Fehler (NuGet/Home#15134). Das betrifft die Aktualitätsprüfung, nicht die Lizenzinventarisierung: Für diese Prüfung wurden die aufgelösten Pakete direkt aus `project.assets.json` gelesen; der erfolgreiche `--include-prerelease`-Workaround ist in `verification.md` dokumentiert.
