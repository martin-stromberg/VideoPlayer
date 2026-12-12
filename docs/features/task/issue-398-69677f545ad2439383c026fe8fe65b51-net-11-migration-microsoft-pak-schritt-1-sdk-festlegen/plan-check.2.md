# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

Grund: Der zentrale Befund der ersten Runde ist behoben. Der neue Mechanismus (mehrzeiliges `dotnet-version` mit
`11.0.x` und `10.0.x`, abgesichert durch `global.json`) funktioniert mit `actions/setup-dotnet@v6`. Das ist am Quelltext
des Tags belegt und lokal nachgestellt (siehe Hinweis 1). In `plan.md` sind auch die übrigen Punkte der ersten Runde
erledigt. Zwei Lücken bleiben:

1. Der Nachweis P7.2 („keine Treffer“ für `NET 10 SDK`) widerspricht den Texten, die der Plan selbst vorsieht. Die neuen
   Schrittnamen und die neue Beschreibung von `build-and-package` enthalten wörtlich „.NET 10 SDK“. P7.2 würde deshalb
   nach der Umsetzung ohne Grund fehlschlagen, mit 10 Treffern.
2. Die Aufgabenliste des Plans (`…-schritt-1-sdk-festlegen-tasks.md`) wurde nicht nachgezogen. Sie schreibt weiter den
   in `@v6` nicht vorhandenen Mechanismus `dotnet-runtime` vor (Nr. 2, 5, 31). Die Visual-Studio-Zeile
   `GUIDE_Installation.md:17` fehlt dort weiterhin (Nr. 17). Das hatte die erste Runde ausdrücklich genannt.

