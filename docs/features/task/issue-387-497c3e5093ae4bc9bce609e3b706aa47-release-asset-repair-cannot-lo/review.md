# Plan-Review

## Ergebnis

**Status:** Offene Aufgaben vorhanden

Die Implementierung selbst ist vollständig und plan-konform; einzig der im Plan als
primärer Funktionsnachweis vorgesehene reale Reparaturlauf auf GitHub steht noch aus —
er ist definitionsgemäß erst nach dem Merge nach `main` auslösbar.

## Umgesetzte Planelemente

- [x] `release.yml`: Schritt „Restore workflow tooling from trigger commit" — angelegt
  (Zeilen 75–91, direkt nach „Check out release tag for asset repair" und vor „Restore
  solution"). Alle Plan-Details erfüllt: identische `if`-Bedingung
  (`released == 'true' && release_action == 'upload-existing'`), `set -euo pipefail`,
  `git checkout "${{ github.sha }}" -- .github/actions`, fail-fast-Existenzprüfung auf
  `.github/actions/build-and-package/action.yml` mit `::error::`-Meldung und `exit 1`,
  Kommentar zur Trigger-/Tag-Trennung vorhanden.
- [x] `action.yml`: `commitSha`-Provenienz — erweitert. Schritt „Write release metadata"
  bezieht `commitSha` nun aus `git rev-parse HEAD` (Zeile 67) statt `$GITHUB_SHA`;
  Kommentar zur `commitSha`-Semantik ergänzt (Zeilen 54–57).
- [x] `docs/STAGING_WORKFLOW.md`: Asset-Repair-Absatz — erweitert (um Zeile 229): Satz zur
  Wiederherstellung von `.github/actions` aus dem auslösenden Commit mit der Regel
  „Werkzeugstand = Trigger, Bauquelle = Tag".
- [x] Validierungsregeln: Verify-Schritt `checked_out_commit == expected_commit` unverändert
  und läuft vor der Werkzeug-Wiederherstellung; Wiederherstellung nur unter
  `upload-existing`-Bedingung (greift im `create`-Pfad nicht).
- [x] Lokale Verifikation — im Review selbst ausgeführt:
  - YAML-Parse beider geänderter Dateien: fehlerfrei.
  - Scratch-Simulation im Worktree auf `v1.12.0`: Negativprobe ohne Restore reproduziert
    den Befund (`action.yml` fehlt); nach `git checkout <Branch-HEAD> -- .github/actions`
    liegt `action.yml` vor, `HEAD` bleibt `63f3775db357f8571a99d674e0b22ffac79df642`,
    `git status` zeigt ausschließlich `.github/actions`-Änderungen (csproj = Tag-Stand).
  - `dotnet build VideoPlayer.sln` Debug und Release: je 0 Fehler, 0 Warnungen.
  - `MarkdownLinkCheck`: bestanden (461 Dateien, 324 lokale Links).
  - Volle Testsuite: 8 Fehler / 2994 erfolgreich / 2 übersprungen (3004) — siehe Hinweise.

## Offene Aufgaben

- [ ] Realer Reparaturlauf auf GitHub (Auto-Sweep auf `v1.12.0` beim nächsten
  `main`-Push nach Merge; Akzeptanzszenarien 1–2: drei Assets am bestehenden Release,
  `commitSha` == Tag-Commit `63f3775…`) — fehlt: erst nach Merge nach `main` auslösbar,
  operativ außerhalb der Implementierung.

## Hinweise

- Änderungen liegen uncommitted im Arbeitsverzeichnis vor (4 Dateien: `release.yml`,
  `action.yml`, `STAGING_WORKFLOW.md`, `todo.md`). Der Plan sieht den `commitSha`-Fix in
  `action.yml` als eigenen Commit vor (Provenienz-Fix, separat rücknehmbar) — die
  Aufteilung ist beim Implementierungscommit einzuhalten.
- Testsuite vs. Baseline (`inventory/tests.md`, 9 bekannte lokale `OsInterface`-Fehler):
  Von den 9 Baseline-Fehlern traten 7 erneut auf; die beiden
  `TvSenderOnAirE2ETests`-Fehler liefen diesmal grün. Zusätzlich flackerte
  `LiveTvE2ETests.LiveTv_ViaNavMenu_ShowsPlayerAndProgram` einmalig
  (Playwright-Assertion-Timeout) — im Einzel-Retry grün (8 s). Alle Fehlschläge liegen in
  der `OsInterface`/E2E-Kategorie; kein Fehler außerhalb. Da kein Anwendungscode geändert
  wurde, ist eine kausale Regression durch diese Änderung ausgeschlossen.
- `v1.12.0` enthält nachweislich kein `.github/actions`-Verzeichnis (`git ls-tree`) —
  die Befund-Grundlage des Plans stimmt.
- Die übrigen Scope-Ausschlüsse des Plans wurden eingehalten: keine Änderungen an
  `staging-ci.yml`, `resolve-release-version.mjs`, Anwendungscode oder Testdateien.
