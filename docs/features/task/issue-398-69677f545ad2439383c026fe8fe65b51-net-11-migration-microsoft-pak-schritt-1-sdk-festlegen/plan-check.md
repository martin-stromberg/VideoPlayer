# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

Prüfbasis: „Erwartete Wirkung“, Scope-Ausschlüsse, Implementierungsansatz und offene Fragen aus `requirement.md`, die
zwei Abweichungen aus `docs/projects/…/acceptance-schritt-1.md` sowie die zwei Lücken und die kleineren Punkte aus
`plan-check.3.md`. Geprüft wurde die vierte Fassung von `plan.md` einschließlich der nachträglichen Bestätigung von
Scope-Ausschluss 6 durch den Orchestrator. Alle Proben liefen im Scratchpad, Einzelheiten unter „Hinweise“.

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Volle Debug-Testsuite ist grün, die 7 bisher fehlschlagenden Tests bestehen | Schritt 5: `EnableHotReloadInRuntimeConfigDevFile=false` in `VideoWebPlayer.csproj`, Bedingung „leer, Debug, `DesignTimeBuild` nicht `true`“ | Schritt 2 (vorher 7/7 rot), Schritt 6 (7/7 grün, Gegenprobe 7/7 rot, danach wieder grün), Schritt 8 (volle Suite); Szenarien 1, 2 | Abgedeckt. Vom Prüfer mit der neuen Bedingung nachgestellt: 7/7 grün, Gegenprobe 7/7 rot (`404 http://127.0.0.1:…/_framework/d…`), danach inkrementell wieder 7/7 grün |
| Im Debug-Build ohne `dotnet watch` wird kein Hot-Reload-Skript mehr angefordert (kein 404) | Schritte 5, 6, Programmablauf „Debug-Build und E2E-Testlauf“ | Manifestprüfung an vier Orten, inkrementell und `--no-incremental`; Szenario 3 | Abgedeckt (nachgestellt: 0 / Datei fehlt / 0 / 0. Nach einem Opt-in-Build 45/1/45/45 setzt ein normaler Debug-Build wieder auf 0 / fehlt / 0 / 0 zurück) |
| `dotnet list package --vulnerable` meldet keine der vier Advisories mehr | Schritt 3: 13 Verweise `10.0.15` → `10.0.16`, Festlegungen `Microsoft.Bcl.Cryptography` (App) und `Microsoft.Extensions.Validation` (Tests) | Schritt 2 (Gegenprobe Exit 1, vier GHSA-IDs), Schritt 4 (Exit 0, genau 6 englische Positivtreffer, kein `GHSA-`); Szenarien 6, 9 | Abgedeckt. An einer vollständigen Kopie mit allen geplanten Änderungen nachgestellt: Restore ohne `NU1xxx`, 6 × „has no vulnerable packages“, 0 × `GHSA-`, Grep der Action trifft nicht. Durch die neue Reihenfolge hängt der Punkt nicht mehr an Schritt 7 |
| CI-Job „static checks“ ist wieder grün | Schritt 4 (Gate 2), Schritt 8 (Gate 1, Gate 3) | CI-äquivalente lokale Läufe; ein echter CI-Lauf erst mit dem PR, im Handover vermerkt | Abgedeckt |
| Build Debug und Release fehlerfrei | Schritt 4 (Grundprüfung vor Commit (1)), Schritt 8 (`--no-incremental`) | `dotnet build VideoPlayer.sln` Debug/Release | Abgedeckt |
| Zielversion ist die niedrigste `10.0.x`, die alle vier Advisories behebt (belegt) | Designentscheidung „Pakete: Zielversion“, Schritt 1 | Schritt 1 (`gh api advisories/<id>`), Schritte 2/4 | Abgedeckt |
| Kein TFM-Wechsel, keine `11.x`-Pakete (auch transitiv) | Scope-Ausschlüsse 1, 2 | Schritt 4, Szenario 7 | Abgedeckt (nachgestellt: kein Microsoft-Paket `11.*`; Identity, Validation, Bcl.Cryptography und die EF-Core-Familie stehen einheitlich auf 10.0.16) |
| Keine Abschwächung der E2E-Tests, kein Tolerieren von 4xx, keine Testcode-Workarounds, keine nur für Tests gesetzten Umgebungsvariablen | Scope-Ausschlüsse 3, 4. Die Behebung steht nur in der Projektdatei | Gegenprobe Schritt 6 | Abgedeckt |
| Hot Reload mit `dotnet watch` bleibt erhalten, soweit technisch vermeidbar | Design-Time-Ausnahme; Scope-Ausschluss 6 (bestätigt, Variante B bewusst nicht umgesetzt); Programmabläufe „mit/ohne Opt-in“; Schritt 7 mit Entscheidungsregel | 7a, 7b, 7c-1 bis 7c-4; Szenarien 5, 10–15 | Abgedeckt. Vom Prüfer nachgestellt: ohne Opt-in kein Absturz, C#-Hot-Reload wird angewendet, der Rude Edit führt zu ENC0014, Neubau und Neustart, das Opt-in wirkt in beiden dokumentierten Formen. Die Kontrollvariante der Vorfassung stürzt im selben Aufbau weiter ab. Der verbleibende Kompromiss (Browser-Tools nur mit Opt-in) ist begründet und hat einen Status, siehe Hinweise |
| Release und Publish unverändert | Debug-Bedingung | Schritt 6 (`-getProperty` Release leer, nachgestellt), Schritt 8 (Publish ohne `*HotReload*`); Szenario 4 | Abgedeckt |
| Verhaltensänderung durch den Patch geprüft, Lizenz unverändert | Schritt 1 (Release Notes 10.0.16), Abschnitt „Lizenz“, `/license-check` | Volle Suite Debug und Release | Abgedeckt (nuspec der vier Advisory-Pakete in 10.0.16 im NuGet-Cache nachgesehen: MIT) |
| Abweichung vom Schrittauftrag samt Begründung in Release Notes und Handover dokumentiert | Schritt 9 (Korrektur EN Z. 5 / DE Z. 182, Folgeeintrag (a)–(c), Installationsleitfaden Z. 12–13), Schritt 10 | Szenario 8 | Abgedeckt. Folgeeintrag (c) und Leitfaden beschreiben jetzt ein Verhalten, das tatsächlich eintritt (nachgestellt) |
| AGENTS.md: Bearbeiter, getrennte Commits, Autorname, Übergabe bei Abbruch, DoD | Schritt 1, Commits (1)–(3), Entscheidungsregel, Schritt 10 | – | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Keine (Status `Plan vollständig`).

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Admin- und Nutzerseiten im Debug-Build ohne 4xx (kein 404 auf `hot-reload-settings.json`) | Die 7 bestehenden Tests in `ProgramSettingsE2ETests`, `UpdatesPageE2ETests`, `MediaSourceSwitchE2ETests` und `UnlockedSourceE2ETests`, unverändert: vorher rot, nachher grün, Gegenprobe rot, dazu die volle Suite | Abgedeckt (vom Prüfer nachgestellt) |
| Anmeldung, Berechtigungen, Navigation nach Paketanhebung | Alle bestehenden `*E2ETests` (volle Debug-Suite, Release-Lanes), Schritt 8 | Abgedeckt |
| Lokale Entwicklung mit `dotnet watch` (mit/ohne Opt-in) | Kein E2E-Test, Sichtprüfung 7c mit festen Erwartungen und Entscheidungsregel | Nicht erforderlich: Entwicklerwerkzeug, kein Anwender-Benutzerfluss. Die Erwartungen in 7c-1 bis 7c-4 und den Szenarien 5, 12–14 stimmen jetzt mit dem tatsächlichen Verhalten überein (nachgestellt) |
| Gate 2 / Restore / Build | Kein E2E-Test | Nicht erforderlich: Build- und CI-Verhalten |
| Neue E2E-Szenarien | Keine | Nicht erforderlich: Weder UI-Code noch Benutzerflüsse ändern sich. Die Begründung (Abschnitt „E2E-Tests“, Scope-Ausschluss 7) ist nachvollziehbar |