Prüfbasis: Die `requirement.md` des Schritts hat keinen eigenen Abschnitt „Akzeptanzkriterien“. Geprüft wurde wie in
Runde 1 gegen die Abnahmekriterien von Schritt 1 in
`docs/projects/task/issue-398-…-net-11-migration-microsoft-pak/project-plan.md` (Zeilen 74–88) und gegen die
Muss-Vorgaben aus `requirement.md` (Fachlicher Scope, Implementierungsansatz, Offene Fragen).

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| AK1: Build der Solution in Debug und Release ist mit dem festgelegten SDK fehlerfrei | Umsetzungsschritte 2 (`global.json`) und 6 | P0.2 (`NETCoreSdkVersion` = 11.0.101), P6.1, P6.2 | Abgedeckt |
| AK2: Volle Testsuite grün; die drei bekannt instabilen Tests werden einzeln mehrfach wiederholt und genannt, nichts wird abgeschwächt | Umsetzungsschritt 6, Seiteneffekte „Instabile Tests“, Scope-Ausschluss 10 | P6.3 (ungefiltert), P6.4, P3.4 (Retry-Skript, Einzelwiederholung), Szenario 10 | Abgedeckt |
| AK3: CI-äquivalenter Lauf (Pflicht-Jobs der PR-CI und Publish der Build-Aktion) fehlerfrei; Befehle, Exit-Codes und Ergebnisse im Bericht | Umsetzungsschritt 6, Testplan P1–P5 in verbindlicher Reihenfolge mit eigenem Restore je Abschnitt | P1 (Gate 1–3), P2 (Testbuild, Tests, ReportGenerator, 70 %), P3 (Playwright, OsInterface), P4, P5 (win-x64/linux-x64) | Abgedeckt. Gate 2 ist offen als Abweichung ausgewiesen (Scope-Ausschluss 12, Designentscheidung „Gate 2“, Szenario 12). Die Begründung stützt sich jetzt auf das Datum, nicht mehr auf den Vergleich zweier Läufe mit SDK 11. Der Datumsbeleg ist nachgeprüft (Hinweis 2). |
| AK4: Verfügbarkeit der gewählten SDK-Version in der Setup-Aktion der CI ist belegt | Designentscheidung „`global.json` – Version“, Umsetzungsschritt 1 (Release-Index, `action.yml`/README am Tag `v6`, Abschnitt „Multiple version installation“) | Beleg (URL, Werte, Datum) im Abnahmebericht | Abgedeckt. Die Werte sind nachgeprüft: Kanal 11.0 hat `latest-sdk` 11.0.101 (2026-12-08, sts, active), Kanal 10.0 hat `latest-sdk` 10.0.405 und Laufzeit 10.0.16. |
| AK5: Alle Workflow-Dateien sind syntaktisch gültig. Jede SDK-Einrichtung stellt die 11er-Linie bereit, gebaut wird nur mit ihr. Eine 10er-Linie dient nur der .NET-10-Laufzeit | Umsetzungsschritte 2 und 3; Designentscheidungen „CI-SDK-Auswahl“, „Übergangsweise .NET-10-Laufzeit“, „LTS-Vorlauf“, „Umfang der 10er-Linie“ | P8.1 (PyYAML plus Strukturprüfung gegen die Eingabeliste am Tag `v6`, mit drei Gegenproben), P8.2, P8.3, P0.6 und Szenarien 5 und 6 | Abgedeckt. Der Mechanismus ist im Quelltext von `v6` belegt (Hinweis 1). Die Prüfung erfasst jetzt auch Schlüssel, die die Aktion nicht kennt und die GitHub nur mit einer Warnung übergeht. |
| AK6: Neue Analysator- und NuGet-Audit-Befunde, die die statische Analyse brechen, sind behoben, die übrigen benannt; Ausnahmeliste unverändert | Umsetzungsschritt 0 (Vorher-Lauf, Vergleichsbasis Lauf `48360396669` mit SDK 10.0.405), Schritt 6, Seiteneffekte „Neue Analysator-/Audit-Befunde“ (Befunde ohne Gate-Bruch werden ausdrücklich genannt), Scope-Ausschluss 4 | P1.0 (`dotnet clean`), P1.2, P1.4 (Warnungscodes mit Anzahl im Vergleich zu Vorher-Lauf und Lauf `48360396669`), P8.3 | Abgedeckt. Lokal nachgestellt: Nach normalem Restore endet Gate 3 mit Exit 0 (Hinweis 3). |
| AK7: Entwicklerdokumentation und Release Notes nennen das .NET-11-SDK | Umsetzungsschritte 4 und 5 (`pre-push:56`, `action.yml:3`, `README.md:56`, `GUIDE_Installation.md` Zeilen 6, 12, neuer Laufzeitpunkt, 17; Release Notes EN/DE) | P7.1, P7.2, P9, Szenarien 8 und 9 | **Lücke im Testnachweis:** P7.2 erwartet „keine Treffer“ für `NET 10 SDK`. Die geplanten neuen Texte enthalten diese Wendung aber selbst (Schrittname 9-mal, `action.yml:3` einmal). Die Umsetzung selbst ist vollständig geplant. |
| Req.: `global.json` erzeugen; Patchversion und Rollforward-Regel festlegen (Offene Frage 1) | Designentscheidungen (`11.0.101`, `latestFeature`, `allowPrerelease: false`), Umsetzungsschritt 2, Validierungsregel | P0.1–P0.5, P8.4 | Abgedeckt. P0.3–P0.5 lokal nachgestellt (Hinweis 3). |
| Req.: .NET-10-Laufzeit in der CI zusätzlich bereitstellen, als Übergang gekennzeichnet (Offene Frage 2) | Zweite Zeile `10.0.x` im Blockskalar mit Übergangskommentar an allen 9 Stellen; Anforderungsfrage 2 mit „zulässig“ beantwortet. Das ist abgeleitet aus `requirement.md` Z. 21 („als zusätzlicher 10er-Eintrag in derselben Einrichtung“) und dem Projektplan. | P8.1 (genau `[11.0.x, 10.0.x]`), Szenario 6 | Abgedeckt |
| Req.: Ein neben dem 11er-SDK installiertes 10er-SDK darf nicht zum Bauen führen, „lokal zu belegen“ | `global.json` (Mindestversion, `latestFeature`); Designentscheidung „Nachweis 10er- und 11er-SDK nebeneinander“ | P0.6a–f (simulierte Parallelinstallation mit Gegenprobe), Szenario 5 | Abgedeckt. Die Auswahlregel ist unabhängig nachgestellt (Hinweis 3). |
| Req.: Entwickler erhalten bei fehlendem SDK den Hinweis auf .NET 11 | Hook-Meldung `pre-push:56`, README, Leitfaden; harter Abbruch durch `global.json` | P0.4, P7.1, P7.2, Szenarien 4 und 8 | Abgedeckt (zu P7.2 siehe AK7) |
| Req.: Keine Änderung für Anwender und Auslieferung (Badge, Laufzeitangaben, `INSTALL_Server.md`) | Scope-Ausschluss 6, Seiteneffekte „Self-contained Publish“ | P5.3 (gebündelte Laufzeit 10.0.x), Szenario 8 (Badge), P8.3/Diff | Abgedeckt |
| Req.: Workflows ohne eigene SDK-Einrichtung auf hart codierte .NET-10-Angaben prüfen (Offene Frage 6) | Scope-Ausschluss 8, Querschnittsliste | P8.2, P8.3 | Abgedeckt |
| Req.: Publish-Befehle, Gate 1, Gate 2, ReportGenerator 5.5.11 und `playwright.ps1 install` mit dem neuen SDK lokal prüfen; Abweichungen unter Windows nennen (Offene Frage 4) | Testplan P1–P5, Gesamterfolg (Liste der Abweichungen) | P1.2, P1.3, P2.4, P2.5, P3.3, P5.1–P5.3 | Abgedeckt |
| Req.: Pre-Push-Hook nur Text, keine Versionsprüfung (Offene Frage 5) | Scope-Ausschluss 7, Umsetzungsschritt 4 (Modus `100755`) | P7.1 | Abgedeckt |
| Req.: Ausnahmeliste unverändert (Offene Frage 3), keine pauschale Unterdrückung, kein TFM- oder Paketwechsel | Scope-Ausschlüsse 1, 2 und 4, Querschnittsliste | P8.3 (`WarningsNotAsErrors` byteidentisch), Diff | Abgedeckt |
| Req.: `docs/help/` nur prüfen | Umsetzungsschritt 4 | P9.2 | Abgedeckt |
| Runde 1, Hinweis 2: `docs/GUIDE_Installation.md:17` durchgängig berücksichtigen | In `plan.md` durchgängig: Übersicht, Designentscheidung „Leitfaden Visual Studio“, Änderungsliste, Umsetzungsschritt 4, Release Notes, Seiteneffekte, Szenario 8 | P7.2 (Muster `Visual Studio 20[0-9]{2}` und zusätzlicher `git grep "Visual Studio"`) | **Lücke außerhalb von `plan.md`:** Die Aufgabenliste (Nr. 17 und 28) ist nicht nachgezogen, siehe unten. |

