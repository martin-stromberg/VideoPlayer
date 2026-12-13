# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

## Abgleich Akzeptanzkriterien

Prüfbasis: Abschnitt „Erwartete Wirkung“, Scope-Ausschlüsse, Implementierungsansatz und offene Fragen aus `requirement.md`,
die zwei Abweichungen aus `docs/projects/…/acceptance-schritt-1.md` sowie die zwei Lücken aus `plan-check.2.md`
(dritte Prüfrunde, dritte Fassung des Plans). Alle Proben liefen im Scratchpad, siehe Hinweise.

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Volle Debug-Testsuite ist grün, die 7 bisher fehlschlagenden Tests bestehen | Schritt 3: `EnableHotReloadInRuntimeConfigDevFile=false` in `VideoWebPlayer.csproj` (Bedingung „leer und Debug“) | Schritt 2 (vorher 7/7 rot), Schritt 4 (7/7 grün, Gegenprobe 7/7 rot), Schritt 8 (volle Suite); Szenarien 1, 2 | Abgedeckt (der Mechanismus selbst ist belegt, siehe Hinweise. Der Plan erreicht diesen Punkt aber nicht, weil er in Schritt 5 deterministisch anhält, siehe Lücke 1) |
| Im Debug-Build ohne `dotnet watch` wird kein Hot-Reload-Skript mehr angefordert (kein 404) | Schritte 3, 4, Programmablauf „Debug-Build und E2E-Testlauf“ | Manifestprüfung an vier Orten (Ausgangswert heute nachgezählt: 45/1/45/45), inkrementell und `--no-incremental`; Szenario 3 | Abgedeckt |
| `dotnet list package --vulnerable` meldet keine der vier Advisories mehr | Schritt 6: 13 Verweise `10.0.15` → `10.0.16`, Festlegungen `Microsoft.Bcl.Cryptography` (App) und `Microsoft.Extensions.Validation` (Tests) | Schritt 2 (Gegenprobe Exit 1, vier GHSA-IDs), Schritt 7 (Exit 0, genau 6 englische Positivtreffer, kein `GHSA-`); Szenarien 6, 9 | Abgedeckt (an Kopien der Projektdateien nachgestellt, siehe Hinweise). Wegen der Kopplung an Schritt 5 wird der Punkt aber nicht erreicht, siehe Lücke 1 |
| CI-Job „static checks“ ist wieder grün | Schritte 7 und 8 (Gate 1–3 CI-äquivalent) | Schritt 7 (Gate 2), Schritt 8 (Gate 1, Gate 3) | Abgedeckt, unter derselben Einschränkung (Lücke 1) |
| Build Debug und Release fehlerfrei | Schritt 8 | `dotnet build VideoPlayer.sln` Debug/Release `--no-incremental` | Abgedeckt |
| Zielversion ist die niedrigste `10.0.x`, die alle vier Advisories behebt (belegt) | Designentscheidung „Pakete: Zielversion“, Schritt 1 | Schritt 1 (`gh api advisories/<id>`), Schritte 2/7 | Abgedeckt |
| Kein TFM-Wechsel, keine `11.x`-Pakete (auch transitiv) | Scope-Ausschlüsse 1, 2 | Schritt 7, Szenario 7 (nachgestellt: kein Microsoft-Paket `11.*`) | Abgedeckt |
| Keine Abschwächung der E2E-Tests, kein Tolerieren von 4xx, keine Testcode-Workarounds, keine nur für Tests gesetzten Umgebungsvariablen | Scope-Ausschlüsse 3, 4. Die Behebung steht nur in der Projektdatei | Gegenprobe Schritt 4 | Abgedeckt |
| Hot Reload mit `dotnet watch` bleibt erhalten, soweit technisch vermeidbar | Designentscheidung „unbedingt statt bedingt“, Scope-Ausschluss 6, Programmablauf „Lokale Entwicklung mit `dotnet watch`“, Entscheidungsregel Schritt 5 | 5a, 5b, 5c-1 bis 5c-4; Szenarien 5, 10, 11, 12 | **Lücke:** Mit der geplanten Eigenschaft stürzt `dotnet watch` 11.0.101 ohne Opt-in vor dem Start der Anwendung ab. Die Annahme „C#-Hot-Reload bleibt ohne Opt-in erhalten“ ist damit widerlegt (Lücke 1). Außerdem löst der vorgesehene Auslöser des zweiten Builds in 5a keinen Build aus (Lücke 2) |
| Release und Publish unverändert | Debug-Bedingung | Schritt 4 (`-getProperty` Release leer, nachgestellt), Schritt 8 (Publish ohne `*HotReload*`); Szenario 4 | Abgedeckt |
| Verhaltensänderung durch den Patch geprüft, Lizenz unverändert | Schritt 1, Abschnitt „Lizenz“, `/license-check` | Volle Suite Debug und Release | Abgedeckt |
| Abweichung vom Schrittauftrag samt Begründung in Release Notes und Handover dokumentiert | Schritt 9 (Korrektur EN Z. 5 / DE Z. 182, Folgeeinträge a–c, Installationsleitfaden), Schritt 10 | Szenario 8 | **Lücke (nur Hot-Reload-Teil):** Folgeeintrag (c), Installationsleitfaden und Handover beschreiben ein `dotnet watch` ohne Opt-in, das „mit C#-Hot-Reload weiterläuft“. Dieser Zustand existiert nicht (Lücke 1). Paketteil und Begründung sind abgedeckt |
| AGENTS.md: Bearbeiter, getrennte Commits, Autorname, Übergabe bei Abbruch, DoD | Schritt 1, Commits (1)–(3), Entscheidungsregel, Schritt 10 | – | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Nur ausfüllen, wenn Status `Plan lückenhaft`:

