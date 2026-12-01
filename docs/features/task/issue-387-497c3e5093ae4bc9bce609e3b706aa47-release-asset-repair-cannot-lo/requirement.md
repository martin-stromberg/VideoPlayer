# Übersetzte Anforderung: Asset-Reparatur im Release-Workflow schlägt für Tags ohne `.github/actions` fehl

### Fachliche Zusammenfassung

Der Reparaturpfad des Release-Workflows (`release_action=upload-existing`) bricht ab, sobald der Schritt „Check out release tag for asset repair" HEAD auf den getaggten Commit detachiert: Tags vor `v1.12.1-rc.1` (verifiziert: `v1.12.0`, Commit `63f3775`) enthalten das Verzeichnis `.github/actions` noch nicht, sodass die lokale Composite Action `./.github/actions/build-and-package` zur Laufzeit nicht aufgelöst werden kann. Die Anforderung ist, den Reparaturpfad so umzubauen, dass die benötigte Workflow-Werkzeuglandschaft unabhängig vom ausgecheckten Tag-Stand verfügbar bleibt, während weiterhin exakt der getaggte Quellstand gebaut und dessen fehlende Assets an das bestehende GitHub-Release hochgeladen werden.

### Fachlicher Scope

- **Verarbeitungseinheit:** Eine „Asset-Reparatur" je unvollständigem GitHub-Release. `resolve-release-version.mjs` klassifiziert den Lauf, erkennt über die GitHub-API ein existierendes Release mit fehlenden erwarteten Assets (`release-win-x64.zip`, `release-linux-x64.zip`, `update.json`) und emittiert `released=true`, `release_action=upload-existing` samt `tag`/`version`. Der Reparaturpfad baut die fehlenden Assets aus dem getaggten Commit neu und lädt sie via `gh release upload ... --clobber` an das bestehende Release hoch.
- **Auslösende Ereignisse:** Push auf `main` oder Push eines `v*.*.*`-Tags — jeweils nur dann relevant, wenn `resolve-release-version.mjs` ein unvollständiges Release findet. Stabile Releases ohne komplette Assets werden dabei auch von späteren, fachlich unabhängigen `main`-Pushes „mitrepariert" (Auto-Sweep über `incompleteReleases`, nur nicht-`prerelease`-Releases).
- **Erwartete Wirkung:** Der Reparaturlauf läuft bis zum Schritt „Upload missing assets to existing release" durch: Die Assets werden aus dem exakt getaggten Commit gebaut (Ergebnis muss dem veröffentlichten Stand entsprechen) und dem bestehenden Release zugeordnet hochgeladen. Sichtbares Ergebnis: Das zuvor unvollständige Release besitzt anschließend alle drei erwarteten Assets; kein neues Release und kein neuer Tag entsteht.
- **Umgang mit fehlenden Objekten:**
  - `.github/actions/build-and-package` (und ggf. weiteres Workflow-seitiges Tooling): im getaggten Tree **nicht vorhanden**, aber zwingend vom Reparaturpfad benötigt — muss aus dem auslösenden Commit bereitgestellt/wiederhergestellt werden, nicht aus dem Tag (implizite Designanforderung: Trennung von „Werkzeugstand des auslösenden Commits" und „zu bauendem Quellstand des Tags").
  - Getaggter Commit selbst: **wiederverwenden** — er ist die verbindliche Bauquelle, kein Ersatz durch `HEAD` des Triggers zulässig.
  - Fehlende Release-Assets: **erzeugen** (Rebuild + Upload); bereits vorhandene Assets werden durch `--clobber` nur im Upload-Schritt überschrieben — unverändert lassen.
