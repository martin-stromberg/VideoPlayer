# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

Grund: Der Plan stellt die übergangsweise .NET-10-Laufzeit an allen 9 Setup-Stellen über die Eingabe
`dotnet-runtime: '10.0.x'` von `actions/setup-dotnet@v6` bereit. Diese Eingabe gibt es in `@v6` nicht. Die
Aussage im Plan („laut README/`action.yml` … vorhanden“) trifft nur auf den Branch `main` der Aktion zu, nicht auf
den Tag, den die Workflows verwenden. Damit ist eine zentrale Designentscheidung so nicht umsetzbar, und der
geplante Nachweis P8 würde das nicht bemerken. Belege stehen unter „Fehlende oder unvollständige Planbestandteile“.

Prüfbasis: Die `requirement.md` des Schritts hat keinen eigenen Abschnitt „Akzeptanzkriterien“. Geprüft wurde
deshalb gegen die Abnahmekriterien von Schritt 1 in
`docs/projects/task/issue-398-…-net-11-migration-microsoft-pak/project-plan.md` (Zeilen 74–88), auf die
`requirement.md` aufbaut, und gegen die Muss-Vorgaben aus `requirement.md` (Fachlicher Scope,
Implementierungsansatz, Offene Fragen).

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| AK1: Build der Solution in Debug und Release ist mit dem festgelegten SDK fehlerfrei | Umsetzungsschritte 2 (`global.json`) und 6 | P0.2 (`NETCoreSdkVersion` = 11.0.101), P6.1 und P6.2 | Abgedeckt |
| AK2: Volle Testsuite grün; die drei bekannt instabilen Tests werden einzeln mehrfach wiederholt und genannt, nichts wird abgeschwächt | Umsetzungsschritt 6, Seiteneffekte „Instabile Tests“, Scope-Ausschluss 10 | P6.3 (ungefiltert), P6.4 (MarkdownLinkCheck.Tests), P3.4 (Retry-Skript, Einzelwiederholung) | Abgedeckt |
| AK3: CI-äquivalenter Lauf (Pflicht-Jobs der PR-CI und Publish der Build-Aktion) fehlerfrei; Befehle, Exit-Codes und Ergebnisse im Bericht | Umsetzungsschritt 6, Testplan P1–P5 in verbindlicher Reihenfolge mit eigenem Restore je Abschnitt | P1 (Gate 1–3), P2 (Testbuild, reguläre Tests, ReportGenerator, 70-%-Schwelle), P3 (Playwright, OsInterface), P4 (Release-Gate), P5 (Publish win-x64/linux-x64) | Abgedeckt. Gate 2 ist bewusst als vorbestehender Befund abweichend bewertet (Offener Punkt 1). Die Entscheidung ist plausibel und jetzt belegt, siehe Hinweis 1. |
| AK4: Verfügbarkeit der gewählten SDK-Version in der Setup-Aktion der CI ist belegt | Designentscheidung „`global.json` – Version“ (Release-Index, Stand 2026-12-12), Umsetzungsschritt 1 (Release-Index erneut abrufen, README/`action.yml` von Tag `v6` prüfen) | Beleg (URL, Werte, Datum) im Abnahmebericht | Abgedeckt für die SDK-Linie `11.0.x`. Zur Laufzeiteingabe siehe AK5. |
| AK5: Alle Workflow-Dateien sind syntaktisch gültig. Jede SDK-Einrichtung stellt die 11er-Linie bereit, gebaut wird nur mit ihr. Eine 10er-Linie dient nur der .NET-10-Laufzeit für Tests und Pakete | Umsetzungsschritte 2 und 3, Designentscheidungen „CI-SDK-Auswahl“ und „Übergangsweise .NET-10-Laufzeit“ (`dotnet-runtime: '10.0.x'`) | P8 (PyYAML-Parsing, Struktur-Skript, `git grep`, Diff), P0 | **Lücke:** `dotnet-runtime` ist in `actions/setup-dotnet@v6` keine gültige Eingabe. GitHub ignoriert sie dann mit einer Warnung, und die 10er-Laufzeit (insbesondere `Microsoft.AspNetCore.App` für `WebApplicationFactory`-Tests) wird nicht installiert. P8 prüft nur, ob der Schlüssel im YAML steht, und wäre trotzdem grün. |
| AK6: Neue Analysator- und NuGet-Audit-Befunde, die die statische Analyse brechen, sind behoben, die übrigen benannt; Ausnahmeliste unverändert | Umsetzungsschritt 0 (Vorher-Lauf mit Warnungsliste nach Code), Schritt 6 (Behebung im Code in eigenen Commits, keine Unterdrückung), Scope-Ausschluss 4 | P1.2 (Gate 1), P1.4 (Gate 3 mit Vergleich der Warnungsliste), P8.3 (`WarningsNotAsErrors` byteidentisch) | Abgedeckt (siehe Hinweis 4 zur ausdrücklichen Nennung der übrigen Befunde) |
| AK7: Entwicklerdokumentation und Release Notes nennen das .NET-11-SDK | Umsetzungsschritte 4 und 5 (`pre-push:56`, `action.yml:3`, `README.md:56`, `GUIDE_Installation.md:6/12`, EN- und DE-Eintrag in den Release Notes) | P7.1, P7.2 (`git grep "NET 10 SDK"`), P9, Szenarien 7 und 8 | Abgedeckt (siehe Hinweis 2 zu `GUIDE_Installation.md:17`) |
| Req.: `global.json` erzeugen; Patchversion und Rollforward-Regel festlegen (Offene Frage 1) | Designentscheidungen (`11.0.101`, `latestFeature`, `allowPrerelease: false`), Umsetzungsschritt 2 | P0.1–P0.5 (Auswahl, Gültigkeit, Gegenproben gegen Ausweichen unter die Mindestversion und über die Hauptversion) | Abgedeckt |
| Req.: .NET-10-Laufzeit in CI zusätzlich bereitstellen, als Übergang gekennzeichnet (Offene Frage 2) | Designentscheidung `dotnet-runtime: '10.0.x'` mit YAML-Kommentar | P8 | **Lücke:** Die Eingabe gibt es in `@v6` nicht (siehe AK5). Die Rückfalloption steht nur als ein Satz unter „Seiteneffekte und Risiken“ und ist nicht ausgeplant. |
| Req.: Ein neben dem 11er-SDK installiertes 10er-SDK darf nicht zum Bauen führen, „lokal zu belegen“ | Der Plan erklärt den Punkt für hinfällig, weil kein 10er-SDK installiert werde („Anforderungsfrage 2 entfällt dadurch“) | P0.4 und P0.5 nur indirekt (Festlegung ohne passendes SDK) | **Lücke:** Die Annahme fällt mit dem Befund zu AK5 weg. Bei der Rückfalloption (`dotnet-version` mit `11.0.x` und `10.0.x`) wird ein 10er-SDK installiert. Dafür fehlt ein Szenario und ein Nachweis für den Fall, dass beide SDKs nebeneinander installiert sind. |
| Req.: Entwickler erhalten bei fehlendem SDK den Hinweis auf .NET 11 | Hook-Meldung `pre-push:56`, README, Installationsleitfaden; harter Abbruch durch `global.json` mit eigener Meldung von `dotnet` | P0.4 (Meldung „A compatible .NET SDK was not found“), P7.1, P7.2, Szenario 7 | Abgedeckt |
| Req.: Keine Änderung für Anwender und Auslieferung (Badge, Laufzeitangaben, `INSTALL_Server.md`) | Scope-Ausschluss 6, Seiteneffekte „Self-contained Publish“ | P5.3 (gebündelte Laufzeit 10.0.x aus `runtimeconfig.json`/`deps.json`), Szenario 7 (Badge unverändert), Diff | Abgedeckt |
| Req.: Workflows ohne eigene SDK-Einrichtung auf hart codierte .NET-10-Angaben prüfen (Offene Frage 6) | Scope-Ausschluss 8, Querschnittsliste | P7.2, P8.2 (`git grep`) | Abgedeckt |
| Req.: Publish-Befehle, Gate 1, Gate 2, ReportGenerator 5.5.11 und `playwright.ps1 install` mit dem neuen SDK lokal prüfen; Abweichungen unter Windows nennen (Offene Frage 4) | Testplan P1–P5, Gesamterfolg (Liste der Abweichungen) | P1.2, P1.3, P2.4, P2.5, P3.3, P5.1–P5.3 | Abgedeckt |
| Req.: Pre-Push-Hook nur Text, keine Versionsprüfung (Offene Frage 5) | Scope-Ausschluss 7, Umsetzungsschritt 4 (Dateimodus `100755` bleibt erhalten) | P7.1 | Abgedeckt |
| Req.: Ausnahmeliste unverändert (Offene Frage 3), keine pauschale Unterdrückung, kein TFM- oder Paketwechsel | Scope-Ausschlüsse 1, 2 und 4, Querschnittsliste (Projektdateien unverändert) | P8.3, Diff | Abgedeckt |
| Req.: `docs/help/` nur prüfen | Umsetzungsschritt 4 | P9.2 | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

