# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

Dritte Prüfrunde (Runde 1 archiviert als `plan-check.1.md`, Runde 2 als `plan-check.2.md`). Beide Restpunkte aus Runde 2
sind behoben. Das ist nicht nur aus der Selbstauskunft übernommen, sondern selbst nachgeprüft (Hinweise 1 und 2):

1. **P7.2 passt zu den geplanten Texten.** Kein geplanter neuer Text enthält die Wendung „.NET 10 SDK“ mit
   Leerzeichen. Die neuen Schrittnamen, die Beschreibung der Build-Aktion und der Übergangskommentar sprechen von der
   „.NET 10 runtime“. README und Leitfaden schreiben „.NET-10-SDK“ mit Bindestrichen. Auf einer Kopie mit dem geplanten
   Endzustand liefert P7.2a 0 Treffer. P7.2b–e und P8.2 liefern genau die Trefferzahlen, die der Plan erwartet.
2. **Die Aufgabenliste ist neu erzeugt und widerspruchsfrei.** `dotnet-runtime` steht nur noch in Belegen,
   Gegenproben, dem Negativ-Grep und der Begründung im Handover. Die Visual-Studio-Zeile `GUIDE_Installation.md:17`
   (Nr. 25) und die Parallelsimulation P0.6 (Nr. 31) sind enthalten. Jede der 54 Aufgaben ist durch `plan.md` gedeckt.
   Umgekehrt hat jeder Umsetzungsschritt 0–7 und jeder Prüfschritt P0–P9 mindestens eine Aufgabe.

Eine kleine Ungereimtheit in der Reihenfolge bleibt: Drei Prüfungen setzen einen Commit voraus, sind aber vor dem
Commit-Schritt eingeplant. Sie ist in Hinweis 3 beschrieben. Nach den Prüfregeln ist sie keine Lücke, denn die
Testanforderungen sind vorhanden und inhaltlich richtig, nur der Zeitpunkt ist unscharf. Bei der Umsetzung sollte sie
aber beachtet werden.