- [ ] **Szenario 5 und 5c-1 erwarten ein Ergebnis, das mit SDK 11.0.101 nicht eintreten kann** (Kriterium „Hot Reload mit `dotnet watch` bleibt erhalten, soweit technisch vermeidbar“).
  - Erwartet wird „ohne Opt-in: C#-Hot-Reload aktiv, Meldung `BrowserToolsNotSupportedByProjectSettings` sichtbar“.
  - Tatsächlich stürzt `dotnet watch` genau beim Protokollieren dieser Meldung ab (Lücke 1).
  - Nach der Neuplanung müssen Erwartung, Einstufung und Nachweis von 5c-1 und Szenario 5 neu festgelegt werden.
- [ ] **Szenario 10 bzw. 5a: Der vorgesehene Auslöser des zweiten Builds baut nicht neu** (Lücke 2).
  - Die Erwartung „Projektdateiänderung → `dotnet watch` baut neu → Zeile mit Marker 2“ trifft nicht zu.
  - Der Ausweichweg (Rude Edit) funktioniert und gehört an die erste Stelle.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Admin- und Nutzerseiten im Debug-Build ohne 4xx (kein 404 auf `hot-reload-settings.json`) | Bestehende 7 Tests in `ProgramSettingsE2ETests`, `UpdatesPageE2ETests`, `MediaSourceSwitchE2ETests`, `UnlockedSourceE2ETests`, unverändert: vorher rot, nachher grün, Gegenprobe rot, volle Suite | Abgedeckt |
| Anmeldung, Berechtigungen, Navigation nach Paketanhebung | Alle bestehenden `*E2ETests` (Debug volle Suite, Release-Lanes), Schritt 8 | Abgedeckt |
| Lokale Entwicklung mit `dotnet watch` (mit/ohne Opt-in) | Kein E2E-Test, Sichtprüfung 5c | Nicht erforderlich: Entwicklerwerkzeug, kein Anwender-Benutzerfluss. Die erwarteten Ergebnisse sind aber falsch, siehe Testanforderungen |
| Gate 2 / Restore / Build | Kein E2E-Test | Nicht erforderlich: Build- und CI-Verhalten |
| Neue E2E-Szenarien | Keine | Nicht erforderlich: Weder UI-Code noch Benutzerflüsse ändern sich. Die Begründung (Abschnitt „E2E-Tests“, Scope-Ausschluss 7) ist nachvollziehbar |

## Fehlende oder unvollständige Planbestandteile

