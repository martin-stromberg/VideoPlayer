# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

## Projektlizenz und Vertriebsmodell

- Projektlizenz: PolyForm Noncommercial License 1.0.0 (Quelle: `LICENSE`, Zeilen 1-13; zusätzlich `README.md`, Abschnitt „Lizenz")
- Vertriebsmodell: Weitergabe/Open-Source-Release einer selbst gehosteten ASP.NET-Core-/Blazor-Anwendung; kein Betrieb als zentraler Netzwerkdienst/SaaS durch den Projektbetreiber (Quelle: `README.md`, Einleitung und Schnellstart: Klonen, Bauen und selbst betreiben; Lizenzabschnitt). Die Weitergabe ist auf nicht-kommerzielle Zwecke beschränkt.

## Paketdiff gegen den Basisbranch

Basisbranch: `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak`  
Merge-Base: `c8fcff7bb1d815990a1f56d7a3195184035627da`

Geprüfte Manifeste: `*.csproj`, `package.json`, `package-lock.json`, `packages.config`, `Directory.Packages.props` sowie die weiteren im Prüfkommando genannten Manifesttypen, soweit vorhanden.

Befund: **In diesem Schritt wurde kein Abhängigkeitsmanifest neu angelegt oder geändert.** Der Diff der genannten Manifestdateien zwischen Merge-Base und `HEAD` ist leer. Es liegt daher **keine neue oder versionsgeänderte Drittanbieter-Abhängigkeit dieses Schritts** vor. Die untenstehende Prüfung ist deshalb eine Bestands- und Stichprobenprüfung der aktuell verwendeten Pakete; der Schwerpunkt lag gemäß Schrittauftrag auf den Microsoft-/ASP.NET-Core-/Microsoft.Extensions-Paketen der .NET-11-Migration.

## Abhängigkeiten

Direkte NuGet-Abhängigkeiten aus den Projektdateien und direkte npm-Entwicklungsabhängigkeiten aus `package.json`:

| Paket | Version | Neu/geändert in diesem Branch | Lizenz | Kategorie | Bewertung |
|-------|---------|-------------------------------|--------|-----------|-----------|
| Microsoft.AspNetCore.Authentication.JwtBearer | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Design | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Sqlite | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Tools | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Bcl.Cryptography | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.IdentityModel.Protocols.OpenIdConnect | 8.23.0 | Nein | MIT | Permissiv | Unauffällig |
| System.IdentityModel.Tokens.Jwt | 8.23.0 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Extensions.Http | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Extensions.Validation | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Authorization | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Analyzers | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Authorization | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Forms | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.Web | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.WebAssembly | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Components.WebAssembly.Authentication | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Metadata | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Mvc.Testing | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.InMemory | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.JSInterop | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.JSInterop.WebAssembly | 11.0.1 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.NET.Test.Sdk | 18.12.0 | Nein | MIT | Permissiv | Unauffällig |
| Microsoft.Playwright | 1.65.1 | Nein | MIT | Permissiv | Unauffällig |
| Makaretu.Dns.Multicast.New | 0.38.0 | Nein | MIT | Permissiv | Unauffällig |
| Nito.AsyncEx | 5.1.2 | Nein | MIT | Permissiv | Unauffällig |
| QRCoder | 1.9.0 | Nein | MIT | Permissiv | Unauffällig |
| SharpCompress | 0.50.12 | Nein | MIT | Permissiv | Unauffällig |
| SkiaSharp | 4.158.0 | Nein | MIT | Permissiv | Unauffällig |
| SkiaSharp.NativeAssets.Linux.NoDependencies | 4.158.0 | Nein | MIT | Permissiv | Unauffällig |
| SSH.NET | 2026.0.1 | Nein | MIT | Permissiv | Unauffällig |
| SQLitePCLRaw.lib.e_sqlite3 | 3.53.3 | Nein | SQLite Public Domain (mitgelieferte `LICENSE.txt`) | Public Domain | Unauffällig |
| Serilog.AspNetCore | 11.0.1 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| Serilog.Settings.Configuration | 11.0.1 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| Serilog.Sinks.Console | 6.1.2 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| Serilog.Sinks.File | 7.0.0 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| msTools.Backup | 1.1.0-RC.4 | Nein | PolyForm Noncommercial License 1.0.0 (mitgelieferte `LICENSE`) | Noncommercial, projektgleich | Unauffällig: Dieselbe Noncommercial-Lizenz wie das Projekt; kommerzielle Nutzung ist in beiden Fällen nur mit separater Freigabe des Urhebers zulässig. |
| msTools.Updater | 1.0.0-rc.1 | Nein | MIT | Permissiv | Unauffällig |
| bunit | 2.15.2 | Nein | MIT | Permissiv | Unauffällig |
| Moq | 4.21.0 | Nein | BSD-3-Clause | Permissiv | Unauffällig |
| xunit.v3 | 3.2.2 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| xunit.runner.visualstudio | 3.1.5 | Nein | Apache-2.0 | Permissiv | Unauffällig |
| coverlet.collector | 10.1.1 | Nein | MIT | Permissiv | Unauffällig |
| @semantic-release/commit-analyzer | 13.0.1 | Nein | MIT | Permissiv | Unauffällig; ausschließlich Release-Werkzeug |
| @semantic-release/github | 12.0.9 | Nein | MIT | Permissiv | Unauffällig; ausschließlich Release-Werkzeug |
| @semantic-release/release-notes-generator | 14.1.1 | Nein | MIT | Permissiv | Unauffällig; ausschließlich Release-Werkzeug |
| conventional-changelog-conventionalcommits | 9.3.1 | Nein | ISC | Permissiv | Unauffällig; ausschließlich Release-Werkzeug |
| semantic-release | 25.0.9 | Nein | MIT | Permissiv | Unauffällig; ausschließlich Release-Werkzeug |

### Microsoft-/ASP.NET-/Extensions-Stichprobe

Für die in diesem Migrationsschritt relevante Microsoft-Paketlinie wurden die NuGet-Metadaten nicht nur pauschal angenommen, sondern im lokalen Paketcache aus den `.nuspec`-Dateien gelesen. Die stichprobenartig konkret kontrollierten Pakete `Microsoft.AspNetCore.Authentication.JwtBearer` 11.0.1, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 11.0.1, `Microsoft.EntityFrameworkCore.Sqlite` 11.0.1, `Microsoft.Extensions.Http` 11.0.1 und `Microsoft.IdentityModel.Protocols.OpenIdConnect` 8.23.0 deklarieren jeweils `license type="expression">MIT`. Damit liegen permissive Lizenzen vor, die mit einer nicht-kommerziellen Weitergabe des Projekts vereinbar sind und kein Copyleft in das Projekt hineintragen.

### Transitive Abhängigkeiten

NuGet wurde mit `dotnet list VideoPlayer.sln package --include-transitive` ausgewertet; die Lizenzmetadaten der 152 eindeutigen NuGet-Pakete wurden aus den jeweiligen `.nuspec`-Dateien im NuGet-Cache bzw. bei den lokalen `msTools`-Paketen aus den `.nupkg`-Artefakten gelesen. Ergebnis nach Klärung zweier Alt-Pakete ohne maschinenlesbares Lizenzfeld:

- 122 × MIT
- 26 × Apache-2.0 (einschließlich `Common.Logging`/`Common.Logging.Core` 3.4.1; deren NuGet-Metadaten enthalten kein Lizenzfeld, das zugehörige Projekt weist ausdrücklich Apache-2.0 aus)
- 1 × BSD-3-Clause
- 2 × SQLite Public Domain
- 1 × PolyForm Noncommercial License 1.0.0 (`msTools.Backup`, projektgleich)

Für npm wurde die vorhandene `package-lock.json` ausgewertet (454 aufgelöste Paketpositionen einschließlich transitiver Pakete der Release-Werkzeuge). Dort treten neben MIT/ISC/Apache/BSD/CC0 auch BlueOak-1.0.0, Artistic-2.0, Python-2.0, CC-BY-3.0 und Mehrfachlizenzen wie `(MIT OR CC0-1.0)` auf. Diese Lizenzen sind hier unauffällig, weil es sich um Entwicklungs-/Release-Werkzeuge und deren transitive Bestandteile handelt, sie nicht als Laufzeitbestandteil der Anwendung ausgeliefert werden und keine Bedingung die Nutzung oder Weitergabe des nicht-kommerziellen Projektrelease untersagt. `qrcode-terminal` 0.12.0 trägt im Lockfile kein Lizenzfeld, enthält aber im Paket eine Apache-2.0-`LICENSE`-Datei und wird entsprechend eingeordnet.

Es wurden weder GPL/AGPL noch LGPL als Paketlizenz gefunden. Eine starke Copyleft- oder Netzwerk-Copyleft-Unverträglichkeit liegt daher nicht vor. Schwache oder attributionspflichtige Einzellizenzen in der npm-Werkzeugkette betreffen keine ausgelieferte Anwendungskomponente und verpflichten nicht zur Lizenzumstellung des Gesamtprojekts.

## Unstimmigkeiten

Keine.

## Einschränkungen der Prüfung

- Die Prüfung erfasst die deklarierten Paketabhängigkeiten der NuGet- und npm-Manifeste einschließlich der mit vertretbarem Aufwand auflösbaren transitiven Pakete. Nicht als Paket eingebundene, separat installierte Laufzeitwerkzeuge wie optional nachladbares `ffmpeg`/`ffprobe` sind nicht Teil dieses Manifest-basierten Paketdiffs und wurden hier nicht als neue Abhängigkeit bewertet.
- Die Lizenzbewertung beruht auf Paketmetadaten, mitgelieferten Lizenzdateien und bei zwei Alt-Paketen auf der Hersteller-/Projektquelle. Sie ersetzt keine juristische Prüfung im Einzelfall.
- Da kein Abhängigkeitsmanifest in diesem Schritt geändert wurde, gab es keine neuen oder versionsgeänderten Pakete, die eine vertiefte Einzelprüfung über die vorgenommene Bestandsprüfung hinaus erforderlich gemacht hätten.
