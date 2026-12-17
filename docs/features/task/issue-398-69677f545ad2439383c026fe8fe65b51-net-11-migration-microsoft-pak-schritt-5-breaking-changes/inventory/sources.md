# Versions- und Quellenregister

Abrufdatum der Webquellen: 2026-12-17. Die folgenden Quellen sind offizielle Microsoft-Dokumentation. Dieses Register hält URL und dokumentierten Themenumfang fest; es enthält keine Betroffenheitsbewertung.

## Exakte Zielversionen im Branch

| Komponente | Version / Ziel | Fundstelle |
|---|---|---|
| .NET SDK | 11.0.101, `rollForward=latestFeature`, `allowPrerelease=false` | `global.json` |
| .NET Runtime | Microsoft.NETCore.App 11.0.1 installiert; zusätzlich 10.0.16 vorhanden | `dotnet --info`, 2026-12-17 |
| ASP.NET Core Runtime | Microsoft.AspNetCore.App 11.0.1 installiert; zusätzlich 10.0.16 vorhanden | `dotnet --info`, 2026-12-17 |
| Web / Client / Tests TFM | `net11.0` | jeweilige `.csproj` |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 11.0.1 | `VideoWebPlayer.csproj` |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 11.0.1 | `VideoWebPlayer.csproj` |
| `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` | 11.0.1 | `VideoWebPlayer.csproj` |
| EF Core Sqlite, Design, Tools (Anwendung) | 11.0.1 | `VideoWebPlayer.csproj` |
| EF Core Sqlite und InMemory (Tests) | 11.0.1 | `VideoWebPlayer.Tests.csproj` |
| `Microsoft.Extensions.Http` | 11.0.1 | `VideoWebPlayer.Client.csproj` |
| `Microsoft.AspNetCore.Components.*`, Authorization, Metadata, JSInterop (explizite Testabhängigkeiten) | 11.0.1 | `VideoWebPlayer.Tests.csproj` |
| `Microsoft.Extensions.Validation` (Testabhängigkeit) | 11.0.1 | `VideoWebPlayer.Tests.csproj` |
| `System.IdentityModel.Tokens.Jwt` / IdentityModel OpenIdConnect | 8.23.0 | `VideoWebPlayer.csproj`, gemeinsame `IdentityModelVersion`-Eigenschaft |
| `Microsoft.Bcl.Cryptography` | 11.0.1 | direkte transitive Versionsfestlegung in `VideoWebPlayer.csproj` |

Verwendete Identity-Funktionen kommen aus dem ASP.NET Core Shared Framework plus `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 11.0.1. Die JWT-Bearer-Integration kommt aus `Microsoft.AspNetCore.Authentication.JwtBearer` 11.0.1; die Tokenhandlerbibliothek ist `System.IdentityModel.Tokens.Jwt` 8.23.0. Direkte `Microsoft.Extensions.Http`-Referenz ist 11.0.1. Weitere Microsoft-Paketreferenzen sind im Schritt-2-Bericht [Paketinventar](../../issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-2-tfm-und-pakete/inventory/pakete.md) verzeichnet.

## Offizielle .NET-11-Quellen

| Quelle | URL | Abgedeckte Themen |
|---|---|---|
| Breaking changes in .NET 11 | https://learn.microsoft.com/en-us/dotnet/core/compatibility/11 | Sammelübersicht der .NET-11-Brüche nach Technologiebereich (u. a. Runtime, Core Libraries, Deployment, Extensions, Networking und SDK/MSBuild), mit Klassifikation in binary/source/behavioral; Seite kennzeichnet Liste als Work in Progress und nicht vollständig. |
| Breaking changes in ASP.NET Core 11 | https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/overview | ASP.NET Core- und Blazor-Brüche nach Bereich; umfasst Blazor, Hosting, Routing, HTTP, Authentication/Authorization und API-nahe Änderungen. |
| What's new in ASP.NET Core 11 | https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11 | Neuigkeiten nach Blazor, Blazor Hybrid, SignalR, gRPC, Minimal APIs, OpenAPI, Authentication/Authorization und miscellaneous; enthält Verweise auf Migrations- und Breaking-Change-Themen. |
| .NET 11 breaking changes: Extensions | https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11 | Microsoft.Extensions-spezifische Kompatibilitätsänderungen. |
| What's new in .NET 11 | https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/overview | Überblick über Runtime, Libraries, SDK, ASP.NET Core, EF Core und Extensions. |
| EF Core 11 breaking changes (Projektbeleg Schritt 4) | https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes | EF Core 11 Breaking-Change-Leitfaden; Schritt 4 hat seine vollständige Datenhaltungsprüfung dokumentiert. Hier wird dieser Bestand nicht dupliziert. |

Bei der Abfrage des offiziellen .NET-11-Übersichtsartikels war der Hinweis enthalten, dass die Liste nicht vollständig und in Arbeit ist. ASP.NET Core 11 umfasst eine eigene dedizierte Breaking-Changes-Übersicht. Die Quellen sind als Start- und Referenzkorpus für die spätere fachliche Befundmatrix gespeichert; diese Bestandsaufnahme klassifiziert keine einzelnen Einträge nach Anwendungsbetroffenheit.