- [ ] **AK5 / Laufzeitbereitstellung:** P8 prüft nur, ob `dotnet-runtime: '10.0.x'` im YAML steht. Es fehlt eine Prüfung,
  dass jeder Schlüssel unter `with:` eine gültige Eingabe **der referenzierten Aktionsversion** ist (Abgleich mit der
  Eingabeliste von `actions/setup-dotnet` am Tag `v6`, nicht `main`). Sonst ergibt ein von GitHub ignorierter
  Schlüssel einen falsch-positiven Nachweis. Gleiches gilt für den gewählten Ersatzmechanismus: Es muss belegt sein,
  dass er `Microsoft.NETCore.App` **und** `Microsoft.AspNetCore.App` 10.0.x bereitstellt (Doku des verwendeten Tags).
- [ ] **Req. „10er-SDK installiert, aber nicht genutzt – lokal zu belegen“:** Wird die Laufzeit über die Rückfalloption
  bereitgestellt (zusätzlicher Eintrag `10.0.x` unter `dotnet-version`, laut Projektplan Schritt 1 ausdrücklich
  zulässig), fehlt ein Akzeptanzszenario samt Nachweis, dass bei nebeneinander installiertem 10er- und 11er-SDK über
  `global.json` das 11er gewählt wird. Möglich ist ein direkter Nachweis (z. B. temporäres `DOTNET_ROOT` mit beiden
  SDKs; das Herunterladen schließt der Plan bisher aus) oder eine ausdrücklich im Plan festgehaltene Begründung, warum
  P0.4 und P0.5 als indirekter Beleg ausreichen.