Prüfbasis wie in Runde 1 und 2: Die `requirement.md` des Schritts hat keinen eigenen Abschnitt „Akzeptanzkriterien“.
Geprüft wurde gegen die Abnahmekriterien von Schritt 1 in
`docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/project-plan.md`
(Zeilen 74–88; Wortlaut am 2026-12-13 nachgelesen) und gegen die Muss-Vorgaben aus `requirement.md` (Fachlicher Scope,
Implementierungsansatz, Offene Fragen).

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| AK1: Build der Solution in Debug und Release ist mit dem festgelegten SDK fehlerfrei | Umsetzungsschritte 2 (`global.json`) und 6; Aufgaben 9, 38 | P0.2 (`NETCoreSdkVersion` = 11.0.101), P6.1, P6.2 | Abgedeckt |
| AK2: Volle Testsuite grün; die drei instabilen Tests werden einzeln mehrfach wiederholt und genannt, nichts wird abgeschwächt | Umsetzungsschritt 6, Seiteneffekte „Instabile Tests“, Scope-Ausschluss 10; Aufgaben 35, 39, 40 | P6.3 (ungefiltert), P6.4, P3.4 (Retry-Skript, Einzelwiederholung), Szenario 10 | Abgedeckt |
| AK3: CI-äquivalenter Lauf (Pflicht-Jobs der PR-CI und Publish der Build-Aktion) fehlerfrei; Befehle, Exit-Codes und Ergebnisse im Bericht | Umsetzungsschritt 6, Testplan P1–P5 mit eigenem Restore je Abschnitt; Aufgaben 32–37 | P1 (Gate 1–3), P2 (Testbuild, Tests, ReportGenerator, 70 %), P3 (Playwright, OsInterface), P4, P5 (win-x64/linux-x64) | Abgedeckt. Gate 2 ist offen als Abweichung ausgewiesen: Scope-Ausschluss 12, Designentscheidung „Gate 2“, Szenario 12, Aufgabe 53. Den Datumsbeleg habe ich erneut nachgeprüft (Hinweis 4). |
| AK4: Verfügbarkeit der gewählten SDK-Version in der Setup-Aktion der CI ist belegt | Designentscheidung „`global.json` – Version“, Umsetzungsschritt 1; Aufgaben 5–8 | Beleg (URL, Werte, Datum) im Abnahmebericht | Abgedeckt |
| AK5: Alle Workflow-Dateien sind syntaktisch gültig. Jede SDK-Einrichtung stellt die 11er-Linie bereit, gebaut wird nur mit ihr. Eine 10er-Linie dient nur der .NET-10-Laufzeit | Umsetzungsschritte 2 und 3; Designentscheidungen „CI-SDK-Auswahl“, „Übergangsweise .NET-10-Laufzeit“, „LTS-Vorlauf“, „Umfang der 10er-Linie“; Aufgaben 9–18 | P8.1 (PyYAML und Struktur gegen die Eingabeliste am Tag `v6`, drei Gegenproben), P8.2, P8.3, P0.6, Szenarien 5 und 6; Aufgaben 31, 45–49 | Abgedeckt. Die Strukturprüfung habe ich auf dem simulierten Endzustand nachgestellt (Hinweis 1). |
| AK6: Neue Analysator- und NuGet-Audit-Befunde, die die statische Analyse brechen, sind behoben, die übrigen benannt; Ausnahmeliste unverändert | Umsetzungsschritt 0 (Vorher-Lauf, Vergleichsbasis Lauf `48360396669` mit SDK 10.0.405), Schritt 6, Seiteneffekte „Neue Analysator-/Audit-Befunde“, Scope-Ausschluss 4; Aufgaben 2, 3, 32, 33, 53 | P1.0 (`dotnet clean`), P1.4 (Warnungscodes mit Anzahl gegen Vorher-Lauf und Lauf `48360396669`), P8.3 (`WarningsNotAsErrors` byteidentisch) | Abgedeckt. Zum Zeitpunkt von P8.3 siehe Hinweis 3. |
| AK7: Entwicklerdokumentation und Release Notes nennen das .NET-11-SDK | Umsetzungsschritte 3–5 (`action.yml:3`, `pre-push:56`, `README.md:56`, `GUIDE_Installation.md` Zeilen 6, 12, neuer Laufzeitpunkt, 17; Release Notes EN/DE); Aufgaben 19–27 | P7.1, P7.2a–e, P9, Szenarien 8 und 9; Aufgaben 41–43, 50 | Abgedeckt. Die Lücke aus Runde 2 ist geschlossen: P7.2a ergibt im simulierten Endzustand 0 Treffer, P7.2b–e die erwarteten Zahlen (Hinweis 1). |
| Req.: `global.json` erzeugen; Patchversion und Rollforward-Regel festlegen (Offene Frage 1) | Designentscheidungen (`11.0.101`, `latestFeature`, `allowPrerelease: false`), Umsetzungsschritt 2, Validierungsregel; Aufgabe 9 | P0.1–P0.5, P8.4; Aufgaben 29, 30, 49 | Abgedeckt |
| Req.: .NET-10-Laufzeit in der CI zusätzlich bereitstellen, als Übergang gekennzeichnet (Offene Frage 2) | Zweite Zeile `10.0.x` im Blockskalar mit Übergangskommentar an allen 9 Stellen; Anforderungsfrage 2 mit „zulässig“ beantwortet; Aufgaben 10–18 | P8.1 (genau `[11.0.x, 10.0.x]`), P8.2, Szenario 6 | Abgedeckt |
| Req.: Ein neben dem 11er-SDK installiertes 10er-SDK darf nicht zum Bauen führen, „lokal zu belegen“ | `global.json` (Mindestversion, `latestFeature`); Designentscheidung „Nachweis 10er- und 11er-SDK nebeneinander“ | P0.6a–f (Simulation mit Gegenprobe), Szenario 5; Aufgabe 31 | Abgedeckt |
| Req.: Entwickler erhalten bei fehlendem SDK den Hinweis auf .NET 11 | Hook-Meldung `pre-push:56`, README, Leitfaden; harter Abbruch durch `global.json`; Aufgaben 20, 21, 23 | P0.4, P7.1, P7.2e, Szenarien 4 und 8 | Abgedeckt |
| Req.: Keine Änderung für Anwender und Auslieferung (Badge, Laufzeitangaben, `INSTALL_Server.md`) | Scope-Ausschluss 6, Seiteneffekte „Self-contained Publish“; Aufgabe 21 (Badge unverändert) | P5.3 (gebündelte Laufzeit 10.0.x), Szenario 8, Diff | Abgedeckt |
| Req.: Workflows ohne eigene SDK-Einrichtung auf hart codierte .NET-10-Angaben prüfen (Offene Frage 6) | Scope-Ausschluss 8, Querschnittsliste | P8.2, P8.3 | Abgedeckt |
| Req.: Publish, Gate 1, Gate 2, ReportGenerator 5.5.11 und `playwright.ps1 install` mit dem neuen SDK lokal prüfen; Abweichungen unter Windows nennen (Offene Frage 4) | Testplan P1–P5, Gesamterfolg (Abweichungsliste); Aufgabe 53 | P1.2, P1.3, P2.4, P2.5, P3.3, P5.1–P5.3 | Abgedeckt |
| Req.: Pre-Push-Hook nur Text, keine Versionsprüfung (Offene Frage 5) | Scope-Ausschluss 7, Umsetzungsschritt 4 (Modus `100755`); Aufgabe 20 | P7.1; Aufgabe 41 | Abgedeckt |
| Req.: Ausnahmeliste unverändert (Offene Frage 3), keine pauschale Unterdrückung, kein TFM- oder Paketwechsel | Scope-Ausschlüsse 1, 2, 4; Querschnittsliste | P8.3, Diff; Aufgabe 48 | Abgedeckt (Zeitpunkt von P8.3: Hinweis 3) |
| Req.: `docs/help/` nur prüfen | Umsetzungsschritt 4; Aufgabe 28 | P9.2 | Abgedeckt |
| Runde 1/2: `docs/GUIDE_Installation.md:17` (Visual Studio) durchgängig berücksichtigen | `plan.md` durchgängig; Aufgaben 25, 42, 43 | P7.2a (Muster `Visual Studio 20[0-9]{2}`), P7.2d (`Visual.Studio` genau 1 Treffer) | Abgedeckt. Die Lücke aus Runde 2 in der Aufgabenliste ist geschlossen. |

