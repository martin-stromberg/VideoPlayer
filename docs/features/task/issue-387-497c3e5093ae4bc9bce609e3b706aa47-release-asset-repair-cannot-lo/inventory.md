# Bestandsaufnahme: Asset-Reparatur im Release-Workflow schlägt für Tags ohne `.github/actions` fehl

Bestandsaufnahme des Ist-Zustands zur übersetzten Anforderung (`requirement.md`). Kein
Plan, keine Implementierungsvorschläge — nur was existiert, mit Belegen.

## Zusammenfassung

- **Reparaturpfad bestätigt:** In `release.yml` detachiert der Schritt „Check out release
  tag for asset repair" (Zeilen 56–73) HEAD auf den getaggten Commit; danach läuft
  „Build and package" (Zeile 110) als lokale Composite Action
  `uses: ./.github/actions/build-and-package` — die einzige lokale Action-Referenz des
  Workflows. Danach folgt nur noch „Upload missing assets to existing release"
  (`gh release upload ... --clobber`, Zeilen 146–153), das außer den Build-Artefakten
  keine Repo-Dateien braucht.
- **Einzige fehlende Datei nach dem Detach:** `.github/actions/` selbst. `scripts/`,
  `package.json`, `node_modules`, `release.config.js` werden im Reparaturpfad nach dem
  Checkout nicht mehr benötigt (`npm ci` + Resolve laufen vorher, `npm run release` nur im
  `create`-Pfad). Details: `inventory/release-workflow.md`.
- **Tag-Beleg:** `v1.12.0` = `63f3775`, enthält kein `.github/actions` (und auch kein
  `scripts/`). `.github/actions` kam mit Commit `63a952c` ins Repo, erster Tag damit ist
  `v1.12.1-rc.1`. **Alle** stabilen Tags bis einschließlich `v1.12.0` (v1.0.0–v1.12.0, 19
  Tags) enthalten das Verzeichnis nicht und wären bei einem Reparaturlauf betroffen.
  Details: `inventory/tags.md`.
- **Action-Versionierung:** `build-and-package` ist seit `v1.12.1-rc.1` in Tag-Trees, aber
  älter: der Schritt `Write release metadata` (inkl. `commitSha: $GITHUB_SHA`, Zeile 64)
  fehlt dort — bei Reparaturen auf Tags ≥ `v1.12.1-rc.1` würde heute die Tag-Version der
  Action laufen. Details: `inventory/actions.md`.
- **Nebenbefund `commitSha`:** `release-metadata.json` schreibt `$GITHUB_SHA` =
  Trigger-Commit, nicht den gebauten Tag-Commit. `resolve-release-version.mjs` emittiert
  heute keinen Tag-Commit-SHA-Output. Details: `inventory/actions.md`, `inventory/scripts.md`.
- **Andere Workflows (Nebenbefund, unverändert):** `staging-ci.yml` nutzt
  `build-and-package` im `prerelease`-Job (Zeile 303) und `security-scan` (Zeile 82),
  detachiert aber nie HEAD; `pr-staging-ci.yml`, `security-scan.yml` und die drei
  `review-*`-Workflows nutzen ebenfalls lokale Actions ohne Detach. Nur `release.yml`
  detachiert.
- **Testinfrastruktur für CI-Artefakte: keine.** Weder JS-Tests für
  `resolve-release-version.mjs` noch Workflow-Linting noch C#-Tests zu den Workflows.
  Details: `inventory/tests.md`.
- **Test-Ausgangszustand:** `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`
  auf Commit `44211411` — **9 Fehler / 2993 erfolgreich / 2 übersprungen / 3004 gesamt**
  (9 m 51 s, Exitcode 1). Alle 9 Fehlschläge sind `OsInterface`-E2E-Tests; 7 davon
  deterministisch mit identischer Signatur (404er auf `/_framework/d…`-Assets) — lokales
  Umgebungsmerkmal, kein Flackern und ohne Bezug zu den CI-Artefakten. Details:
  `inventory/tests.md` + `inventory/test-results/`.

## Details

- `inventory/release-workflow.md` — `release.yml` komplett: Schritt-Tabelle mit
  Bedingungen, Reparaturpfad, benötigte Repo-Dateien nach dem Checkout, `uses:`-Übersicht.
- `inventory/actions.md` — die drei Composite Actions: Inputs, aufgerufene Skripte/Tools,
  `commitSha`-Stelle, Versionsunterschied Tag ↔ Trigger.
- `inventory/scripts.md` — `resolve-release-version.mjs` (Outputs, `upload-existing`-Logik,
  Auto-Sweep), übrige `scripts/`-Dateien, `package.json`/`release.config.js`,
  Publish-relevante Projektdateien.
- `inventory/tags.md` — welche Tags `.github/actions` enthalten bzw. nicht, mit
  `git ls-tree`/`git tag`-Belegen.
- `inventory/tests.md` — Test-Ausgangszustand (Rahmendaten, Testläufe, Fehler, Testlücken).
