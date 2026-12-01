# Übersetzte Anforderung: Wöchentliche NuGet-Paketprüfung (2026-W49)

### Fachliche Zusammenfassung

Es ist ein wiederkehrender Wartungslauf über die NuGet-Abhängigkeiten der Lösung `VideoPlayer.sln` durchzuführen: Alle direkten `PackageReference`-Einträge der drei Projekte (`VideoWebPlayer`, `VideoWebPlayer.Client`, `VideoWebPlayer.Tests`) sowie sicherheitsrelevante transitive Pakete werden auf Updates, Schwachstellen, Veraltung und Nachfolgepakete geprüft. Das Ergebnis ist eine dokumentierte Risikobewertung je Paket; die als niedrig bis mittel eingestuften Updates werden direkt als Pull Request umgesetzt, risikoreiche Empfehlungen werden dokumentiert bzw. als Folge-Issue ausgelagert. Es handelt sich um eine Wartungsaufgabe ohne Änderung fachlicher Funktionalität — kein Feature-Ausbau der Anwendung.

### Fachlicher Scope

- **Verarbeitungseinheit:** Ein „Paketprüflauf" für die Kalenderwoche 2026-W49. Er umfasst alle verwendeten NuGet-Pakete der Lösung: direkte Referenzen in `VideoWebPlayer/VideoWebPlayer.csproj`, `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` und `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` sowie transitive Pakete, soweit sie für Schwachstellen- und Veraltungsprüfung relevant sind (z. B. über `dotnet list package --include-transitive`).
- **Auslösende Ereignisse:** Automatisch erzeugtes Issue #396 (Label `automated-review-nuget`), angelegt durch den Workflow `.github/workflows/review-nuget-weekly.yml` (wöchentlich montags 05:00 UTC). Der Lauf wird durch die Bearbeitung dieses Issues gestartet, nicht durch eine Nutzeraktion in der Anwendung.
- **Erwartete Wirkung:**
  - Ein Pull Request auf dem Task-Branch, der die als niedriges bis mittleres Risiko eingestuften Paket-Updates enthält (aktualisierte `Version`-Attribute in den `.csproj`-Dateien).
  - Im PR-Body bzw. in der Prüfdokumentation: je Paket die Analyseergebnisse — aktuelle vs. neueste Version, Update-Typ (Patch/Minor/Major), Security-Relevanz, Pflegestatus, Nachfolgeempfehlung, mögliche Breaking Changes — samt Risikobewertung und Begründung der Einstufung.
  - Für risikoreiche oder bewusst aufgeschobene Empfehlungen: Dokumentation im PR-Body und/oder ein eigenes Folge-Issue.
- **Umgang mit fehlenden Objekten:**
  - Folge-Issue für risikoreiche Empfehlungen: bei Bedarf erzeugen (es existiert kein festes Folge-Issue-Objekt; der Workflow unterdrückt lediglich doppelte Prüf-Issues über das Label `automated-review-nuget`).
  - Lokal bereitgestellte Pakete (`msTools.Backup`, `msTools.Updater` aus dem Feed `lib/packages` gemäß `NuGet.config`): neue Versionen können nur umgesetzt werden, wenn eine entsprechende `.nupkg` im lokalen Feed bzw. auf nuget.org vorliegt; andernfalls wird die Empfehlung nur dokumentiert.
  - Referenzdaten (neueste Versionen, Schwachstellen-DB, Pflegestatus): externe Voraussetzung, werden zur Laufzeit über nuget.org bzw. `dotnet list package` bezogen, nicht im Repo vorgehalten.
- **Scope-Ausschlüsse:**
  - Keine Umsetzung von Major-Version-Updates ohne vorherige Prüfung von Lizenz, Release-Build und CI-Skripten (verbindliche Regel aus `AGENTS.md` §7) — solche Updates gelten per Definition als risikoreich und werden dokumentiert, nicht angewendet. Bekannter Präzedenzfall: `SixLabors.ImageSharp` 4.x brach den Release-Build.
  - Keine npm-/Frontend-Pakete (`package.json`, `package-lock.json`) — die Anforderung betrifft ausschließlich NuGet.
  - Keine Änderungen am Anwendungscode, die über das hinausgehen, was zum kompilier- und testfähigen Einspielen eines als unbedenklich eingestuften Updates nötig ist; keine fachlichen Funktionsänderungen, keine EF-Migrationen, keine UI-Änderungen.
  - Keine Einrichtung von Dependabot/Renovate und keine Änderung des Prüf-Workflows `review-nuget-weekly.yml` oder des Vulnerability-Scans `security-scan.yml`.
  - Pakete, bei denen kein Update ansteht und keine Auffälligkeit besteht, werden nur im Ergebnisbericht gelistet, nicht verändert.

### Betroffene Klassen und Komponenten

Keine C#-Klassen im engeren Sinn betroffen. Betroffene bzw. zu erzeugende Artefakte:

- `VideoWebPlayer/VideoWebPlayer.csproj` — direkte Paketreferenzen (u. a. `Microsoft.AspNetCore.*`/`Microsoft.EntityFrameworkCore.*` 10.0.15, `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`, `QRCoder`, `SharpCompress`, `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies`, `SSH.NET`, `SQLitePCLRaw.lib.e_sqlite3`, `Serilog.*`, `System.IdentityModel.Tokens.Jwt`, `msTools.Backup`, `msTools.Updater`).
- `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` — `Microsoft.Extensions.*`-Pakete.
- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` — Testabhängigkeiten (`bunit`, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.NET.Test.Sdk`, `Microsoft.Playwright`, `Moq`, `xunit.v3`, `xunit.runner.visualstudio`, `coverlet.collector`, `msTools.Updater`, `SQLitePCLRaw.lib.e_sqlite3`).
- `NuGet.config` / `lib/packages/` — nur Lesekontext (lokaler Feed für `msTools.*`); Änderung nur, falls ein neues `msTools.*`-Paket einzuspielen ist.
- `.github/workflows/` (u. a. `staging-ci.yml`, `pr-staging-ci.yml`, `release.yml`) — nur prüfender Kontext: Bei Major-Updates muss geprüft werden, ob CI-Skripte betroffen sind; keine Workflow-Änderung als Teil dieses Laufs.
- Prüfbericht: Dokumentation der Analyse im PR-Body; bei Folge-Issues entsprechende Issue-Anlage über `gh issue create`.
- Tests: keine neuen Testklassen erforderlich; Verifikation über die bestehende volle Testsuite.

### Implementierungsansatz

- Bestandsaufnahme mit den .NET-SDK-Bordmitteln: `dotnet list package --outdated`, `dotnet list package --vulnerable --include-transitive`, `dotnet list package --deprecated` auf `VideoPlayer.sln` bzw. den drei Projekten.
- Ergänzende Recherche auf nuget.org bzw. in den Projekt-Repositories je Paket: letztes Veröffentlichungsdatum, Pflegestatus, offizielle Nachfolgepakete, Release Notes zu Breaking Changes.
- Risikoeinstufung je Update (vorgeschlagene Heuristik, als Annahme gekennzeichnet): Patch/Minor ohne API-Brüche und ohne bekannte Release-/CI-Fallen = niedrig; Minor mit relevanten Änderungen oder sicherheitsrelevant = mittel; Major, Pflege eingestellt ohne Drop-in-Nachfolger, bekannte Breaking Changes oder Prerelease-Sprünge = hoch (nur dokumentieren).
- Umsetzung der unbedenklichen Updates durch Anpassung der `Version`-Attribute in den `.csproj`-Dateien; anschließend `dotnet restore` und Verifikation gemäß Definition of Done (`AGENTS.md` §7): `dotnet build VideoPlayer.sln` in Debug **und** Release sowie volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`.
- Ein PR je Prüflauf (nicht je Paket), mit strukturierter Tabelle aller geprüften Pakete und der Risikobewertung im Body; risikoreiche Empfehlungen zusätzlich als Folge-Issue, falls der PR-Body allein nicht ausreicht.
- Abhängigkeiten zu bestehenden Komponenten: keine fachlichen; relevante Prozess-Constraints sind `AGENTS.md` §7 (Release-Build-Verhalten, keine ungeprüften NuGet-Hauptversionen) und der Staging-Workflow (PR zielt auf den Task-Branch, Promotion erfolgt über `staging`).

### Konfiguration

Keine Konfigurierbarkeit gefordert. Paketversionen stehen deklarativ in den `.csproj`-Dateien; der Prüfintervall ist bereits fest im Workflow `review-nuget-weekly.yml` verdrahtet und nicht Teil dieser Anforderung.

### Offene Fragen

- **Risikoschwelle „niedrig bis mittel":** Die Anforderung definiert die Kriterien nicht. Annahme: oben skizzierte Heuristik (Patch/Minor ohne API-Bruch = umsetzbar; Major und Pakete mit bekannten Breaking Changes = nur dokumentieren). Abweichende Schwellen mit dem Anwender abstimmen, falls gewünscht.
- **Prerelease-Pakete:** `msTools.Backup` (1.1.0-RC.4) und `msTools.Updater` (0.11.0-rc.6) sind interne Pakete aus dem lokalen Feed; `xunit.v3` ist ein Prerelease-nahes Ökosystem. Annahme: Updates nur, wenn eine stabilere bzw. neuere Version verfügbar ist und im Feed/einer Quelle bereitliegt; sonst dokumentieren.
- **Folge-Issue vs. PR-Body:** Die Anforderung erlaubt beides („im PR-Body bzw. als eigenes Folge-Issue"). Annahme: PR-Body genügt für reine Verschiebungen; ein Folge-Issue wird nur angelegt, wenn ein risikoreiches Update eigenständig nachverfolgt werden soll (z. B. Major-Upgrade mit Migrationsaufwand).
- **Pakete ohne gepflegten Nachfolger:** Falls ein Paket als veraltet/eingestellt erkannt wird (Kandidat zur Prüfung: `Makaretu.Dns.Multicast.New`, selbst bereits ein Fork-Nachfolger), aber kein Drop-in-Ersatz existiert — nur dokumentieren, oder Ersatzimplementierung als Folge-Issue anregen? Annahme: dokumentieren + Folge-Issue.
- **Transitive Schwachstellen:** Falls nur transitive Pakete betroffen sind, ist unklar, ob ein direkter `PackageReference`-Pin als Fix gewünscht ist. Annahme: ja, wenn ein kompatibles Update der direkten Referenz nicht ausreicht — sonst nur dokumentieren.
