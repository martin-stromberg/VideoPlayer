# Umsetzungsplan: Asset-Reparatur im Release-Workflow für Tags ohne `.github/actions`

## Übersicht

Der Reparaturpfad des Release-Workflows (`release_action=upload-existing` in `.github/workflows/release.yml`) bricht für alle Tags vor `v1.12.1-rc.1` ab: Der Schritt „Check out release tag for asset repair" detachiert HEAD auf den getaggten Commit, danach kann die lokale Composite Action `./.github/actions/build-and-package` nicht mehr aufgelöst werden, weil das Verzeichnis `.github/actions` in diesen Tag-Trees nicht existiert (19 stabile Tags betroffen, `v1.0.0`–`v1.12.0`). Gewählter Fix: Nach dem Verifizieren des Tag-Checkouts wird das Verzeichnis `.github/actions` gezielt aus dem auslösenden Commit (`${{ github.sha }}`) in den Working Tree zurückgeholt — der gebaute Quellstand bleibt der des Tags, der Werkzeugstand ist der des Triggers. Zusätzlich wird der Nebenbefund `commitSha` in `release-metadata.json` mitbehoben (bislang Trigger-Commit statt gebautem Tag-Commit). Kein Anwendungscode betroffen; `resolve-release-version.mjs` bleibt unverändert.

## Scope-Klärung