## Fehlende oder unvollständige Planbestandteile

Keine (Status `Plan vollständig`).

## Hinweise

### Eigene empirische Nachprüfung (SDK 11.0.101, `DOTNET_CLI_UI_LANGUAGE=en`)

Aufbau: `git archive HEAD` (`be2f54c`) nach `C:\Users\Martin\AppData\Local\Temp\claude\s\006807547282\scratchpad\pc5\repo`.
Darin wurde der geplante Endstand nachgebaut, in der Reihenfolge des Plans: zuerst die 13 Verweise auf 10.0.16 und die
zwei Festlegungen, dann die Hot-Reload-Eigenschaft mit der neuen Bedingung. Dazu kam ein XML-Kommentar nach der
Planvorgabe (ohne `--`, Verweis auf `docs/GUIDE_Installation.md`), der fehlerfrei lädt. `dotnet watch` lief über ein
eigenes PowerShell-Skript (`run-watch.ps1`) mit `DOTNET_WATCH_SUPPRESS_LAUNCH_BROWSER=1`, damit kein Browser auf dem
Arbeitsplatz aufgeht. Dass diese Variable den Absturzpfad nicht umgeht, belegt der Kontrolllauf (Zeile 1 der Tabelle).

| Prüfung | Ergebnis |
|---------|----------|
| **Kontrolle:** Vorfassung (Bedingung nur „leer und Debug“), `dotnet watch --project VideoWebPlayer --non-interactive` | Der Build gelingt, dann `KeyNotFoundException: The given key '1021' …` in `BrowserToolsBuildOutputsExtensions.FromProject`, Exit 1. Der Befund aus Runde 3 ist damit im selben Aufbau reproduziert |
| `-getProperty` mit der neuen Bedingung | Debug `false`/`false`; Release leer/leer; Debug mit `-p:…=true` `true`/`true`; Debug mit `-p:DesignTimeBuild=true -p:SkipCompilerExecution=true -p:ProvideCommandLineArgs=true` `true`/`true`; Umgebungsvariable `true`/`true` |
| `dotnet watch` ohne Opt-in, neue Bedingung (sauberer Lauf, `--verbose`) | „Design-time build completed“, „Using browser-refresh middleware“, Refresh-Server gestartet, „Application started“ auf 5039. Kein „unexpected error“, keine `KeyNotFoundException`, keine Meldung „Hot Reload in the browser is not supported …“ |
| Hot-Reload-fähige Änderung (`return "unbekannt";` → `"unbekannt-hr"`) ohne Opt-in | „C# and Razor changes applied in 2170ms“, kein Neustart. Die Rücknahme wird ebenfalls als Delta angewendet |
| Rude Edit (`PlaylistCoverValidator : System.EventArgs`) ohne Opt-in | `error ENC0014: Das Aktualisieren der Basisklasse und/oder der Basisschnittstelle(n) von class erfordert eine Neustart der Anwendung.` (Wortlaut der SDK-Meldung), dann „Restart is needed to apply the changes.“, Neubau als Kindprozess (`dotnet build <csproj> --property:NuGetInteractive=false`), Neustart ohne Absturz. Bei der Rücknahme dasselbe noch einmal. Das Manifest bleibt bei 0 |
| `dotnet watch` mit `--property:EnableHotReloadInRuntimeConfigDevFile=true` | Startet, Manifest 45/1/45, `browser-tools-key.*.json` vorhanden, C#-Änderung angewendet |
| Normaler Debug-Build danach (Zwischen-Build) | Manifest wieder 0 / Datei fehlt / 0 |
| `dotnet watch` mit Umgebungsvariable `EnableHotReloadInRuntimeConfigDevFile=true` | Startet, Manifest 45/1/45 mit neuem Zeitstempel, Schlüsseldateien neu, C#-Änderung angewendet |
| 7 Tests Debug (Filter aus Schritt 2) | 7/7 grün; Gegenprobe `-p:EnableHotReloadInRuntimeConfigDevFile=true` 7/7 rot (404 auf `/_framework/d…`, Manifest 45); danach ohne `-p` 7/7 grün, Manifest an allen vier Orten 0 bzw. Datei fehlt |
| Gate 2 am geplanten Endstand | `set -o pipefail`, Liste Exit 0, Grep der Action ohne Treffer (Action-Exit 0), 6 × „has no vulnerable packages“, 0 × `GHSA-`. Kein Microsoft-Paket `11.*` |
| 13 Verweise `10.0.15` | 6/3/4 bestätigt |