Nur ausfüllen, wenn Status `Plan lückenhaft`:

- [ ] **Lücke 1 (blockierend): Mit `EnableHotReloadInRuntimeConfigDevFile=false` stürzt `dotnet watch` 11.0.101 bei Webprojekten ab, bevor die Anwendung startet.**
  - **Befund (vom Prüfer nachgestellt, dreifach):**
    - Minimales Web-SDK-Projekt mit genau der geplanten Eigenschaft samt Bedingung in der Projektdatei.
    - `dotnet new blazor -f net10.0` mit `--property:EnableHotReloadInRuntimeConfigDevFile=false`.
    - Kopie des echten `VideoWebPlayer` (`git archive HEAD`, Scratchpad) mit `dotnet watch --project VideoWebPlayer --property:EnableHotReloadInRuntimeConfigDevFile=false --non-interactive`.
    - In allen drei Fällen derselbe Ablauf: Der Build gelingt, dann „Loaded 2 project(s)“ und `dotnet watch ❌ An unexpected error occurred: System.Collections.Generic.KeyNotFoundException: The given key '1021' was not present in the dictionary` in `Microsoft.DotNet.Watch.BrowserToolsBuildOutputsExtensions.FromProject` (über `WebApplicationAppModel.TryCreateRefreshServer` und `ProjectLauncher.TryLaunchProcessAsync`). Exit 1, die Anwendung startet nicht, Port 5039 bleibt frei.
    - Gegenprobe mit `=true` bzw. SDK-Standard: Die Anwendung startet normal.
    - Ursache laut Dekompilat (`ilspycmd` 11.0.0.9375): `FromProject` protokolliert `LogEvents.BrowserToolsNotSupportedByProjectSettings`, sobald die Browser-Tools per Projekteinstellung abgeschaltet sind. Für diese Ereignis-ID fehlt in `dotnet-watch` der Meldungsdeskriptor, ein SDK-Fehler. Der Fehler ist deterministisch und hängt nicht von der CLI-Sprache ab.
  - **Widerlegte Planaussagen:**
    - Scope-Ausschluss 6 (Z. 25): „C#-Hot-Reload über den Startup-Hook bleibt für das Zielframework `net10.0` unberührt“. Die Bestätigung durch den Orchestrator stützt sich auf genau diese Annahme.
    - Designentscheidung „unbedingt statt bedingt“ (Z. 34): „C#-Hot-Reload unter `dotnet watch` bleibt deshalb erwartungsgemäß erhalten“.
    - Programmablauf „Lokale Entwicklung“, Schritt 1 (Z. 57).
    - Seiteneffekte „Hot Reload in der lokalen Entwicklung“ (Z. 114).
    - Erwartungen in 5c-1 (Z. 201) und Szenario 5 (Z. 345).
    - Dokumentationsinhalte in Schritt 9 (c) und im Installationsleitfaden.
  - **Folge für die Umsetzung, so wie der Plan geschrieben ist:**
    - 5c-1 erfüllt W3: ohne Opt-in kein C#-Hot-Reload, weil gar nichts startet, mit Opt-in schon.
    - Die Umsetzung hält deshalb sicher in Schritt 5 an, einschließlich der Paketschritte 6 ff.
    - Damit wird keine der beiden Abweichungen behoben, und Gate 2 bleibt rot. Der Plan führt so nicht zur geforderten Wirkung.
  - **Der Plan muss vor der Umsetzung:**
    - die Hot-Reload-Entscheidung mit dem tatsächlichen Verhalten neu bewerten. Folge der geplanten Lösung: „`dotnet watch` ohne Opt-in ist unbenutzbar“, nicht nur „Browser-Tools aus“;
    - Scope-Ausschluss 6 mit dieser realen Wirkung vom Anwender neu bestätigen lassen oder eine andere Lösung wählen;
    - Programmablauf, Seiteneffekte, 5c-1, die Entscheidungsregel (W3 träte sonst planmäßig ein), Szenario 5 und die Dokumentationstexte daran anpassen.
