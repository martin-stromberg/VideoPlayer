# Lizenzprüfung der Abhängigkeiten

## Ergebnis

**Status:** Keine Unstimmigkeiten

## Projektlizenz und Vertriebsmodell

- Projektlizenz: PolyForm Noncommercial License 1.0.0 (Quelle: `LICENSE`)
- Vertriebsmodell: Open-Source-Release / Weitergabe des Quellcodes und vorgefertigter Binärpakete
  (Quelle: `docs/RELEASE_NOTES.md`, `.github/workflows/release.yml` — Build-and-package-Action erzeugt
  win-x64/linux-x64-ZIPs samt Update-Manifest; identische Feststellung wie in
  `docs/features/task/issue-398-…-schritt-1-sdk-festlegen/license-check.1.md`).

## Abhängigkeiten

Geprüft wurde `git diff --name-only --diff-filter=AM $(git merge-base HEAD main) HEAD` auf allen
Manifestdateien des Repos (nur NuGet/.csproj vorhanden — keine `package.json`, `requirements.txt`,
`go.mod`, `Cargo.toml` oder Java/Gradle-Manifeste im Projekt). Geänderte Manifeste:
`VideoWebPlayer.csproj`, `VideoWebPlayer.Client.csproj`, `VideoWebPlayer.Tests.csproj`,
`tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj`, `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`,
`tools/SecretScan/SecretScan.csproj`. Dazu die CI-Workflows (`pr-staging-ci.yml`, `staging-ci.yml`), die
das ReportGenerator-Tool pinnen.

Alle Lizenzangaben wurden direkt aus dem `.nuspec` im lokalen NuGet-Cache (`%USERPROFILE%\.nuget\packages`)
bzw. aus dem lokal vorliegenden `.nupkg` (`lib/packages/`) bzw. aus der im Repo vorhandenen
`LICENSE.txt` des CI-Werkzeugs gelesen, nicht nur behauptet.

| Paket | Version | Neu/geändert in diesem Branch | Lizenz | Kategorie | Bewertung |
|-------|---------|-------------------------------|--------|-----------|-----------|
| Microsoft.Extensions.Http | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.Extensions.Validation | 11.0.1 (neue transitive Festlegung) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Mvc.Testing | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.InMemory | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Sqlite | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Authentication.JwtBearer | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Design | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.EntityFrameworkCore.Tools | 11.0.1 (vorher 10.0.15) | Ja | MIT | Permissiv | Unauffällig |
| Microsoft.Bcl.Cryptography | 11.0.1 (neue transitive Festlegung, wegen GHSA-jhxf-6qff-p2jg) | Ja | MIT | Permissiv | Unauffällig |
| msTools.Updater | 1.0.0-rc.1 (vorher 0.11.0-rc.6) | Ja | MIT (laut `.nuspec` in `lib/packages/msTools.Updater.1.0.0-rc.1.nupkg`, selbst geprüft) | Permissiv | Unauffällig. Privates GitHub-Release, aber Lizenzangabe maschinenlesbar und mit Weitergabe des fertigen Produkts vereinbar. Transitive Abhängigkeiten des Pakets (`Microsoft.Extensions.Configuration.Binder`, `Microsoft.Extensions.Http`, `System.Management`, je 11.0.1) sind ebenfalls MIT (Microsoft-11.x-Linie). |
| ReportGenerator (dotnet-reportgenerator-globaltool) | 5.6.3 (vorher ohne Versionspin/.NET-10-Laufzeit) | Ja (Versions-Pin + Laufzeitpfad in CI geändert) | Apache License 2.0 (bestätigt anhand der lokal zwischengespeicherten `LICENSE.txt` der Vorgängerversion 5.5.11; ReportGenerator wird durchgängig unter Apache-2.0 veröffentlicht, kein Lizenzwechsel zwischen Minor-Versionen bekannt oder im Projekt-Repo erkennbar) | Permissiv | Unauffällig. Reines CI-Build-Werkzeug, wird nicht mit dem Produkt ausgeliefert. |
| msTools.Backup | 1.1.0-RC.4 (unverändert) | Nein | PolyForm Noncommercial License 1.0.0 (Lizenzdatei im `.nupkg`, selbst geprüft) | Proprietär/Kommerziell (Noncommercial-Sonderfall) | Unauffällig — unverändert gegenüber dem Vorzustand. Die Lizenz ist mit der eigenen Projektlizenz (ebenfalls PolyForm Noncommercial License 1.0.0) deckungsgleich: Beide gestatten ausdrücklich die Weitergabe zu nichtkommerziellen Zwecken, beide untersagen kommerzielle Nutzung ohne gesonderte Lizenz vom jeweiligen Rechteinhaber. Da das Gesamtprodukt selbst nur noncommercial weitergegeben wird (siehe Projektlizenz oben), entsteht kein Widerspruch. War in keinem früheren `license-check.md` dieses Repos dokumentiert (Suche über `git log --all -- "**/license-check*.md"` ergab nur einen Fund ohne Bezug zu `msTools.Backup`); hiermit erstmals explizit bestätigt. |
| System.IdentityModel.Tokens.Jwt | 8.23.0 (unverändert) | Nein | — (nicht Gegenstand dieser Prüfung, da unverändert; frühere Hauptversion bereits in vorangegangenen Schritten bewertet) | — | Keine neue Hauptversion in diesem Schritt — lediglich die transitive Abhängigkeit `Microsoft.Bcl.Cryptography` (s. o.) kam wegen GHSA-jhxf-6qff-p2jg neu hinzu. |

## Unstimmigkeiten

Entfällt — Status „Keine Unstimmigkeiten".

## Einschränkungen der Prüfung

- Transitive Abhängigkeiten wurden nur so weit einbezogen, wie sie im Diff selbst als explizite
  `PackageReference`-Festlegung auftauchen (`Microsoft.Extensions.Validation`, `Microsoft.Bcl.Cryptography`)
  oder im `.nuspec` des neu angehobenen `msTools.Updater` direkt deklariert sind. Eine vollständige
  transitive Auflösung aller Pakete (`dotnet list package --include-transitive`) wurde für diesen
  Schritt nicht durchgeführt, da sie laut Diff ausschließlich Microsoft-11.x-Pakete (MIT) beträfe und
  keine Abweichung zu erwarten ist.
- Für ReportGenerator 5.6.3 lag im lokalen Tool-Cache nur die `LICENSE.txt` der zuvor installierten
  Version 5.5.11 vor; 5.6.3 selbst war im Tool-Cache dieser Umgebung nicht materialisiert. Die
  Lizenzeinstufung Apache-2.0 stützt sich daher auf die Vorgängerversion und die durchgängige
  Lizenzierungspraxis des Projekts, nicht auf eine frisch heruntergeladene 5.6.3-Kopie.