Damit ist die Kernannahme der überarbeiteten Lösung belegt: Die Design-Time-Ausnahme behebt den Absturz, und der echte
Build wertet weiterhin `false` aus.

### Nachprüfung der Punkte aus `plan-check.3.md`

| Punkt Runde 3 | Behebung im Plan | Bewertung |
|---------------|------------------|-----------|
| Lücke 1 (blockierend): `dotnet watch` stürzt ab | Bedingung `… and '$(DesignTimeBuild)' != 'true'` (Z. 5, 33, 63, 112, 142 gleichlautend). Ursache und verworfene Ansätze (1)–(3) begründet (Z. 34). Neues Kriterium W5 für einen Absturz ohne Opt-in | **Behoben**, empirisch bestätigt (siehe oben) |
| Lücke 2: Auslöser des zweiten Builds | Rude Edit als primärer Weg (Z. 250), Projektdateiänderung ausdrücklich als ungeeignet benannt, Szenario 10 angepasst | **Behoben.** Basistypänderung führt zu ENC0014 und erzwingt Neubau und Neustart (nachgestellt) |
| F1/F2-Bezeichnung | Einheitlich „Befehlssyntax (erwartetes Scheitern)“ in Z. 292, 294, 364 und Szenario 12 | **Behoben** |
| Planfehler bei Syntaxfehler einer dokumentierten Form: Umgang mit der uncommitteten Änderung | Z. 295 verweist auf die Folge bei „widerlegt“. Z. 310–313: `git restore VideoWebPlayer/VideoWebPlayer.csproj`, Prüfung mit `git diff --quiet`, nur ein `step:`-Commit, Commit (1) bleibt | **Behoben** |
| W2-Formulierung | Z. 306 an „mindestens eine echte Build-Zeile (7a-1 ‚bestätigt‘)“ gebunden, ohne echte Build-Zeile ausdrücklich „nicht prüfbar“ | **Behoben** |
| Log bei Wiederholung von 7a | Z. 247: Log leeren oder nur ab der jüngsten `START`-Zeile auswerten | **Behoben** |
| 5c-3 nicht unabhängig von 5c-2 | Zwischen-Build vor 7c-3 (Z. 285), Zeitstempelbedingung in 7c-3 und Szenario 13 | **Behoben**, nachgestellt (45 → 0 → 45 mit neuem Zeitstempel) |
| XML-Kommentar: kein `--`, nicht auf `-` enden, Verweis statt wörtlichem Befehl | Z. 116–117, 161, Schritt 5 | **Behoben.** Ein Kommentar nach dieser Vorgabe lädt fehlerfrei |
| Regel „Befehle aus dem Log übernehmen“ galt auch für den XML-Kommentar | Z. 341: Die Regel gilt nur für Release Notes und Leitfaden. Der XML-Kommentar umschreibt und verweist und ist mit Commit (2) festgeschrieben | **Behoben** |
| Empfehlung Entkopplung (Pakete vor Hot Reload) | Neue Reihenfolge 3–4 (Pakete, Commit (1)), 5–7 (Hot Reload, Commit (2) erst nach Schritt 7), 8–10 | **Umgesetzt**, siehe nächster Abschnitt |