Verbindliche fachliche Abgrenzung — übernommen aus dem Abschnitt „Fachlicher Scope" der `requirement.md` und durch den gewählten Ansatz präzisiert:

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Eine „Asset-Reparatur" je unvollständigem GitHub-Release: `resolve-release-version.mjs` emittiert `released=true`, `release_action=upload-existing` samt `tag`/`version`; der Reparaturpfad baut `release-win-x64.zip`, `release-linux-x64.zip` und `update.json` aus dem getaggten Commit und lädt sie via `gh release upload ... --clobber` an das bestehende Release hoch. |
| Auslösende Ereignisse | Push auf `main` oder Push eines `v*.*.*`-Tags — jeweils nur wenn `resolve-release-version.mjs` ein unvollständiges Release findet (inkl. Auto-Sweep über `incompleteReleases`, nur nicht-`prerelease`-Releases). |
| Erwartete Wirkung | Der Reparaturlauf läuft bis „Upload missing assets to existing release" durch: Das zuvor unvollständige Release besitzt anschließend alle drei erwarteten Assets, gebaut aus dem exakt getaggten Commit; kein neues Release und kein neuer Tag entsteht. |
| Umgang mit fehlenden Objekten | `.github/actions/` (einzige fehlende Workflow-Ressource nach dem Detach): aus dem **auslösenden Commit** wiederherstellen, niemals aus dem Tag — verbindliche Trennung „Werkzeugstand des Triggers" vs. „zu bauender Quellstand des Tags". Getaggter Commit: wiederverwenden (verbindliche Bauquelle; Verify-Schritt `checked_out_commit == expected_commit` bleibt). Fehlende Release-Assets: erzeugen; vorhandene Assets bleiben vom `--clobber`-Verhalten unverändert. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | `release_action=create`-Läufe (automatisch und manuell): keine Änderung am Ablauf | HEAD wird nie detachiert; die Composite Action ist im Trigger-Checkout ohnehin vorhanden | bestätigt (2026-11-29) |
| 2 | Operatives (Wieder-)Auslösen eines Reparaturlaufs für `v1.12.0` nach dem Merge | Reine Folgeaufgabe außerhalb der Codeänderung; der Sweep triggert beim nächsten `main`-Push automatisch | bestätigt (2026-11-29) |
| 3 | Rückwirkende Korrektur falscher `commitSha`-Werte in bereits veröffentlichten Assets | Bereits hochgeladene ZIPs werden nicht erneut erzeugt; nur neu erzeugte Uploads erhalten die korrigierte Provenienz | bestätigt (2026-11-29) |
| 4 | Sweep-Verhalten bei dauerhaft nicht reparierbaren Tags (z. B. Tag-Quellstand mit heutigem Werkzeug nicht mehr baubar) | Unverändertes Verhalten des `incompleteReleases`-Sweeps; ein dauerhaft scheiternder Tag würde bei jedem `main`-Push erneut versucht — kein neuer Schutzmechanismus eingeplant | bestätigt (2026-11-29) |
| 5 | Dateien unter `.github/actions` im Tag-Tree, die im Trigger-Stand nicht existieren, werden nicht entfernt | `git checkout <sha> -- <pfad>` ergänzt/überschreibt nur die im Quell-Commit vorhandenen Pfade; überschüssige Reste sind irrelevant, da nur `build-and-package` referenziert wird | bestätigt (2026-11-29) |
| 6 | Keine Änderungen an Anwendungscode, `staging-ci.yml` und den übrigen Workflows | Nur `release.yml` detachiert HEAD; alle anderen Workflows sind vom Befund nicht betroffen | bestätigt (2026-11-29) |
| 7 | Alternativansätze (b) „Reparatur-Build in separatem Job/Workflow ohne Detach" und (c) „Paketierungsschritte inlinen" werden nicht umgesetzt | (b) erfordert eine Pfad-Parametrisierung der Action (harte Relativpfade `VideoWebPlayer/…`, `publish/`, ZIPs im Workspace-Root); (c) dupliziert die Publish-/Zip-/Manifest-Schritte und widerspricht dem Zweck der gerade eingeführten Composite Action | bestätigt (2026-11-29) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| Fix-Ansatz | `.github/actions` nach dem Tag-Checkout aus dem Trigger-Commit wiederherstellen (`git checkout "${{ github.sha }}" -- .github/actions`, gefolgt von einer Existenzprüfung auf `build-and-package/action.yml`) — Issue-Kandidat (a) | Minimalinvasiv (ein neuer Schritt), erhält exakt die bestehende Architektur-Trennung „Werkzeug vom Trigger, Quelle vom Tag". `git checkout <sha> -- <pfad>` ändert gezielt den Working Tree ohne HEAD zu bewegen — die zuvor erfolgte Commit-Verifikation bleibt gültig. Die laufende Workflow-Definition ist bereits geparst und wird durch den Befehl nicht berührt. |
| Platzierung | Eigener Schritt direkt nach „Check out release tag for asset repair", mit identischer `if`-Bedingung (`released == 'true' && release_action == 'upload-existing'`) | Klare Fehlerzuordnung im Job-Log; die Commit-Verifikation läuft vorher unverändert auf dem sauberen Tag-Tree. Die Bedingung garantiert: `create`-Pfad und `staging-ci.yml` bleiben unberührt. |
| Werkzeugstand | Immer der Stand des **auslösenden Commits** — auch für Tags ≥ `v1.12.1-rc.1`, die eine ältere Action-Version im eigenen Tree haben (heute würde dort die Tag-Version laufen) | Die Workflow-Definition stammt stets vom Trigger-Ref; die Action-Version muss zu deren Aufrufstellen (Inputs, erwartete Schritte wie „Write release metadata") passen. Einheitlicher Stand verhindert Versions-Drift je nach zu reparierendem Tag und macht das bisher implizite Design explizit (Offene Frage 3 der Anforderung). |
| Wiederherzustellende Pfade | Nur `.github/actions` (gesamtes Verzeichnis, nicht nur `build-and-package`) | Inventory-Beleg (`inventory/release-workflow.md`, `inventory/scripts.md`): Nach dem Detach liest der Reparaturpfad als einzige Repo-Datei `VideoWebPlayer/VideoWebPlayer.csproj` (Tag-Stand, gewollt); `scripts/`, `package.json`, `release.config.js`, `node_modules` werden nur vorher oder im `create`-Pfad benötigt; `jq`, `zip`, `sha256sum`, `stat`, `gh` kommen vom Runner-Image. Das ganze Verzeichnis ist zukunftssicher, falls der Reparaturpfad künftig weitere lokale Actions nutzt. |
| Quelle der Wiederherstellung | `${{ github.sha }}` (bzw. `GITHUB_SHA`) — bleibt nach dem Detach als Runner-Umgebungsvariable erhalten | Jeder Lauf **dieser** `release.yml`-Version impliziert, dass der Trigger-Ref die aktuelle Workflow-Datei enthält — und damit auch `.github/actions`: Tags vor `v1.12.1-rc.1` besitzen eine andere Workflow-Datei (`main-release.yml`), lösen diesen Lauf also gar nicht aus; ein Push auf `main` liefert ohnehin den neuen Stand. Verletzung der Invariante → Schritt schlägt laut fehl (fail-fast, beabsichtigt). Kein vor dem Detach gesicherter SHA nötig. |
| `commitSha`-Provenienz (Nebenbefund) | **Mitfixen**: In `action.yml`, Schritt „Write release metadata", `commitSha` aus `git rev-parse HEAD` statt `$GITHUB_SHA` beziehen — als eigener Plan-Schritt/eigener Commit | Im `create`-Pfad und in `staging-ci.yml` ist `HEAD` == `GITHUB_SHA` → dort verhaltensgleich; im Reparaturpfad liefert `HEAD` den tatsächlich gebauten Tag-Commit. Kein neuer Action-Input und kein neuer Output aus `resolve-release-version.mjs` nötig — Skript bleibt unverändert. |
| Verifikationsweg | Primärer Funktionsnachweis = ein **realer Reparaturlauf auf GitHub** (Sweep auf `v1.12.0` beim nächsten `main`-Push nach Merge), ergänzt durch lokale Scratch-Klon-Simulation des Schritt-Skripts und YAML-Parse vor dem Merge | Es existiert keine CI-Testinfrastruktur (kein JS-Runner, kein actionlint — siehe `inventory/tests.md`). Der reale Lauf produziert exakt die ohnehin gewünschten Assets — die „Probe" ist zugleich die produktive Reparatur und damit kein Zusatzrisiko. |

## Programmabläufe

### Reparaturpfad `release_action=upload-existing` (geändert)

1. Push auf `main` oder Push eines `v*.*.*`-Tags löst `release.yml` aus. Schritte `Checkout` (Trigger-Stand), `Setup Node.js`, `Setup .NET 10`, `Install dependencies` (`npm ci`) laufen wie bisher auf dem Trigger-Commit.
2. `Resolve release version` führt `scripts/resolve-release-version.mjs` aus und emittiert `released=true`, `release_action=upload-existing`, `tag`, `version` (unverändert).
3. `Check out release tag for asset repair` (Bedingung erfüllt): `git checkout --detach "$RELEASE_TAG"`, anschließend Verifikation `git rev-parse HEAD` == `git rev-parse "$RELEASE_TAG^{commit}"`; bei Abweichung Abbruch (unverändert).
4. **Neu — `Restore workflow tooling from trigger commit`** (gleiche `if`-Bedingung): `git checkout "${{ github.sha }}" -- .github/actions` holt den Werkzeugstand des auslösenden Commits in den Working Tree, ohne HEAD zu bewegen; danach Existenzprüfung auf `.github/actions/build-and-package/action.yml` — schlägt sie fehl, bricht der Schritt laut ab (fail-fast).
5. `Build and package` (`uses: ./.github/actions/build-and-package`): Die lokale Composite Action ist nun wieder auflösbar und publiziert aus dem Tag-Quellstand (`VideoWebPlayer.csproj` des Tags), schreibt `release-metadata.json` (mit korrigiertem `commitSha` = Tag-Commit via `git rev-parse HEAD`), erzeugt `release-win-x64.zip`, `release-linux-x64.zip`, `update.json`.
6. `Upload missing assets to existing release`: `gh release upload "$tag" release-win-x64.zip release-linux-x64.zip update.json --clobber` (unverändert). Ergebnis: Das bestehende Release besitzt alle drei Assets; kein neues Release, kein neuer Tag.

Beteiligte Artefakte: `.github/workflows/release.yml`, `.github/actions/build-and-package/action.yml`

### Erstell-/Normalpfad `release_action=create` (unverändert, zur Regression kontrollieren)

1.–3. wie bisher; Schritte 3/4 des Reparaturpfads greifen nicht (`if`-Bedingung falsch). `Build and package` läuft auf dem Trigger-Checkout; `commitSha` aus `git rev-parse HEAD` ist dort identisch zu `GITHUB_SHA` → keine Verhaltensänderung.

## Neue Klassen

Keine — es werden keine neuen Artefakte (Skripte, Actions, Workflows) angelegt. Der Wiederherstellungsbefehl ist ein kurzer Inline-`run`-Schritt in `release.yml` (Konvention: Shell-Logik liegt inline im Workflow, nicht in Skriptdateien).

## Änderungen an bestehenden Klassen

Keine C#-Klassen betroffen. Angepasste Artefakte:

### `.github/workflows/release.yml`

- Neuer Schritt „Restore workflow tooling from trigger commit" zwischen „Check out release tag for asset repair" (Zeilen 56–73) und „Restore solution" (Zeile 75): gleiche `if`-Bedingung wie der Checkout-Schritt; Inhalt: `set -euo pipefail`, `git checkout "${{ github.sha }}" -- .github/actions`, Existenzprüfung auf `.github/actions/build-and-package/action.yml` mit Fehlermeldung bei Misserfolg.
- Kommentar am neuen Schritt dokumentiert die Regel „Werkzeugstand = Trigger-Commit, Bauquelle = Tag-Commit" und den Grund (Tag-Trees vor `v1.12.1-rc.1` ohne `.github/actions`).

### `.github/actions/build-and-package/action.yml` (eigener Commit: Provenienz-Fix)

- Schritt „Write release metadata" (Zeilen 47–74): `commitSha` wird aus `git rev-parse HEAD` ermittelt statt aus `$GITHUB_SHA` (Zeile 64). Im `create`-Pfad und in `staging-ci.yml` (Job `prerelease`, Zeile 303) ist `HEAD` == `GITHUB_SHA` → kein Verhaltensunterschied; im Reparaturpfad entsteht die korrekte Provenienz (Tag-Commit).
- Kommentar am Schritt um einen Satz zur `commitSha`-Semantik („Commit, der tatsächlich gebaut wurde — im Reparaturpfad der Tag-Commit") ergänzen.

### `docs/STAGING_WORKFLOW.md`

- Abschnitt „Stage 3: Final Release" bzw. den Asset-Repair-Absatz (um Zeile 79/229) um einen Satz ergänzen: Im Reparaturpfad wird `.github/actions` nach dem Tag-Checkout aus dem auslösenden Commit wiederhergestellt, weil Tag-Trees vor `v1.12.1-rc.1` das Verzeichnis nicht enthalten; Werkzeugstand ist damit immer der des Triggers, Bauquelle immer die des Tags.

## Datenbankmigrationen

Keine.

## Validierungsregeln

Keine Benutzereingaben. Als Robustheitsregeln gelten intern:

- Bestehender Verify-Schritt `checked_out_commit == expected_commit` bleibt unverändert und läuft **vor** der Werkzeug-Wiederherstellung (sauberer Tag-Tree).
- Der neue Restore-Schritt muss fail-fast sein: `set -euo pipefail`; schlägt `git checkout` fehl oder existiert `build-and-package/action.yml` anschließend nicht, bricht der Job sofort ab — kein stilles Weiterlaufen bis zum `uses:`-Fehler.
- Die Wiederherstellung erfolgt ausschließlich unter der `upload-existing`-Bedingung — sie darf niemals im `create`-Pfad den Trigger-Tree verändern.

## Konfigurationsänderungen

Keine — `GITHUB_SHA`/`github.sha` und die bestehenden Outputs `steps.version.outputs.*` werden wiederverwendet. Keine neuen Secrets oder Permissions (`contents: write` reicht weiterhin für Checkout und `gh release upload`).

## Seiteneffekte und Risiken

- **Dirty Working Tree:** `git checkout <sha> -- <pfad>` spiegelt die Pfade auch in den Index (staged changes). Nachfolgende Schritte committen nichts und prüfen kein `git status` — bewertet als harmlos; der Commit-Vergleich läuft zuvor.
- **Verhaltensänderung für Tags ≥ `v1.12.1`:** Künftig läuft bei deren Reparatur die Trigger-Version der Action statt der Tag-Version — gewollt (siehe Designentscheidung). Konkrete Folge: `release-metadata.json` wird dann auch bei Reparaturen dieser Tags in die ZIPs gelegt (die Tag-Version der Action hätte den Schritt noch nicht).
- **Alte Assets mit falscher Provenienz:** `commitSha: $GITHUB_SHA` in bereits veröffentlichten ZIPs bleibt falsch, bis das Asset durch einen Reparaturlauf neu erzeugt/hochgeladen wird (Scope-Ausschluss 3).
- **Werkzeug-Drift in die Zukunft:** Repariert ein künftiger Trigger-Stand einen sehr alten Tag, baut die (dann neuere) Action gegen den alten Quellstand — Inkompatibilitäten (z. B. geändertes Projekt-Layout) würden die Reparatur brechen. Bewusst akzeptiert: lauter Fehler statt stiller Abhängigkeit von der Tag-eigenen Action-Version; `v1.12.0`/`net10.0` ist mit dem heutigen Werkzeug kompatibel (Beleg: `inventory/scripts.md`, `inventory/tags.md`).
- **`staging-ci.yml`/`prerelease`:** Die `commitSha`-Umstellung auf `git rev-parse HEAD` ist dort wirkungsgleich (`HEAD` == `GITHUB_SHA`, kein Detach) — keine Verhaltensänderung, aber bewusst mitgeprüft.
- **Kein `workflow_dispatch`:** `release.yml` bleibt ohne manuellen Trigger; der Reparaturlauf wird ausschließlich durch den nächsten `main`-Push (Sweep) oder Tag-Push ausgelöst (siehe Offene Punkte).
- **MarkdownLinkCheck:** Änderungen an `docs/STAGING_WORKFLOW.md` müssen den lokalen Link-Check (Pre-Commit-Hook) bestehen.

## Umsetzungsreihenfolge

1. **`release.yml`: Restore-Schritt einfügen**
   - Voraussetzungen: Keine (isolierte Workflow-Änderung auf diesem Branch).
   - Beschreibung: Neuer Schritt „Restore workflow tooling from trigger commit" mit `if: steps.version.outputs.released == 'true' && steps.version.outputs.release_action == 'upload-existing'` direkt nach dem Checkout-Schritt; Inhalt gemäß Programmablauf Schritt 4 inkl. Kommentar zur Trigger-/Tag-Trennung.

2. **`action.yml`: `commitSha`-Provenienz korrigieren** (eigener Commit)
   - Voraussetzungen: Keine (unabhängig von Schritt 1; bewusst separat commit-tbar, damit der Provenienz-Fix einzeln review- und ggf. rücknehmbar ist — vgl. `AGENTS.md` §7 „Änderungen außerhalb des Auftrags").
   - Beschreibung: `commitSha` im Schritt „Write release metadata" aus `git rev-parse HEAD` beziehen; Kommentar anpassen.

3. **`docs/STAGING_WORKFLOW.md` ergänzen**
   - Voraussetzungen: Schritt 1 (beschreibt den eingeführten Schritt).
   - Beschreibung: Ein Satz zur Werkzeug-Wiederherstellung im Asset-Repair-Abschnitt.

4. **Lokale Verifikation und DoD-Gate**
   - Voraussetzungen: Schritte 1–3.
   - Beschreibung: (a) YAML-Parse beider geänderter YAML-Dateien; (b) lokale Simulation im Scratch-Klon gemäß Tests/E2E; (c) `dotnet build VideoPlayer.sln` in Debug **und** Release fehlerfrei; (d) volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` — die 9 aus der Bestandsaufnahme bekannten, deterministischen lokalen `OsInterface`-Fehler sind als Umgebungsmerkmal zu dokumentieren (Baseline: `inventory/tests.md`), nicht als neue Regression; (e) `MarkdownLinkCheck` für `STAGING_WORKFLOW.md`.

5. **Verifikation auf GitHub nach Merge** (operativ, außerhalb der Implementierung)
   - Voraussetzungen: Merge dieses Branches nach `main` (über den Staging-Workflow), danach ein beliebiger weiterer `main`-Push oder der Merge-Push selbst.
   - Beschreibung: `resolve-release-version.mjs` findet `v1.12.0` (oder ein anderes unvollständiges stabiles Release) via `incompleteReleases`, der Reparaturlauf läuft inklusive neuem Restore-Schritt durch; Nachweis gemäß Akzeptanzszenarien 1–2.

## Tests

### Neue Tests

Keine automatisierbaren Tests möglich — es existiert keine Testinfrastruktur für CI-Artefakte (kein JS-Testrunner, kein actionlint, keine C#-Tests zu Workflows; Beleg: `inventory/tests.md`). Eine neue Testinfrastruktur (JS-Runner, Workflow-Linter) einzuführen ist nicht Teil dieser Anforderung.

### Betroffene bestehende Tests

Keine — kein Anwendungscode, keine C#-Änderung. Die volle Suite dient lediglich als DoD-Gate gegen versehentliche Nebenänderungen (Baseline mit 9 bekannten lokalen `OsInterface`-Fehlern dokumentiert).

### E2E-Tests (primärer Funktionsnachweis)

UI-E2E-Tests sind nicht einschlägig (keine UI-/Anwendungsänderung). Als realer Nachweis gilt eine dreistufige Kette:

1. **YAML-Validierung (vor Merge):** Beide geänderten Dateien parsen fehlerfrei (z. B. Python/PowerShell-YAML); zusätzlich Sichtprüfung der `if`-Bedingungen und Einrückung.
2. **Lokale Simulation des Schritt-Skripts (vor Merge):** In einem Scratch-Klon/-Worktree: `git checkout --detach v1.12.0` (enthält kein `.github/actions`, Beleg `inventory/tags.md`), anschließend `git checkout <HEAD-Commit des Branches> -- .github/actions`. Erwartet: `.github/actions/build-and-package/action.yml` liegt vor, `git rev-parse HEAD` liefert weiterhin `63f3775` (Tag-Commit unverändert), `VideoWebPlayer/VideoWebPlayer.csproj` stammt aus dem Tag-Stand. **Negativprobe:** Dieselbe Sequenz ohne den Restore-Befehl bestätigt den ursprünglichen Befund (Action fehlt) — dokumentiert, dass die Simulation den Fehler überhaupt reproduzieren kann.
3. **Realer Reparaturlauf auf GitHub (nach Merge):** Der Auto-Sweep auf `v1.12.0` beim nächsten `main`-Push ist der verbindliche End-to-End-Nachweis vom Auslöser bis zur sichtbaren Wirkung (drei Assets am bestehenden Release). Begründung, warum das ausreicht: Der Lauf produziert exakt die fachlich gewünschten Assets — selbst im Fehlerfall ist das Ergebnis nicht schlechter als der heutige Zustand (Assets fehlen weiterhin); ein Test-Tag-/Fork-Szenario hätte denselben Codepfad ohne produktiven Nutzen und ist nicht eingeplant (siehe Offene Punkte).

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|-----------------|----------|-------------------|----------|
| 1 | Reparatur `v1.12.0` via Auto-Sweep (Happy Path) | Push auf `main` nach Merge des Fixes | GitHub-Release `v1.12.0` existiert, Assets unvollständig; Tag-Commit `63f3775` enthält kein `.github/actions` | Resolve → `upload-existing` → Detach + Verify → Restore-Schritt → `Build and package` → `gh release upload --clobber` | Release `v1.12.0` besitzt `release-win-x64.zip`, `release-linux-x64.zip`, `update.json`; Workflow-Lauf grün | `gh release view v1.12.0` listet alle drei Assets; Job-Log zeigt erfolgreichen Restore-Schritt und ausgeführte Composite Action |
| 2 | Korrekte Provenienz in reparierten Assets | Wie Szenario 1 | Wie Szenario 1 | `release-*.zip` herunterladen, `release-metadata.json` auslesen | `commitSha` == `63f3775db357f8571a99d674e0b22ffac79df642` (Tag-Commit), nicht der Trigger-Commit | `unzip -p release-win-x64.zip release-metadata.json \| jq .commitSha` == Tag-Commit |
| 3 | Reparatur eines Tags ≥ `v1.12.1` (Trigger-Werkzeug schlägt Tag-Werkzeug) | Unvollständiges stabiles Release eines neueren Tags + `main`-Push | Tag-Tree enthält ältere Action-Version ohne „Write release metadata" | Wie Szenario 1 | Reparierte ZIPs enthalten `release-metadata.json` (Trigger-Version der Action lief) | `release-metadata.json` in beiden ZIPs vorhanden; Schritt-Log zeigt den Metadata-Schritt |
| 4 | `create`-Pfad unverändert | Normaler Release-Lauf (kein bestehendes Release) | – | `create`-Pfad inkl. `Build and package` | Release wie bisher; `commitSha` == Trigger-Commit (identisch zu `GITHUB_SHA`, da kein Detach) | Workflow-Lauf grün; `release-metadata.json` enthält den Trigger-Commit |
| 5 | Lokale Vorab-Simulation (vor Merge) | Manuell im Scratch-Klon | Repo-Klon, `v1.12.0` detached | `git checkout <branch-head> -- .github/actions`, dann Prüfungen | `build-and-package/action.yml` vorhanden; `HEAD` == `63f3775`; `csproj` aus Tag-Stand | Konsolenausgaben (`test -f`, `git rev-parse HEAD`, `git status`); Negativprobe ohne Restore zeigt ursprünglichen Fehler |
| 6 | Fail-fast bei verletzter Invariante | Restore-Quelle ohne `.github/actions` (theoretisch: `github.sha` zeigt auf Stand ohne Verzeichnis) | – | `git checkout <sha> -- .github/actions` schlägt bzw. Existenzprüfung scheitert | Job bricht im Restore-Schritt ab, nicht erst am `uses:` | Fehlermeldung im Schritt-Log; Job-Status rot |

## Offene Punkte

Keine — alle Punkte wurden am 2026-11-29 durch den Anwender entschieden und sind als Designentscheidungen bzw. Verifikationsweg im Plan eingearbeitet.