## Fehlende oder unvollständige Testanforderungen

Keine.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Benutzeroberfläche, Dialoge, APIs der Anwendung | Keiner neu oder angepasst | Nicht erforderlich: Die Anforderung ändert weder Anwendungscode noch UI noch API. Die Begründung im Plan (Abschnitt „E2E-Tests“) ist nachvollziehbar. |
| Bestehende E2E-Tests als Regressionsnachweis unter dem 11er-SDK | P4 (`Category!=OsInterface`, enthält E2E), P3 (OsInterface), P6.3 (volle Suite) | Abgedeckt (Regression) |
| Entwicklerfluss lokaler Build und Test (SDK-Auswahl über `global.json`, auch neben einem 10er-SDK) | P0.1–P0.6, P6 (echte `dotnet`-Aufrufe), Szenarien 3–5 | Nicht erforderlich als UI-E2E. Ersatznachweis geplant und vollständig. |
| Entwicklerfluss `git commit` (pre-commit: SecretScan, MarkdownLinkCheck mit `global.json`) | P7.3 (echter Commit durch den Hook) | Nicht erforderlich als UI-E2E. Ersatznachweis geplant (Zeitpunkt: Hinweis 3). |
| Entwicklerfluss `git push` (pre-push, Abdeckungstest, Fehlermeldung) | P7.1 (Syntax, Dateimodus), P7.2e (Text), Testbefehl über P2 abgedeckt | Nicht erforderlich als UI-E2E. Ersatznachweis geplant. |
| CI-Abläufe (PR-CI, Staging-CI, Release inkl. Reparaturpfad, Sicherheitsprüfung) | Lokale Nachstellung P1–P5, P8 (Struktur gegen die Eingabeliste `v6`), P0.6d (Reparaturpfad ohne `global.json`). Die echte Linux-CI hat der Anwender aus der Abnahme ausgeschlossen (Scope-Ausschluss 5). | Nicht erforderlich als UI-E2E. Ersatznachweis geplant. |

## Fehlende oder unvollständige Planbestandteile

Keine.

## Hinweise