- **Scope-Ausschlüsse:**
  - `release_action=create`-Läufe (automatisch und manuell): HEAD wird nie detachiert, kein Änderungsbedarf, Verhalten bleibt unverändert.
  - Reparaturen von Tags ≥ `v1.12.1-rc.1`: die Action existiert in deren Trees — außer Scope ist lediglich die Entscheidung, ob deren (ältere) Action-Version oder die Trigger-Version gelten soll (siehe Offene Fragen).
  - Falsche Provenienz in `release-metadata.json` (`commitSha: $GITHUB_SHA` = Trigger-Commit statt Tag-Commit): vom Issue als Nebenbefund markiert, Entscheidung „mitfixen oder separat tracken" steht aus.
  - Das eigentliche Auslösen eines neuen Reparaturlaufs für `v1.12.0` nach dem Fix ist operative Folgeaufgabe, nicht Teil der Codeänderung.
  - Keine Änderungen am Anwendungscode der VideoPlayer-Lösung, an `staging-ci.yml` (dessen „Pre-Release"-Job detachiert HEAD nie) oder an den übrigen Workflows.

### Betroffene Klassen und Komponenten

Keine C#-Klassen betroffen. Betroffene Artefakte:

- `.github/workflows/release.yml` — zentral: Schritt „Check out release tag for asset repair" (Zeilen 56–73, `git checkout --detach "$RELEASE_TAG"`) und Schritt „Build and package" (Zeilen 108–113, `uses: ./.github/actions/build-and-package` mit `if: steps.version.outputs.released == 'true'`, läuft also auch im Reparaturpfad). Ebenfalls im Reparaturpfad aktiv: „Upload missing assets to existing release" (Zeilen 146–153).
- `.github/actions/build-and-package/action.yml` — die Composite Action, die aus dem Workspace-Checkout geladen wird und deshalb nach dem Detach fehlt; ggf. anzupassen (z. B. um Quell- bzw. Metadaten-Inputs), je nach gewähltem Ansatz.
- `scripts/resolve-release-version.mjs` — emittiert `release_action`, `tag`, `version`; voraussichtlich unverändert, es sei denn, der Fix braucht zusätzliche Outputs (z. B. den Tag-Commit-SHA für die `commitSha`-Korrektur).
- `.github/actions/security-scan`, `.github/actions/create-review-issue` — weitere lokale Actions; in `release.yml` nicht referenziert, aber bei einem generellen „Tooling wiederherstellen"-Ansatz mitzuberücksichtigen.
- `release.config.js` / `package.json` / `node_modules`: `npm ci` und der Resolve-Schritt laufen **vor** dem Tag-Checkout auf dem Trigger-Stand und sind vom Detach nicht betroffen; `npm run release` (semantic-release) läuft nur im `create`-Pfad — im Reparaturpfad kein Bedarf.
- Tests: Keine Unit-/E2E-Testinfrastruktur für Workflows vorhanden (kein JS-Testrunner im Repo). Verifikation realistischerweise über kontrollierten Reparaturlauf (z. B. erneuter Push des `v1.12.0`-Tags oder Push auf `main`, der den Auto-Sweep auf `v1.12.0` auslöst) bzw. über einen nachgestellten Checkout-Lauf; ggf. als Akzeptanzkriterium definieren.

### Implementierungsansatz

Die Richtung ist im Issue ausdrücklich **unentschieden** — Kandidaten (alle Annahmen, keine Festlegung):

1. **Tooling-Stand nach dem Tag-Checkout wiederherstellen:** Nach `git checkout --detach "$RELEASE_TAG"` die Workflow-seitigen Verzeichnisse aus dem auslösenden Commit zurückholen, z. B. `git checkout "$GITHUB_SHA" -- .github/actions` (ggf. plus weitere Pfade wie `scripts/`, falls der Reparaturpfad sie benötigt). Minimalinvasiv, erhält die jetzige Trennung „Werkzeug vom Trigger, Quelle vom Tag". Zu klären: vollständige Liste der wiederherzustellenden Pfade.
2. **Reparatur-Build in separaten Job/Workflow verlagern:** Ein Job, der HEAD nie detachiert — z. B. primärer Workspace bleibt auf dem Trigger-Commit (liefert die Actions), der Tag-Quellstand wird in einen Unterpfad ausgecheckt. Erfordert, dass `build-and-package` einen konfigurierbaren Quellpfad unterstützt oder die Schritte pfadbewusst werden (aktuell harte Relativpfade wie `VideoWebPlayer/VideoWebPlayer.csproj`, `publish/`, ZIPs im Workspace-Root).
3. **Paketierungsschritte für den Reparaturpfad inlinen:** Die Publish-/Zip-/Manifest-Kommandos als `run:`-Schritte direkt in `release.yml` duplizieren — `run:`-Inhalte kommen aus der Workflow-Definition des auslösenden Refs und sind vom Workspace-Checkout unabhängig. Kostet Duplikation zur Composite Action, die gerade zur Vermeidung von Duplikation eingeführt wurde.

Für alle Ansätze gilt: Der Reparaturpfad muss weiterhin (a) den exakt getaggten Commit bauen (bestehender Verify-Schritt „checked_out_commit == expected_commit" beibehalten) und (b) nur fehlende Assets an das bestehende Release hochladen. Nebenbefund: `release-metadata.json` schreibt `commitSha: $GITHUB_SHA` — bei Reparaturläufen der Trigger-Commit, nicht der Tag-Commit (`.github/actions/build-and-package/action.yml` Zeile 64); falls mitgefixt, braucht es einen korrekten SHA-Bezug (Tag-Commit, z. B. via `git rev-parse HEAD` nach dem Checkout oder eigenem Input).

### Konfiguration

- Keine neue Laufzeitkonfiguration gefordert. Der auslösende Commit ist über `GITHUB_SHA`/`github.sha` bereits verfügbar; Tag und Version kommen aus den bestehenden Outputs `steps.version.outputs.*`.
- Keine neuen Secrets oder Permissions: `contents: write` auf Workflow-Ebene reicht weiterhin (Checkout, `gh release upload`).

### Offene Fragen

- **Fix-Richtung:** Welcher der drei Kandidaten (Tooling nach Tag-Checkout wiederherstellen / separater Reparatur-Job / Inlining) soll umgesetzt werden? Entscheidung vor Implementierung treffen.
- **Umfang des „Workflow-Toolings":** Reicht `.github/actions` allein, oder müssen weitere Pfade (z. B. `scripts/`, `release.config.js`, `package.json`) aus dem Trigger-Commit wiederhergestellt werden? (Annahme: im Reparaturpfad nur `.github/actions` nötig, da Resolve/npm ci vor dem Checkout laufen und `npm run release` nur im `create`-Pfad läuft — zu verifizieren.)
- **Werkzeugstand vs. Tag-Stand:** Das aktuelle Design verlangt implizit „Action-Version des Trigger-Commits + Quellstand des Tags". Soll das explizit so festgelegt werden — auch für Tags ≥ `v1.12.1-rc.1`, die eine ältere Action-Version im Tree haben (heute würde deren Version verwendet)?
- **`commitSha`-Provenienz:** Soll der `release-metadata.json`-Nebenbefund (falscher Commit-SHA bei Reparaturläufen) in derselben Änderung behoben oder als separates Issue getrackt werden?
- **Verifikation:** Wie wird der Fix abgenommen — reicht ein tatsächlicher Reparaturlauf gegen `v1.12.0` (der zugleich die fehlenden Assets produktiv hochlädt), oder soll eine gefahrlosere Probe (z. B. `workflow_dispatch` auf einem Test-Tag/Fork) erfolgen?
- **Wiederholte Reparatur desselben Tags:** Soll der Sweep-Charakter (jeder `main`-Push versucht die Reparatur des ältesten unvollständigen stabilen Releases) unverändert bleiben, auch wenn ein Tag dauerhaft nicht reparierbar wäre?