### Neue Umsetzungsreihenfolge und Querverweise

- Alle Schrittverweise wurden einzeln gegen die neue Nummerierung geprüft: Designentscheidungen, Seiteneffekte,
  Schritte 1–10, Abschnitt „Tests“ und die Szenarien 1–15. Sie stimmen. Reste der alten Bezeichner (`5a`/`5b`/`5c`)
  gibt es nicht mehr.
- Der Rücknahmepfad ist korrekt beschrieben (Z. 159, 310–316, Szenario 11). Bei „widerlegt“ oder einem Syntaxfehler
  einer dokumentierten Form wird nur die uncommittete Hot-Reload-Änderung zurückgenommen. Commit (1) bleibt bestehen,
  es folgen kein Commit (2) und keine Doku-Commits. Der Diagnose-Worktree entsteht aus `HEAD`, enthält also Commit (1)
  und nicht die Änderung aus Schritt 5. Das ist in Z. 231, 240 und Szenario 10 richtig benannt.
- Einzige ungenaue Stelle: Z. 36 nennt für `-p:EnableHotReloadInRuntimeConfigDevFile=true` „Schritte 6 und 8“.
  Schritt 8 verwendet diese Form nicht. Gemeint sind Schritt 6 sowie die Szenarien 2 und 15. Das ist rein redaktionell.