## Fehlende oder unvollständige Testanforderungen

- [ ] **AK7 / P7.2 widerspricht den geplanten Texten.** P7.2 verlangt
  `git grep -n -E "NET 10 SDK|Visual Studio 20[0-9]{2}" -- . ':!.gitignore' ':!docs/features' ':!docs/projects' ':!docs/RELEASE_NOTES.md'`
  → „keine Treffer“. Dazu heißt es: „neue Texte verwenden für die Voraussetzung ausschließlich .NET 11 SDK“. Der Plan sieht
  aber selbst Texte mit genau dieser Wendung vor:
  - Schrittname an allen 9 Setup-Stellen: `Setup .NET 11 SDK (+ .NET 10 SDK for its runtime, transitional)`
    (Designentscheidung „Schrittnamen“ und Abschnitt „Änderungen an bestehenden Klassen“);
  - `.github/actions/build-and-package/action.yml:3`: „Provisions the .NET 11 SDK (plus, transitionally, the
    .NET 10 SDK for its runtime)“.

  Nach plangemäßer Umsetzung liefert P7.2 also 10 Treffer und schlägt fehl. Der Implementierer müsste dann vom Plan
  abweichen: entweder bei den Texten oder bei der Prüfung. Nötig ist eine eindeutige Festlegung im Plan. Eine
  Möglichkeit: Die Übergangstexte so formulieren, dass das Muster sie nicht erfasst, z. B. „.NET 10 runtime“ oder
  „.NET-10-SDK“. Die andere: P7.2 auf die fünf alten Fundstellen beschränken (z. B. `Install the .NET 10 SDK`,
  `Provisions the .NET 10 SDK,`, `das .NET 10 SDK`, `^- \.NET 10 SDK\.`, `Visual Studio 20[0-9]{2}`) oder die erwarteten
  Übergangstreffer ausdrücklich zählen (genau 10, nur in `.github/`). Szenario 8 und die Erfolgsdefinition von P7 sind
  entsprechend anzupassen.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Benutzeroberfläche, Dialoge, APIs der Anwendung | Keiner neu oder angepasst | Nicht erforderlich: Die Anforderung ändert weder Anwendungscode noch UI noch API. Die Begründung im Plan (Abschnitt „E2E-Tests“) ist nachvollziehbar. |