- [ ] **Lücke 2 (allein nicht blockierend): Der Auslöser des erzwungenen zweiten Builds in 5a ist falsch begründet und funktioniert nicht.**
  - Die Planaussage (Z. 182) lautet: Eine Projektdateiänderung „kann `dotnet watch` nicht als Hot-Reload-Delta … anwenden. Es wertet das Projekt neu aus, baut neu und startet die Anwendung neu“.
  - Nachgestellt am Blazor-Probeprojekt mit dem Diagnose-Target aus 5a: Nach der Änderung `WatchDiagMarker` 1 → 2 meldet `dotnet watch` nur „File updated: .\blz\blz.csproj“, „Loading projects …“ und „No managed code changes to apply.“ Es gab keinen Build, keinen Neustart und in 120 s keine Zeile mit Marker 2.
  - Der Ausweichweg funktioniert: Rude Edit, Basistyp einer vorhandenen Klasse geändert. Ergebnis: „Restart is needed to apply the changes.“, dann Neubau, Neustart und eine zweite echte Build-Zeile mit späterem Zeitstempel. Auch dort sind `DOTNET_WATCH`, `DOTNET_WATCH_ITERATION` und `DotNetWatchBuild` leer.
  - Die Entscheidungsregel fängt den Fehlschlag zwar ab: Nach etwa 2 Minuten greift der Ausweichweg, und ein Ergebnis wird nie fälschlich „bestätigt“.
  - Planbegründung und Szenario 10 beschreiben aber ein Verhalten, das nicht eintritt. Der Rude Edit gehört an die erste Stelle, die falsche Begründung wird gestrichen.

## Hinweise

### Nachprüfung der zwei Lücken aus `plan-check.2.md`

| Lücke Runde 2 | Behebung im Plan | Bewertung |
|---------------|------------------|-----------|
| 1. Falsche Opt-in-Syntax `-p:` bei `dotnet watch` | `--property:` mit `--project` überall: Übersicht Z. 5, Scope-Ausschluss 6 Z. 25, Designentscheidungen Z. 33–35, Programmablauf Z. 58–59, XML-Kommentar Z. 83, Konfiguration Z. 108, Seiteneffekte Z. 124–125, 5c-2 Z. 202, 5c-3 Z. 206, F1/F2 Z. 208–209, Release Notes (c) Z. 274, Installationsleitfaden Z. 275, Szenarien 5 und 12. `-p:` bleibt nur bei `dotnet build/test/msbuild` (Z. 159, 168, 257, Szenario 2) | **Behoben und konsistent.** Jede `-p`-Fundstelle wurde einzeln geprüft. Nur Z. 34 (b) spricht noch von „`-p:`-Argumenten“, die `HotReloadDotNetWatcher` übergibt. Das beschreibt Interna und keinen Befehl, „Eigenschaftsargumente“ wäre klarer. **Vom Prüfer nachgestellt (SDK 11.0.101):** `--property:` kommt im Build an (`EnableHR=[true] BrowserTools=[true]`) und wird nicht an die Anwendung durchgereicht (`args=[]`). Die Umgebungsvariable wirkt ebenso. F1 endet mit Exit 1 und „Die Optionen „--project“ und „-p“ können nicht gemeinsam angegeben werden.“, F2 mit Exit 1, NETSDK1174 und „Die Projektdatei „…\EnableHotReloadInRuntimeConfigDevFile=true“ ist nicht vorhanden.“ Die Meldungen stimmen mit dem Plan überein. `dotnet watch --help` listet `--property` nicht auf, die Option wird trotzdem angenommen |
| 2. Diagnoselauf 5a kann leer bleiben und trotzdem als „bestätigt“ gelten | `START`-Zeile mit Zeitstempel, Definition „echte Build-Zeile“ (nach `START`, `DesignTimeBuild` leer oder `false`), 5a-1 nur mit mindestens einer echten Zeile mit Marker 1, 5a-2 mit zwei Belegen (Watch-Log und zweite echte Zeile), sonst „nicht prüfbar“, nie „bestätigt“ | **Behoben.** Ein leeres Log, ein fehlender oder ein fehlgeschlagener Folgebuild führen nirgends zu „bestätigt“. Ein fehlgeschlagener Build schreibt keine `AfterTargets="Build"`-Zeile. Fehlt einer der beiden Belege, lautet die Einstufung ausdrücklich „nicht prüfbar“. Bei „nicht prüfbar“ geht die Arbeit mit Vermerk weiter, so ist best effort gewollt, und W2 fängt den Fall „5a nicht prüfbar + Dekompilat zeigt ein Signal“ ab. Offen ist nur der falsche Auslöser (Lücke 2) und eine Formulierung (unten) |