### Entscheidung des Orchestrators zu Scope-Ausschluss 6 (Variante B)

- **In sich sauber dokumentiert, mit einer redaktionellen Unstimmigkeit:**
  - Die Status-Spalte von Scope-Ausschluss 6 trägt Datum, Entscheider und die korrigierte Begründung.
  - „Offene Punkte“ lautet „Keine“, mit Verweis auf diese Entscheidung.
  - Die Begründungsspalte beschreibt die technische Möglichkeit über `MSBUILD_EXE_PATH` und begründet,
    warum sie nicht gewählt wird.
  - Stehen geblieben sind zwei Verweise auf den erledigten Punkt. In der Designentscheidung „keine automatische
    Kopplung“ (Z. 35) heißt es am Ende noch „Die Entscheidung liegt beim Anwender (Offener Punkt 1)“, in der
    Begründung von Scope-Ausschluss 6 (Z. 25) noch „(Designentscheidungen, Offener Punkt 1)“.
  - Beides widerspricht dem Status „bestätigt“ und „Offene Punkte: Keine“. Eine Leserin oder ein Implementierer könnte
    daraus noch eine ausstehende Anwenderentscheidung ableiten. Eine Korrektur auf „entschieden am 2026-12-13, siehe
    Scope-Ausschluss 6“ genügt.
  - Für die Planvollständigkeit ist das unkritisch: Status und Begründung sind vorhanden, und die Handover-Vorgabe in
    Schritt 10 (Z. 351) verlangt ohnehin, die Entscheidung festzuhalten.
- **An der Hot-Reload-Lösung selbst wurde sonst nichts verändert:**
  - `plan.md` ist untracked, ein Diff gegen die Vorfassung ist daher nicht möglich. Geprüft wurde stattdessen die
    innere Konsistenz.
  - Eigenschaft und Bedingung stehen an allen fünf Stellen gleich.
  - Variante B kommt nur als Planungsbeleg vor (Tabelle „Empirische Belege“) und als bekanntes, ausdrücklich nicht als
    W1 gewertetes Signal im Diagnoselauf (Z. 245, 255, 305).
  - Es gibt keinen Umsetzungsschritt für Variante B.
  - Entscheidungsregel, Szenarien und Dokumentationsinhalte entsprechen der gewählten Lösung.
- **Inhaltliche Einordnung, keine Lücke:**
  - Die Anforderung lautet „keine Änderung an der Hot-Reload-Funktion für echte lokale Entwicklung mit `dotnet watch`,
    soweit technisch vermeidbar“.
  - Variante B zeigt, dass der Verlust der Browser-Tools ohne Opt-in technisch vermeidbar wäre. Der Plan begründet den
    Kompromiss mit Verhältnismäßigkeit: undokumentierter SDK-Nebeneffekt, Bruch bei SDK-Updates, 404 unter
    `dotnet watch test`. Die Begründung ist nachvollziehbar. Den letzten Punkt hat der Prüfer nicht selbst nachgestellt.
  - Offene Frage 1 der Anforderung lässt die Entscheidung „durch den Anwender oder Prüfer“ zu. Weil die Bestätigung vom
    Orchestrator stammt und die wörtliche Lesart der Anforderung strenger wäre, sollte der Anwender von dieser
    Auslegung erfahren, etwa über das Handover oder die Release Notes. Das Ergebnis dieser Prüfung hängt davon nicht ab.

