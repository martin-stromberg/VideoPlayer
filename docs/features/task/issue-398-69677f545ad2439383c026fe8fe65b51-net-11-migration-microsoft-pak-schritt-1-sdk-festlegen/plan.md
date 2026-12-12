# Umsetzungsplan: Build-Umgebung auf das .NET-11-SDK festlegen

## Übersicht

Eine neue `global.json` im Repository-Wurzelverzeichnis legt das SDK auf die 11.0-Linie fest (Mindestversion
`11.0.101`, `rollForward: latestFeature`, keine Vorabversionen). Alle neun `actions/setup-dotnet@v6`-Einrichtungen
in vier Workflows und der Composite Action `build-and-package` installieren künftig über einen mehrzeiligen
`dotnet-version`-Wert zwei SDK-Linien: `11.0.x` (zum Bauen) und übergangsweise `10.0.x` (nur, damit die darin
enthaltene .NET-10-Laufzeit `Microsoft.NETCore.App` und `Microsoft.AspNetCore.App` für die `net10.0`-Tests und
-Werkzeuge vorhanden ist). Das 10er-SDK wird installiert, aber durch `global.json` nie zum Bauen gewählt.
Schrittnamen (`Setup .NET 11 SDK (+ .NET 10 runtime, transitional)`) und die Beschreibung der Build-Aktion nennen
die 10er-Linie deshalb nach ihrem Zweck „.NET 10 runtime“, nicht „.NET 10 SDK“. Entwicklertexte (Pre-Push-Hook, Beschreibung der Build-Aktion, README, Installationsleitfaden einschließlich
Visual-Studio-Zeile) und die Release Notes werden angepasst. Zielframework (`net10.0`), Paketversionen,
Anwendungscode und Ausnahmeliste der statischen Analyse bleiben unverändert. Die Wirkung wird lokal über eine
CI-äquivalente Befehlsfolge und eine simulierte Parallelinstallation von 10er- und 11er-SDK nachgewiesen.

## Scope-Klärung

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Ein Build-, Test- oder Publish-Lauf der Solution `VideoPlayer.sln` (lokal, über Git-Hooks oder in einem CI-Job), dessen SDK über `global.json` und die Setup-Schritte bestimmt wird. |
| Auslösende Ereignisse | Lokal: `dotnet restore/build/test/run/format/publish` im Repository, `git commit` (`.githooks/pre-commit`: SecretScan, MarkdownLinkCheck), `git push` (`.githooks/pre-push`). CI: PR nach `staging` (`pr-staging-ci.yml`), Push auf `staging` (`staging-ci.yml`, inkl. Job `prerelease` über `build-and-package`), Release (`release.yml`, inkl. `build-and-package`), wöchentliche Sicherheitsprüfung (`security-scan.yml`, nutzt `.github/actions/security-scan`). |
| Erwartete Wirkung | Jeder `dotnet`-Aufruf im Repository wählt ein SDK der 11.0-Linie (≥ `11.0.101`), auch wenn daneben ein 10er-SDK installiert ist; ist kein passendes 11er-SDK vorhanden, bricht `dotnet` mit „A compatible .NET SDK was not found“ ab, statt auf ein 10er-SDK auszuweichen. CI-Jobs installieren die neueste 11.0.x-SDK-Version plus die neueste 10.0.x-SDK-Version; Letztere dient nur als Träger der .NET-10-Laufzeit (Microsoft.NETCore.App und Microsoft.AspNetCore.App), damit `net10.0`-Tests und -Werkzeuge laufen. Entwickler sehen in Hook, README und Leitfaden das .NET-11-SDK als Voraussetzung. Anwender und ausgelieferte Pakete: keine Änderung (weiter self-contained mit .NET-10-Laufzeit). |
| Umgang mit fehlenden Objekten | `global.json`: **erzeugen** (existiert nicht). 11er-SDK auf dem CI-Runner: **erzeugen** je Job über die erste Zeile `11.0.x` von `dotnet-version`. .NET-10-Laufzeit in CI: **zusätzlich bereitstellen** über die zweite Zeile `10.0.x` von `dotnet-version` in jeder der 9 Setup-Stellen (installiert das 10er-SDK samt gebündelter Laufzeiten), als Übergang kommentiert, Entfernung in Projektschritt 2. 11er-SDK lokal fehlt: **verwerfen** (harter Abbruch durch `global.json`, Hinweis in Hook/README/Leitfaden). 10er-SDK lokal oder auf dem Runner zusätzlich vorhanden: **wiederverwenden nur als Laufzeitträger**, nie zum Bauen (Auswahlregel von `global.json`). `global.json` fehlt im Arbeitsbaum (Asset-Reparaturpfad von `release.yml` mit Checkout alter Tags): **wiederverwenden** des neuesten installierten SDK, das ist 11.0.x (höher als 10.0.x). Build-Artefakte: werden je Lauf neu erzeugt, keine Wiederverwendung. |

### Scope-Ausschlüsse