1. **Punkt (a) aus Runde 2, eigene Nachprüfung am 2026-12-13.**
   - In `plan.md` steht „NET 10 SDK“ in 10 Zeilen: 12, 57, 104, 129, 135, 139, 144, 275, 362, 405. Jede Fundstelle ist
     entweder der **alte** Text links vom Pfeil (129, 135, 139, 144, ebenso in 57), ein **Verbot** („Kein neuer Text
     enthält …“, 12, 57, 104, 275, 405) oder das Grep-Muster selbst (362). Kein **neuer** Text enthält die Wendung.
     Die neuen Texte lauten: `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)`, „Provisions the .NET 11 SDK (plus,
     transitionally, the .NET 10 runtime)“, der Kommentar mit „the .NET 10 runtime“ und „Install the .NET 11 SDK (see
     global.json) …“. README und Leitfaden schreiben „.NET-10-SDK“ mit Bindestrichen, das Muster `NET 10 SDK` erfasst sie
     nicht. Die Release Notes sind aus P7.2a ausgenommen.
   - Ausgangsstand am HEAD `47a4a4e`: P7.2a liefert genau die 5 im Plan genannten Treffer (`pre-push:56`,
     `action.yml:3`, `README.md:56`, `GUIDE_Installation.md:12` und `:17`). Die Ausnahme `:!.gitignore` ist nötig, sonst
     treffen dort 3 Kommentarzeilen „Visual Studio 2015/2017“.
   - **Simulation des Endzustands**: Ich habe die getrackten Dateien `.github/**` (einschließlich `skills/` und
     `agents/`), `.githooks/pre-push`, `README.md` und `docs/GUIDE_Installation.md` in ein Scratchpad-Repository kopiert und
     dort die geplanten Änderungen wörtlich eingesetzt (9 Setup-Stellen, `action.yml:3`, Hook, README, Leitfaden Zeilen 6,
     12, neuer Punkt, 17). Danach habe ich die Prüfbefehle des Plans mit `git grep` ausgeführt. Ergebnisse: P7.2a 0 Treffer,
     P7.2b 9 und 9, P7.2c 1, P7.2d 1, P7.2e je 1 in allen drei Dateien. Bei P8.2 ergab `dotnet-version` 9 Treffer, die
     Zeilen `11.0.x`/`10.0.x` 18 Treffer, die verbotenen Wörter 0. PyYAML parst alle 14 Workflow- und Action-Dateien. Es
     gibt genau 9 Schritte mit `actions/setup-dotnet@v6`. Jeder hat unter `with` nur `dotnet-version`, gültig laut
     Eingabeliste `v6`, mit dem Wert `11.0.x\n10.0.x\n`. Der Schrittname als Plain-Scalar wird korrekt gelesen. Der
     Kommentar über dem Schlüssel wird nicht Teil des Werts. Der Teil der Querschnitts-Grep-Suche, der `.github/skills/`
     ausgenommen hatte, verfälscht die Zählungen von P7.2b und P8.2 nicht, denn dort gibt es keine Treffer.

2. **Punkt (b) aus Runde 2, eigene Nachprüfung der Aufgabenliste.**
   - `dotnet-runtime` kommt nur in Nr. 6 (Beleg: Eingabeliste **ohne** `dotnet-runtime`), Nr. 46 (Gegenprobe), Nr. 47
     (Negativ-Grep) und Nr. 52 (Begründung im Handover) vor. Die Setup-Aufgaben Nr. 10–18 schreiben die mehrzeilige Form
     `11.0.x` und `10.0.x` vor. Nr. 54 nennt für Schritt 2 die Entfernung der zweiten `dotnet-version`-Zeile.
   - „NET 10 SDK“ steht nur in Nr. 19 und 23 (alter Text) und in Nr. 42 (Grep-Muster).
   - Enthalten sind die Visual-Studio-Zeile (Nr. 25, „danach Zeile 18“ passend zu `plan.md`), die Simulation P0.6
     (Nr. 31), die Vergleichsbasis (Nr. 3, Lauf `48360396669`) und `published_at` der Advisories (Nr. 4).
   - Plan nach Aufgaben: Schritt 0 → Nr. 1–4; Schritt 1 → Nr. 5–8; Schritt 2 → Nr. 9; Schritt 3 → Nr. 10–19; Schritt 4 →
     Nr. 20–25 und 28; Schritt 5 → Nr. 26–27; Schritt 6 → Nr. 29–50 (P0.1–P9.2 vollständig, P9.2 als Nr. 28); Schritt 7 →
     Nr. 51–54. Keine Aufgabe ohne Grundlage in `plan.md`.
   - Zwei Kleinigkeiten ohne Folgen, weil `plan.md` maßgeblich ist: In Nr. 53 fehlt `--results-directory` in der
     Abweichungsliste (im Gesamterfolg von `plan.md` steht es). Das Vorgehen bei unbeständigen Build-Ergebnissen
     (Szenario 11: Abschnitt ab Restore wiederholen, beide Läufe nennen) hat keine eigene Aufgabe.

