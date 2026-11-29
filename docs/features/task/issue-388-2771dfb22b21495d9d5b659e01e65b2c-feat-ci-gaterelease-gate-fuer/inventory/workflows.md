# Bestandsaufnahme: GitHub-Actions-Workflows

Alle elf Workflow-Dateien unter `.github/workflows/` wurden vollständig gelesen.
Maßgeblich für die Anforderung sind `pr-staging-ci.yml` und `staging-ci.yml`; die
übrigen dienen dem Gesamtkontext (Trigger-Überschneidungen, Check-Namen, Konventionen).

## `pr-staging-ci.yml` — „PR CI for Staging"

Datei: `.github/workflows/pr-staging-ci.yml` (277 Zeilen)

- **Trigger:** `pull_request` auf Zielbranch `staging`, Types `opened`, `synchronize`, `reopened` (Z. 3–10)
- **Concurrency:** `pr-staging-${{ github.event.pull_request.number }}`, `cancel-in-progress: true` (Z. 12–14)
- **Permissions:** `contents: read`, `checks: write`, `pull-requests: read` (Z. 16–19) — `checks: write` ist bereits gesetzt.
- **Workflow-`name:`:** „PR CI for Staging" — bei required Checks zählt der Job-`name:` (bzw. Job-ID ohne `name:`), nicht der Workflow-Name.