- [ ] **Validierungsregel und P8.1/P8.2:** Die Erwartungen „`10.0.x` kommt in `.github/` nirgends als `dotnet-version`
  vor“ und „`git grep 10.0.x` → nur `dotnet-runtime`-Zeilen“ müssen an den tatsächlich gewählten Mechanismus angepasst
  werden. Mit der Rückfalloption würden sie sonst grundlos fehlschlagen.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Benutzeroberfläche, Dialoge, APIs der Anwendung | Keiner neu oder angepasst | Nicht erforderlich: Die Anforderung ändert weder Anwendungscode noch UI noch API. Die Begründung im Plan (Abschnitt „E2E-Tests“) ist nachvollziehbar. |
| Bestehende E2E-Tests als Regressionsnachweis unter dem 11er-SDK | P4 (`Category!=OsInterface`, enthält E2E), P3 (OsInterface), P6.3 (volle Suite) | Abgedeckt (Regression) |
| Entwicklerfluss lokaler Build und Test im Repository (SDK-Auswahl über `global.json`) | P0, P6 (Ende-zu-Ende-Ersatznachweis über echte `dotnet`-Aufrufe) | Nicht erforderlich als UI-E2E. Ersatznachweis ist geplant. |
| Entwicklerfluss `git commit` (pre-commit: SecretScan, MarkdownLinkCheck mit `global.json`) | P7.3, echter Commit (`core.hooksPath=.githooks` ist gesetzt, geprüft) | Nicht erforderlich als UI-E2E. Ersatznachweis ist geplant. |
| Entwicklerfluss `git push` (pre-push, Abdeckungstest) | P7.1 (Syntax und Dateimodus), Testbefehl über P2 und P3 abgedeckt | Nicht erforderlich als UI-E2E. Ersatznachweis ist geplant. |
| CI-Abläufe (PR-CI, Staging-CI, Release, Sicherheitsprüfung) | Lokale Nachstellung P1–P5 und P8; echte Linux-CI vom Anwender ausgeschlossen (Scope-Ausschluss 5) | Nicht erforderlich als UI-E2E. Ersatznachweis ist geplant. Für die Laufzeitbereitstellung ist er lückenhaft, siehe oben. |

## Fehlende oder unvollständige Planbestandteile