3. **Reihenfolge der Prüfungen, die einen Commit voraussetzen (keine Lücke, aber bei der Umsetzung beachten).**
   - Umsetzungsschritt 6 verlangt „P0–P9 vollständig“. Schritt 7 (Commits) setzt „Schritt 6 erfüllt“ voraus. Drei
     Prüfungen lassen sich aber erst mit bzw. nach dem Commit sinnvoll ausführen:
     - **P7.3** ist ausdrücklich „der echte Commit“.
     - **P8.4** `git ls-files global.json` liefert vor `git add` nichts, die Prüfung schlägt also fehl.
     - **P8.3** `git diff main...HEAD -- .github` vergleicht nur committete Stände. Am heutigen HEAD ist das Ergebnis leer
       (nachgeprüft). Vor dem Commit wäre P8.3 also leer und damit scheinbar „erfüllt“. Das gilt auch für den Nachweis
       „`WarningsNotAsErrors` byteidentisch“ zu AK6 und Offener Frage 3.
   - Ähnlich verlangt Umsetzungsschritt 3, nach den Workflow-Änderungen „P8 und P7.2“ auszuführen. Zu diesem Zeitpunkt
     sind Hook, README und Leitfaden noch nicht geändert (Schritt 4). P7.2a liefert dann erwartungsgemäß noch 4 Treffer,
     P7.2e keine.
   - Empfehlung für die Umsetzung: In Schritt 3 nur die `.github`-Teile prüfen (P7.2b, P7.2c, P8.1, P8.2). P7.3, P8.3 und
     P8.4 nach dem ersten Commit in Schritt 7 ausführen und ins Protokoll aufnehmen. Alternativ P8.3 mit
     `git diff main -- .github` (einschließlich Arbeitsbaum) und P8.4 nach `git add` ausführen.
   - Warum keine Lücke: Alle drei Testanforderungen sind im Plan vorhanden und inhaltlich richtig. Nur der Zeitpunkt ist
     unscharf, und P7.3 macht die Absicht erkennbar. Zudem prüft nach AGENTS.md §4 ein anderer Agent den committeten Diff
     bei der Abnahme.

4. **In Runde 1 und 2 bestätigte Teile: Stichproben erneut nachgeprüft.**
   - `actions/setup-dotnet`: Tag `v6` zeigt auf Commit `0f4a354dd5547a28c70b7853dbd95d5b67886e73`. Die Eingabeliste aus
     `action.yml?ref=v6` stimmt exakt mit den 13 Eingaben im Plan überein. `dotnet-runtime` ist nicht dabei.
   - Gate-2-Datumsbeleg: Lauf `48360396669` vom 2026-12-09T17:20Z (`staging`, `success`). `published_at`:
     GHSA-47j5-f64q-w7xc 2026-12-10T01:02Z, GHSA-rqwp-67g9-2w53 2026-12-10T01:31Z, GHSA-jhxf-6qff-p2jg 2026-12-10T01:42Z.
     Die Angaben im Plan stimmen.
   - Ausgangsstand für P8.2 und P7.2b am HEAD `47a4a4e`: 9 `dotnet-version`-Treffer, 9 `name: Setup .NET 10`, 9
     `setup-dotnet@v6`. Keine Treffer für die verbotenen Wörter, keine reinen `10.0.x`-Zeilen, kein Leser von
     `outputs.dotnet-version`. Die Zeilennummern der Setup-Stellen (75, 124, 204 / 69, 104, 181 / 36 / 29 / 23) und der
     Aufrufe von `build-and-package` (`release.yml:128`, `staging-ci.yml:303`) stimmen.
   - Anker der Release Notes stimmen: „Important Notes Before Update“ in Zeile 3, „Wichtige Hinweise vor dem Update“ in
     Zeile 178. `artifacts/` ist per `.gitignore:64` ignoriert, die Ablage `artifacts/ci-local/` ist also zulässig.
   - Querschnitt: Jede Fundstelle aus `inventory/querschnitt.md` (Abschnitte A–G, einschließlich der 9 Setup-Stellen, aller
     `dotnet`-Aufrufe, der Playwright-Pfade, der Hooks, Skripte und `build_script.bat`) steht in der Querschnittsliste
     mit Entscheidung und Begründung.
   - Die Scope-Klärung ist vollständig. Alle 12 Scope-Ausschlüsse haben Status und Begründung. Happy Paths sind die
     Szenarien 1 und 2. Fehlende Objekte decken Szenario 4 (SDK) und Szenario 7 (`global.json` im Reparaturpfad) ab,
     externe Abhängigkeiten die Szenarien 11 und 12.
   - Der Bearbeiter-Eintrag in `handover.md` steht auf „aktiv“ (Aufgabe 1).

5. **Offener Punkt für den Anwender, keine Planlücke:** Gate 2 bleibt in diesem Schritt rot. Ursache sind Advisories, die
   nach dem letzten grünen Staging-Lauf veröffentlicht wurden, nicht das SDK. Der Plan weist AK3 für Gate 2 offen als
   „wörtlich nicht erfüllt“ aus. Der Abnahmebericht und das Handover müssen das melden, ebenso den Hinweis, dass auch
   `staging`, `main` und die wöchentliche `security-scan.yml` ab jetzt rot sind. Ob das so hingenommen wird, entscheidet
   der Anwender. Die Behebung ist für Projektschritt 2 vorgesehen (Paketwelle).