### Rude Edit an `PlaylistCoverValidator`

- **Die Klasse eignet sich:**
  - Sie steht in `VideoWebPlayer/Services/PlaylistCover/PlaylistCoverValidator.cs`, Z. 21, als `public class
    PlaylistCoverValidator`: ohne Basistyp und Schnittstelle, nicht `sealed`, nicht `partial`, mit öffentlichem
    Konstruktor.
  - `System.EventArgs` hat einen öffentlichen parameterlosen Konstruktor, die Änderung kompiliert also.
  - `return "unbekannt";` kommt genau einmal vor (Z. 148).
  - Die Klasse wird nur per DI als Scoped-Service und in `PlaylistService` benutzt. Eine temporäre Basistypänderung hat
    keine Seiteneffekte über die Diagnose hinaus.
- **Einordnung als Rude Edit:**
  - Roslyn meldet `ENC0014` (Basisklasse bzw. Basisschnittstelle geändert, Neustart erforderlich), nachgestellt.
  - Die im Plan zitierte Seite „Supported code changes (C#)“ auf Microsoft Learn nennt die Basisklassenänderung nicht
    ausdrücklich. Sie verweist für die Einzelheiten auf das Roslyn-Wiki „EnC Supported Edits“ (`dotnet/roslyn`,
    `docs/wiki/EnC-Supported-Edits.md`). Dort steht unter „Not Supported Edits“: „Modify a type parameter, base type,
    delegate type“.
  - Für das Handover empfiehlt sich als Beleg `ENC0014` bzw. das Roslyn-Wiki statt der Learn-Seite. An der Eignung
    ändert das nichts.

### Weitere Beobachtungen für die Umsetzung (nicht blockierend)

- **Kindprozess-Build:**
  - Der Plan beschreibt den von `dotnet watch` ausgelösten Build als `dotnet build <Projekt> … --no-restore`
    (Z. 35 (b), 76, 266).
  - Beobachtet wurde bei allen drei Builds `dotnet build <csproj> --property:NuGetInteractive=false`, ohne
    `--no-restore`.
  - Nach der W2-Regel ist das ein ungenaues Mechanismusdetail und kein Befund. Es gehört als Korrektur ins Handover.
- **Rücknahme der Teständerungen nur mit neuem Zeitstempel:**
  - `git restore` oder der Editor sind geeignet. Eine zeitstempelerhaltende Kopie (`Copy-Item`, `cp -p`) ist es nicht.
  - Beim ersten eigenen Durchlauf hat der Prüfer genau so zurückkopiert. Der nächste Build übersprang `CoreCompile`, die
    DLL enthielt noch den Teststand, und `dotnet watch` meldete danach `ENC1008` (veraltetes Projekt) und „Restart is
    needed“ statt eines Hot-Reload-Deltas.
  - Das hätte sich als W3 fehldeuten lassen. Mit sauberem Neubau war das Verhalten wie erwartet.
- **Frische Entwicklungsdatenbank:**
  - Das Arbeitsverzeichnis des Implementierers hat keine `VideoWebPlayer/Data/WebVideoPlayer.db`, ebenso wenig der
    Diagnose-Worktree.
  - Beim ersten Start mit frischer Datenbank beendete sich die Anwendung einmal direkt nach „Application started“
    („UNIQUE constraint failed: index 'UX_Setups_SingleRow'“, „database is locked“, dann „Application is shutting
    down…“). Das ist ein bestehendes Startverhalten und hat mit dieser Änderung nichts zu tun. Ein zweiter Versuch mit
    frischer Datenbank lief normal.
  - Die Änderung danach löste dann einen Neubau statt eines Deltas aus.
  - Empfehlung für 7a und 7c-1: Vor der Teständerung im Log prüfen, dass kein „Exited“ bzw. „Waiting for a file to
    change before restarting“ steht. Andernfalls ist der Lauf „nicht prüfbar“ und wird wiederholt. Er ist dann kein W3,
    und in 7a-2 fehlt sonst womöglich die Zeile „Restart is needed“.
- **Störmeldungen im Watch-Log:**
  - Die Anwendung schreibt unter `dotnet watch` in `VideoWebPlayer/Data/` und `VideoWebPlayer/Logs/`.
  - `dotnet watch` meldet dazu fortlaufend „No managed code changes to apply.“. Diese Zeile taugt nicht als Reaktion auf
    die Teständerung. Maßgeblich sind „C# and Razor changes applied“ bzw. „Restart is needed“ nach „File updated:
    …PlaylistCoverValidator.cs“.
- **Halt-Pfad:**
  - Hält die Umsetzung in Schritt 7 an, ist Commit (1) laut Z. 312 „in Schritt 4 nachgewiesen“. Schritt 4 belegt aber
    nur Gate 2, den Paketgraphen und den Build, nicht den Regressionsnachweis. Die volle Suite und die Release-Lanes
    folgen erst in Schritt 8.
  - Im Halt-Pfad sollte das Handover den Regressionsnachweis für Commit (1) ausdrücklich als offen führen. Alternativ
    laufen die Release-Lanes vor dem `step:`-Commit.
  - Der Schritt ist dann ohnehin nur „pausiert“, nicht „Fertig“, deshalb ist das keine Lücke.

### Aus früheren Runden bestätigte Punkte (unverändert korrekt im Plan)

- **Pakete:** Anhebung auf 10.0.16 mit Advisory-Tabelle (Z. 37). 13 Verweise (6/3/4) mit NU1605-Begründung für den
  vollen Umfang (Z. 38, 118, 123, 127). Zwei transitive Festlegungen samt XML-Kommentar und Ort (Z. 39, 119, 128).
- **Lizenz:** MIT (Z. 156). Am NuGet-Cache für die vier Advisory-Pakete nachgesehen.
- **Gate 2:** Sprachabhängigkeit mit `DOTNET_CLI_UI_LANGUAGE=en`, Gegenprobe Exit 1 vorher und genau 6
  Positivtreffer nachher (Z. 40, 158, Schritte 2 und 4). Die Grep-Zeile der Action
  (`.github/actions/security-scan/action.yml:29`) ist unverändert.
- **Scope:** Scope-Ausschlüsse 1–5 und 7 tragen Status und Begründung.
- **Dokumentation:** Die Stellen stimmen mit dem Repository überein: `docs/RELEASE_NOTES.md` Z. 5 (EN) und Z. 182 (DE)
  mit „CI/build only, no application change“ bzw. „nur CI/Build, keine Anwendungsänderung“, `docs/GUIDE_Installation.md`
  Z. 12–13 (Voraussetzungen). Dazu kommen Handover und die Prüfung von `README.md` und `docs/help/`.
- **Querschnitt:** Eine `inventory/querschnitt.md` gibt es nicht, die Querschnittsliste entfällt zu Recht.

### Nebenwirkungen der Prüfung

- **Arbeitsverzeichnis des Repositorys:**
  - Dort wurde nichts gebaut und nichts verändert. Es wurden nur Dateien gelesen und diese Datei geschrieben.
  - Der Git-Status ist bis auf `plan-check.md` im untracked Feature-Ordner unverändert.
- **Proben:**
  - Alle Proben liegen unter `C:\Users\Martin\AppData\Local\Temp\claude\s\006807547282\scratchpad\pc5\`:
    `git archive`-Kopie `repo\`, Skript `run-watch.ps1`, Watch-Logs `watch-*.log`, Testlogs `test7-*.log`,
    `scan-nachher.log`.
  - Die Entwicklungsdatenbank der Kopie wurde für den Frisch-Start-Versuch nach `db-backup\` verschoben.
- **Prozesse:**
  - Selbst gestartete Prozesse (`dotnet watch`, `dotnet-watch.dll`, `dotnet run`, `VideoWebPlayer.exe`) wurden
    gezielt über die Prozesskette ihrer gestarteten PID beendet. Danach war Port 5039 frei, und es lief kein Prozess
    mit `pc5` in der Befehlszeile mehr.
  - Laufende `dotnet`-/`testhost`-Prozesse eines anderen Repositorys (`Softwareschmiede.Tests`) wurden nicht
    angefasst.
