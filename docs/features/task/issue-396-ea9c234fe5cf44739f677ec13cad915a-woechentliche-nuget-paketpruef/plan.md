# Umsetzungsplan: Wöchentliche NuGet-Paketprüfung (2026-W49, Issue #396)

## Übersicht

Wiederkehrender Wartungslauf über alle NuGet-Abhängigkeiten der `VideoPlayer.sln`:
Analyse aller 40 direkten `PackageReference`-Einträge (plus sicherheitsrelevanter
transitiver Pakete) auf Updates, Schwachstellen, Veraltung und Nachfolgepakete;
dokumentierte Risikobewertung je Paket; Umsetzung der als niedrig bis mittel
eingestuften Updates durch Anpassung der `Version`-Attribute in vier `.csproj`-Dateien;
Verifikation über Debug- und Release-Build sowie die volle Testsuite; ein PR mit
strukturierter Ergebnistabelle und ggf. Folge-Issue für risikoreiche Empfehlungen.
Keine fachliche Funktionsänderung, keine neuen Klassen, keine Migrationen, keine
UI-Änderungen.

## Scope-Klärung

Verbindliche fachliche Abgrenzung, übernommen aus dem Abschnitt `Fachlicher Scope`
der `requirement.md`:

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Ein „Paketprüflauf" für Kalenderwoche 2026-W49: alle direkten Paketreferenzen in `VideoWebPlayer.csproj` (21), `VideoWebPlayer.Client.csproj` (3), `VideoWebPlayer.Tests.csproj` (13) und `tools/MarkdownLinkCheck.Tests.csproj` (3) sowie transitive Pakete, soweit für Schwachstellen-/Veraltungsprüfung relevant (via `dotnet list package --include-transitive`) |
| Auslösende Ereignisse | Automatisch erzeugtes Issue #396 (Label `automated-review-nuget`, Workflow `review-nuget-weekly.yml`, wöchentlich Mo 05:00 UTC); Bearbeitung startet den Lauf — keine Nutzeraktion in der Anwendung |
| Erwartete Wirkung | (1) PR auf dem Task-Branch mit allen als niedrig/mittel eingestuften Updates (geänderte `Version`-Attribute); (2) je Paket dokumentierte Analyse im PR-Body: aktuelle vs. neueste Version, Update-Typ, Security-Relevanz, Pflegestatus, Nachfolger, Breaking Changes, Risikobewertung mit Begründung; (3) risikoreiche/aufgeschobene Empfehlungen dokumentiert im PR-Body und/oder als Folge-Issue |
| Umgang mit fehlenden Objekten | Folge-Issue für risikoreiche Empfehlungen: bei Bedarf **erzeugen** (kein festes Folge-Issue-Objekt vorhanden; Workflow unterdrückt nur doppelte Prüf-Issues). Lokale `msTools.*`-Pakete: Update nur **wiederverwenden**, wenn ein neueres `.nupkg` in `lib/packages` oder auf nuget.org liegt — sonst Empfehlung nur dokumentieren. Referenzdaten (neueste Versionen, Advisory-DB, Pflegestatus): externe Voraussetzung, zur Laufzeit über nuget.org/`dotnet list package` beziehen, nicht im Repo vorhalten. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Keine Major-Version-Updates ohne vorherige Prüfung von Lizenz, Release-Build und CI-Skripten — solche Updates werden dokumentiert, nicht angewendet | Verbindliche Regel `AGENTS.md` §7; Präzedenzfall `SixLabors.ImageSharp` 4.x brach den Release-Build (Lizenzcheck-Target) | bestätigt (Festlegung in `requirement.md` bzw. `AGENTS.md` §7) |
| 2 | Keine npm-/Frontend-Pakete (`package.json`, `package-lock.json`, semantic-release) | Anforderung betrifft ausschließlich NuGet | bestätigt (Festlegung in `requirement.md`) |
| 3 | Keine Anwendungscode-Änderungen über das zum Einspielen unbedenklicher Updates Nötige hinaus; keine EF-Migrationen, keine UI-Änderungen, keine neuen Testklassen | Wartungslauf ohne fachliche Funktionsänderung | bestätigt (Festlegung in `requirement.md`) |
| 4 | Keine Einrichtung von Dependabot/Renovate; keine Änderung der Workflows `review-nuget-weekly.yml` und `security-scan.yml` | Workflow-Änderungen sind nicht Teil der Anforderung; Workflows nur prüfender Kontext bei Major-Updates | bestätigt (Festlegung in `requirement.md`) |
| 5 | Pakete ohne anstehendes Update und ohne Auffälligkeit werden nur im Ergebnisbericht gelistet, nicht verändert | Anforderung: nur Empfehlungen umsetzen/dokumentieren | bestätigt (Festlegung in `requirement.md`) |
| 6 | Der kalenderabhängige preexisting Testfehlschlag `ProgramRuleServiceTests_GenreMaterial.GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel` wird **nicht** in diesem Lauf behoben | Nachweis als preexisting in `inventory/tests.md` (nur 01.12.–26.12. reproduzierbar); Behebung ist eigene fachliche Aufgabe, kein Paketthema; §7 verbietet Abschwächen, eine inhaltliche Korrektur gehört in einen separaten Vorgang | bestätigt (Anwender, 2026-12-01) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| Versionsverwaltung | Versionsnummern weiterhin direkt in den `Version`-Attributen der `.csproj`-Dateien pflegen — keine Einführung von `Directory.Packages.props` (Central Package Management) | Inventory: keine zentrale Versionsverwaltung vorhanden; deren Einführung wäre ein Strukturumbau jenseits des Scope („keine Extras") |
| Update-Batching | Ein PR je Prüflauf mit allen unbedenklichen Updates, nicht ein PR je Paket | Festlegung in `requirement.md`; ein gemeinsamer Build-/Testlauf deckt Wechselwirkungen ab |
| Prüf-Werkzeug | SDK-Bordmittel (`dotnet list package --outdated/--vulnerable --include-transitive/--deprecated` auf `VideoPlayer.sln`) + ergänzende nuget.org-/Repo-Recherche je Paket | Festlegung in `requirement.md`; identisch zum bereits produktiven CI-Mechanismus (Composite-Action `security-scan`), keine neue Tool-Abhängigkeit |
| Versionsgleichheit `SkiaSharp`/`SkiaSharp.NativeAssets.Linux.NoDependencies` | Beide Pakete nur gemeinsam auf dieselbe Version heben | Inventory dokumentiert die Zwangskopplung; einseitiges Update erzeugt Laufzeitrisiko in den Linux-Publish-Artefakten |
| Ergebnisdokumentation | Strukturierte Pakettabelle (Paket, alt, neu, Update-Typ, Advisory, Pflegestatus, Risikostufe, Aktion) im PR-Body; gleiche Tabelle zusätzlich als `docs/features/task/issue-396-.../ergebnis.md` bzw. im finalen Bericht, damit sie den PR überlebt | PR-Bodies sind schwer durchsuchbar; Anforderung verlangt „Prüfdokumentation" neben dem PR |

## Programmabläufe

### Ablauf 1: Paketinventur und Update-Ermittlung

1. `dotnet restore VideoPlayer.sln` ausführen (Baseline sicherstellen; lokal Feed `lib/packages` laut `NuGet.config` einbeziehen).
2. `dotnet list VideoPlayer.sln package --outdated` ausführen → Liste aller Pakete mit verfügbarem Update (aktuelle vs. neueste stabile Version).
3. `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` ausführen → alle Pakete mit bekannten Advisories inkl. Transitiver (identisch zum CI-Security-Scan-Gate).
4. `dotnet list VideoPlayer.sln package --deprecated` ausführen → veraltete/eingestellte Pakete und ggf. vom Autor benannte Nachfolger.
5. `lib/packages/` auf neuere `msTools.*`-`.nupkg` prüfen (lokale Pakete erscheinen nicht in `--outdated`).
6. Ergebnislisten zusammenführen; jedes der 40 direkten Pakete bekommt einen Eintrag in der Ergebnistabelle.

Beteiligte Artefakte: `VideoPlayer.sln`, die vier `.csproj` mit Paketen, `NuGet.config`, `lib/packages/`.

### Ablauf 2: Recherche und Risikobewertung je Paket

1. Je Paket mit Update-Befund oder Auffälligkeit: Recherche auf nuget.org bzw. im Projekt-Repository — letztes Veröffentlichungsdatum, Pflegestatus, offizielles Nachfolgepaket, Release Notes/Changelog auf Breaking Changes.
2. Risikoeinstufung nach Heuristik (verbindlich vorbehaltlich Offener Punkt 1):
   - **niedrig:** Patch-/Minor-Update ohne dokumentierte API-Brüche, ohne bekannte Release-/CI-Fallen.
   - **mittel:** Minor mit relevanten Änderungen oder sicherheitsrelevantes Update (Advisory-Fix), weiterhin ohne Breaking Changes.
   - **hoch:** Major-Update, Pflege eingestellt ohne Drop-in-Nachfolger, dokumentierte Breaking Changes, Prerelease-Sprung ohne stabile Zielversion → nur dokumentieren, nicht anwenden.
3. Zusatzprüfung bei jedem Major-Kandidaten (auch wenn nur dokumentiert): Lizenz, Release-Build-Verhalten, Betroffenheit der CI-Skripte (`staging-ci.yml`, `pr-staging-ci.yml`, `release.yml`, Composite-Action `build-and-package`) — Pflicht gemäß `AGENTS.md` §7.
4. Kopplungsregel anwenden: `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies` nur gemeinsam; `Microsoft.EntityFrameworkCore.*`- und `Microsoft.AspNetCore.*`/`Microsoft.Extensions.*`-Pakete derselben 10.0.x-Linie konsistent heben (geteilte Servicelinie, Mischversionen vermeiden).
5. Bei Advisory auf rein transitivem Paket: prüfen, ob ein Update der direkten Referenz das transitive Paket auf eine gepatchte Version hebt; falls nicht ausreichend → direkten `PackageReference`-Pin als Fix (siehe Offener Punkt 5).

Beteiligte Artefakte: Ergebnistabelle, `.github/workflows/*` (nur lesend), `nuget.org`, Projekt-Repos der Pakete.

### Ablauf 3: Umsetzung der unbedenklichen Updates

1. In den betroffenen `.csproj`-Dateien die `Version`-Attribute der als niedrig/mittel eingestuften Pakete anheben (nur `VideoWebPlayer.csproj`, `VideoWebPlayer.Client.csproj`, `VideoWebPlayer.Tests.csproj`, `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`).
2. `dotnet restore VideoPlayer.sln` — muss fehlerfrei laufen (insbesondere darf kein Paket nur in einer Version existieren, die der lokale Feed nicht liefert; `msTools.*` bleiben unverändert, sofern kein neueres `.nupkg` vorliegt).
3. `dotnet build VideoPlayer.sln` (Debug) — 0 Fehler.
4. `dotnet build VideoPlayer.sln -c Release` — 0 Fehler (Release unterscheidet sich: Präzedenzfall ImageSharp-Lizenzcheck brach nur Release).
5. Volle Testsuite: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` — Erwartung: grün bis auf den dokumentierten preexisting Kalender-Fehlschlag (2577/2578-Baseline aus `inventory/tests.md`); zusätzlich `dotnet test tools/MarkdownLinkCheck.Tests` (6 Tests).
6. Bei neuem Fehlschlag, der paketbedingt ist: betroffenes Paket auf die letzte funktionierende Version zurücksetzen und in der Ergebnistabelle als „zurückgestuft/dokumentiert" führen — kein Test wird abgeschwächt oder deaktiviert (`AGENTS.md` §7).
7. Erneuter Lauf `dotnet list package --vulnerable --include-transitive` als Abnahme, dass kein Advisory-Befund zurückbleibt bzw. verbleibende Befunde dokumentiert sind (CI-Gate würde sonst rot).

Beteiligte Artefakte: vier `.csproj`-Dateien, `VideoPlayer.sln`.

### Ablauf 4: Dokumentation, PR und Folge-Issue

1. Ergebnistabelle vervollständigen: je Paket aktuelle/neueste Version, Update-Typ, Security-Relevanz, Pflegestatus, Nachfolger, Breaking-Change-Hinweis, Risikostufe, durchgeführte Aktion (aktualisiert/dokumentiert/kein Befund).
2. PR auf dem Task-Branch erstellen: Tabelle in den Body; risikoreiche Empfehlungen mit Begründung und empfohlenem Vorgehen auflisten; Commit-Messages deutsch mit Closing-Keyword `Closes #396`.
3. Falls risikoreiche Empfehlung eigenständig nachverfolgt werden soll (Kriterium siehe Offener Punkt 3): Folge-Issue über `gh issue create` anlegen (Anforderung erlaubt beides).
4. PR-Checks beobachten mit Fail-fast (`gh pr checks --watch --fail-fast` bzw. polling auf `fail`) — insbesondere Gate 2 Security scan und der statische Analyse-Build mit `TreatWarningsAsErrors`.

Beteiligte Artefakte: PR, `gh`-CLI, ggf. neues Issue.

## Neue Klassen

Keine.

## Änderungen an bestehenden Klassen

Keine C#-Klassenänderungen. Geänderte Artefakte sind ausschließlich Projektdateien:

### `VideoWebPlayer/VideoWebPlayer.csproj` (Projektdatei)

- **Geänderte Attribute:** `Version` bei den per Ablauf 2 als niedrig/mittel eingestuften `PackageReference`-Einträgen — Kandidaten gemäß Inventory: `Microsoft.AspNetCore.*`/`Microsoft.EntityFrameworkCore.*` (10.0.15), `Makaretu.Dns.Multicast.New`, `Nito.AsyncEx`, `QRCoder`, `Serilog.*`, `SharpCompress`, `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies` (versionsgleich), `SQLitePCLRaw.lib.e_sqlite3`, `SSH.NET`, `System.IdentityModel.Tokens.Jwt`; `msTools.Backup`/`msTools.Updater` nur bei vorliegendem neuem `.nupkg`.

### `VideoWebPlayer.Client/VideoWebPlayer.Client.csproj` (Projektdatei)

- **Geänderte Attribute:** `Version` bei `Microsoft.Extensions.Configuration.Abstractions`, `Microsoft.Extensions.Http`, `Microsoft.Extensions.Logging.Abstractions` (10.0.15) — konsistent zur Server-Servicelinie.

### `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Projektdatei)

- **Geänderte Attribute:** `Version` bei als niedrig/mittel eingestuften Testabhängigkeiten (`bunit`, `coverlet.collector`, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.Extensions.Logging.Abstractions`, `Microsoft.NET.Test.Sdk`, `Microsoft.Playwright`, `Moq`, `SQLitePCLRaw.lib.e_sqlite3`, `xunit.runner.visualstudio`, `xunit.v3`, `msTools.Updater` analog Server).
- **Sonderprüfung `Microsoft.Playwright`:** Update nur, wenn das lokal installierte Browser-Bundle (chromium-1255 für 1.65.1) kompatibel bleibt oder die Installation erneut läuft — sonst dokumentieren.

### `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` (Projektdatei)

- **Geänderte Attribute:** `Version` bei `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio`, `xunit.v3` — versionsgleich zur Haupt-Testsuite halten.

## Datenbankmigrationen

Keine.

## Validierungsregeln

Keine. (Es werden keine neuen oder geänderten Eingaben verarbeitet; Paketversionen sind deklarativ und werden vom NuGet-Restore validiert.)

## Konfigurationsänderungen

Keine. (`NuGet.config` bleibt unverändert; nur bei einem neuen `msTools.*`-Paket käme ein `.nupkg` in `lib/packages` hinzu — aktuell kein Befund, der das erfordert.)

## Seiteneffekte und Risiken

- **Release-Build-Verhalten:** Pakete können Debug-Builds passieren lassen und Release/Publish brechen (Präzedenzfall `SixLabors.ImageSharp` 4.x Lizenzcheck-Target, der `dotnet publish -c Release` hart scheitern ließ). Deshalb Pflicht-Verifikation Debug **und** Release; `dotnet publish` der `build-and-package`-Action fällt erst auf `staging` an — lokaler Release-Build ist die lokale Annäherung.
- **SkiaSharp-Kopplung:** `SkiaSharp` und `SkiaSharp.NativeAssets.Linux.NoDependencies` müssen versionsgleich bleiben; SkiaSharp wird breit in Bildgenerierung/-validierung genutzt (~20 Verwendungsstellen inkl. Tests) — ein Major-Sprung ist hochriskant.
- **SDK-Diskrepanz:** lokal SDK 11.0.100, CI 10.0.x (kein `global.json`) — `dotnet list package`-Ausgaben und NuGet-Audit-Verhalten können geringfügig abweichen; ein lokal grüner Stand garantiert nicht zwingend identische CI-Auflösung. Gegenmaßnahme: PR-Checks früh beobachten.
- **Security-Scan-Gate:** die Composite-Action grept das `dotnet list package --vulnerable`-Log; jeder verbleibende Advisory-Befund macht `static-checks` im PR rot — Updates dürfen keine neuen Advisories einführen und bestehende müssen entweder gefixt oder als Befund dokumentiert werden.
- **`msTools.Updater`-Transitive:** deklariert `Microsoft.Extensions.* 10.0.7`/`System.Management 10.0.11`; direkte Referenzen auf 10.0.15 übersteuern die Extensions bereits — ein Advisory auf `System.Management` ließe sich nur per direktem Pin beheben (siehe Offener Punkt 5).
- **Kalenderabhängiger Test:** der bekannte Fehlschlag (nur 01.12.–26.12.) liegt im Verifikationsfenster — er darf nicht als paketbedingt fehlinterpretiert werden und umgekehrt dürfen echte neue Fehlschläge nicht als „preexisting" abgetan werden; Abgleich strikt gegen die Baseline-Liste aus `inventory/tests.md`.
- **Playwright-Flakiness:** einzelne E2E-Tests flackern unter Last; einmaliger Ausfall wird einzeln wiederholt und ehrlich berichtet (`AGENTS.md` §7).
- **Test-Updates:** Updates von `xunit.v3`/`Microsoft.NET.Test.Sdk`/`bunit` wirken auf die gesamte Suite; ein brechender Test-Runner ist schwerer zu diagnostizieren als ein brechendes Feature — deshalb Testsuite erst nach allen Testpaket-Updates komplett laufen lassen.
- **`Git-Hooks`:** `csproj-xmldoc-check.py` kann bei `.csproj`-Änderungen greifen — bei Hook-Fehlern prüfen, nicht umgehen.

## Umsetzungsreihenfolge

1. **Paketinventur durchführen (Ablauf 1)**
   - Voraussetzungen: SDK ≥ 10 installiert (vorhanden: 10.0.404, 11.0.100), nuget.org erreichbar (geprüft), `dotnet restore` funktionsfähig (geprüft) — keine weiteren.
   - Beschreibung: `dotnet restore` + `dotnet list package --outdated/--vulnerable --include-transitive/--deprecated` auf `VideoPlayer.sln`; `lib/packages/` auf neuere `msTools.*` prüfen; Rohlisten sichern (Ergebnistabelle initialisieren).

2. **Recherche und Risikobewertung (Ablauf 2)**
   - Voraussetzungen: Schritt 1 abgeschlossen (Befundliste); Netz-Zugriff auf nuget.org/Paket-Repos.
   - Beschreibung: Je Befund Pflegestatus, Nachfolger und Breaking Changes recherchieren; Risikostufe vergeben; Major-Kandidaten gemäß §7 auf Lizenz/Release-Build/CI-Auswirkung prüfen; Kopplungsregeln (SkiaSharp, 10.0.x-Linie) anwenden; Ergebnis: je Paket verbindliche Aktion (aktualisieren/dokumentiert/kein Befund).

3. **Unbedenkliche Updates in `.csproj` anheben (Ablauf 3, Schritte 1–2)**
   - Voraussetzungen: Schritt 2 abgeschlossen; Liste der freigegebenen Updates.
   - Beschreibung: `Version`-Attribute anpassen, `dotnet restore VideoPlayer.sln` erfolgreich.

4. **Build-Verifikation Debug + Release (Ablauf 3, Schritte 3–4)**
   - Voraussetzungen: Schritt 3 erfolgreich.
   - Beschreibung: `dotnet build VideoPlayer.sln` (Debug) und `-c Release`; bei Fehler betroffenes Paket zurückstufen.

5. **Volle Testsuite + Vulnerability-Re-Scan (Ablauf 3, Schritte 5–7)**
   - Voraussetzungen: Schritt 4 erfolgreich; Playwright-Browser lokal vorhanden (chromium-1255 installiert).
   - Beschreibung: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (beide Lanes mindestens die blockierende reguläre Lane), `dotnet test tools/MarkdownLinkCheck.Tests`; Ergebnis gegen Baseline `inventory/tests.md` abgleichen (genau 1 bekannter Kalender-Fehlschlag zulässig); erneuter `--vulnerable --include-transitive`-Lauf.

6. **Ergebnistabelle + PR erstellen (Ablauf 4, Schritte 1–2)**
   - Voraussetzungen: Schritte 1–5 abgeschlossen; `gh`-CLI authentifiziert.
   - Beschreibung: Tabelle in PR-Body, deutsche Commit-Messages mit `Closes #396`, PR auf Task-Branch.

7. **Folge-Issue für risikoreiche Empfehlungen (Ablauf 4, Schritt 3)**
   - Voraussetzungen: Schritt 2 abgeschlossen (Liste risikoreicher Befunde); Entscheidung zu Offenem Punkt 3.
   - Beschreibung: Bei nachverfolgenswerten risikoreichen Empfehlungen `gh issue create` mit Paket, Version, Risikobegründung, empfohlenem Vorgehen; im PR verlinken.

8. **PR-Checks überwachen und Abschluss (Ablauf 4, Schritt 4)**
   - Voraussetzungen: Schritt 6 abgeschlossen.
   - Beschreibung: `gh pr checks <nr> --watch --fail-fast`; bei `fail` sofort `gh run view --job <id> --log-failed` diagnostizieren (Fail-fast-Regel aus global_rules); besonderes Augenmerk auf Security-Scan-Gate und `TreatWarningsAsErrors`-Build; Zwischenstände dem Anwender melden.

## Tests

### Neue Tests

Keine — die Anforderung ist ein Wartungslauf ohne fachliche Änderung; Verifikation
erfolgt über die bestehende volle Testsuite (Festlegung in `requirement.md`).

### Betroffene bestehende Tests

| Test / Testklasse | Grund der Anpassung |
|-------------------|---------------------|
| Gesamte Suite (Verifikation, nicht Anpassung) | Updates an `xunit.v3`, `Microsoft.NET.Test.Sdk`, `bunit`, `Moq`, `Microsoft.Playwright`, `Microsoft.EntityFrameworkCore.*`, `Microsoft.AspNetCore.Mvc.Testing` können Laufzeitverhalten der Suite ändern — keine Anpassung geplant, aber strenger Baseline-Abgleich (2577 grün + 1 bekannter Kalender-Fehlschlag; OsInterface 431 grün + 2 Skips; MarkdownLinkCheck 6/6) |

### E2E-Tests (primärer Funktionsnachweis)

Keine E2E-Tests erforderlich. Begründung: Die Anforderung berührt keinen über UI
oder Nutzeraktion erreichbaren Ablauf — der Auslöser ist ein automatisiertes
GitHub-Issue, die Wirkung sind geänderte `Version`-Attribute und ein PR. Die
Paket-Updates selbst werden durch die bestehende Suite (inkl. der vorhandenen
Playwright-E2E-Lane) regressionsgeprüft; ein neuer Benutzerfluss entsteht nicht.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | Happy Path: Prüflauf mit umsetzbaren Updates | Bearbeitung von Issue #396 auf dem Task-Branch | Alle Pakete restored; keine fehlenden Objekte (Referenzdaten extern) | Inventur → Recherche/Risikostufe → `Version`-Attribute der niedrig/mittel eingestuften Pakete anheben → `dotnet restore` → Build Debug + Release grün → Testsuite grün (bis auf bekannten Kalender-Fehlschlag) → Vulnerability-Re-Scan sauber → PR mit Ergebnistabelle | PR auf dem Task-Branch mit aktualisierten `.csproj`-Dateien und vollständiger Pakettabelle im Body | Build-/Testlogs; PR-Checks grün inkl. Security-Scan-Gate |
| 2 | Advisory-Befund auf Paket ohne gepatchte kompatible Version | `--vulnerable --include-transitive` meldet Fund | Betroffenes Paket direkt oder transitiv referenziert | Patchbare Route suchen (direktes Update bzw. Update der direkten Referenz); bei rein transitivem Fund ohne Update-Pfad direkten Pin setzen (Offener Punkt 5) oder dokumentieren | Befund entweder behoben (PR enthält Fix) oder mit Severity/Begründung in der Ergebnistabelle dokumentiert; CI-Gate-Status bekannt | `--vulnerable`-Log im PR; ggf. Folge-Issue |
| 3 | Hochriskantes Update (Major/Breaking/Pflege eingestellt) | Recherche ergibt Major-Sprung oder eingestellte Pflege | Kandidaten u. a. `Makaretu.Dns.Multicast.New`, `SSH.NET`, `xunit.v3`-Ökosystem | §7-Pflichtprüfung (Lizenz, Release-Build, CI-Skripte) dokumentieren; Update **nicht** anwenden | Eintrag „dokumentiert, nicht angewendet" mit Begründung und empfohlenem Vorgehen in der Ergebnistabelle; ggf. Folge-Issue | Ergebnistabelle im PR-Body; ggf. Issue-Verweis |
| 4 | Neues `msTools.*`-Paket liegt nicht vor | `lib/packages/` enthält nur `msTools.Backup 1.1.0-RC.4` und `msTools.Updater 0.11.0-rc.6` | Lokale Prerelease-Pakete, keine neueren `.nupkg` | Empfehlung dokumentieren statt Update erfinden | Ergebnistabelle vermerkt „kein Update verfügbar (nur lokaler Feed)" | Ergebnistabelle |
| 5 | Kalender-Fehlschlag im Verifikationsfenster | Testlauf zwischen 01.12. und 26.12. | Preexisting Fehlschlag laut `inventory/tests.md` | Fehlschlag gegen Baseline abgleichen — exakt dieser eine Test, kein weiterer | Im Bericht ehrlich als preexisting benannt; kein Fix, kein Abschwächen | Vergleich mit `test-results-inventory-baseline.trx` |

## Offene Punkte

Alle Punkte wurden dem Anwender am 2026-12-01 vorgelegt; er hat entschieden,
jeweils den empfohlenen Vorschlag zu übernehmen (Entscheidung: „Alle Vorschläge
übernehmen"). Damit gelten die Vorschläge als verbindliche Festlegung:

| # | Offener Punkt | Empfohlener Vorschlag (vom Anwender übernommen, 2026-12-01) |
|---|---------------|----------------------|
| 1 | **Risikoschwelle „niedrig bis mittel":** Die Anforderung definiert die Kriterien nicht; die Heuristik (Patch/Minor ohne API-Bruch = umsetzbar, Major/Breaking = nur dokumentieren) ist eine Annahme. | Heuristik wie in Ablauf 2 beschrieben anwenden: Patch+Minor ohne dokumentierte Breaking Changes → umsetzen; sicherheitsrelevante Advisory-Fixes → umsetzen, sofern kompatibel (mittel); Major, eingestellte Pflege ohne Drop-in, dokumentierte Breaking Changes, Prerelease-Sprünge → nur dokumentieren (hoch). Schwelle so belassen, falls der Anwender nicht widerspricht. |
| 2 | **Prerelease-Pakete `msTools.Backup`/`msTools.Updater` und `xunit.v3`:** Umgang mit Prerelease-nahen Ökosystemen ist nicht festgelegt. | `msTools.*`: Update nur bei vorliegendem neuerem `.nupkg` in `lib/packages` (aktuell keins vorhanden → dokumentieren). `xunit.v3`: Minor/Patch-Updates innerhalb von v3 umsetzen; kein Downgrade auf xunit v2, kein Sprung auf Major 4.x-Prereleases. |
| 3 | **Kriterium Folge-Issue vs. nur PR-Body:** Die Anforderung erlaubt beides. | Folge-Issue anlegen, wenn die Empfehlung eigenständigen Arbeitsaufwand erfordert (z. B. Major-Upgrade mit Codeanpassungen, Paketersatz bei eingestellter Pflege) oder über Wochen nachverfolgt werden muss; reine „auf nächste Woche verschoben"-Verschiebungen nur im PR-Body. |
| 4 | **Veraltetes Paket ohne gepflegten Drop-in-Nachfolger (Kandidat `Makaretu.Dns.Multicast.New`):** dokumentieren vs. Ersatz als Folge-Issue. | Dokumentieren + Folge-Issue mit Befund (letztes Release-Datum, Alternativen-Recherche, geschätzter Migrationsaufwand für `MdnsAdvertiserWorker`), da ein Paketwechsel Code-Änderungen am mDNS-Worker bedeutet und außerhalb des Update-Scope liegt. |
| 5 | **Direkter Pin bei rein transitiven Schwachstellen:** Ist ein `PackageReference`-Pin als Fix gewünscht, wenn kein kompatibles Update der direkten Referenz reicht? | Ja: temporären direkten Pin auf die gepatchte Version setzen und in der Ergebnistabelle als „transitiver Pin (Folge: bei Update der Ursprungsreferenz wieder entfernen)" markieren — entspricht gängiger NuGet-Praxis und hält das Security-Gate grün. |
| 6 | **Behandlung des kalenderabhängigen Testfehlschlags:** im Verifikationsfenster (bis 26.12.) schlägt `GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel` preexisting fehl — nur dokumentieren oder als Folge-Issue erfassen? | Im PR-Body als preexisting dokumentieren (Baseline-Nachweis liegt vor) und ein Folge-Issue zur inhaltlichen Korrektur des Tests vorschlagen, da der Test kalenderbedingt falsch ist — Behebung außerhalb dieses Laufs (siehe Scope-Ausschluss 6). |
