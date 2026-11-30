# Staging Branch Workflow Documentation

## Overview

This project implements a two-stage CI/CD process with a dedicated `staging` branch to ensure code quality and stability before releases reach the `main` branch.

## Branch Structure

### Main Branch
- **Purpose**: Contains only stable, release-ready code
- **Protection**: No direct commits allowed
- **Trigger**: Creates final release artifacts
- **Artifacts**: Windows and Linux release.zip files

### Staging Branch
- **Purpose**: Integration and quality assurance stage
- **Protection**: No direct commits allowed (PRs only)
- **Trigger**: Runs comprehensive integration tests and quality gates
- **Artifacts**: Pre-release versions with RC suffix

### Feature Branches
- **Purpose**: Individual feature development
- **Target**: All PRs must target `staging` branch
- **Workflow**: Feature → PR to staging → Validation → Merge to staging

## CI/CD Pipeline Stages

### Stage 1: PR Validation (against staging)

**Trigger**: Pull requests targeting `staging` branch

**Workflow**: `.github/workflows/pr-staging-ci.yml`

**Checks performed**:
- ✅ Build validation (ensures code compiles)
- ✅ Regular test lane `build & test`: deterministic tests only (`--filter "Category!=E2E&Category!=OsInterface"`, feeds the 70% coverage gate)
- ✅ OS interface lane `os-interface tests`: environment-sensitive tests (`--filter "Category=OsInterface"` — browser E2E via Playwright, real processes/ports/file databases), `continue-on-error`, one filtered re-run of `Flaky`-marked failures plus TRX flake statistics — best effort, does not block the merge
- ✅ Security scans (dependency vulnerabilities, CodeQL analysis)
- ✅ Code quality checks (formatting, static analysis)
- ✅ Lint checks (compiler warnings as errors)
- ✅ Kein offener Back-Merge-PR `main` → `staging` (`no pending backmerge`; entfaellt bei Back-Merge-PRs selbst)
- ✅ Aggregierter Check `ci gate` (Job `ci-gate`) — wertet die Ergebnisse von `detect-backmerge`, `no pending backmerge`, `static checks` und `build & test` aus und ist der einzige required Check auf `staging`

**Blocking**: Only the aggregate `ci gate` check is required for the merge (see "Required Status Checks" below). It runs with `if: always()` and reports success only when all four gated jobs succeeded — a skipped or failed `detect-backmerge`, `no pending backmerge`, `static checks` or `build & test` fails the gate, while a back-merge PR passes it trivially. The best-effort `os-interface tests` job stays outside the gate: its failures remain visible (job result, annotations, `test-results-os-interface-pr` artifact) without blocking. Reruns are limited to exactly one `gh run rerun --job <job-id>` for the `os-interface tests` job — never `gh run rerun --failed` and never a rerun of the blocking lane. Conventions: `docs/help/stabilitaet/os-interface-tests.md`

### Stage 2: Staging Validation

**Trigger**: Push to `staging` branch

**Workflow**: `.github/workflows/staging-ci.yml` (display name "Pre-Release")

**Checks performed**:
- ✅ Regular test lane `build & test` (`Category!=E2E&Category!=OsInterface`, blocking)
- ✅ Code coverage analysis (minimum 70% threshold, measured on the regular lane)
- ✅ OS interface lane `os-interface tests` (`Category=OsInterface`, `continue-on-error`, `Flaky` retry + flake statistics; not in the `needs:` chain of `version`/`prerelease`)
- ✅ Comprehensive security analysis
- ✅ Code quality gates
- ✅ Version bumping (semantisch, Conventional Commits)
- ✅ Pre-release artifact creation
- ✅ Aggregierter Check `release gate` (Job `release-gate`) — wertet die Ergebnisse von `detect-backmerge`, `static checks`, `build & test`, `version` und `prerelease` aus; er meldet auf den Push-SHA und erscheint dadurch auf dem Promotion-PR `staging` → `main`, wo er required ist (siehe "Required Status Checks")
- ✅ Automated PR creation to main (Workflow `staging-to-main-promotion.yml`)

**Artifacts created**:
- Pre-release GitHub release (e.g., v1.2.3-rc.4)
- Windows release.zip
- Linux release.zip
- Automated PR to main branch

**Version format**: `v{major}.{minor}.{patch}-rc.{n}` (n je Version ab 1, lowercase)

### Stage 3: Final Release

**Trigger**: Push to `main` branch (via automated PR from staging) or a manually pushed `v*.*.*` tag