### Weitere Prüfergebnisse

- **XML-Kommentar:**
  - Die Regel „kein `--` im Kommentar“ ist korrekt und vom Prüfer bestätigt. Eine Projektdatei mit `--property:` im Kommentar bricht mit `MSB4025: … An XML comment cannot contain '--', and '-' cannot be the last character.`
  - Ein Kommentar nach der Planbeschreibung („Option property mit zwei Bindestrichen, nicht -p, weil -p dort für project steht“, Umgebungsvariable, Verweis auf `docs/GUIDE_Installation.md`) enthält kein `--` und lädt fehlerfrei.
  - Ergänzend gilt laut Meldung: Der Kommentartext darf auch nicht auf `-` enden.
- **Unterscheidung „Befehlssyntax“:** Sie ist im Kern klar: eigener Fall, kein W4, und eine dokumentierte Form mit Syntaxfehler gilt als Planfehler mit Halt vor Commit (1). Zwei Kleinigkeiten:
  - F1/F2 heißen in der Entscheidungsregel „bestätigt (falsche Form scheitert an der Syntax)“ (Z. 214), in Schritt 10 (Z. 298) und Szenario 12 dagegen „Befehlssyntax (erwartet)“. Eine Bezeichnung genügt.
  - Beim Planfehler (Z. 215) fehlt die Angabe, ob die uncommittete Änderung an `VideoWebPlayer.csproj` zurückgenommen oder im `step:`-Commit festgehalten wird. Bei „widerlegt“ steht es ausdrücklich da.
- **W2, Formulierung:** Der Satz „Zeigt 5a keine gesetzte Variable, gilt die Kernaussage als bestätigt“ (Z. 226) sollte an „mindestens eine echte Build-Zeile (5a-1 bestätigt)“ gebunden werden. Sonst lässt sich ein leeres 5a so lesen. Die Mindestbedingungen in 5a gehen zwar vor, eindeutig ist die Stelle aber nicht.
- **Diagnose-Worktree 5a:** korrekt beschrieben.
  - Er entsteht nur aus `HEAD`, also vor der uncommitteten Änderung aus Schritt 3, nie durch Kopieren oder `git stash`.
  - Vorab prüft `git grep`, dass die Eigenschaft fehlt. Heute: `git grep -n EnableHotReloadInRuntimeConfigDevFile HEAD -- VideoWebPlayer/VideoWebPlayer.csproj` liefert Exit 1, keinen Treffer.
  - Der Hinweis „`true` im Log ist kein Fehlbefund“ steht im Plan.
  - Wird 5a wiederholt, sollte das Log vorher geleert oder nur ab der jüngsten `START`-Zeile ausgewertet werden.
