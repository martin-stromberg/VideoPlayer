# Bestandsaufnahme: Aggregierte Gate-Checks `ci gate` / `release gate` (Issue #388)

Analysiert wurde die CI-/Dokumentationslandschaft des Repos — alle elf Workflows unter
`.github/workflows/`, die Composite Actions, die CI-/Branch-Protection-Dokumentation sowie
die Referenzimplementierung im Schwesterprojekt martin-stromberg/Softwareschmiede —
bezogen auf die Anforderung, `ci-gate`/`release-gate` als aggregierende required
Status-Checks einzuführen.

## Zusammenfassung

- **`pr-staging-ci.yml`** (277 Z.) enthält die Jobs `detect-backmerge` (Output
  `is_backmerge`), `static-checks`, `build-and-test`, `os-interface-tests`
  (`continue-on-error`), `no-pending-backmerge` und `back-merge-skip` — **kein `ci-gate`**.
  Alle Pflichtjobs hängen an `detect-backmerge` und werden per
  `if: is_backmerge != 'true'` übersprungen. `checks: write` ist bereits gesetzt.
- **`staging-ci.yml`** (318 Z.) enthält `detect-backmerge`, `static-checks`,
  `build-and-test`, `os-interface-tests`, `version` (Outputs `changed`, `version`,
  `rc_tag`, `rc_version`) und `prerelease` — **kein `release-gate`**. `checks: write`
  ist bereits gesetzt.
- **`detect-backmerge`** existiert identisch in beiden Workflows: Erkennung über
  Merge-Parent-Test (`origin/main` ∈ Eltern von `HEAD`) oder Baum-Identität
  (`git diff --quiet origin/main HEAD`); Output `is_backmerge`.
- **Check-Kontexte** werden über Job-`name:` vergeben (`static checks`, `build & test`,
  `no pending backmerge`, `verify-source` ohne `name:` = Job-ID). Die heute required
  Kontexte (laut Issue: drei auf `staging`, `verify-source` auf `main`) existieren alle.
- **Referenzimplementierung** aus Softwareschmiede ist per `gh api` erreichbar und
  wurde als Kopie gesichert: `ci-gate`/`release-gate`-Jobs mit `if: always()` und
  `result`-Auswertung, `docs/CI_CD.md` mit Falltabellen sowie die Stilvorlage
  `docs/images/pr-pipeline-checks.svg`. Wichtiger befundener Unterschied: die
  Referenz prüft den `result`-Wert von `version`/`detect-backmerge` nicht — ein
  Fehlschlag dort würde das Referenz-Gate trivial passieren lassen; die Anforderung
  verlangt hier explizit ein Fehlschlagen (Anwender-Entscheidung). SW kennt zudem
  kein `no-pending-backmerge` — VideoPlayers `ci-gate` braucht einen vierten
  geprüften Job.
- **Doku-Ist-Zustand:** `docs/STAGING_WORKFLOW.md` und `docs/BRANCH_PROTECTION_SETUP.md`
  sind an mehreren Stellen veraltet (generische bzw. `main-release.yml`-Check-Namen;
  Aussage „übersprungene Jobs gelten für Branch-Protection als erfolgreich").
  `docs/images/` existiert nicht; kein SVG im gesamten Repo.
- **GitHub-Seite:** keine offenen PRs gegen `staging`; Promotion-PR #391 gegen `main`
  offen. `staging` und `main` sind `protected`, die required-Check-Listen sind ohne
  Admin-Rechte nicht per API lesbar (404).
- **Repo-Hooks:** `pre-commit` führt MarkdownLinkCheck über `docs/` aus;
  `pre-push` verlangt eine `RELEASE_NOTES.md`-Änderung je gepushtem Branch —
  beides berührt die späteren Umsetzungs-/Push-Schritte.

**Test-Ausgangszustand:** deterministische Lane (`Category!=E2E&Category!=OsInterface`)
grün — 2571/2571 Tests bestanden, 0 Fehlschläge (TRX-Nachweis in
`inventory/test-results/`). OS-Interface-/E2E-Lane lokal nicht ausgeführt (kein
Playwright-Setup; in CI best-effort). Details in [Tests](inventory/tests.md).

## Details

- [Workflows: Jobs, needs/if/outputs, Trigger, detect-backmerge](inventory/workflows.md)
- [Dokumentation und Bilder: Doku-Ist-Zustand, docs/images, GitHub-Zustand, Hooks](inventory/docs.md)
- [Referenzimplementierung Softwareschmiede: Gate-Jobs, Doku, SVG-Stil, Abweichungen](inventory/referenz-softwareschmiede.md)
- [Tests: Ausgangszustand, Läufe, Lücken](inventory/tests.md)

### Gesicherte Referenzartefakte (in `inventory/`)

- `referenz-sw-pr-staging-ci.yml`, `referenz-sw-staging-ci.yml` — SW-Workflows (Stand 2026-11-29)
- `referenz-sw-CI_CD.md` — SW-CI-Dokumentation inkl. required-Check-Beschreibung
- `pr-pipeline-checks-referenz.svg` — SW-Stilvorlage für das neue Diagramm
- `test-results/test-results-deterministic-lane.trx` — TRX des Ausgangslaufs