| Bestehende E2E-Tests als Regressionsnachweis unter dem 11er-SDK | P4 (`Category!=OsInterface`, enthält E2E), P3 (OsInterface), P6.3 (volle Suite) | Abgedeckt (Regression) |
| Entwicklerfluss lokaler Build und Test (SDK-Auswahl über `global.json`, auch neben einem 10er-SDK) | P0.1–P0.6, P6 (echte `dotnet`-Aufrufe), Szenarien 3–5 | Nicht erforderlich als UI-E2E. Ersatznachweis geplant und vollständig. |
| Entwicklerfluss `git commit` (pre-commit: SecretScan, MarkdownLinkCheck mit `global.json`) | P7.3 (echter Commit durch den Hook) | Nicht erforderlich als UI-E2E. Ersatznachweis geplant. |
| Entwicklerfluss `git push` (pre-push, Abdeckungstest, Fehlermeldung) | P7.1 (Syntax, Dateimodus), Testbefehl über P2/P3 abgedeckt | Nicht erforderlich als UI-E2E. Ersatznachweis geplant. |
| CI-Abläufe (PR-CI, Staging-CI, Release inkl. Reparaturpfad, Sicherheitsprüfung) | Lokale Nachstellung P1–P5, P8 (Struktur gegen die Eingabeliste `v6`), P0.6d (Reparaturpfad ohne `global.json`); echte Linux-CI vom Anwender ausgeschlossen (Scope-Ausschluss 5) | Nicht erforderlich als UI-E2E. Ersatznachweis geplant. Die Lücke aus Runde 1 (Laufzeitbereitstellung) ist geschlossen. |

## Fehlende oder unvollständige Planbestandteile

- [ ] **Aufgabenliste nicht an die überarbeitete Planfassung angepasst.**
  `docs/features/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen-tasks.md`
  ist das Arbeitsergebnis von `/plan`, Schritt 4. Sie hat den Stand 22:29, `plan.md` den Stand 22:51. Sie widerspricht
  dem Plan an folgenden Stellen:
  - Nr. 2: „Unterstützung von … `dotnet-runtime` in `actions/setup-dotnet@v6` belegen“. Die Eingabe gibt es in `v6`
    nicht.
  - Nr. 5: „`pr-staging-ci.yml` Setup … auf `11.0.x` + `dotnet-runtime: '10.0.x'`“. Das ist genau der in Runde 1
    beanstandete, nicht umsetzbare Mechanismus. Nr. 6–13 verweisen nur auf „umstellen“ und übernehmen damit dieselbe
    Vorgabe.
  - Nr. 31: „Handover für Schritt 2 (Entfernung `dotnet-runtime` …)“. Laut Plan ist dort die zweite
    `dotnet-version`-Zeile `10.0.x` zu entfernen.
  - Nr. 17 nennt für `GUIDE_Installation.md` nur Zeile 12, den Laufzeitpunkt und Zeile 6. Die Visual-Studio-Zeile 17
    fehlt weiterhin. Runde 1 hatte das ausdrücklich genannt (Hinweis 2).
  - Nr. 28 nennt nur „keine .NET 10 SDK-Reste“, ohne die Visual-Studio-Prüfung.
  - Nr. 21 nennt die Parallelsimulation P0.6 nicht. Nr. 3 nennt die Vergleichsbasis nicht (Log von Lauf `48360396669`,
    `published_at` der Advisories).

  Die Aufgabenliste wird beim Planungscommit mit eingecheckt. `/review-plan` gleicht die Umsetzung gegen sie ab. In
  diesem Zustand führt sie entweder zu einer falschen Umsetzung oder zu falsch offenen Aufgaben im Review. Sie ist
  aus der aktuellen `plan.md` neu zu erzeugen.

## Hinweise