- **5c-3 nach 5c-2:** Die Manifest-Treffer aus 5c-2 liegen noch in `obj/`, das Kriterium „mehr als 0 Treffer“ ist in 5c-3 also schon vorher erfüllt. Ein normaler Debug-Build zwischen beiden Läufen oder ein Blick auf den Zeitstempel der Datei macht 5c-3 unabhängig.
- **Gate-2-Zahl 6:** stimmt.
  - `VideoPlayer.sln` enthält 6 Projekte. Auch Projekte ohne `PackageReference` (`MarkdownLinkCheck`, `SecretScan`) bekommen eine eigene Zeile.
  - Heute (unveränderter Stand, `DOTNET_CLI_UI_LANGUAGE=en`): 4 Zeilen „has no vulnerable packages“, Grep trifft, Action-Exit 1, genau die vier GHSA-IDs.
  - An Kopien der 6 Projektdateien mit den geplanten 13+2 Änderungen: Restore Exit 0 ohne jeden `NU1xxx`-Code, genau 6 Zeilen „has no vulnerable packages“ (alle Projekte namentlich), 0 × `GHSA-`, Action-Exit 0. Kein Microsoft-Paket `11.*`. `Microsoft.Bcl.Cryptography`, `Microsoft.Extensions.Identity.Core`, `Microsoft.Extensions.Validation`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` und die ganze EF-Core-Familie stehen auf 10.0.16.
- **Aus Runde 1/2 bestätigte Punkte bleiben korrekt:**
  - NU1605 der Minimalvariante erneut nachgestellt (`Microsoft.Extensions.Logging.Abstractions` 10.0.16 → 10.0.15).
  - 13 Verweise mit `10.0.15` (6/3/4) gezählt.
  - Advisory-Zuordnung und Lizenz sind unverändert.
  - Scope-Ausschlüsse 1–5 und 7 sowie die Dokumentationsstellen (RELEASE_NOTES Z. 5/182, Installationsleitfaden Z. 12–13) passen.
  - Die Commit-Reihenfolge ist stimmig.
  - Es gibt keine `inventory/querschnitt.md`.
- **Neue kleinere Unstimmigkeit:** Schritt 9 (Z. 276) verlangt für „alle drei Stellen (XML-Kommentar, …)“, die Befehle aus dem Log zu übernehmen. Der XML-Kommentar darf den Befehl aber nicht wörtlich enthalten und ist zu diesem Zeitpunkt schon mit Commit (1) festgeschrieben. Die Regel sollte nur für Release Notes und Leitfaden gelten.

### Hinweise zur Nachplanung (keine Entscheidung des Prüfers)

- Laut Dekompilat protokolliert `FromProject` dieselbe abstürzende Meldung für **jede** Projekteinstellung, bei der `BrowserToolsBuildOutputs.FromProjectSettings` `null` liefert. Eingaben sind `EnableHotReloadInRuntimeConfigDevFile`, `HotReloadBrowserToolsAssetPrefix`, `StaticWebAssetsEnabled` und `JSModulesEnabled`. Alternativen über diese Eigenschaften dürften deshalb denselben Absturz auslösen. Einzeln geprüft wurde nur `EnableHotReloadInRuntimeConfigDevFile`.
- Denkbare Richtungen, über die der Anwender entscheidet:
  - (a) Den Kompromiss offen benennen: „`dotnet watch` nur mit Opt-in“. Scope-Ausschluss 6 und die Entscheidungsregel werden angepasst, die Dokumentation sagt dann ausdrücklich, dass `dotnet watch` ohne Opt-in abstürzt.
  - (b) Die verworfene Variante `AdditionalProperties` am `ProjectReference` des Testprojekts. Sie lässt `dotnet watch` unberührt, behebt aber den 404 bei `dotnet run` (Debug) nicht. Das berührt die Anforderung „im Debug-Build ohne `dotnet watch` kein Hot-Reload-Skript“.
  - (c) Prüfen, ob ein neueres 11.0-SDK den fehlenden Meldungsdeskriptor behebt.
- **Entkopplung empfohlen:** Die Paketanhebung (Abweichung 2, Sicherheits-Advisories, Gate 2) hängt fachlich nicht vom Hot-Reload-Befund ab. Nach der heutigen Regel blockiert ein W-Befund in Schritt 5 auch die Schritte 6 ff., und diese Lage tritt laut Lücke 1 sicher ein.

### Nebenwirkungen der Prüfung

- Im Arbeitsverzeichnis lief nur `dotnet list VideoPlayer.sln package --vulnerable --include-transitive`, ein No-op-Restore. Der Git-Status ist unverändert.
- Alle Proben lagen unter `C:\Users\Martin\AppData\Local\Temp\claude\s\006807547282\scratchpad\pc3\`: Probeprojekte, Blazor-Vorlage, `git archive`-Kopie von `VideoWebPlayer`/`VideoWebPlayer.Client` und Kopien der Projektdateien.
- Selbst gestartete Anwendungsprozesse wurden über ihre PID beendet. Danach lief kein Probeprozess mehr, und die Ports 5039 und 5191 waren frei.