- [ ] **Bereitstellung der .NET-10-Laufzeit ist mit `actions/setup-dotnet@v6` so nicht umsetzbar.** Belege (abgerufen am
  2026-12-12 über `gh api`):
  - `repos/actions/setup-dotnet/contents/action.yml?ref=v6`: Die Eingaben sind `dotnet-version`, `dotnet-quality`,
    `dotnet-channel`, `skip-lts-prepass`, `global-json-file`, `source-url`, `owner`, `config-file`, `cache`,
    `cache-dependency-path`, `workloads`, `architecture` und `check-latest`. **`dotnet-runtime` gehört nicht dazu.**
  - `v6` ist identisch mit `v6.1.0` (veröffentlicht 2026-11-03). `dotnet-runtime` kam erst mit Commit `84bc3a3`
    („Add support for installing .NET runtimes alongside SDKs (#806)“, 2026-11-20) auf `main`. Laut
    `compare/v6...84bc3a3` liegt dieser Commit 1 Commit vor `v6` (`ahead_by=1`) und ist in keinem Release-Tag enthalten.
  - Davon betroffen und anzupassen: Übersicht; Scope-Klärung („Umgang mit fehlenden Objekten“: `dotnet-runtime: '10.0.x'`
    in jeder Setup-Stelle); die Designentscheidungen „Übergangsweise .NET-10-Laufzeit“ (inkl. „Anforderungsfrage 2
    entfällt“) und „Umfang der Laufzeitbereitstellung“; Programmablauf „CI-Job“, Schritt 2; Konfigurationsänderungen
    (Zeile `dotnet-runtime`); Validierungsregeln; die Begründungen „dito“ der 9 Setup-Stellen in der Querschnittsliste;
    Inhalt der Release Notes („nur übergangsweise die .NET-10-Laufzeit“); Akzeptanzszenario 5 („nur die
    10er-Laufzeit“); Umsetzungsschritt 3; Umsetzungsschritt 7 und die Handover-Notiz für Schritt 2 (was dort zu
    entfernen ist).
  - Nötig ist eine Entscheidung für einen in `@v6` tatsächlich verfügbaren Weg, samt Begründung. Naheliegend ist die
    bereits genannte und laut Projektplan Schritt 1 zulässige Rückfalloption mit mehrzeiligem `dotnet-version`
    (`11.0.x` und `10.0.x`; im README von `v6` als „Multiple version installation“ dokumentiert). `global.json`
    (`11.0.101`, `latestFeature`) schließt das 10er-SDK vom Bauen aus. Alternativ ginge ein eigener
    Laufzeit-Installationsschritt. Die Festlegung auf einen unveröffentlichten Commit-SHA wiche von der Tag-Konvention
    der Workflows ab und bräuchte eine eigene Begründung.
- [ ] **Seiteneffekte und Risiken – Aussage korrigieren und Mechanismus der Aktion berücksichtigen:** Der Satz
  „`dotnet-runtime`-Eingabe: Laut README/`action.yml` von `actions/setup-dotnet` (Stand 2026-12-12) vorhanden“ ist für
  `@v6` falsch und muss korrigiert werden. Außerdem installiert `v6` laut seinem README standardmäßig vor dem SDK eine
  „minimal LTS runtime“ (`skip-lts-prepass`, Standard `false`). Derzeit ist das .NET 10; das Staging-CI-Log von Lauf
  `48360396669` zeigt „Installed version is 10.0.16“ vor dem SDK 10.0.405. Der Plan sollte festhalten, ob dieser
  Vorlauf für den Übergang eine Rolle spielt und ob er `Microsoft.AspNetCore.App` enthält (nicht belegt; vermutlich
  nicht). Auf ihn darf sich die Laufzeitbereitstellung nur verlassen, wenn das belegt ist.

## Hinweise

1. **Entscheidung zu Offenem Punkt 1 (Gate 2) ist plausibel und jetzt belegt.** Der Plan begründet „SDK-unabhängig“
   nur mit einem Vorher-Nachher-Vergleich, der beide Male mit SDK 11.0.101 läuft. Daraus lässt sich die
   Unabhängigkeit vom SDK nicht ableiten. Gegenbelege aus der Prüfung:
   - Der letzte Staging-CI-Lauf `48360396669` (2026-12-09, Job „static checks“, SDK 10.0.405, gleiche Paketversionen
     10.0.15) meldet „No vulnerable packages found“.
   - Die Advisories GHSA-47j5-f64q-w7xc, GHSA-jhxf-6qff-p2jg und GHSA-rqwp-67g9-2w53 wurden laut `gh api advisories/…`
     am 2026-12-10 veröffentlicht, also nach diesem Lauf.

   Der Unterschied liegt also am Datum, nicht am SDK. Empfehlung: Diesen Beleg in den Abnahmebericht übernehmen. Das
   Abnahmekriterium AK3 („fehlerfrei“) ist für Gate 2 wörtlich nicht erfüllt. Das muss offen im Bericht und im
   Handover stehen, damit der Anwender es sieht. Außerhalb des Auftrags gilt: Auch `staging`/`main` (nächster Push auf
   `staging`, wöchentliche Sicherheitsprüfung) laufen ab jetzt unabhängig von diesem Projekt bei Gate 2 auf Rot. Das
   sollte der Anwender erfahren. Die Entscheidung darüber gehört nicht in diesen Schritt (Scope-Ausschluss 2,
   Projektplan „Keine Mischstände“).
2. **Entscheidung zu Offenem Punkt 2 (`docs/GUIDE_Installation.md:17`) ist plausibel, aber nicht übertragen.** Die
   Umformulierung steht nur unter „Offene Punkte“. Sie fehlt in „Änderungen an bestehenden Klassen“ (dort als
   „vollständige Liste“ bezeichnet; für den Leitfaden nur Zeilen 6 und 12 und der neue Laufzeitpunkt), in
   Umsetzungsschritt 4, in der Aufgabenliste (`…-tasks.md`, Nr. 17) und in P7.2: Der `git grep` dort sucht nur „NET 10
   SDK“ und findet „Visual Studio 2022“ nicht. Bei der Nachplanung mitziehen.
3. **Scope-Ausschlüsse:** Alle 11 Ausschlüsse haben Status („bestätigt“) und Begründung. Die Bestätigungen vom
   2026-12-12 sind fachlich plausibel und mit Anforderung und Projektplan vereinbar. Kleinigkeit bei den Quellen: Die
   als „requirement.md“ zitierten Wendungen (z. B. „Seine Ausnahmeliste wird nicht erweitert, Befunde werden nicht
   pauschal unterdrückt“) stammen aus `project-plan.md`, Schritt 1, nicht aus der `requirement.md` des Schritts. Der
   Inhalt ist gleich.
4. **AK6, „übrige benannt“:** Der Plan protokolliert die Gate-3-Warnungsliste nach Code. Im Bericht sollten die
   Befunde, die kein Gate brechen, ausdrücklich als solche genannt werden (derzeit 7 Warnungen NU1902/NU1903 sowie die
   Gate-2-Advisories). Lokal steht kein 10er-SDK zur Verfügung. Als Vergleich mit dem 10er-SDK, um „neue Befunde des
   11er-SDK“ abzugrenzen, eignet sich das Gate-3-Log des Staging-Laufs `48360396669` (SDK 10.0.405).
5. **Querschnitt:** Jede Fundstelle aus `inventory/querschnitt.md` (Abschnitte B–G inkl. `build_script.bat:4`,
   `security-scan/action.yml:27`, Hooks, Skripte, Playwright-Pfade, Workflows ohne SDK-Bezug) steht in der
   Querschnittsliste des Plans mit Entscheidung und Begründung. Die 9 Setup-Stellen aus `sdk-pinning.md` ebenfalls.
   Die im Plan genannten Zeilennummern der Setup-Stellen und Playwright-Pfade stimmen mit HEAD überein. Nur die
   Begründungen „dito“ der Setup-Stellen hängen am nicht verfügbaren `dotnet-runtime` (siehe oben).
6. **Scope-Klärung und Akzeptanzszenarien** sind vollständig: Verarbeitungseinheit, auslösende Ereignisse, erwartete
   Wirkung und Umgang mit fehlenden Objekten sind gefüllt. Es gibt Happy Paths (Szenarien 1 und 2), fehlende Objekte
   (Szenario 4: SDK, Szenario 6: `global.json`) und eine externe Abhängigkeit (Szenario 10: NuGet-Audit). Nach der
   Nachplanung ist Szenario 5 an den gewählten Laufzeitmechanismus anzupassen, und ein Szenario „10er- und 11er-SDK
   nebeneinander“ kommt hinzu, falls die Rückfalloption gewählt wird.