**Workflow**: `.github/workflows/release.yml` (display name "Release")

**Process**:
- ✅ Classify the ref: branch push to `main` → automatic version via `semantic-release --dry-run`; tag push `vX.Y.Z` → manual, version taken directly from the tag name
- ✅ `scripts/resolve-release-version.mjs` checks whether a GitHub Release for the target version already exists: fully present → no-op, partially uploaded → repair only the missing assets, absent → create it
- ✅ Build final release artifacts
- ✅ Run the deterministic test suite as release gate (`--filter "Category!=OsInterface"`; the OS lane already ran best-effort on `staging` for the same tree)
- ✅ Create/repair the GitHub release
- ✅ Verify release tag
- ✅ `sync-staging-with-main.yml` creates the back-merge PR `main` → `staging` (see below — unconditional, not gated on this release job's success)

**Artifacts created**:
- Stable GitHub release (e.g., v1.2.3)
- Windows release.zip
- Linux release.zip
- Git tag

## Developer Workflow

### 1. Create Feature Branch
```bash
git checkout -b feature/your-feature-name
```

### 2. Develop and Test
```bash
# Make your changes
git add .
git commit -m "feat: add your feature"
```

### 3. Create PR to Staging
```bash
git push origin feature/your-feature-name
# Create PR in GitHub targeting staging branch
```

### 4. Wait for CI Validation
- PR checks will run automatically
- All checks must pass before merge
- Address any failures and push fixes

### 5. Merge to Staging
- Once all checks pass, merge the PR
- This triggers the staging CI pipeline

### 6. Monitor Staging Pipeline
- Watch the staging workflow run
- Check integration tests and quality gates
- Review pre-release artifacts

### 7. Merge to Main (Automated)
- Once staging validation passes, an automated PR to main is created
- Review the automated PR
- Merge to trigger final release

## Required Status Checks

![Ablaufdiagramm der drei PR-Phasen (PR → staging, PR → main, PR Backmerge) mit ihren Checks; required sind ci gate, verify-source und release gate](images/pr-pipeline-checks.svg)

Drei Status-Checks sind in der Branch Protection als *required* hinterlegt — alle anderen Checks laufen zwar, blockieren aber keinen Merge:

- **`staging`:** nur `ci gate` (Job `ci-gate` in `pr-staging-ci.yml`).
- **`main`:** `verify-source` (`.github/workflows/verify-pr-source.yml` — prueft, dass der Kopf-Branch des PR `staging` ist) sowie `release gate` (Job `release-gate` in `staging-ci.yml`).

`release gate` laeuft nicht im PR gegen `main` selbst — der automatisch erzeugte Promotion-PR (`staging-to-main-promotion.yml`) hat `staging` als Kopf-Branch, also denselben Commit-SHA, fuer den `staging-ci.yml` beim vorausgegangenen Push auf `staging` bereits gelaufen ist. GitHub ordnet Status-Checks dem SHA zu, nicht dem ausloesenden Workflow-Lauf, daher erscheint `release gate` trotzdem auf dem Promotion-PR.

`no pending backmerge`, `static checks` und `build & test` sind bewusst **nicht** einzeln required: alle drei Jobs haengen an `detect-backmerge` und werden fuer einen Backmerge-PR (`main` → `staging`) per `if:` uebersprungen. Ein uebersprungener Job meldet dabei `skipped`, was GitHub fuer required Checks als **Erfolg** wertet — als direkt required Checks kaemen sie auf einem Backmerge-PR zwar durch, aber bei einem `detect-backmerge`-Fehlschlag wuerden alle drei implizit uebersprungen und dennoch „gruen" melden: ein stiller Erfolg, der den Fehlschlag maskiert. Umgekehrt blockiert ein required Check mit „Expected", wenn auf einem SHA gar kein Check-Run entsteht (der Workflow nie lief) — beides spricht fuer genau einen stabilen Aggregat-Kontext.

`ci gate` loest das, indem er `if: always()` setzt — das hebt das implizite `success()`-Gate von `needs:` auf, der Job laeuft also immer, unabhaengig davon, ob seine Vorgaenger erfolgreich waren, fehlschlugen oder uebersprungen wurden:

| Fall | `detect-backmerge` | `no pending backmerge` / `static checks` / `build & test` | `ci gate` | Ergebnis |
|---|---|---|---|---|
| Feature-PR, alle gruen | `success` | `success` | laeuft | prueft Ergebnisse → alle `success` → **passt** |
| Feature-PR, ein Job schlaegt fehl | `success` | `failure`/`skipped` | laeuft | `result != 'success'` → **exit 1** |
| `detect-backmerge`-Fehlschlag | `failure` | `skipped` | laeuft | `result != 'success'` → **exit 1** |
| Backmerge-PR | `success` (`is_backmerge=true`) | `skipped` | laeuft | Backmerge-Shortcut → **passt trivial** |

`os-interface tests` ist bewusst **nicht** Teil der `needs:` von `ci gate` — der Job ist best-effort (`continue-on-error: true`) und darf den Merge nicht zusaetzlich auf seine bis zu ~30-minuetige Laufzeit warten lassen.

`release gate` (in `staging-ci.yml`) folgt demselben Prinzip, muss aber zusaetzliche Faelle unterscheiden, die `ci gate` nicht kennt: `version` laeuft auf jedem Push, der kein Backmerge ist (`if: needs.detect-backmerge.outputs.is_backmerge != 'true'`), und ermittelt dabei `changed`; nur `prerelease` wird zusaetzlich uebersprungen, wenn semantic-release fuer die neuen Commits keine Versionserhoehung ermittelt (`version.outputs.changed != 'true'`, z. B. bei reinen `docs:`/`chore:`-Commits). Ein fehlendes Pre-Release ist in diesem Fall kein Fehler. Die `result`-Werte werden **vor** `version.outputs.changed` ausgewertet — ein `version`-Fehlschlag oder ein indirekt uebersprungener `version`-Job (leerer `changed`-Output) wird sonst als „nichts zu releasen" fehlinterpretiert:

| Fall | `static checks` / `build & test` | `version` | `prerelease` | `release gate` |
|---|---|---|---|---|
| Backmerge-Push | `skipped` | `skipped` | `skipped` | **passt trivial** (`is_backmerge=true`) |
| Push ohne release-relevante Commits | `success` | `success`, `changed=false` | `skipped` | **passt** (nichts zu gaten) |
| Push mit release-relevanten Commits, Pre-Release gelingt | `success` | `success`, `changed=true` | `success` | **passt** |
| `detect-backmerge`-Fehlschlag | `skipped` | `skipped` | `skipped` | **exit 1** |
| `static checks`/`build & test` schlaegt fehl | `failure` | `skipped` (`changed` leer) | `skipped` | **exit 1** |
| `version` schlaegt fehl | `success` | `failure` (`changed` leer) | `skipped` | **exit 1** |
| `prerelease` schlaegt fehl | `success` | `success`, `changed=true` | `failure` | **exit 1** |

## Branch Protection Rules

### Required Branch Protection Settings

#### Staging Branch
- ✅ Require pull request before merging
- ✅ Require status checks to pass before merging
  - `ci gate` (einziger required Check — aggregiert `detect-backmerge`, `no pending backmerge`, `static checks`, `build & test`; siehe "Required Status Checks")
- ✅ Require branches to be up to date before merging
- ❌ Do not allow bypassing the above settings

#### Main Branch
- ✅ Require pull request before merging
- ✅ Require status checks to pass before merging
  - `verify-source` (Kopf-Branch muss `staging` sein)
  - `release gate` (Job `release-gate` aus `staging-ci.yml`, gemeldet auf dem Push-SHA = Head-SHA des Promotion-PRs)
- ✅ Require branches to be up to date before merging
- ✅ Restrict who can push to main (maintainers only)
- ❌ Do not allow bypassing the above settings

Die verbindliche Reihenfolge fuer die Umstellung der required Checks (Zeitpunkt, Vorbedingungen) steht in `BRANCH_PROTECTION_SETUP.md` — ein verfruehter Eintrag blockiert aeltere PRs bzw. den offenen Promotion-PR mit „Expected".

## Quality Gates

### Code Coverage
- **Minimum threshold**: 70%
- **Measurement**: Line coverage across all test projects
- **Enforcement**: Fails staging pipeline if below threshold

### Security
- **Dependency vulnerabilities**: Zero high/critical vulnerabilities allowed
- **CodeQL analysis**: Must pass without security alerts
- **Static analysis**: Must pass compiler warnings as errors
- **Review-Automatisierung**: Der woechentliche Vulnerability-Scan bleibt unveraendert; das woechentliche NuGet-Review-Issue (`review-nuget-weekly.yml`) ist ein ergaenzender Analyse-Auftrag fuer @softwarewerkstatt, kein Ersatz

### Code Quality
- **Formatting**: Code must match dotnet-format standards
- **Build**: Must compile without errors
- **Tests**: All tests must pass (unit + integration)

## Version Management

### Automatic Version Bumping
Die Versionsermittlung erfolgt ueber **semantic-release** (`release.config.js`), nicht mehr ueber ein
Custom-Bash-Skript. Der `version`-Job in `staging-ci.yml` ruft semantic-release mit einem
`--branches`-Override gegen dieselbe Config auf, um die naechste RC-Version zu bestimmen, ohne bereits
zu veroeffentlichen:
- Basis ist der letzte **stabile** Tag (`vX.Y.Z` ohne Suffix)
- Der Bump ergibt sich aus den Conventional Commits zwischen diesem Tag und `HEAD` (Standard-semantic-release-Regeln:
  `BREAKING CHANGE`/`<type>!:` → major, `feat:` → minor, `fix:` → patch)
- Der RC-Zaehler wird pro Zielversion gefuehrt (Anzahl vorhandener `v<version>-rc.*`-Tags + 1) und beginnt
  fuer jede neue Version wieder bei 1
- Beispiel: stabil `v1.2.3` + `feat:` → `v1.3.0-rc.1`, naechster Push → `v1.3.0-rc.2` (RC-Suffix durchgehend
  Kleinschreibung)

### Release Version
`release.yml` klassifiziert den ausloesenden Ref und ermittelt die Version entsprechend:
- Branch-Push auf `main` → automatisch, Version via `semantic-release --dry-run`
- Tag-Push `vX.Y.Z` → manuell, Version direkt aus dem Tag-Namen
- `scripts/resolve-release-version.mjs` prueft vor der Veroeffentlichung, ob fuer die Zielversion bereits ein
  GitHub-Release existiert: vollstaendig vorhanden → nichts tun; vorhanden aber Assets fehlen → nur die
  fehlenden Assets nachladen (kein neuer Tag); nicht vorhanden → neu erstellen. Das deckt sowohl automatische
  als auch manuell gepushte Tags einheitlich ab (Asset-Repair-Mechanismus). Im Reparaturpfad wird HEAD auf den
  getaggten Commit detachiert; weil Tag-Trees vor `v1.12.1-rc.1` das Verzeichnis `.github/actions` nicht
  enthalten, stellt der Schritt "Restore workflow tooling from trigger commit" es anschliessend aus dem
  ausloesenden Commit wieder her — der Werkzeugstand ist damit immer der des Triggers, die Bauquelle immer
  die des Tags.

### Back-Merge main → staging
Ein reiner Back-Merge (Tree identisch zu `main`, oder `main` als direkter Merge-Parent von `HEAD`) wird in
`staging-ci.yml` und `pr-staging-ci.yml` jeweils im Job `detect-backmerge` erkannt; Tests, Quality-Gates und
Prerelease werden dann uebersprungen, und `staging-to-main-promotion.yml` erstellt keinen Promotion-PR.
Uebersprungene Jobs melden dabei `skipped`, was GitHub bei required Checks still als **Erfolg** wertet —
ein wegen eines Vorgaenger-Fehlschlags uebersprungener Pflichtjob wuerde als direkt required Check also
durchgehen. Genau deshalb uebernehmen die Aggregat-Jobs `ci gate` und `release gate` die Bewertung: sie
laufen mit `if: always()` und werten `is_backmerge` selbst aus — im Backmerge-Fall passieren sie trivial,
in jedem anderen Fall schlaegt ein uebersprungener oder fehlgeschlagener Pflichtjob das Gate fehl
(`result != 'success'` → `exit 1`).

`sync-staging-with-main.yml` ("Backmerge Main to Staging") erstellt bei **jedem** Push auf `main` automatisch
einen PR von `main` nach `staging` (Label `automated-backmerge`) — unabhaengig davon, ob der zeitgleich
laufende `release.yml`-Lauf erfolgreich war. Diese Kopplung an einen erfolgreichen Release wurde bewusst
aufgegeben, damit `staging` auch nach einem fehlschlagenden Release-Build den aktuellen `main`-Stand kennt.
Der PR muss mit "Create a merge commit" gemergt werden, nicht "Rebase and merge", damit Merge-Commit und Tag
von `staging` aus erreichbar bleiben.

Solange ein solcher Back-Merge-PR offen ist, blockiert der Job `no pending backmerge` in `pr-staging-ci.yml`
alle anderen PRs gegen `staging` — der Back-Merge geht immer zuerst, damit er nicht durch einen
dazwischengemergten Feature-PR veraltet oder konfliktbehaftet wird.

### Manual Version Override
If manual version control is needed:
1. Update version in project files manually
2. Add `[skip ci]` to commit message to skip automated versioning
3. Pipeline will use your specified version

## Troubleshooting

### PR Checks Failing
1. Check the specific failing job in the Actions tab
2. Review logs for error details
3. Fix the issue locally
4. Push to your feature branch
5. PR checks will re-run automatically

### Staging Pipeline Failing
1. Identify the failing stage (integration tests, coverage, security)
2. Fix the issue in a new feature branch
3. Create PR to staging
4. After merge, staging pipeline will re-run

### Version Conflicts
If version bumping fails:
1. Check git tags for version history
2. Ensure project files have valid version elements
3. Manual version override may be needed

### Main Release Failing
1. Ensure staging PR was properly validated
2. Check that version format is correct
3. Verify all artifacts were created in staging
4. Manual intervention may be required

## CI Workflow Files

- `.github/workflows/verify-pr-source.yml` - Erzwingt, dass PRs gegen `main` nur aus `staging` kommen
- `.github/workflows/pr-staging-ci.yml` ("PR CI for Staging") - PR validation for staging
- `.github/workflows/staging-ci.yml` ("Pre-Release") - Staging branch validation and prerelease
- `.github/workflows/staging-to-main-promotion.yml` - Automatischer Draft-PR staging -> main
- `.github/workflows/sync-staging-with-main.yml` ("Backmerge Main to Staging") - Automatischer PR main -> staging nach jedem Push auf main
- `.github/workflows/release.yml` ("Release") - Release-Pipeline (push auf main oder `v*.*.*`-Tag)
- `.github/workflows/security-scan.yml` ("Security Scan") - Woechentlicher, von Code-Aenderungen unabhaengiger Dependency-Scan
- `.github/workflows/review-architecture-security.yml` ("Architecture and Security Review") - Monatliches Review-Issue fuer @softwarewerkstatt (Cron am 1., Duplikat-Guard per Label `automated-review-architecture-security`)
- `.github/workflows/review-nuget-weekly.yml` ("NuGet Dependency Review") - Woechentliches NuGet-Review-Issue fuer @softwarewerkstatt (Cron montags, Label `automated-review-nuget`)
- `.github/workflows/review-compliance-yearly.yml` ("Compliance and Copyright Review") - Jaehrliches Compliance-Review-Issue fuer @softwarewerkstatt (Cron am 1. Januar, Label `automated-review-compliance`)
- `.github/workflows/pages.yml` ("GitHub Pages") - Veroeffentlicht die statische Praesentationsseite unter `pages/` als GitHub-Pages-Artefakt (push auf `main` mit `paths: pages/**` sowie `workflow_dispatch`; siehe `docs/GITHUB_PAGE.md`)
- `scripts/resolve-release-version.mjs` - Versions-/Ref-Klassifikation und Asset-Repair fuer `release.yml`
- `release.config.js` - semantic-release-Konfiguration (ersetzt das fruehere `compute-version.sh`)

## Migration from Old Workflow

### For Existing Features
1. Current PRs against main should be closed
2. Create new PRs targeting staging
3. Follow the new workflow

### For Release Process
1. Current main branch remains stable
2. Next release should go through staging
3. Automated PR will handle main merge

### For Team Processes
1. Update documentation to reference staging branch
2. Update developer onboarding materials
3. Configure branch protection rules
4. Monitor first few staging cycles

## Best Practices

### Feature Development
- Keep feature branches focused and small
- Write tests alongside features
- Run tests locally before pushing
- Review PR check results promptly

### Staging Management
- Monitor staging pipeline regularly
- Review pre-release artifacts before main merge
- Keep staging branch relatively stable
- Address integration issues quickly

### Release Management
- Review automated PR to main carefully
- Release notes are generated automatically by semantic-release from Conventional Commits, not from a manually maintained file
- Test pre-release artifacts when possible
- Plan release timing around staging validation

## Support and Maintenance

### CI Pipeline Issues
- Check workflow logs in GitHub Actions
- Review workflow files for syntax errors
- Ensure GitHub Actions secrets are configured
- Verify .NET SDK version compatibility

### Workflow Updates
- Test workflow changes in feature branches first
- Use staging for CI workflow validation
- Document any workflow changes
- Communicate changes to the team

## Additional Resources

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [Branch Protection Rules](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches)
- [Semantic Release](https://github.com/semantic-release/semantic-release)
- [.NET CLI Tools](https://docs.microsoft.com/en-us/dotnet/core/tools/)
