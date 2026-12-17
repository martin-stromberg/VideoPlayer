# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

## Projektlizenz und Vertriebsmodell

- Projektlizenz: PolyForm Noncommercial License 1.0.0 (Quelle: `LICENSE`; zusätzlich `README.md`, Abschnitt „Lizenz“)
- Vertriebsmodell: Weitergabe als quellverfügbares, nichtkommerzielles Release einer selbst gehosteten ASP.NET-Core-/Blazor-Netzwerkanwendung; kommerzielle Nutzung ist nur mit separater Lizenz zulässig (Quellen: `README.md` Einleitung und Abschnitt „Lizenz“, `LICENSE`)

## Branch-Prüfung

Basisbranch: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak`  
Merge-Base: `50087739c29730fb225495721f21c75b034335d0`

Der Diff des aktuellen Branches zur Merge-Base enthält keine hinzugefügten oder geänderten Manifestdateien (`*.csproj`, `packages.config`, `Directory.Packages.props`, `package.json`, `package-lock.json`, `yarn.lock`, `requirements.txt`, `pyproject.toml`, `Pipfile.lock`, `go.mod`, `go.sum`, `Cargo.toml`, `Cargo.lock`, `pom.xml`, `build.gradle(.kts)`). Ein ergänzender Diff ohne Änderungsfilter zeigte ebenfalls keine Manifeständerung. Daher gibt es in Schritt 4 keine neue oder versionsgeänderte Paketabhängigkeit. Die vollständige Bestandsprüfung wurde trotzdem durchgeführt.

Ermittelte Paketökosysteme: NuGet (`*.csproj`, lokale Paketquelle `lib/packages` in `NuGet.config`) und npm (`package.json`, `package-lock.json`, ausschließlich Release-Tooling in `devDependencies`). Manifeste für Python, Go, Rust oder Java/Kotlin wurden nicht gefunden.

## Abhängigkeiten

Direkte NuGet-Abhängigkeiten:

| Paket | Version | Neu/geändert in diesem Branch | Lizenz | Kategorie | Bewertung |
|-------|---------|-------------------------------|--------|-----------|-----------|
| bunit | 2.15.2 | Nein | MIT | Permissiv | Unauffällig |
| coverlet.collector | 10.1.1 | Nein | MIT | Permissiv | Unauffällig |
| Makaretu.Dns.Multicast.New | 0.38.0 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Authentication.JwtBearer | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Authorization | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Analyzers | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Authorization | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Forms | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Web | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.WebAssembly | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.WebAssembly.Authentication | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Metadata | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Mvc.Testing | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Bcl.Cryptography | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Design | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.InMemory | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Sqlite | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Tools | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Extensions.Http | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Extensions.Validation | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.IdentityModel.Protocols.OpenIdConnect | 8.23.0 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.JSInterop | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.JSInterop.WebAssembly | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.NET.Test.Sdk | 18.12.0 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Playwright | 1.65.1 | Nein | MIT | Permissiv | Unauffällig |
| Moq | 4.21.0 | Nein | BSD-3-Clause | Permissiv | Unauffällig |
| msTools.Backup | 1.1.0-RC.4 | Nein | PolyForm Noncommercial License 1.0.0 (Lizenzdatei im Paket) | Proprietär/Noncommercial | Unauffällig: Dieselbe Noncommercial-Lizenz wie das Projekt; Paketautor und Copyright-Inhaber sind Martin Stromberg und entsprechen dem Projektinhaber. |
| msTools.Updater | 1.0.0-rc.1 | Nein | MIT | Permissiv | Unauffällig |
| Nito.AsyncEx | 5.1.2 | Nein | MIT | Permissiv | Unauffällig |
| QRCoder | 1.9.0 | Nein | MIT | Permissiv | Unauffällig |
| Serilog.AspNetCore | 11.0.1 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| Serilog.Settings.Configuration | 11.0.1 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| Serilog.Sinks.Console | 6.1.2 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| Serilog.Sinks.File | 7.0.0 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| SharpCompress | 0.50.12 | Nein | MIT | Permissiv | Unauffällig |
| SkiaSharp | 4.158.0 | Nein | MIT | Permissiv | Unauffällig |
| SkiaSharp.NativeAssets.Linux.NoDependencies | 4.158.0 | Nein | MIT | Permissiv | Unauffällig |
| SQLitePCLRaw.lib.e_sqlite3 | 3.53.3 | Nein | SQLite Public Domain (Lizenzdatei im Paket) | Public Domain/permissiv | Unauffällig |
| SSH.NET | 2026.0.1 | Nein | MIT | Permissiv | Unauffällig |
| System.IdentityModel.Tokens.Jwt | 8.23.0 | Nein | MIT | Permissiv | Unauffällig |
| xunit.runner.visualstudio | 3.1.5 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| xunit.v3 | 3.2.2 | Nein | Apache-2.0 | Permissiv | Unauffällig |

Direkte npm-Abhängigkeiten (nur Release-Tooling, nicht Teil der ausgelieferten Anwendung):

| Paket | Version | Neu/geändert in diesem Branch | Lizenz | Kategorie | Bewertung |
|-------|---------|-------------------------------|--------|-----------|-----------|
| @semantic-release/commit-analyzer | 13.0.1 | Nein | MIT | Permissiv | Unauffällig |
| @semantic-release/github | 12.0.9 | Nein | MIT | Permissiv | Unauffällig |
| @semantic-release/release-notes-generator | 14.1.1 | Nein | MIT | Permissiv | Unauffällig |
| conventional-changelog-conventionalcommits | 9.3.1 | Nein | ISC | Permissiv | Unauffällig |
| semantic-release | 25.0.9 | Nein | MIT | Permissiv | Unauffällig |

### Transitive Abhängigkeiten

- NuGet: `dotnet list VideoPlayer.sln package --include-transitive` und die Paketmetadaten/Lizenzdateien im lokalen NuGet-Cache wurden ausgewertet. Insgesamt wurden 152 eindeutige NuGet-Pakete inklusive transitiver Pakete erfasst. Nach Auflösung der dateibasierten Lizenzen und der fehlenden NuGet-Metadaten von `Common.Logging`/`Common.Logging.Core` über das upstream Projekt ergaben sich: 122 × MIT, 26 × Apache-2.0, 1 × BSD-3-Clause, 2 × SQLite Public Domain und 1 × PolyForm Noncommercial 1.0.0 (`msTools.Backup`). Es wurden keine GPL-, LGPL-, AGPL- oder MPL-lizenzierten NuGet-Pakete gefunden.
- npm: Die 454 Nicht-Root-Paketeinträge in `package-lock.json` wurden ausgewertet. Es wurden keine GPL-, LGPL-, AGPL- oder MPL-Lizenzen gefunden. Die vorhandenen Lizenzen sind überwiegend MIT/ISC/Apache-2.0/BSD sowie permissive oder attribution-basierte Lizenzen beziehungsweise Lizenzkombinationen wie BlueOak-1.0.0, Artistic-2.0, Python-2.0, CC0-1.0, `(MIT OR CC0-1.0)` und `(BSD-2-Clause OR MIT OR Apache-2.0)`. `qrcode-terminal` 0.12.0 hat keine Lizenzangabe in den Lock-Metadaten; das upstream Repository weist eine Apache-2.0-`LICENSE`-Datei aus. Sämtliche npm-Pakete sind transitive oder direkte Bestandteile des reinen Release-Toolings.

### Externe Laufzeitwerkzeuge

`ffmpeg`/`ffprobe` sind keine NuGet-/npm-Abhängigkeiten und werden nach `README.md` nicht mitgeliefert, sondern separat installiert oder erst nach Bestätigung durch den Anwender nachgeladen. Ihre Builds sind je nach Ausprägung LGPL- oder GPL-lizenziert. Da sie als separate externe Prozesse ausgeführt und nicht als Bestandteil dieses Branches paketiert oder verlinkt werden, entsteht daraus hier keine Copyleft-Unstimmigkeit. Eine etwaige künftige Binärauslieferung von FFmpeg zusammen mit der Anwendung müsste gesondert auf die dann geltenden LGPL/GPL-Weitergabepflichten geprüft werden.

## Unstimmigkeiten

Keine.

## Einschränkungen der Prüfung

Keine fachliche Einschränkung bei den paketverwalteten Abhängigkeiten: Direkte Abhängigkeiten sind einzeln gelistet; transitive NuGet- und npm-Abhängigkeiten wurden maschinell einbezogen und aus Lesbarkeitsgründen aggregiert bewertet. Die Prüfung ersetzt keine juristische Prüfung strittiger Einzelfälle.