| Job-ID | `name:` (Check-Kontext) | `needs:` | `if:` | `outputs:` | Bemerkung |
|--------|------------------------|----------|-------|------------|-----------|
| `detect-backmerge` (Z. 22) | — (Job-ID wird Kontext) | — | — | `is_backmerge` (Z. 30–31) | siehe Abschnitt detect-backmerge unten |
| `static-checks` (Z. 62) | `static checks` | `detect-backmerge` | `needs.detect-backmerge.outputs.is_backmerge != 'true'` | — | Format-Check, Security-Scan (Composite Action), Static Analysis (`TreatWarningsAsErrors` + `WarningsNotAsErrors`-Liste) |
| `build-and-test` (Z. 114) | `build & test` | `detect-backmerge` | `is_backmerge != 'true'` | — | deterministische Lane `Category!=E2E&Category!=OsInterface` + Coverage-Gate 70 % + TRX-/Coverage-Artefakte |
| `os-interface-tests` (Z. 187) | `os-interface tests` | `detect-backmerge` | `is_backmerge != 'true'` | — | `continue-on-error: true` auf Job-Ebene (Z. 197); bewusst in keiner `needs:`-Liste der Blocker |
| `no-pending-backmerge` (Z. 246) | `no pending backmerge` | `detect-backmerge` | `is_backmerge != 'true'` | — | `gh pr list --base staging --head main --state open`; schlägt fehl, solange ein Backmerge-PR offen ist |
| `back-merge-skip` (Z. 271) | — (Job-ID) | `detect-backmerge` | `is_backmerge == 'true'` | — | reine Sichtbarkeitsmeldung („Back-merge PR … skipped"), kein `name:`-Feld |

**Es existiert kein `ci-gate`-Job.** `no-pending-backmerge` fehlt in der
Softwareschmiede-Referenz — der Job ist VideoPlayer-spezifisch.

## `staging-ci.yml` — „Pre-Release"

Datei: `.github/workflows/staging-ci.yml` (318 Zeilen)

- **Trigger:** `push` auf `staging` (Z. 6–9)
- **Concurrency:** `staging-ci`, `cancel-in-progress: true` (Z. 11–13)
- **Permissions:** `contents: write`, `checks: write` (Z. 15–17) — `checks: write` bereits gesetzt.
- Kommentar Z. 3–4: Dateiname bleibt `staging-ci.yml`, Anzeigename „Pre-Release".

| Job-ID | `name:` (Check-Kontext) | `needs:` | `if:` | `outputs:` | Bemerkung |
|--------|------------------------|----------|-------|------------|-----------|
| `detect-backmerge` (Z. 20) | — | — | — | `is_backmerge` (Z. 27–28) | identische Logik wie in `pr-staging-ci.yml` |
| `static-checks` (Z. 59) | `static checks` | `detect-backmerge` | `is_backmerge != 'true'` | — | gleiche Gates wie PR-Variante |
| `build-and-test` (Z. 94) | `build & test` | `detect-backmerge` | `is_backmerge != 'true'` | — | gleiche Gates wie PR-Variante |
| `os-interface-tests` (Z. 164) | `os-interface tests` | `detect-backmerge` | `is_backmerge != 'true'` | — | `continue-on-error: true` (Z. 174); nicht in `needs:` von `version`/`prerelease` |
| `version` (Z. 223) | `version` | `[detect-backmerge, static-checks, build-and-test]` | `is_backmerge != 'true'` | `changed`, `version`, `rc_tag`, `rc_version` (Z. 229–233) | `npx semantic-release --dry-run --no-ci --branches staging`; parst „The next release version is X.Y.Z"; `changed=true` nur bei gefundener Version. `Determine RC number` läuft nur `if: steps.semver.outputs.changed == 'true'` (Z. 277) |
| `prerelease` (Z. 292) | `prerelease` | `[detect-backmerge, version]` | `is_backmerge != 'true' && needs.version.outputs.changed == 'true'` (Z. 295) | — | Composite Action `build-and-package` + `gh release create --prerelease` |

**Es existiert kein `release-gate`-Job.**

Abhängigkeitsgraph `staging-ci.yml` (bestehend):

```
detect-backmerge ─┬─> static-checks ─┐
                  ├─> build-and-test ┼─> version ─> prerelease
                  ├─> os-interface-tests (isoliert, continue-on-error)
                  └─> (kein Aggregations-Job)
```

Abhängigkeitsgraph `pr-staging-ci.yml` (bestehend):

```
detect-backmerge ─┬─> static-checks
                  ├─> build-and-test
                  ├─> os-interface-tests (isoliert, continue-on-error)
                  ├─> no-pending-backmerge
                  └─> back-merge-skip (nur bei is_backmerge == 'true')
```

## `detect-backmerge` — Funktionsweise (identisch in beiden Workflows)

`pr-staging-ci.yml` Z. 22–60 / `staging-ci.yml` Z. 20–57:

1. `actions/checkout@v7` mit `fetch-depth: 0`; zusätzlich
   `git fetch origin main:refs/remotes/origin/main --no-tags`.
2. Step-ID `check` (daran hängt `outputs.is_backmerge: ${{ steps.check.outputs.is_backmerge }}`):
   - **Test A (Merge-Parent):** Ist `git rev-parse origin/main` unter den Eltern von `HEAD`
     (`git show -s --format=%P HEAD`)? → `is_backmerge=true`.
   - **Test B (Baum-Identität):** `git diff --quiet origin/main HEAD` → `is_backmerge=true`.
   - Sonst `is_backmerge=false`.
3. Beim `pull_request`-Event ist `HEAD` der synthetische Merge-Commit (base+head) —
   „origin/main ist Elternteil" bedeutet: Head-Branch ist exakt `main`-Spitze, also der
   automatische Backmerge-PR aus `sync-staging-with-main.yml` (Kommentar Z. 23–28).
   Beim `push`-Event ist `HEAD` der gepushte Commit selbst; Test A fängt den mit
   „Create a merge commit" gemergten Backmerge ab (Kommentar Z. 21–25 in `staging-ci.yml`).

Relevant für die Gates: schlägt `detect-backmerge` selbst fehl, ist `is_backmerge`
leer — jede Gate-Auswertung muss diesen Fall als Fehlschlag behandeln (siehe
`requirement.md`, offene Frage 1).

## Übrige Workflows (Kontext, nicht Gegenstand der Anforderung)

| Datei | `name:` | Trigger | Jobs | Relevanz |
|-------|---------|---------|------|----------|
| `verify-pr-source.yml` | Verify PR Source | `pull_request` → `main` (alle Types) | `verify-source` (kein `name:` → Kontext = `verify-source`) | Laut Issue bereits required auf `main`; prüft `github.head_ref == 'staging'`; `permissions: {}` |
| `staging-to-main-promotion.yml` | Staging to Main Promotion | `push` → `staging` | `promote` | Erstellt Draft-PR `staging`→`main` (Label `automated-promotion`); Baum-Identität zu `main` → `commits_ahead=0` → kein PR; kein Duplikat bei bereits offenem PR. Kopf-Branch = `staging` ⇒ Head-SHA des PR = gepushter SHA = SHA des `staging-ci`-Laufs |
| `sync-staging-with-main.yml` | Backmerge Main to Staging | `push` → `main` | `backmerge` | Erstellt PR `main`→`staging` (Label `automated-backmerge`), wenn `main` ahead; Hinweis im Header: Merge mit „Create a merge commit", nicht Rebase |
| `release.yml` | Release | `push` → `main`, `push` Tag `v*.*.*` | `release` | Versionsauflösung via `scripts/resolve-release-version.mjs`; Schritt „Release gate - deterministic test suite" (Z. 83–98) ist ein **Prozess-Schritt**, kein Check-Kontext namens `release gate` — Namenskollision bei Doku-Formulierungen beachten; Composite Action `build-and-package`; `gh release create`/`upload` bzw. `npm run release` |
| `pages.yml` | GitHub Pages | `push` → `main` `paths: pages/**`, `workflow_dispatch` | `build`, `deploy` | irrelevant für Gates |
| `security-scan.yml` | Security Scan | `schedule` (Mo 04:00 UTC), `workflow_dispatch` | `security-scan` | nutzt Composite Action `.github/actions/security-scan` wie die `static-checks`-Jobs |
| `review-architecture-security.yml` | Architecture and Security Review | `schedule` (1. d. M. 04:00), `workflow_dispatch` | Issue-Erzeugung via `.github/actions/create-review-issue` | irrelevant für Gates |
| `review-nuget-weekly.yml` | NuGet Dependency Review | `schedule` (Mo 05:00), `workflow_dispatch` | Issue-Erzeugung | irrelevant für Gates |
| `review-compliance-yearly.yml` | Compliance and Copyright Review | `schedule` (1. Jan 04:00), `workflow_dispatch` | Issue-Erzeugung | irrelevant für Gates |

## Composite Actions und Skripte

- `.github/actions/security-scan/action.yml` — `dotnet list package --vulnerable --include-transitive`,
  Inputs `solution-path`, `artifact-name`. Wird von `static-checks` (beide Workflows) und `security-scan.yml` genutzt.
- `.github/actions/build-and-package/action.yml` — .NET-10-Setup, `dotnet publish` win-x64 + linux-x64,
  `release-metadata.json`, ZIPs, `update.json`. Wird von `prerelease` (`staging-ci.yml`) und `release` (`release.yml`) genutzt.
- `.github/actions/create-review-issue/action.yml` — Issue-Erzeugung für Review-Workflows.
- `scripts/Retry-FlakyTests.ps1`, `scripts/Analyze-FlakyTestResults.ps1` — Flaky-Retry/Statistik der OS-Lane.
- `scripts/resolve-release-version.mjs` — Ref-Klassifikation und Asset-Repair für `release.yml`.
- `release.config.js` — semantic-release: `branches: ["main"]`, `tagFormat: "v${version}"`,
  `conventionalcommits`-Preset; `RESOLVE_DRY_RUN=true` wählt reduziertes Plugin-Set.
- `package.json` — `npm run release` = `semantic-release`; devDependencies semantic-release ^25.0.9.

## Namens- und Kommentar-Konventionen im Bestand

- Job-IDs mit Bindestrich (`detect-backmerge`, `build-and-test`, `no-pending-backmerge`, `back-merge-skip`).
- Sichtbare Check-Namen über `name:` in Kleinbuchstaben mit Leerzeichen (`static checks`, `build & test`, `os interface tests`, `no pending backmerge`, `version`, `prerelease`); Jobs ohne `name:` melden die Job-ID (`detect-backmerge`, `back-merge-skip`, `verify-source`).
- Ausführliche englische Kommentarblöcke mit Entscheidungsbegründung und Querverweisen auf `ci-inventory.md`/`ci-target-schema.md` (liegen **nicht** in diesem Repo — sie stammen aus dem Softwareschmiede-Kontext der CI-Migration).
- `uses: actions/checkout@v7`, `actions/setup-dotnet@v6` (`dotnet-version: '10.0.x'`), `actions/setup-node@v7` (Node 24), `actions/upload-artifact@v7`.
- `timeout-minutes` auf fast allen Jobs (5–30 min); `ci-gate`/`release-gate` in der Referenz haben kein Timeout (trivial kurze Jobs).