1. **Mechanismus der Laufzeitbereitstellung: mit `actions/setup-dotnet@v6` funktionsfähig.** Eigene Recherche vom
   2026-12-13 über `gh api`:
   - Tag `v6` und `v6.1.0` zeigen auf denselben Commit `0f4a354dd5547a28c70b7853dbd95d5b67886e73`.
   - `action.yml?ref=v6`: Die Eingaben stimmen exakt mit der Liste im Plan überein (`dotnet-version`, `dotnet-quality`,
     `dotnet-channel`, `skip-lts-prepass`, `global-json-file`, `source-url`, `owner`, `config-file`, `cache`,
     `cache-dependency-path`, `workloads`, `architecture`, `check-latest`). `dotnet-runtime` ist nicht dabei.
   - `README.md?ref=v6`, Abschnitt „Multiple version installation“: Er zeigt `dotnet-version: |` mit `8.0.x`/`9.0.x`.
     Zur Syntax heißt es: „A.B or A.B.x … installs the latest patch version of .NET SDK on the channel“.
   - `src/setup-dotnet.ts?ref=v6`: `core.getMultilineInput('dotnet-version')` liest den Wert zeilenweise. Jede
     Zeile wird einzeln installiert (`for (const version of uniqueVersions) … installDotnet()`). Die `global.json`
     im Wurzelverzeichnis wird nur gelesen, wenn `dotnet-version` leer ist (`if (!versions.length)`). Die neue
     `global.json` beeinflusst die Installation also nicht.
   - `src/installer.ts?ref=v6`: `11.0.x` bzw. `10.0.x` wird zu `install-dotnet.sh --skip-non-versioned-files --channel
     11.0` bzw. `10.0`. Das ist dasselbe Verfahren wie heute bei `10.0.x`.
   - Log des Staging-Laufs `48360396669` (Job „build & test“): Der LTS-Vorlauf installiert nur
     `dotnet-runtime-10.0.16` (`--runtime dotnet`), danach `dotnet-sdk-10.0.405` (243 MB) nach `/usr/share/dotnet`. Die
     Aussagen des Plans zum LTS-Vorlauf und zur Downloadgröße stimmen.
   - Kleine Ungenauigkeit ohne Folgen: Laut Quelltext läuft der LTS-Vorlauf vor **jeder** Zeile, nicht nur einmal
     (Programmablauf „CI-Job“, Schritt 2). Ab der zweiten Zeile ist er wirkungslos.
   - Am Abschnitt „Supported version syntax“ fällt auf: `A.B.x` schließt Vorabversionen ein, solange auf dem Kanal
     keine stabile Version vorliegt. Für 11.0 und 10.0 liegen stabile Versionen vor. Zusätzlich würde
     `allowPrerelease: false` in `global.json` ein Vorschau-SDK hart abweisen, statt still damit zu bauen. Kein
     Handlungsbedarf.
2. **Gate-2-Begründung mit Datumsbeleg: korrigiert und nachgeprüft.** Lauf `48360396669` ist laut
   `gh run view` vom 2026-12-09T17:20Z (Push auf `staging`, alle Jobs `success`). `published_at` laut
   `gh api advisories/…`: GHSA-47j5-f64q-w7xc am 2026-12-10T01:02Z, GHSA-rqwp-67g9-2w53 am 2026-12-10T01:31Z,
   GHSA-jhxf-6qff-p2jg am 2026-12-10T01:42Z. Behoben ist jeweils ab 10.0.16 bzw. 11.0.1. Die Angaben im Plan stimmen.
   Der falsche Schluss „SDK-unabhängig“ aus dem Vergleich zweier Läufe mit SDK 11 ist entfernt. Nach Abschnitt 5a gilt
   Scope-Ausschluss 12 als „bestätigt“. Die Bitte an den Anwender um Kenntnisnahme (`staging`, `main` und die
   wöchentliche Prüfung zeigen ebenfalls rot) ist im Plan als Pflichtinhalt von Bericht und Handover festgelegt.