Quellen: „requirement.md“ meint den Abschnitt „Fachlicher Scope → Scope-Ausschlüsse“ bzw. die angegebene Stelle der
`requirement.md` dieses Schritts; „Projektplan“ meint `docs/projects/task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak/project-plan.md`, Schritt 1 (Zeilen 38–88).

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Kein Wechsel des Zielframeworks `net10.0` → `net11.0` (alle 6 Projekte) und keine Änderung der hart codierten `net10.0`-Playwright-Pfade (`pr-staging-ci.yml:216`, `staging-ci.yml:193`) | requirement.md: „Kein Wechsel des Zielframeworks von `net10.0` auf `net11.0` in Projekten“; Projektplan Schritt 2. Die Pfade bleiben gültig, solange das TFM `net10.0` ist | bestätigt (2026-12-12, gibt einen Ausschluss der requirement.md wieder) |
| 2 | Keine Änderung von Paketversionen, auch nicht der vom NuGet-Audit gemeldeten Pakete (siehe Designentscheidung „Gate 2“) | requirement.md: „Keine Anhebung von Paketversionen (NuGet-Hauptversionen)“; Projektplan: Paketwelle in Schritt 2 („Keine Mischstände“) | bestätigt (2026-12-12, gibt einen Ausschluss der requirement.md wieder) |
| 3 | Kein Entfernen der übergangsweisen 10er-Linie (`10.0.x` in `dotnet-version`) | requirement.md: „Kein Entfernen der übergangsweisen .NET-10-Laufzeit“; wird für `net10.0`-Tests/-Werkzeuge gebraucht, Entfernung zusammen mit dem TFM-Wechsel | bestätigt (2026-12-12, gibt einen Ausschluss der requirement.md wieder) |
| 4 | Keine Änderung/Erweiterung/Kürzung der Ausnahmeliste `WarningsNotAsErrors` und keine pauschale Unterdrückung (`NoWarn`, `SuppressMessage`, NuGet-Audit-Ausnahmen) | requirement.md: „Keine Erweiterung, Änderung oder Kürzung der Ausnahmeliste `WarningsNotAsErrors`“ und „Keine pauschale Unterdrückung neuer Befunde“ (inhaltsgleich Projektplan: „Seine Ausnahmeliste wird nicht erweitert, Befunde werden nicht pauschal unterdrückt“) | bestätigt (2026-12-12, gibt einen Ausschluss der requirement.md wieder) |
| 5 | Kein Lauf der echten CI auf Linux-Runnern als Abnahme; Ersatz ist der lokale CI-äquivalente Lauf unter Windows | requirement.md: „Kein Lauf der CI auf den Linux-Runnern als Teil der Abnahme“; Projektplan: vom Anwender bestätigt | bestätigt (Projektplan Schritt 1, Anwenderbestätigung dort vermerkt) |
| 6 | Badge `README.md:7`, Laufzeitangaben der Anwendung und `docs/INSTALL_Server.md` bleiben unverändert | requirement.md: „Keine Änderung des Badge in der README (Zeile 7) und keine Änderung der Laufzeitangaben der Anwendung“ und „Keine Änderung am Zielserver-Leitfaden“ | bestätigt (2026-12-12, gibt einen Ausschluss der requirement.md wieder) |
| 7 | Pre-Push-Hook: nur Text der Fehlermeldung, keine neue SDK-Versionsprüfung im Hook | requirement.md, „Betroffene Klassen → Hook“ und Offene Frage 5; Versionsprüfung übernimmt `global.json` beim ersten `dotnet`-Aufruf des Hooks | bestätigt (2026-12-12, konkretisiert ohne inhaltliche Abweichung die requirement.md) |
| 8 | Workflows ohne SDK-Bezug (`review-*.yml`, `staging-to-main-promotion.yml`, `sync-staging-with-main.yml`, `verify-pr-source.yml`, `pages.yml`) und `.github/actions/security-scan`/`create-review-issue` bleiben unverändert | requirement.md, „CI-Workflows“ und Offene Frage 6 (prüfen, dass nichts hart codiert auf .NET 10 verweist); Bestandsaufnahme: kein Fund | bestätigt (2026-12-12, Ergebnis der geforderten Prüfung) |
| 9 | Keine inhaltliche Breaking-Change-Analyse von SDK/Laufzeit 11 | requirement.md: „Keine inhaltliche Breaking-Change-Analyse des SDK und der Laufzeit“; folgt in Projektschritt 5 | bestätigt (2026-12-12, gibt einen Ausschluss der requirement.md wieder) |
| 10 | Keine Deaktivierung/Abschwächung von Tests, auch nicht der drei bekannt instabilen E2E-Tests | requirement.md: „Keine Deaktivierung oder Abschwächung von Tests“; AGENTS.md §7 | bestätigt (2026-12-12, gibt einen Ausschluss der requirement.md wieder) |
| 11 | `build_script.bat` (Altbestand, MAUI-Projekt außerhalb des Repos, `net9.0-android`) bleibt unverändert | Nicht Teil der CI, Projekt existiert nicht im Repository (Bestandsaufnahme) | bestätigt (2026-12-12, Befund ohne Bezug zur Anforderung) |
| 12 | Gate 2 (Sicherheitsprüfung) wird in diesem Schritt nicht grün gemacht | Die gemeldeten Advisories wurden am 2026-12-10 veröffentlicht und gelten unabhängig vom SDK; die Behebung verlangt Paketanhebungen (Ausschluss 2) und gehört in Projektschritt 2. Siehe Designentscheidung „Gate 2“ | bestätigt (2026-12-12, Prüfschleife Schritt 5a; Begründung in dieser Planfassung mit Datumsbeleg präzisiert) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| `global.json` – Version | `"version": "11.0.101"` | Stand 2026-12-12 laut offiziellem Release-Index (`https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json`): Kanal 11.0, `latest-sdk` 11.0.101, `latest-release` 11.0.1 vom 2026-12-08, `release-type` sts, `support-phase` active (keine Vorabversion). Identisch mit dem lokal installierten SDK. Die Version wirkt als Untergrenze, nicht als exakter Pin. |
| `global.json` – Rollforward | `"rollForward": "latestFeature"`, `"allowPrerelease": false` | `latestFeature` akzeptiert jedes 11.0.x-SDK ≥ 11.0.101 einschließlich künftiger Feature-Bänder (11.0.2xx …), aber nie 12.x und nie etwas unterhalb von 11.0.101 – ein 10er-SDK wird also nie gewählt, auch wenn es installiert ist, und bei fehlendem 11er-SDK bricht `dotnet` ab statt auszuweichen. Der Standard `latestPatch` würde brechen, sobald die CI über `11.0.x` ein neueres Feature-Band installiert; `disable` zwänge jeden Entwickler auf genau 11.0.101; `latestMajor` würde 12.x zulassen. `allowPrerelease: false` schließt Vorschau-SDKs aus. Kein `test`-Abschnitt (Test-Runner-Modus bleibt unverändert). |
| CI-SDK-Auswahl | In allen 9 Setup-Stellen `dotnet-version` mit erster Zeile `11.0.x` (statt `global-json-file`) | Installiert die jeweils neueste stabile 11.0.x-Version, die `global.json` akzeptiert. `global-json-file` würde im Asset-Reparaturpfad von `release.yml` scheitern (README `v6`: „If the file that was supplied to `global-json-file` input doesn't exist, the action will fail with error“): Dort wird ein alter Tag ohne `global.json` ausgecheckt, und nur `.github/actions` aus dem auslösenden Commit wird zurückgeholt. Einheitlicher Ansatz an allen Stellen. |
| Übergangsweise .NET-10-Laufzeit | Zweite Zeile `10.0.x` im selben mehrzeiligen `dotnet-version`-Wert (YAML-Blockskalar `\|`), darüber ein YAML-Kommentar als Übergangskennzeichnung (Entfernung mit dem TFM-Wechsel, Issue #398 Projektschritt 2) | `actions/setup-dotnet@v6` (Tag `v6` = `v6.1.0`, 2026-11-03) kennt laut `action.yml` am Tag `v6` nur die Eingaben `dotnet-version`, `dotnet-quality`, `dotnet-channel`, `skip-lts-prepass`, `global-json-file`, `source-url`, `owner`, `config-file`, `cache`, `cache-dependency-path`, `workloads`, `architecture`, `check-latest`. Eine reine Laufzeitinstallation (`dotnet-runtime`) gibt es dort nicht; sie existiert nur auf `main` (Commit `84bc3a3`, in keinem Release-Tag) und wird nicht verwendet (eine Festlegung auf einen unveröffentlichten Commit-SHA wiche von der Tag-Konvention aller Workflows ab). Der README von `v6` dokumentiert ausdrücklich „Multiple version installation“ über einen mehrzeiligen `dotnet-version`-Wert. Ein .NET-SDK enthält die Laufzeiten `Microsoft.NETCore.App` und `Microsoft.AspNetCore.App` seiner Linie; Beleg in der Praxis: Der aktuelle Stand (`dotnet-version: '10.0.x'`, Staging-Lauf `48360396669` vom 2026-12-09, SDK 10.0.405) führt die `WebApplicationFactory`-Tests im Job „build & test“ erfolgreich aus. Das ist wörtlich die in requirement.md („als zusätzlicher 10er-Eintrag in derselben Einrichtung“) und Projektplan Schritt 1 zugelassene Variante. Anforderungsfrage 2 („installiertes, nicht genutztes 10er-SDK zulässig?“) ist damit **nicht** hinfällig, sondern wird mit „ja, zulässig“ beantwortet: Die requirement.md erlaubt beide Formen ausdrücklich, Bedingung ist „kein Build mit einem 10er-SDK“. Diese Bedingung sichert `global.json` (Mindestversion 11.0.101, `latestFeature`) und wird lokal belegt (Testplan P0.6, Akzeptanzszenario 5). Eigener Laufzeit-Installationsschritt (z. B. `dotnet-install`-Skript) verworfen: zusätzlicher Code an 9 Stellen und eigener Download-Mechanismus statt dokumentierter Aktionsfunktion. |
| LTS-Vorlauf von `setup-dotnet@v6` | Wird nicht genutzt und nicht verändert (`skip-lts-prepass` bleibt ungesetzt, Standard `false`); die Laufzeitbereitstellung stützt sich ausschließlich auf den expliziten Eintrag `10.0.x` | Laut README `v6` installiert die Aktion vor dem SDK „a minimal LTS runtime“. Das Log von Lauf `48360396669` zeigt den Aufruf `install-dotnet.sh --skip-non-versioned-files --runtime dotnet --channel LTS` → `dotnet-runtime-10.0.16-linux-x64.tar.gz`, also nur `Microsoft.NETCore.App`, **kein** `Microsoft.AspNetCore.App` (nötig für `WebApplicationFactory`-Tests und die Anwendung). Zudem folgt der Vorlauf dem Kanal „LTS“ und wechselt mit dem nächsten LTS-Release von selbst die Hauptversion. Er ist daher kein tragfähiger Mechanismus; ihn abzuschalten wäre eine nicht geforderte Verhaltensänderung. |
| Umfang der 10er-Linie | Alle 9 Setup-Stellen erhalten die zweite Zeile `10.0.x`, auch Jobs ohne Testausführung (`static-checks`, `security-scan.yml`, `build-and-package`) | Zwingend nötig ist die Laufzeit in den Test-Jobs (`build-and-test`, `os-interface-tests`, `release.yml` Release-Gate; ReportGenerator 5.5.11 als Tool ebenfalls). Für die übrigen Jobs lässt sich lokal nicht belegen, dass kein Werkzeug die 10er-Laufzeit braucht (lokal ist sie immer vorhanden), und `ubuntu-latest` garantiert keine vorinstallierte 10er-Laufzeit. Einheitliche Stellen erfüllen „Jede SDK-Einrichtung stellt die 11er-SDK-Linie bereit“ sichtbar gleichförmig und machen die Entfernung in Schritt 2 zu einer einzigen Suche nach der Zeile `10.0.x` unter `dotnet-version`. Kosten: ein zusätzlicher SDK-Download (~240 MB laut Staging-Log) je Job, wenige Sekunden. |
| Reihenfolge der Zeilen | `11.0.x` zuerst, `10.0.x` danach | Lesbarkeit (Bau-SDK zuerst). Die Reihenfolge beeinflusst die SDK-Auswahl nicht; diese bestimmt allein `global.json`. Die Ausgabe `dotnet-version` der Aktion („latest version that is installed“) wird in keinem Workflow ausgewertet (geprüft: kein `outputs.dotnet-version` in `.github/`). |
| Schrittnamen und Übergangstexte | Schrittname `Setup .NET 10` → `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)` (YAML-Plain-Scalar ohne Anführungszeichen wie bisher; gültig, da weder „: “ noch „ #“ enthalten); Beschreibung `build-and-package/action.yml:3` „Provisions the .NET 10 SDK, …“ → „Provisions the .NET 11 SDK (plus, transitionally, the .NET 10 runtime), …“; Übergangskommentar spricht von „the .NET 10 runtime“. Kein neuer Text in `.github/`, Hook, README oder Leitfaden enthält die Wendung „.NET 10 SDK“ (mit Leerzeichen); wo das mitgelieferte 10er-SDK erwähnt werden muss (README/Leitfaden-Laufzeithinweis), heißt es „.NET-10-SDK“ | Fachlich passend: Die zweite `dotnet-version`-Zeile dient ausschließlich als Träger der .NET-10-Laufzeit, gebaut wird nie mit ihr. Zugleich bleibt die Restprüfung P7.2 eindeutig: Ihr Muster `NET 10 SDK` erfasst genau die alten Voraussetzungstexte (vorher 4 Treffer plus 1 Visual-Studio-Treffer) und muss nach der Umsetzung „keine Treffer“ liefern, ohne Ausnahmeliste für Übergangstexte. Lesbarkeit der CI-Logs; Kommentare und Schrittnamen bleiben englisch wie die bestehenden. |
| SDK-Nachweis in der CI | Kein zusätzlicher Workflow-Schritt (z. B. `dotnet --version`-Ausgabe) | Ein stilles Bauen mit dem 10er-SDK ist durch `global.json` ausgeschlossen: Fehlt ein passendes 11er-SDK, bricht `dotnet` ab, statt auszuweichen. Der Mechanismus wird lokal belegt (P0.4–P0.6). Keine Extras über die Anforderung hinaus. |
| Gate 2 (Sicherheitsprüfung) | Gate 2 wird in diesem Schritt als vorbestehender, **vom SDK unabhängiger** Befund gewertet; Abnahmemaßstab: keine zusätzlichen oder abweichenden Befunde als Folge des SDK-Wechsels. Ehrliche Nennung im Abnahmebericht und im Handover: AK3 („fehlerfrei“) ist für Gate 2 wörtlich **nicht** erfüllt | Beleg für die SDK-Unabhängigkeit ist **nicht** der lokale Vorher-Nachher-Vergleich (beide Läufe mit SDK 11.0.101, beweist nichts über SDK 10), sondern das Datum: Der Staging-Lauf `48360396669` (2026-12-09, Job „static checks“, SDK 10.0.405, identische Paketversionen 10.0.15) meldete „No vulnerable packages found“; die jetzt gemeldeten Advisories GHSA-47j5-f64q-w7xc (2026-12-10T01:02Z), GHSA-jhxf-6qff-p2jg (2026-12-10T01:42Z) und GHSA-rqwp-67g9-2w53 (2026-12-10T01:31Z) wurden erst danach veröffentlicht (`gh api advisories/<id>`, Feld `published_at`). Gepatcht ist jeweils ab 10.0.16; die Anhebung wäre eine Paketänderung (Scope-Ausschluss 2) und folgt in Projektschritt 2. Folge außerhalb dieses Auftrags: Auch `staging`/`main` (nächster Push auf `staging`, wöchentliche `security-scan.yml`) zeigen ab sofort unabhängig von diesem Projekt Gate 2 rot. Das ist dem Anwender als Information mitzuteilen; die Entscheidung darüber liegt außerhalb dieses Schritts. |
| Leitfaden Visual Studio | `docs/GUIDE_Installation.md:17` „Optional: Visual Studio 2022 oder neuer mit ASP.NET-/Web-Workload.“ → „Optional: eine Visual-Studio-Version mit Unterstützung für das .NET-11-SDK, mit ASP.NET-/Web-Workload.“ | Mit `global.json` scheitern IDEs, deren MSBuild das 11er-SDK nicht laden kann; „2022 oder neuer“ trifft danach nicht mehr sicher zu. Neutral formuliert ohne unverifizierte Versionsnummer (Entscheidung der Prüfschleife 2026-12-12). |
| Dokumentation der 10er-Laufzeit für Entwickler | README und Installationsleitfaden nennen neben dem .NET-11-SDK die übergangsweise benötigte .NET- und ASP.NET-Core-Laufzeit 10.0 (bzw. ein vorhandenes .NET-10-SDK, das sie mitbringt) | Das .NET-11-SDK bringt keine 10er-Laufzeit mit; ohne sie laufen lokal weder Tests, Hook-Werkzeuge (SecretScan, MarkdownLinkCheck) noch `dotnet run` der Anwendung. Ein bereits installiertes .NET-10-SDK stört dank `global.json` nicht und liefert die Laufzeit mit. |
| Lokale YAML-Prüfung | PyYAML (lokal vorhanden, 6.0.3) per Skript im Scratchpad: Parsen aller Workflow-/Action-Dateien plus Strukturprüfung der Setup-Schritte gegen die Eingabeliste von `actions/setup-dotnet` **am Tag `v6`** | `actionlint` ist nicht installiert. PyYAML belegt die Syntax; der Abgleich mit der per `gh api repos/actions/setup-dotnet/contents/action.yml?ref=v6` geholten Eingabeliste verhindert, dass ein von GitHub nur mit Warnung ignorierter Schlüssel einen falsch-positiven Nachweis ergibt. |
| Nachweis „10er- und 11er-SDK nebeneinander“ | Lokale Simulation einer Parallelinstallation im Scratchpad (siehe P0.6), ohne Download eines echten 10er-SDK | Ein echtes 10er-SDK ist lokal nicht installiert, und Downloads per `curl`/`wget` sind in dieser Umgebung gesperrt. Die SDK-Auswahl trifft der `dotnet`-Muxer (`hostfxr`) allein anhand der Ordnernamen unter `sdk/` und der Existenz von `dotnet.dll`; ein Platzhalterordner `sdk/10.0.405` mit leerer `dotnet.dll` ist für die Auswahl ein vollwertiger Kandidat. Dass er tatsächlich als Kandidat zählt, belegt eine Gegenprobe (Festlegung auf 10.0.100 → Auswahl fällt auf den Platzhalter). Machbarkeit bei der Planung am 2026-12-12 vorgeprüft: Repo-äquivalente `global.json` → „SDK path resolved to […\sdk\11.0.101]“, Ausgabe `11.0.101`, Exit 0; Gegenprobe → „SDK path resolved to […\sdk\10.0.405]“. |

## Programmabläufe

### SDK-Auswahl bei einem lokalen `dotnet`-Aufruf

1. Entwickler bzw. Hook ruft `dotnet <befehl>` im Repository (oder einem Unterordner) auf.
2. Der `dotnet`-Muxer sucht ab dem aktuellen Verzeichnis aufwärts `global.json` und findet die Datei im Wurzelverzeichnis.
3. Auswahlregel: höchstes installiertes SDK mit Version 11.0.x und ≥ `11.0.101` (`latestFeature`), keine Vorabversion. Installierte SDKs anderer Hauptversionen (z. B. 10.0.x) werden übergangen.
4. Gefunden: Befehl läuft mit diesem SDK (lokal 11.0.101); `net10.0`-Projekte werden mit dem 11er-SDK gebaut, Tests/Werkzeuge laufen auf der installierten Laufzeit 10.0.x.
5. Nicht gefunden (z. B. nur 10er-SDK installiert): Abbruch mit „A compatible .NET SDK was not found“ und Verweis auf `global.json`; kein Ausweichen auf ein anderes SDK.

Beteiligte Komponenten: `global.json`, `dotnet`-Muxer/`hostfxr`, `.githooks/pre-commit`, `.githooks/pre-push`.

### SDK- und Laufzeiteinrichtung in einem CI-Job

1. `actions/checkout@v7` holt den Baum (inkl. `global.json`).
2. `actions/setup-dotnet@v6` installiert zuerst (unverändert) die LTS-Grundlaufzeit (derzeit `Microsoft.NETCore.App` 10.0.x, ohne ASP.NET Core), danach je Zeile von `dotnet-version`: die neueste 11.0.x-SDK-Version und die neueste 10.0.x-SDK-Version, jeweils mit ihren gebündelten Laufzeiten (für 10.0.x: `Microsoft.NETCore.App` und `Microsoft.AspNetCore.App` 10.0.x).
3. Folgende `dotnet`-Schritte (Restore, Format, `list package`, Build, Test, `tool install`, Publish) wählen über `global.json` das 11er-SDK; das eben installierte 10er-SDK und vorinstallierte SDKs des Runners werden durch Mindestversion 11.0.101 und `latestFeature` nicht gewählt.
4. `dotnet test` führt den `net10.0`-Testhost auf der Laufzeit 10.0.x aus; `reportgenerator` läuft als Tool ebenfalls auf einer installierten Laufzeit.
5. `build-and-package`: Publish `-r win-x64`/`-r linux-x64 --self-contained` mit dem 11er-SDK; die gebündelte Laufzeit stammt aus den Runtime-Packs für `net10.0` (10.0.x), nicht aus der installierten Laufzeit.
6. Reparaturpfad `release.yml`: Nach `git checkout --detach <tag>` fehlt `global.json` ggf.; `dotnet` wählt dann das neueste installierte SDK, also 11.0.x (11.0.x > 10.0.x).

Beteiligte Komponenten: `.github/workflows/pr-staging-ci.yml`, `staging-ci.yml`, `release.yml`, `security-scan.yml`, `.github/actions/build-and-package/action.yml`, `.github/actions/security-scan/action.yml` (unverändert, nutzt das Aufrufer-SDK).

## Neue Klassen

Keine Klassen. Einzige neue Datei:

| Datei | Typ | Zweck |
|--------|-----|-------|
| `global.json` (Repository-Wurzel) | SDK-Konfiguration (JSON) | `sdk.version` `11.0.101`, `sdk.rollForward` `latestFeature`, `sdk.allowPrerelease` `false` |

## Änderungen an bestehenden Klassen

Keine Anwendungsklassen. Geänderte Dateien (vollständige Liste). Einheitliche Form jeder Setup-Stelle (Struktur,
kein Code): Schrittname `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)`; `uses:
actions/setup-dotnet@v6` unverändert; unter `with:` ausschließlich `dotnet-version` als Blockskalar mit den
Zeilen `11.0.x` und `10.0.x`; darüber ein englischer YAML-Kommentar sinngemäß „10.0.x only provides the .NET 10
runtime (Microsoft.NETCore.App + Microsoft.AspNetCore.App) for net10.0 tests/tools; global.json prevents building
with it. Remove together with the TFM switch (Issue #398, step 2).“ Der Kommentar enthält weder die Wendung
„.NET 10 SDK“ noch `dotnet-version` noch eines der in P8.2 ausgeschlossenen Wörter und steht oberhalb des Schlüssels
`dotnet-version`, nicht innerhalb des Blockskalars.

### `.github/workflows/pr-staging-ci.yml` (Workflow)

- **Zeilen 75–78** (Job `static-checks`), **124–127** (Job `build-and-test`), **204–207** (Job `os-interface-tests`): auf die einheitliche Form umstellen.
- Unverändert: alle `dotnet`-Befehle (81, 88, 111–112 inkl. `WarningsNotAsErrors`, 130, 133, 144, 147, 210, 213, 219), Playwright-Pfad 216.

### `.github/workflows/staging-ci.yml` (Workflow)

- **Zeilen 69–72** (`static-checks`), **104–107** (`build-and-test`), **181–184** (`os-interface-tests`): einheitliche Form.
- Unverändert: 75, 79, 82, 91 (inkl. `WarningsNotAsErrors`), 110, 113, 123, 126, 187, 190, 193, 196; Job `prerelease` (303) erhält das SDK über `build-and-package`.

### `.github/workflows/release.yml` (Workflow)

- **Zeilen 36–39**: einheitliche Form.
- Unverändert: 95, 99, 116, 128.

### `.github/workflows/security-scan.yml` (Workflow)

- **Zeilen 29–32**: einheitliche Form.
- Unverändert: 35, 38.

### `.github/actions/build-and-package/action.yml` (Composite Action)

- **Zeile 3** (Beschreibung, gefalteter Blockskalar `>`): „Provisions the .NET 10 SDK, publishes …“ → „Provisions the .NET 11 SDK (plus, transitionally, the .NET 10 runtime), publishes …“. Der neue Satzanfang steht vollständig in Zeile 3 (die Zeile wird dadurch länger); die Zeilen 4–8 werden nicht neu umbrochen.
- **Zeilen 23–26**: einheitliche Form.
- Unverändert: Publish-Befehle 29 und 33 (`-r win-x64`/`-r linux-x64`, `--self-contained true`, `-p:NoWarn=NU1903`); sie funktionieren mit dem 11er-SDK für `net10.0` (lokal nachzuweisen, P5).

### `.githooks/pre-push` (Hook)

- **Zeile 56**: „Install the .NET 10 SDK …“ → „Install the .NET 11 SDK (see global.json) or set SKIP_COVERAGE_HOOK=1 for this push.“ Keine weitere Logik. Dateimodus `100755` bleibt erhalten.

### `README.md`

- **Zeile 56** (Schnellstart): „das .NET 10 SDK“ → „das .NET 11 SDK (11.0.101 oder neuer, festgelegt über `global.json`), übergangsweise zusätzlich die .NET- und ASP.NET-Core-Laufzeit 10.0 (oder ein vorhandenes .NET-10-SDK, das sie mitbringt), weil Tests, Hook-Werkzeuge und Anwendung noch auf `net10.0` zielen“. Badge Zeile 7 unverändert.

### `docs/GUIDE_Installation.md`

- **Zeile 6** „Letzte Aktualisierung“ auf das Umsetzungsdatum (Dokumentkonvention).
- **Zeile 12**: „.NET 10 SDK.“ → „.NET 11 SDK (11.0.101 oder neuer; festgelegt über `global.json` im Repository-Wurzelverzeichnis).“
- Neuer Punkt direkt darunter: „.NET- und ASP.NET-Core-Laufzeit 10.0 – übergangsweise, solange die Projekte auf `net10.0` zielen (Tests, Hook-Werkzeuge, `dotnet run`); ein bereits installiertes .NET-10-SDK bringt sie mit und stört dank `global.json` nicht.“
- **Zeile 17** (verschiebt sich durch den neuen Punkt um eine Zeile): „Optional: Visual Studio 2022 oder neuer mit ASP.NET-/Web-Workload.“ → „Optional: eine Visual-Studio-Version mit Unterstützung für das .NET-11-SDK, mit ASP.NET-/Web-Workload.“

### `docs/RELEASE_NOTES.md`

- Neuer erster Eintrag unter „Important Notes Before Update“ (Zeile 3 ff.) und gespiegelt unter „Wichtige Hinweise vor dem Update“ (Zeile 178 ff.), Stil der CI-Einträge (#388, #387): „Build environment switched to the .NET 11 SDK (CI/build only, no application change, Issue #398, step 1)“. Inhalt: neue `global.json` (11.0.101, `latestFeature`, keine Previews); alle Workflows und `build-and-package` bauen ausschließlich mit der neuesten 11.0.x-SDK-Linie; die CI installiert übergangsweise zusätzlich das .NET-10-SDK, aber nur als Träger der .NET-10-Laufzeit für Tests/Werkzeuge – `global.json` verhindert, dass damit gebaut wird; Entfernung mit dem TFM-Wechsel; Projekte zielen weiter auf `net10.0`, Paketversionen unverändert; **Entwickler** brauchen das .NET-11-SDK (≥ 11.0.101) plus vorerst die .NET-/ASP.NET-Core-Laufzeit 10 (bzw. ein vorhandenes .NET-10-SDK), mit nur einem 10er-SDK schlagen `dotnet`-Befehle im Repository mit „A compatible .NET SDK was not found“ fehl; Visual Studio muss das .NET-11-SDK unterstützen; ausgelieferte Anwendung und Laufzeit unverändert.

### Code-Dateien

Keine geplante Änderung. Nur falls im CI-äquivalenten Lauf Gate 1 oder Gate 3 neue Befunde als Fehler melden,
werden diese im Code behoben (eigene, benannte Commits; keine Unterdrückung, keine Listen-Erweiterung).

## Datenbankmigrationen

Keine.

## Validierungsregeln

| Feld / Objekt | Regel | Fehlerfall |
|---------------|-------|------------|
| `global.json` | Im Repository versioniert (`git ls-files global.json` liefert die Datei); gültiges JSON; `sdk.version` vollqualifiziert `11.0.101`, `rollForward` `latestFeature`, `allowPrerelease` `false`; keine weiteren Schlüssel | `dotnet` meldet ungültige `global.json` bzw. findet kein SDK → jeder Build bricht ab; Prüfung P0.3/P8.4 schlägt fehl |
| Wirksamkeit von `global.json` | Im Repository wird nachweislich das 11er-SDK gewählt, auch wenn daneben ein 10er-SDK vorhanden ist | P0.1, P0.2, P0.6 schlagen fehl |
| Setup-Stellen in Workflows/Action | Genau 9 Schritte mit `uses: actions/setup-dotnet@v6`; je Schritt enthält `with` **ausschließlich** den Schlüssel `dotnet-version`; jeder Schlüssel unter `with` ist eine gültige Eingabe laut `action.yml` am Tag `v6`; der Wert ergibt nach Zerlegung in nicht leere, getrimmte Zeilen **genau** die Liste `11.0.x`, `10.0.x` (keine weitere Version, kein `latest`, kein `global-json-file`, kein `dotnet-runtime`) | Strukturprüfskript (P8.1) schlägt fehl |
| SDK-Erzwingung außerhalb des Setups | Kein `run:`-Befehl und kein `env:`-Eintrag (Workflow-, Job- oder Schrittebene) in `.github/` erzwingt ein anderes SDK oder einen anderen SDK-Ort: keine Vorkommen von `DOTNET_ROOT`, `DOTNET_INSTALL_DIR`, `MSBuildSDKsPath`, `DOTNET_MSBUILD_SDK_RESOLVER`, `dotnet-install`, `global.json`-Erzeugung/-Änderung, `-p:NETCoreSdk…`, expliziten Pfaden auf `…/sdk/<version>` | Strukturprüfskript bzw. `git grep` (P8.2) meldet Treffer |

## Konfigurationsänderungen

| Eintrag | Typ | Standardwert | Zweck |
|---------|-----|--------------|-------|
| `global.json` → `sdk.version` | String | `11.0.101` | Mindest-SDK-Version |
| `global.json` → `sdk.rollForward` | String | `latestFeature` | Akzeptiert neuere 11.0-Feature-Bänder/Patches, nie 12.x oder < 11.0.101 (also nie 10.x) |
| `global.json` → `sdk.allowPrerelease` | Bool | `false` | Keine Vorschau-SDKs |
| `actions/setup-dotnet@v6` → `dotnet-version` (9 Stellen) | YAML-Blockskalar (mehrzeilig) | Zeilen `11.0.x` und `10.0.x` (bisher einzeilig `'10.0.x'`) | `11.0.x`: SDK-Linie zum Bauen. `10.0.x`: übergangsweise nur als Träger der .NET-10-Laufzeit, durch `global.json` vom Bauen ausgeschlossen |

Keine `appsettings`-Änderungen. Keine neue Eingabe an `actions/setup-dotnet` (insbesondere kein `dotnet-runtime`,
kein `skip-lts-prepass`).

## Seiteneffekte und Risiken

- **Gate 2 (Sicherheitsprüfung) ist bereits im Ausgangszustand rot – unabhängig vom SDK, abhängig vom Datum:** Planungsvorprüfung 2026-12-12 (`DOTNET_CLI_UI_LANGUAGE=en dotnet list VideoPlayer.sln package --vulnerable --include-transitive`): `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15 (Moderate, GHSA-47j5-f64q-w7xc, direkt), transitiv `Microsoft.Bcl.Cryptography` 10.0.2 (High, GHSA-jhxf-6qff-p2jg), `Microsoft.Extensions.Identity.Core` 10.0.15 (Moderate, GHSA-47j5-f64q-w7xc), `Microsoft.Extensions.Validation` 10.0.13 (High, GHSA-rqwp-67g9-2w53). Datumsbeleg siehe Designentscheidung „Gate 2“ (letzter grüner Staging-Lauf `48360396669` am 2026-12-09 mit SDK 10.0.405; Advisories veröffentlicht am 2026-12-10). AK3 ist für Gate 2 wörtlich nicht erfüllbar, gleich mit welchem SDK. Pflicht im Abnahmebericht und Handover: Befundliste, Datumsbeleg, Hinweis, dass `staging`/`main` und die wöchentliche Sicherheitsprüfung ab sofort ebenfalls Gate 2 rot zeigen (Information an den Anwender, Entscheidung außerhalb dieses Schritts), und Übergabe der Behebung an Projektschritt 2.
- **Lokale Ausgabesprache:** Das lokale SDK gibt deutsche Meldungen aus; die Grep-Logik von Gate 2 erwartet englische Texte. Lokale Nachstellung immer mit `DOTNET_CLI_UI_LANGUAGE=en`, sonst ist Gate 2 lokal fälschlich grün.
- **Unbeständige Build-Ergebnisse (NU1902/NU1903 „Warnung als Fehler“):** Ein Build **ohne** `--no-restore` und **mit** `TreatWarningsAsErrors=true` führt einen impliziten Restore aus, der die Audit-Befunde als Fehler in `obj/project.assets.json` schreibt; folgende `--no-restore`-Builds spielen sie wieder ab, bis ein normaler Restore die Datei neu schreibt. Folge für den Testplan: Jede CI-äquivalente Befehlsfolge beginnt wie in der CI mit eigenem `dotnet restore VideoPlayer.sln`; ein Build mit implizitem Restore und `TreatWarningsAsErrors` wird nicht dazwischengelegt. Tritt dennoch ein unerklärter Fehlschlag auf, wird der Abschnitt ab Restore wiederholt und beides im Bericht genannt.
- **Neue Analysator-/Audit-Befunde des 11er-SDK (AK6):** Lokal ist ausschließlich SDK 11.0.101 installiert, ein lokaler Vorher-Nachher-Vergleich belegt daher nur, dass die Dateiänderungen dieses Schritts keine Befunde erzeugen – nicht den Unterschied 10er/11er-SDK. Vergleichsbasis für „neue Befunde des 11er-SDK“ ist das Gate-3-Log des Staging-Laufs `48360396669` (SDK 10.0.405, Linux): „Build succeeded“, 0 Fehler, 139 Warnungen, ausschließlich Codes BL0008, CS0414, CS0436, CS8601, CS8602, CS8603, CS8604, CS8618, CS8620 (alle in der Ausnahmeliste), kein NU190x. Der lokale Gate-3-Lauf muss dafür vollständig kompilieren (vorher `dotnet clean VideoPlayer.sln -c Debug`), da ein inkrementeller Build kaum Compiler-Warnungen ausgibt und nicht vergleichbar ist. Erwartung: dieselben Codes plus NU1902/NU1903 aus den Advisories vom 2026-12-10 (bei der Planung 7 solche Warnungen). Jeder weitere Code ist ein neuer Befund des 11er-SDK: Bricht er Gate 3 → im Code beheben; sonst im Bericht benennen. Im Bericht werden alle Befunde, die kein Gate brechen, ausdrücklich als solche genannt (NU1902/NU1903-Warnungen mit Anzahl, Gate-2-Advisories, Warnungscodes mit Anzahl im Vergleich zu Lauf `48360396669`). Unterschiede zur CI bleiben möglich (Linux, andere 11.0.x-Patchversion des Runners); sie zeigen sich erst beim PR des Projekt-Branches nach `staging`.
- **Self-contained Publish:** Das 11er-SDK wählt für `net10.0` die Runtime-Packs gemäß seinen gebündelten `KnownFrameworkReference`-Daten (erwartet 10.0.16). Die ausgelieferte Laufzeit bleibt .NET 10; im Nachweis wird die Version aus `VideoWebPlayer.runtimeconfig.json`/`deps.json` des Publish-Ergebnisses festgehalten und den Advisory-Bereichen der Runtime-Packs gegenübergestellt (betroffen `< 10.0.16` bzw. `<= 10.0.15`, gepatcht ab 10.0.16). Nur Information, keine Änderung in diesem Schritt.
- **Zusätzliches 10er-SDK auf dem Runner:** Wird bewusst installiert (Designentscheidung). Risiko „Bauen mit dem 10er-SDK“ ist durch `global.json` ausgeschlossen und lokal per Simulation belegt (P0.6). Restrisiko: Ein künftiger Schritt, der `global.json` entfernt oder auf `latestMajor`/eine 10er-Version ändert, hebt den Schutz auf – Hinweis im Handover für Projektschritt 2 (dort wird `10.0.x` ohnehin entfernt).
- **LTS-Vorlauf von `setup-dotnet@v6`:** Installiert nur `Microsoft.NETCore.App` des aktuellen LTS-Kanals (Beleg Lauf `48360396669`: `--runtime dotnet --channel LTS` → `dotnet-runtime-10.0.16`), kein ASP.NET Core, und wechselt mit dem nächsten LTS-Release. Die Laufzeitbereitstellung verlässt sich nicht darauf (Designentscheidung).
- **Korrektur der früheren Planfassung:** Die Eingabe `dotnet-runtime` existiert in `actions/setup-dotnet@v6` nicht (nur auf `main`, nach dem Tag). Sie wird nicht verwendet; die Strukturprüfung P8.1 schließt sie und jeden anderen am Tag `v6` unbekannten Schlüssel ausdrücklich aus, weil GitHub unbekannte Eingaben nur mit einer Warnung ignoriert.
- **Entwickler ohne 11er-SDK / Visual Studio:** Mit `global.json` scheitern Builds auf Rechnern mit nur einem 10er-SDK sofort; ebenso IDEs, deren MSBuild das 11er-SDK nicht laden kann. Deshalb werden README, Leitfaden (Zeilen 12 und 17) und Release Notes angepasst.
- **Vorinstallierte SDKs auf `ubuntu-latest`:** Werden wegen `global.json` (Mindestversion 11.0.101, `latestFeature`) nicht gewählt; im Reparaturpfad ohne `global.json` gilt das neueste installierte SDK (11.0.x).
- **Playwright lokal:** Unter Windows nur `playwright.ps1 install chromium` ohne `--with-deps` (Linux-Systempakete) möglich; Abweichung wird im Bericht genannt. Linux-spezifische Tests (z. B. `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit`) werden lokal übersprungen.
- **Instabile Tests:** `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`, `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`, `TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` können unter Last fehlschlagen; Vorgehen nach AGENTS.md §7 (einzeln mehrfach wiederholen, ehrlich berichten, nichts abschwächen).
- **Simulation P0.6 – Sicherheit beim Aufräumen:** Die Simulation verwendet Verzeichnisverbindungen (Junctions) auf `C:\Program Files\dotnet\host`, `…\shared` und `…\sdk\11.0.101`. Entfernt werden nur die Verbindungen selbst (`cmd /c rmdir <verbindung>` ohne `/s`), nie rekursiv – sonst würde die echte .NET-Installation gelöscht.
- **Lizenzen:** Keine neuen oder geänderten Pakete; kein Lizenzrisiko.
- **Keine Wirkung auf Anwender:** Anwendungscode, Datenbank, Konfiguration, Auslieferungsformat und Auto-Update bleiben unverändert.

### Querschnittsliste

| Fundstelle | Entscheidung | Begründung |
|------------|-------------|------------|
| `.github/actions/build-and-package/action.yml:23–26` (Setup) | Migriert | `dotnet-version` mehrzeilig `11.0.x` + `10.0.x` (10er nur als Laufzeitträger, Übergangskommentar); `global.json` schließt das 10er-SDK vom Publish aus |
| `.github/workflows/pr-staging-ci.yml:75–78` (Setup `static-checks`) | Migriert | `11.0.x` + `10.0.x` wie oben; 10er-Linie einheitlich, weil nicht belegbar ist, dass kein Werkzeug dieses Jobs die 10er-Laufzeit braucht |
| `.github/workflows/pr-staging-ci.yml:124–127` (Setup `build-and-test`) | Migriert | `11.0.x` + `10.0.x`; 10er-Laufzeit inkl. ASP.NET Core zwingend für `net10.0`-Tests und ReportGenerator |
| `.github/workflows/pr-staging-ci.yml:204–207` (Setup `os-interface-tests`) | Migriert | `11.0.x` + `10.0.x`; 10er-Laufzeit zwingend für OsInterface-Tests und `playwright.ps1` |
| `.github/workflows/staging-ci.yml:69–72` (Setup `static-checks`) | Migriert | wie PR-CI `static-checks` |
| `.github/workflows/staging-ci.yml:104–107` (Setup `build-and-test`) | Migriert | wie PR-CI `build-and-test` |
| `.github/workflows/staging-ci.yml:181–184` (Setup `os-interface-tests`) | Migriert | wie PR-CI `os-interface-tests` |
| `.github/workflows/release.yml:36–39` (Setup) | Migriert | `11.0.x` + `10.0.x`; 10er-Laufzeit zwingend für das Release-Gate (Tests) |
| `.github/workflows/security-scan.yml:29–32` (Setup) | Migriert | `11.0.x` + `10.0.x`; einheitlich, Bedarf der Laufzeit nicht ausschließbar |
| `.github/workflows/pr-staging-ci.yml:81` (`dotnet restore`) | Bewusst unverändert | SDK-neutraler Befehl; SDK kommt aus Setup + `global.json` |
| `.github/workflows/pr-staging-ci.yml:88` (Gate 1 `dotnet format`) | Bewusst unverändert | SDK-neutral; mit 11.0.101 lokal grün |
| `.github/workflows/pr-staging-ci.yml:91` (Gate 2 Action) | Bewusst unverändert | Nutzt Aufrufer-SDK; Befunde vorbestehend und datumsbedingt (Scope-Ausschluss 12) |
| `.github/workflows/pr-staging-ci.yml:111` (Gate 3 inkl. `WarningsNotAsErrors`) | Bewusst unverändert | Ausnahmeliste laut Anforderung fix; mit 11.0.101 grün |
| `.github/workflows/pr-staging-ci.yml:130` (`dotnet restore`) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/pr-staging-ci.yml:133` (Testprojekt-Build) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/pr-staging-ci.yml:144` (reguläre Tests + Abdeckung) | Bewusst unverändert | Läuft auf der 10er-Laufzeit aus dem 10.0.x-Eintrag |
| `.github/workflows/pr-staging-ci.yml:147` (ReportGenerator 5.5.11) | Bewusst unverändert | Tool-Installation mit 11er-SDK, Ausführung auf installierter Laufzeit; lokal nachzuweisen |
| `.github/workflows/pr-staging-ci.yml:210` (`dotnet restore`) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/pr-staging-ci.yml:213` (Testprojekt-Build) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/pr-staging-ci.yml:216` (Playwright `net10.0`-Pfad) | Bewusst unverändert | Pfad hängt am TFM `net10.0`, das sich in diesem Schritt nicht ändert (Scope-Ausschluss 1) |
| `.github/workflows/pr-staging-ci.yml:219` (OsInterface-Tests) | Bewusst unverändert | Läuft auf der 10er-Laufzeit |
| `.github/workflows/staging-ci.yml:75` (`dotnet restore`) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/staging-ci.yml:79` (Gate 1) | Bewusst unverändert | wie PR-CI |
| `.github/workflows/staging-ci.yml:82` (Gate 2 Action) | Bewusst unverändert | wie PR-CI |
| `.github/workflows/staging-ci.yml:91` (Gate 3 inkl. `WarningsNotAsErrors`) | Bewusst unverändert | wie PR-CI |
| `.github/workflows/staging-ci.yml:110` (`dotnet restore`) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/staging-ci.yml:113` (Testprojekt-Build) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/staging-ci.yml:123` (reguläre Tests + Abdeckung) | Bewusst unverändert | 10er-Laufzeit vorhanden |
| `.github/workflows/staging-ci.yml:126` (ReportGenerator) | Bewusst unverändert | wie PR-CI |
| `.github/workflows/staging-ci.yml:187` (`dotnet restore`) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/staging-ci.yml:190` (Testprojekt-Build) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/staging-ci.yml:193` (Playwright `net10.0`-Pfad) | Bewusst unverändert | TFM unverändert (Scope-Ausschluss 1) |
| `.github/workflows/staging-ci.yml:196` (OsInterface-Tests) | Bewusst unverändert | 10er-Laufzeit vorhanden |
| `.github/workflows/release.yml:95` (`dotnet restore`) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/release.yml:99` (Testprojekt-Build) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/release.yml:116` (Release-Gate-Tests) | Bewusst unverändert | 10er-Laufzeit vorhanden |
| `.github/workflows/release.yml:128` (Aufruf `build-and-package`) | Bewusst unverändert | Setup erfolgt in der Action (migriert) |
| `.github/workflows/security-scan.yml:35` (`dotnet restore`) | Bewusst unverändert | SDK-neutral |
| `.github/workflows/security-scan.yml:38` (Aufruf `security-scan`) | Bewusst unverändert | Nutzt Aufrufer-SDK |
| `review-nuget-weekly.yml`, `review-architecture-security.yml`, `review-compliance-yearly.yml` | Bewusst unverändert | Kein `dotnet`, kein Setup, keine 10er-Angabe (Bestandsaufnahme) |
| `staging-to-main-promotion.yml`, `sync-staging-with-main.yml`, `verify-pr-source.yml`, `pages.yml` | Bewusst unverändert | Kein `dotnet`-Aufruf |
| `.github/actions/build-and-package/action.yml:3` (Beschreibung) | Migriert | Text auf „.NET 11 SDK (plus, transitionally, the .NET 10 runtime)“ |
| `.github/actions/build-and-package/action.yml:29` (Publish win-x64) | Bewusst unverändert | Funktioniert mit 11er-SDK für `net10.0`; lokal nachzuweisen (P5) |
| `.github/actions/build-and-package/action.yml:33` (Publish linux-x64) | Bewusst unverändert | dito |
| `.github/actions/security-scan/action.yml:27` (`dotnet list … --vulnerable`) | Bewusst unverändert | Kein eigenes Setup, nutzt Aufrufer-SDK; Verhalten mit 11.0.101 lokal geprüft |
| `.github/actions/create-review-issue/` | Bewusst unverändert | Keine .NET-Angaben |
| `.githooks/pre-commit:60` (SecretScan `dotnet run`) | Bewusst unverändert | Wählt SDK über `global.json`; braucht lokal die 10er-Laufzeit (in README/Leitfaden genannt) |
| `.githooks/pre-commit:69` (MarkdownLinkCheck `dotnet run`) | Bewusst unverändert | dito |
| `.githooks/pre-push:56` (Fehlermeldung) | Migriert | Text auf .NET 11 SDK |
| `.githooks/pre-push:64` (`dotnet test` mit Abdeckung) | Bewusst unverändert | SDK über `global.json`; Hook läuft im Repository-Wurzelverzeichnis |
| `scripts/Retry-FlakyTests.ps1:94` | Bewusst unverändert | SDK-neutral, `--no-build` |
| `scripts/lib/TestDiscovery.ps1:23` | Bewusst unverändert | SDK-neutral, `--no-build` |
| `build_script.bat:4` | Bewusst unverändert | Altbestand für ein nicht im Repository liegendes MAUI-Projekt (absoluter Pfad außerhalb dieses Repos, `net9.0-android`), nicht Teil der CI; `global.json` dieses Repos greift dort nicht |
| Projektdateien (`TargetFramework` je Projekt, `PackageReference`) | Bewusst unverändert | Scope-Ausschlüsse 1 und 2 |

## Umsetzungsreihenfolge

0. **Bearbeiter prüfen / Ausgangsnachweis**
   - Voraussetzungen: Keine.
   - Beschreibung: Laut AGENTS.md §2 ist der Bearbeiter in `docs/projects/…/handover.md` bereits eingetragen (Commit `47a4a4e`); prüfen, sonst nachholen. Vor jeder Änderung P1 als „Vorher“-Stand ausführen (mit vorherigem `dotnet clean VideoPlayer.sln -c Debug`, damit Gate 3 vollständig kompiliert) und protokollieren: Gate-2-Befundliste, Gate-3-Warnungen nach Code mit Anzahl. Zusätzlich die Vergleichsbasis SDK 10.0.405 sichern: `gh run view --job <id> --log` für Job „static checks“ von Lauf `48360396669` → Gate-2-Ausgabe („No vulnerable packages found“) und Gate-3-Warnungen nach Code (Planungsstand: 139 Warnungen, Codes siehe Seiteneffekte). Advisory-Daten per `gh api advisories/<id> --jq .published_at` für die drei GHSA-Kennungen festhalten.

1. **Verfügbarkeit und Aktionsfähigkeiten belegen**
   - Voraussetzungen: Keine.
   - Beschreibung: Release-Index (`https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json`) erneut abrufen und Kanal 11.0 und 10.0 (`latest-sdk`, `latest-release-date`, `release-type`, `support-phase`) mit Datum festhalten; ist inzwischen ein neueres 11.0.x-SDK erschienen, bleibt `global.json` bei der Untergrenze 11.0.101 (Rollforward deckt neuere ab) und der Befund wird notiert. Von `actions/setup-dotnet` **am Tag `v6`** per `gh api repos/actions/setup-dotnet/contents/action.yml?ref=v6` und `…/README.md?ref=v6` belegen: Eingabeliste (ohne `dotnet-runtime`), Unterstützung des `x`-Platzhalters, Abschnitt „Multiple version installation“ (mehrzeiliges `dotnet-version`), Abschnitt `skip-lts-prepass`. Die Eingabeliste als Datei im Scratchpad ablegen (Eingabe für P8.1). Beleg zum LTS-Vorlauf (nur `--runtime dotnet`) und zur erfolgreichen ASP.NET-Core-Testausführung mit `dotnet-version: '10.0.x'` aus dem Log von Lauf `48360396669`, Job „build & test“. Belege (URL, Werte, Datum) für den Abnahmebericht notieren.

2. **`global.json` anlegen**
   - Voraussetzungen: Schritt 1.
   - Beschreibung: Datei im Wurzelverzeichnis mit `sdk.version` `11.0.101`, `rollForward` `latestFeature`, `allowPrerelease` `false`. Sofort SDK-Nachweis P0 (inkl. Parallelsimulation P0.6) ausführen.

3. **CI-Setup-Stellen umstellen (9 Stellen, 5 Dateien)**
   - Voraussetzungen: Schritt 2 (die Workflows verlassen sich auf `global.json`, um das ebenfalls installierte 10er-SDK vom Bauen auszuschließen); Schritt 1 (Eingabeliste `v6`).
   - Beschreibung: `pr-staging-ci.yml` (75–78, 124–127, 204–207), `staging-ci.yml` (69–72, 104–107, 181–184), `release.yml` (36–39), `security-scan.yml` (29–32), `build-and-package/action.yml` (23–26) auf die einheitliche Form umstellen: Schrittname `Setup .NET 11 SDK (+ .NET 10 runtime, transitional)`, `dotnet-version` als Blockskalar mit den Zeilen `11.0.x` und `10.0.x`, Übergangskommentar (10.0.x nur als Träger der .NET 10 runtime, Entfernung beim TFM-Wechsel, Issue #398 Schritt 2). Keine weitere Eingabe hinzufügen (kein `dotnet-runtime`, kein `skip-lts-prepass`). Beschreibung `build-and-package/action.yml:3` auf „Provisions the .NET 11 SDK (plus, transitionally, the .NET 10 runtime), publishes …“ anpassen. Kein neuer Text enthält „.NET 10 SDK“ (Designentscheidung „Schrittnamen und Übergangstexte“). Keine weiteren Zeilen ändern. Prüfung P8 und P7.2 ausführen.

4. **Entwicklertexte anpassen**
   - Voraussetzungen: Schritt 2.
   - Beschreibung: `.githooks/pre-push:56`, `README.md:56`, `docs/GUIDE_Installation.md` Zeile 6 (Datum), Zeile 12 (.NET 11 SDK), neuer Laufzeitpunkt darunter, Zeile 17 (Visual-Studio-Zeile, neutral auf „Visual-Studio-Version mit Unterstützung für das .NET-11-SDK“). Dateirechte des Hooks erhalten (`git ls-files -s .githooks/pre-push` → `100755`). `docs/help/` nur prüfen (Bestandsaufnahme: kein Bedarf).

5. **Release Notes ergänzen**
   - Voraussetzungen: Schritte 2–4 (Inhalt beschreibt den Endzustand).
   - Beschreibung: EN- und DE-Eintrag oben in „Important Notes Before Update“ bzw. „Wichtige Hinweise vor dem Update“ mit dem oben beschriebenen Inhalt (11er-SDK zum Bauen, 10er-SDK nur als Laufzeitträger in CI, Entwicklervoraussetzungen, Visual Studio).

6. **CI-äquivalenter lokaler Lauf und DoD-Nachweis**
   - Voraussetzungen: Schritte 2–5.
   - Beschreibung: Testplan P0–P9 vollständig in der angegebenen Reihenfolge; Befehle, Exit-Codes, Zählungen, Abdeckung und Abweichungen protokollieren. Nur falls Gate 1/Gate 3 neue Befunde als Fehler melden: im Code beheben (eigener Commit je Befundgruppe, Nennung im Handover), dann ab P1 wiederholen.

7. **Commits und Handover**
   - Voraussetzungen: Schritt 6 erfüllt (Gate 2 gemäß Designentscheidung „Gate 2“ bewertet).
   - Beschreibung: Commits auf dem Schritt-Branch (deutsche Nachrichten, `GIT_AUTHOR_NAME`/`GIT_COMMITTER_NAME` = „Claude (Softwareschmiede Bot)“, `Co-Authored-By`-Zeile); sinnvoll getrennt: `global.json` + Workflows/Action, Hook/Doku/Release Notes. `handover.md` aktualisieren mit: Stand; Entscheidungen (Rollforward `latestFeature`, 10er-Linie als zweite `dotnet-version`-Zeile statt der in `v6` nicht vorhandenen Eingabe `dotnet-runtime`, LTS-Vorlauf nicht tragfähig); Gate 2 ehrlich als „nicht erfüllt, vorbestehend, datumsbedingt“ samt Datumsbeleg und Hinweis, dass `staging`/`main`/wöchentliche Sicherheitsprüfung ebenfalls rot werden (Information an den Anwender); Befunde, die kein Gate brechen (NU1902/NU1903-Warnungen mit Anzahl, Warnungscodes im Vergleich zu Lauf `48360396669`). Hinweise für Projektschritt 2: an allen 9 Setup-Stellen die zweite `dotnet-version`-Zeile `10.0.x` samt Übergangskommentar entfernen (bleibt einzeilig `11.0.x`), die Schrittnamen auf `Setup .NET 11 SDK` kürzen und in `build-and-package/action.yml:3` den Zusatz „(plus, transitionally, the .NET 10 runtime)“ streichen; Playwright-Pfade `net10.0` → `net11.0` (`pr-staging-ci.yml:216`, `staging-ci.yml:193`); Laufzeithinweis 10.0 in README/Leitfaden/Release Notes entfernen; Gate-2-Advisories durch die Paketwelle beheben (gepatcht ab 10.0.16 bzw. 11.0.1); `global.json` beibehalten.

## Tests

### Neue Tests

Keine neuen automatisierten Testmethoden im Repository. Begründung: Die Änderung betrifft ausschließlich Build-/CI-Konfiguration und Texte; das Testprojekt prüft keine Workflow-Dateien, und eine Testklasse zur `global.json` würde nur das Verhalten des `dotnet`-Muxers nachstellen. Der Nachweis erfolgt über den folgenden CI-äquivalenten Testplan. Hilfsskripte und Hilfsdateien liegen nur im Scratchpad (nicht im Repository):

| Hilfsmittel | Ort | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| Eingabeliste `setup-dotnet@v6` | Scratchpad (aus `gh api …/action.yml?ref=v6`) | Referenz der am Tag `v6` gültigen Eingaben für P8.1 |
| YAML-/Struktur-Prüfskript (Python, PyYAML) | Scratchpad | Parst `.github/workflows/*.yml` und `.github/actions/*/action.yml`; findet alle Schritte mit `uses: actions/setup-dotnet@…`; prüft: genau 9, alle `@v6`; `with`-Schlüssel genau `{dotnet-version}` und jeder Schlüssel in der Eingabeliste `v6`; Wert zerlegt in getrimmte, nicht leere Zeilen = genau `[11.0.x, 10.0.x]`; kein `env:` auf Workflow-, Job- oder Schrittebene mit `DOTNET_ROOT`, `DOTNET_INSTALL_DIR`, `MSBuildSDKsPath` oder `DOTNET_MSBUILD_SDK_RESOLVER*`; kein `run:` mit `dotnet-install`, `global.json`, `NETCoreSdk`, `DOTNET_ROOT` oder Pfad `/sdk/` |
| `global.json`-Gegenproben | Scratchpad-Unterordner außerhalb des Repos | Auflösung mit Kopie der Repo-`global.json` sowie Negativfälle (P0.3–P0.5) |
| Simulierte Parallelinstallation | Scratchpad `sdkprobe/root` | Kopie von `C:\Program Files\dotnet\dotnet.exe`; Junctions `host`, `shared`, `sdk\11.0.101` auf die echte Installation (PowerShell `New-Item -ItemType Junction`); Platzhalterordner `sdk\10.0.405` mit leerer `dotnet.dll` als Stellvertreter eines 10er-SDK (P0.6) |

### Lokaler CI-äquivalenter Testplan (Ersatz für die nicht auslösbare CI)

Rahmen: Repository-Wurzel, Git-Bash, `export DOTNET_CLI_UI_LANGUAGE=en` für alle Schritte (Gate-2-Grep-Parität und vergleichbare Logs), Logs nach `artifacts/ci-local/` (per `.gitignore` ignoriert). Jeder Schritt wird mit Befehl, Exit-Code und Kernergebnis protokolliert. Reihenfolge ist verbindlich (Abschnitte beginnen wie die CI-Jobs mit eigenem Restore).

**P0 – SDK-Nachweis**
1. `dotnet --version` → `11.0.101` (bzw. neueres 11.0.x); `dotnet --list-sdks`; `dotnet --list-runtimes` (Microsoft.NETCore.App und Microsoft.AspNetCore.App 10.0.x vorhanden).
2. `dotnet msbuild VideoWebPlayer/VideoWebPlayer.csproj -getProperty:NETCoreSdkVersion -getProperty:TargetFramework` → `11.0.101` / `net10.0`.
3. Scratchpad-Ordner mit Kopie der Repo-`global.json`: `dotnet --version` → 11.0.101 (Datei gültig, auflösbar).
4. Scratchpad-Ordner mit `global.json` `version 11.0.999`, `latestFeature`: `dotnet --version` → Exit ≠ 0, „A compatible .NET SDK was not found“ (Beleg: kein Ausweichen unter die Mindestversion).
5. Scratchpad-Ordner mit `global.json` `version 10.0.100`, `latestFeature` (echte Installation, nur 11.0.101 vorhanden): Exit ≠ 0 (Beleg: `latestFeature` überschreitet die Hauptversion nicht).
6. **Parallelinstallation 10er + 11er-SDK (simuliert):**
   a. Simulationsordner aufbauen (siehe Hilfsmittel). `<sim>/dotnet.exe --list-sdks` → listet `10.0.405` und `11.0.101`.
   b. Im Repository-Wurzelverzeichnis (echte Repo-`global.json`): `COREHOST_TRACE=1 COREHOST_TRACE_VERBOSITY=4 <sim>/dotnet.exe --version 2> <log>` → Ausgabe `11.0.101`, Exit 0; Trace enthält „Found global.json [<repo>\global.json]“, „Resolving SDKs with version = '11.0.101', rollForward = 'latestFeature', allowPrerelease = false“ und „SDK path resolved to [<sim>\sdk\11.0.101]“.
   c. Gegenprobe Nicht-Trivialität: Scratchpad-Ordner mit `global.json` `version 10.0.100`, `latestFeature` → Trace „SDK path resolved to [<sim>\sdk\10.0.405]“ (Exit ≠ 0 ist hier erwartet, weil der Platzhalter keine echte `dotnet.dll` hat). Belegt, dass der Platzhalter ein vollwertiger Auswahlkandidat ist.
   d. Scratchpad-Ordner ohne `global.json` im gesamten Pfad nach oben → `11.0.101` (entspricht dem Reparaturpfad von `release.yml`: ohne `global.json` gewinnt das höhere 11er-SDK).
   e. Hinweis zur Auswertung: Der Trace enthält zusätzlich aus einem zweiten `hostfxr_resolve_sdk2`-Aufruf des AOT-Teils des SDK (mit leerem `exe_dir`) die Zeilen „A compatible .NET SDK was not found“/„No .NET SDKs were found“. Das ist ein Artefakt der Simulation (bei der Planung auch mit gesetztem `DOTNET_ROOT` beobachtet), ändert weder Auswahl noch Exit-Code und wird nicht ausgewertet. Maßgeblich ist die erste Auflösung des Muxers („SDK path resolved to …“). Ein `dotnet build` über den Simulationsordner wird deshalb nicht verlangt; das Bauen mit dem gewählten SDK belegen P0.2 und P6 in der echten Installation – die Auswahlregel des Muxers ist in beiden Fällen dieselbe, und ein echtes 10er-SDK ist für sie ein Kandidat wie der Platzhalter (belegt durch c).
   f. Aufräumen: Junctions nur mit `cmd /c rmdir <verbindung>` (ohne `/s`) entfernen, danach den Simulationsordner.
   Erfolg: 1–3 und 6b/6d wie erwartet; 4, 5 schlagen erwartungsgemäß fehl; 6c löst auf den Platzhalter auf.

**P1 – Job `static-checks` (pr-staging-ci.yml 80–112)**
0. `dotnet clean VideoPlayer.sln -c Debug` (damit Gate 3 wie auf einem frischen Runner vollständig kompiliert).
1. `dotnet restore VideoPlayer.sln` → Exit 0.
2. `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` → Exit 0.
3. Gate 2: `dotnet list VideoPlayer.sln package --vulnerable --include-transitive 2>&1 | tee …` und Grep-Logik der Action. Erwartet: dieselben 4 Pakete/3 Advisories wie im Vorher-Lauf (Gate rot, vorbestehend, datumsbedingt). Erfolgskriterium: keine zusätzlichen oder abweichenden Pakete/Advisories gegenüber Schritt 0; Bewertung im Bericht gemäß Designentscheidung „Gate 2“ (AK3 für Gate 2 wörtlich nicht erfüllt, mit Datumsbeleg).
4. Gate 3: `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414%3BBL0008"` → Exit 0, 0 Fehler. Warnungen nach Code mit Anzahl auflisten und vergleichen (a) mit dem Vorher-Lauf (Schritt 0) und (b) mit Lauf `48360396669` (SDK 10.0.405). Neue Codes gegenüber (b) außer NU1902/NU1903 = neue Befunde des 11er-SDK → benennen bzw., falls Fehler, beheben.

**P2 – Job `build-and-test` (pr-staging-ci.yml 129–169)**
1. `dotnet restore VideoPlayer.sln` → Exit 0.
2. `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` → Exit 0.
3. `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --results-directory artifacts/ci-local/TestResults --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"` → Exit 0, 0 Fehlschläge (Ausgangszustand: 2578 bestanden).
4. `dotnet tool install --tool-path artifacts/ci-local/tools dotnet-reportgenerator-globaltool --version 5.5.11` → Exit 0 (Abweichung: `--tool-path` statt `-g`, um die globalen Tools des Entwicklers nicht zu verändern).
5. `artifacts/ci-local/tools/reportgenerator "-reports:artifacts/ci-local/TestResults/**/coverage.cobertura.xml" "-targetdir:artifacts/ci-local/coverage-report" "-reporttypes:TextSummary"` → Exit 0; „Line coverage“ aus `Summary.txt` ≥ 70 % (Schwellenlogik wie Workflow-Schritt „Enforce coverage threshold“).

**P3 – Job `os-interface-tests` (pr-staging-ci.yml 209–228)**
1. `dotnet restore VideoPlayer.sln`; 2. Testprojekt-Build wie P2.2 → Exit 0.
3. `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install chromium` → Exit 0 (Abweichung: ohne `--with-deps`, Windows).
4. `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --results-directory artifacts/ci-local/TestResults --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"` → Exit 0 (Ausgangszustand: 431 bestanden, 2 übersprungen). Bei Fehlschlag: `pwsh scripts/Retry-FlakyTests.ps1 -TestProject VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -PrimaryTrx artifacts/ci-local/TestResults/test-results-os-interface.trx -Configuration Release`, betroffene Tests zusätzlich einzeln mehrfach wiederholen und berichten.

**P4 – Release-Gate (release.yml 93–116)**
1. `dotnet restore VideoPlayer.sln`; 2. Testprojekt-Build wie P2.2.
3. `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=OsInterface" --results-directory artifacts/ci-local/TestResults --logger "trx;LogFileName=final-test-results.trx"` → Exit 0.

**P5 – Composite Action `build-and-package` (Publish)**
1. `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o artifacts/ci-local/publish/win-x64 -p:Version=0.0.0-local -p:NoWarn=NU1903` → Exit 0.
2. Dasselbe mit `-r linux-x64` → `artifacts/ci-local/publish/linux-x64` → Exit 0.
3. Beide Ordner nicht leer (Logik „Verify publish output“); Laufzeitversion aus `VideoWebPlayer.runtimeconfig.json` (`includedFrameworks`) bzw. `VideoWebPlayer.deps.json` festhalten → 10.0.x (nicht 11); Version den Advisory-Bereichen der Runtime-Packs gegenüberstellen (nur Information).
4. Danach `dotnet restore VideoPlayer.sln` (der RID-Publish schreibt die Assets-Dateien um; folgende Schritte sollen auf normalem Restore-Stand laufen).

**P6 – DoD-Builds und volle Testsuite (AGENTS.md §7)**
1. `dotnet build VideoPlayer.sln -c Debug` → Exit 0. 2. `dotnet build VideoPlayer.sln -c Release` → Exit 0.
3. `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (ungefiltert, volle Suite) → Exit 0; bekannt instabile Tests ggf. einzeln mehrfach wiederholen und nennen.
4. `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release` → Exit 0 (Ausgangszustand: 6 bestanden).

**P7 – Hooks und Entwicklertexte**
1. `sh -n .githooks/pre-push` → Exit 0; `git ls-files -s .githooks/pre-push` → Modus `100755`.
2. Restprüfung und Positivprüfung der Texte:
   a. `git grep -n -E "NET 10 SDK|Visual Studio 20[0-9]{2}" -- . ':!.gitignore' ':!docs/features' ':!docs/projects' ':!docs/RELEASE_NOTES.md'` → **keine Treffer**. Das Muster erfasst die alten SDK-Angaben in Hook (`pre-push:56`), Action-Beschreibung (`action.yml:3`), README (`:56`), Leitfaden (`:12`) **und** die alte Visual-Studio-Zeile `docs/GUIDE_Installation.md:17`; Planungsstand vor der Umsetzung (HEAD `47a4a4e`, am 2026-12-13 nachgeprüft): genau diese 5 Treffer. Die neuen Übergangstexte erzeugen keinen Treffer, weil sie gemäß Designentscheidung „Schrittnamen und Übergangstexte“ von der „.NET 10 runtime“ sprechen; die Schreibweise „.NET-10-SDK“ (mit Bindestrichen, nur im Laufzeithinweis von README/Leitfaden) wird vom Muster bewusst nicht erfasst. Ein Treffer ist daher immer ein echter Rest oder ein planwidriger neuer Text.
   b. `git grep -n -F "name: Setup .NET 11 SDK (+ .NET 10 runtime, transitional)" .github` → **genau 9 Treffer** (die 9 Setup-Stellen der Querschnittsliste); `git grep -n -E "name: Setup \.NET" .github` → ebenfalls genau 9 Treffer (kein alter Name `Setup .NET 10` übrig).
   c. `git grep -n -F "Provisions the .NET 11 SDK (plus, transitionally, the .NET 10 runtime)" .github/actions/build-and-package/action.yml` → **genau 1 Treffer** in Zeile 3.
   d. `git grep -n -E "Visual.Studio" docs/GUIDE_Installation.md` → **genau 1 Treffer**, die neue Zeile „Optional: eine Visual-Studio-Version mit Unterstützung für das .NET-11-SDK, mit ASP.NET-/Web-Workload.“ (Muster mit `.`, weil die neue Formulierung „Visual-Studio“ mit Bindestrich schreibt).
   e. `git grep -n -F ".NET 11 SDK" -- .githooks/pre-push README.md docs/GUIDE_Installation.md` → je mindestens 1 Treffer (neue Voraussetzungstexte).
   Erfolg P7.2: a ohne Treffer, b–d mit genau der angegebenen Trefferzahl, e in allen drei Dateien.
3. Der echte Commit des Schritts läuft durch `pre-commit` (SecretScan, MarkdownLinkCheck) – Exit 0 belegt die Hook-Werkzeuge mit `global.json`. Der Pre-Push-Coverage-Teil wird nicht ausgelöst, da Schritt-Branches nicht gepusht werden müssen; P2 deckt dessen Testbefehl ab.

**P8 – Workflow-Syntax, Setup-Struktur und `global.json`**
1. YAML-/Strukturskript (siehe Hilfsmittel) über alle Workflow- und Action-Dateien → Exit 0: alle Dateien gültiges YAML; genau 9 `setup-dotnet@v6`-Schritte; je Schritt `with`-Schlüssel genau `dotnet-version`, gültig laut Eingabeliste `v6`; Versionsliste je Schritt genau `11.0.x`, `10.0.x`; keine SDK-erzwingenden `env:`/`run:`-Inhalte. Gegenprobe des Skripts (Nicht-Trivialität): auf einer Scratchpad-Kopie einer Workflow-Datei nacheinander (a) einen Schlüssel `dotnet-runtime`, (b) eine dritte Version `9.0.x`, (c) das Fehlen der Zeile `10.0.x` einbauen → das Skript schlägt jeweils fehl.
2. `git grep -n "dotnet-version" .github` → genau 9 Treffer (Blockskalar-Zeilen); `git grep -n -E "^\s*(11|10)\.0\.x\s*$" .github` → genau 18 Treffer (je 9); `git grep -n -E "dotnet-runtime|DOTNET_ROOT|DOTNET_INSTALL_DIR|MSBuildSDKsPath|dotnet-install|global-json-file|skip-lts-prepass" .github` → keine Treffer.
3. `git diff main...HEAD -- .github` durchsehen: keine Änderung außerhalb der 9 Setup-Schritte und `action.yml:3`; `WarningsNotAsErrors`-Zeilen byteidentisch; alle Build-, Test- und Publish-Befehle unverändert.
4. `git ls-files global.json` → `global.json`; Inhalt per JSON-Parser gegen die Validierungsregel prüfen (genau die drei Schlüssel unter `sdk`).

**P9 – Dokumentation**
1. MarkdownLinkCheck über geänderte Markdown-Dateien (über den `pre-commit`-Hook oder `dotnet run --project tools/MarkdownLinkCheck -- …` wie im Hook) → Exit 0.
2. `docs/help/` per `git grep -n -E "\.NET ?1[01]|SDK" docs/help` gegenprüfen → kein Anpassungsbedarf.

Gesamterfolg: P0–P9 erfüllt; Gate 2 gemäß Designentscheidung „Gate 2“ bewertet und im Bericht ausdrücklich als „AK3 für Gate 2 nicht erfüllt, vorbestehend, datumsbedingt“ mit Beleg genannt; alle Befunde, die kein Gate brechen, benannt; alle Abweichungen (Windows statt Linux, Playwright ohne `--with-deps`, `--tool-path`, `--results-directory`, `dotnet clean` vor Gate 3, simulierte statt echter Parallelinstallation, ggf. Wiederholungen) im Bericht genannt.

### Betroffene bestehende Tests

Keine. Es ändern sich weder Signaturen noch Verhalten der Anwendung; alle Tests laufen unverändert mit dem 11er-SDK auf der .NET-10-Laufzeit (lokal bereits im Ausgangszustand so).

### E2E-Tests (primärer Funktionsnachweis)

Keine neuen oder angepassten E2E-Tests. Begründung: Die Anforderung berührt keinen über UI oder Nutzeraktion erreichbaren Ablauf – weder Seiten, Dialoge noch APIs ändern sich; die „Benutzer“ dieses Schritts sind Entwickler und CI-Jobs, deren Ablauf (Restore → Build → Test → Publish) im CI-äquivalenten Testplan als Ende-zu-Ende-Nachweis vollständig mit echten `dotnet`-Aufrufen ausgeführt wird. Die bestehenden E2E-Tests laufen als Regressionsnachweis im Release-Gate-Lauf (P4), im OsInterface-Lauf (P3) und in der vollen Suite (P6) mit.

| Test / Testklasse | Grund der Anpassung |
|-------------------|---------------------|
| Keine | – |

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | Happy Path PR-CI-Pflichtjobs (lokal nachgestellt) | Entwickler führt die CI-Befehlsfolgen aus | `global.json` neu angelegt; lokal nur SDK 11.0.101 + Laufzeit 10.0.16; `dotnet clean`, frischer Restore | P1 → P2 → P3 | Gate 1 und 3 Exit 0, Testbuild Exit 0, reguläre Tests 0 Fehler, Abdeckung ≥ 70 %, OsInterface 0 Fehler; Gate 2 nur mit den vorbestehenden, datumsbedingten Befunden; Gate-3-Warnungscodes wie Lauf `48360396669` plus NU1902/NU1903 | Logs/Exit-Codes P1–P3, Warnungsvergleich |
| 2 | Release-Pfad: Release-Gate und Paketierung | Nachstellung `release.yml` + `build-and-package` | wie 1 | P4 → P5 | Tests Exit 0; win-x64- und linux-x64-Publish nicht leer, gebündelte Laufzeit 10.0.x | Logs P4/P5, `runtimeconfig.json` |
| 3 | SDK-Auswahl über `global.json` | `dotnet --version`/Build im Repository | `global.json` vorhanden | P0.1–P0.3 | 11.0.101 wird gewählt, `NETCoreSdkVersion` = 11.0.101, TFM `net10.0` | P0-Ausgaben |
| 4 | Kein passendes 11er-SDK vorhanden (fehlendes Objekt: SDK) | `dotnet`-Aufruf | Festlegung, der kein installiertes SDK entspricht (Ersatz für „nur 10er-SDK installiert“) | P0.4, P0.5 im Scratchpad | Abbruch „A compatible .NET SDK was not found“, kein Ausweichen auf ein anderes SDK | P0-Ausgaben |
| 5 | 10er- und 11er-SDK nebeneinander installiert (Lage auf dem CI-Runner nach dem Setup) | `dotnet --version` im Repository mit einer `dotnet`-Installation, die beide SDKs enthält | Simulierte Installation mit `sdk/11.0.101` (echt) und `sdk/10.0.405` (Platzhalter); echte Repo-`global.json` | P0.6a–d | `--list-sdks` zeigt beide; im Repository wird nachweislich `sdk\11.0.101` gewählt (Trace „SDK path resolved to“); Gegenprobe mit 10er-Festlegung wählt den Platzhalter (Kandidat ist gültig); ohne `global.json` gewinnt 11.0.101 | Trace-Logs P0.6, Begründung zur Simulation im Bericht |
| 6 | CI-Einrichtung stellt 11er-SDK und die 10er-Linie nur als Laufzeitträger bereit | Workflow-Dateien | 9 Setup-Stellen umgestellt | P8.1–P8.3 | Alle Dateien gültiges YAML; jede Setup-Stelle `@v6` mit genau `dotnet-version` = `11.0.x`, `10.0.x`; keine am Tag `v6` unbekannte Eingabe; keine SDK-Erzwingung in `run:`/`env:`; Ausnahmeliste unverändert; Gegenproben des Skripts schlagen fehl | Skriptausgabe inkl. Gegenproben, `git grep`, Diff |
| 7 | Reparaturpfad ohne `global.json` (alter Tag) | `release.yml` mit `release_action=upload-existing` | Arbeitsbaum eines Tags ohne `global.json`, Setup mit `11.0.x` + `10.0.x` | Analyse der Schrittfolge; Auswahlregel ohne `global.json` per P0.6d belegt | SDK-Auswahl fällt auf das neueste installierte SDK 11.0.x; `build-and-package` scheitert nicht an fehlender Datei (kein `global-json-file`) | P0.6d, Begründung im Bericht, Diff `build-and-package/action.yml` |
| 8 | Entwicklerhinweise | Entwickler liest README/Leitfaden bzw. pusht ohne `dotnet` | Texte angepasst | P7, Sichtprüfung | Hook-Meldung, README, Leitfaden (Zeilen 12, neuer Laufzeitpunkt, 17) nennen .NET 11 SDK (+ Übergangslaufzeit 10, Visual Studio mit .NET-11-Unterstützung); CI-Schrittnamen und `action.yml:3` nennen die 10er-Linie „.NET 10 runtime“; kein „.NET 10 SDK“ und keine „Visual Studio 20xx“-Angabe mehr außerhalb von Release Notes und Feature-/Projektordnern; Badge unverändert | Diff, P7.2a (keine Treffer), P7.2b–e (Positivprüfung) |
| 9 | Release Notes | Leser der Release Notes | Eintrag ergänzt | Sichtprüfung | EN- und DE-Eintrag „CI/build only, no application change, Issue #398“ vorhanden, beschreibt 10er-SDK als reinen Laufzeitträger | Diff |
| 10 | DoD: Build Debug/Release und volle Testsuite | Abnahme | nach allen Änderungen | P6 | Exit 0 in allen vier Befehlen; instabile Tests ggf. einzeln wiederholt und benannt | Logs P6 |
| 11 | Unbeständige Build-Ergebnisse (externe Abhängigkeit NuGet-Audit) | Advisory-Daten ändern sich oder Assets-Datei durch Restore mit `TreatWarningsAsErrors` verunreinigt | Gate-3-Lauf meldet NU190x als Fehler | Abschnitt ab `dotnet restore` wiederholen | Ergebnis nach frischem Restore stabil; beide Läufe im Bericht | Logs beider Läufe |
| 12 | Gate 2 rot unabhängig vom SDK (externe Abhängigkeit Advisory-Datenbank) | Gate-2-Befehl | Advisories vom 2026-12-10, Pakete 10.0.15 | P1.3, Schritt 0 (Log Lauf `48360396669`, `published_at` der Advisories) | Bericht und Handover nennen: AK3 für Gate 2 nicht erfüllt, Ursache Veröffentlichungsdatum, nicht SDK; `staging`/`main`/wöchentliche Prüfung ebenfalls betroffen; Behebung in Projektschritt 2 | Gate-2-Logs lokal und Lauf `48360396669`, `gh api advisories` |

## Offene Punkte

Keine.