3. **Eigene Nachstellungen zur Plausibilität des Testplans** (Scratchpad, nichts im Repository geändert außer
   ignorierten Build-Ausgaben unter `obj/`/`bin/`):
   - **P0.6 (Auswahl bei 10er- und 11er-SDK nebeneinander):** Simulationsordner mit Kopie von `dotnet.exe` und
     `host/fxr/11.0.1` und Platzhaltern `sdk/10.0.405/dotnet.dll` und `sdk/11.0.101/dotnet.dll`. Mit einer Kopie der
     geplanten `global.json` zeigt der Trace „Resolving SDKs with version = '11.0.101', rollForward = 'latestFeature',
     allowPrerelease = false“ und „SDK path resolved to […\sdk\11.0.101]“. Die Gegenprobe mit `10.0.100` ergibt
     „SDK path resolved to […\sdk\10.0.405]“. Die Annahmen des Plans stimmen.
   - Diese Variante kommt **ohne Junctions** auf `C:\Program Files\dotnet` aus. Sie ist sicherer als die geplante
     Variante, belegt aber nur die Auswahl (Exit 131 statt 0, weil kein echtes SDK vorhanden ist). Will der Plan
     Exit 0 und die Ausgabe `11.0.101` sehen, bleiben die Junctions nötig, mit der dort beschriebenen Vorsicht
     (`rmdir` ohne `/s`).
   - **P0.3–P0.5:** Die Kopie der geplanten `global.json` ergibt `11.0.101` mit Exit 0. `11.0.999` und `10.0.100` mit
     `latestFeature` enden jeweils mit Exit 155 und „A compatible .NET SDK was not found“.
   - **Gate 3 (P1.4):** Nach `dotnet restore VideoPlayer.sln` endet der CI-äquivalente Build mit Exit 0, 0 Fehlern
     und 7 Warnungen (NU1902/NU1903). Damit ist die Erklärung des Plans zu den roten Builds der Bestandsaufnahme
     bestätigt: Sie gehen auf eine Assets-Datei zurück, die ein Restore mit `TreatWarningsAsErrors` verunreinigt hatte.
     Dieser Lauf war inkrementell. Den vollständigen Vergleich der Warnungscodes leistet erst P1 mit `dotnet clean`.
   - Lokale Besonderheit: `C:\Program Files\dotnet\sdk\` enthält Restordner `10.0.101` … `10.0.403` mit nur
     `Roslyn/` und ohne `dotnet.dll`. `hostfxr` zählt sie nicht (`--list-sdks` zeigt nur 11.0.101). Sie sind kein
     Ersatz für ein echtes 10er-SDK. Das sollte im Bericht kurz stehen, damit P0.1 nicht falsch gelesen wird.
4. **Validierungsregeln und P8: an den neuen Mechanismus angepasst.** Die Regel „Setup-Stellen“ verlangt genau den
   Schlüssel `dotnet-version`, gültig laut Eingabeliste `v6`, und die Zeilenliste `[11.0.x, 10.0.x]`. P8.1 enthält
   drei Gegenproben (`dotnet-runtime`, dritte Version, fehlende `10.0.x`). Die Grep-Erwartungen von P8.2 passen zum
   Ausgangsstand: heute 9 `dotnet-version`-Treffer, keine Treffer für `dotnet-runtime|DOTNET_ROOT|…|skip-lts-prepass`
   in `.github/` und kein Leser von `outputs.dotnet-version`. Der Übergangskommentar darf weder `dotnet-version` noch
   eines der ausgeschlossenen Wörter enthalten. Er darf auch nicht **innerhalb** des Blockskalars stehen, sonst wird er
   Teil des Werts. P8.1 würde beides erkennen.
5. **Quellenangaben der Scope-Ausschlüsse: korrigiert.** Alle als „requirement.md“ zitierten Wendungen stehen
   wörtlich in `requirement.md`, Zeilen 24–33 bzw. 49, 54 und 93–94. Die Projektplan-Zitate stimmen ebenfalls
   („Seine Ausnahmeliste wird nicht erweitert, Befunde werden nicht pauschal unterdrückt“, Leitlinie „Keine
   Mischstände“, „Schritt 5 bleibt für die inhaltliche Breaking-Change-Analyse zuständig“). Alle 12 Ausschlüsse haben
   Status und Begründung.
6. **Querschnitt, Scope-Klärung, Akzeptanzszenarien:** Jede Fundstelle aus `inventory/querschnitt.md` (Abschnitte A–G)
   und jede der 9 Setup-Stellen steht in der Querschnittsliste mit Entscheidung und eigener Begründung. Die früheren
   „dito“-Verweise auf `dotnet-runtime` sind ersetzt. Die Zeilennummern stimmen mit HEAD `47a4a4e` überein. Die
   Scope-Klärung ist vollständig. Es gibt Happy Paths (Szenarien 1 und 2) und fehlende Objekte (Szenario 4: SDK,
   Szenario 7: `global.json` im Reparaturpfad). Szenario 5 ist neu (10er- und 11er-SDK nebeneinander). Externe
   Abhängigkeiten sind erfasst (Szenarien 11 und 12).
