# Branch Protection Rules Setup Guide

This guide provides step-by-step instructions for configuring branch protection rules to support the staging branch workflow.

## Overview

Branch protection rules are essential for enforcing the new CI/CD workflow and preventing direct commits to protected branches. This guide covers the setup for both `staging` and `main` branches.

## Prerequisites

- Repository admin access
- GitHub repository with staging branch created
- CI workflows deployed and tested

## Step 1: Create Staging Branch

If the staging branch doesn't exist yet, create it:

```bash
git checkout main
git pull origin main
git checkout -b staging
git push origin staging
```

## Step 2: Configure Staging Branch Protection

### Navigate to Branch Protection Settings

1. Go to your repository on GitHub
2. Click **Settings** tab
3. Click **Branches** in the left sidebar
4. Click **Add branch protection rule**

### Configure Staging Branch Rule

**Branch name pattern**: `staging`

#### Basic Settings

✅ **Require a pull request before merging**
- Require approvals: `1` (optional, based on team preference)
- Dismiss stale PR approvals when new commits are pushed: ✅ (recommended)
- Require review from CODEOWNERS: ❌ (unless you have CODEOWNERS file)
- Require approvals from: (select appropriate reviewers)
- Allow auto-merge: ❌ (recommended for safety)

✅ **Require status checks to pass before merging**
- Require branches to be up to date before merging: ✅ (critical)
- **Required status checks**:
  - `ci gate` (Job `ci-gate` in `pr-staging-ci.yml`) — **einziger** required Check;
    er aggregiert `detect-backmerge`, `no pending backmerge`, `static checks` und
    `build & test` und laeuft mit `if: always()`, meldet also auf jedem Lauf ein
    Ergebnis — auch wenn einzelne Vorgaenger uebersprungen wurden oder fehlschlugen
    (dann schlaegt das Gate fehl); bei einem Backmerge-PR `main` → `staging` passt
    er trivial. Die Einzeljobs werden **nicht** mehr required eingetragen — ein
    uebersprungener Job meldet `skipped`, was GitHub fuer required Checks als
    Erfolg wertet: bei einem `detect-backmerge`-Fehlschlag wuerden alle drei
    implizit ueberspringen und der Merge ginge trotz Fehlschlag still durch.
    („Expected" ohne Meldung entsteht nur, wenn auf einem SHA gar kein
    Check-Run erzeugt wird, z. B. weil der Workflow dort nie lief.)

#### Additional Settings

❌ **Do not allow bypassing the above settings** (uncheck this box)
✅ **Require signed commits** (optional, based on security requirements)
❌ **Require linear history** (optional, but recommended for cleaner history)
✅ **Allow force pushes** (optional, may be needed for cleanup)
❌ **Allow deletions** (critical - prevent branch deletion)

### Save the Rule

Click **Create** or **Save changes** to apply the staging branch protection.

## Step 3: Configure Main Branch Protection

### Add Main Branch Rule

1. Still in **Branches** settings
2. Click **Add branch protection rule**

**Branch name pattern**: `main`

#### Basic Settings

✅ **Require a pull request before merging**
- Require approvals: `1` (recommended)
- Dismiss stale PR approvals when new commits are pushed: ✅ (recommended)
- Require review from CODEOWNERS: ❌ (unless you have CODEOWNERS file)
- Require approvals from: (select maintainers/leads)
- Allow auto-merge: ❌ (recommended for safety)

✅ **Require status checks to pass before merging**
- Require branches to be up to date before merging: ✅ (critical)
- **Required status checks**:
  - `verify-source` (Job `verify-source` in `verify-pr-source.yml`) — laeuft im PR
    gegen `main` und erzwingt, dass der Kopf-Branch `staging` ist
  - `release gate` (Job `release-gate` in `staging-ci.yml`) — laeuft auf jedem
    `push` nach `staging`; da der Promotion-PR (`staging-to-main-promotion.yml`)
    `staging` als Kopf-Branch hat, ist sein Head-SHA identisch mit dem Push-SHA
    und der Check erscheint auf dem Promotion-PR. Er aggregiert
    `detect-backmerge`, `static checks`, `build & test`, `version` und
    `prerelease` (`if: always()`): Backmerge-Push oder keine Versionserhoehung
    → trivial erfolgreich; sonst nur erfolgreich, wenn die Pre-Release-Pipeline
    komplett gruen war.

#### Additional Settings

❌ **Do not allow bypassing the above settings** (uncheck this box)
✅ **Require signed commits** (optional, based on security requirements)
❌ **Require linear history** (optional, but recommended)
❌ **Allow force pushes** (critical - prevent history rewrite)
❌ **Allow deletions** (critical - prevent branch deletion)

#### Restrict Who Can Push

1. In the **Restrict who can push to this branch** section
2. Click **Add people/teams**
3. Add only maintainers/leads who should have direct push access
4. ✅ **Restrict who can push to matching branches**

### Save the Rule

Click **Create** or **Save changes** to apply the main branch protection.

## Umstellungsreihenfolge fuer die Gate-Checks (verbindlich)

Die required Checks `ci gate` und `release gate` duerfen **nicht** sofort nach dem Merge
der Gate-Jobs eingetragen werden — ein required Check, der fuer einen SHA nie meldet,
bleibt auf „Expected" und blockiert den Merge. Verbindliche Reihenfolge:

1. **PR mit den Gate-Jobs nach `staging` mergen.** Erst ab dann existiert der Job
   `ci-gate` auf den Branches neuer PRs und `release-gate` im Push-Workflow.
2. **`ci gate` auf `staging` eintragen** — als Ersatz fuer die drei bisher required
   Einzelchecks `no pending backmerge`, `static checks`, `build & test`. Vorher pruefen,
   dass **keine aelteren offenen PRs gegen `staging`** existieren, deren letzter Lauf auf
   ihrem aktuellen Head-SHA `ci gate` noch nicht meldete (`gh pr list --base staging
   --state open`) — fuer diese bliebe der Kontext „Expected". Der Feature-Branch muss den
   Job dafuer nicht selbst enthalten: der `pull_request`-Workflow laeuft auf dem
   Merge-Commit aus Base + Head, sodass jeder neue Lauf (Push bzw. Merge von `staging`
   in den Feature-Branch) `ci gate` meldet — nur ein alter Head-SHA ohne neuen Lauf
   meldet nichts. Solche PRs muessen zuerst gemergt, geschlossen oder per Merge von
   `staging` in den Feature-Branch aktualisiert werden.
3. **`release gate` auf `main` eintragen** — zusaetzlich zu `verify-source` (das required
   bleibt). Vorher muss der Job `release-gate` **einmal auf dem Head-SHA des aktuell
   offenen Promotion-PRs** gelaufen sein: der naechste `push` auf `staging` verschiebt
   den Head des Promotion-PRs (dessen Kopf-Branch `staging` ist) auf den neuen SHA, auf
   dem `release-gate` dann meldet. Auf dem alten Head-SHA eines bereits offenen
   Promotion-PRs fehlt der Kontext und bliebe „Expected" — uebergangsweise kann ein
   solcher PR geschlossen werden (der Promotion-Workflow erzeugt beim naechsten Push
   automatisch einen neuen).
4. **Uebergangszeit:** Bis zur Umstellung bleiben die bisherigen Einzelchecks required;
   die Gates laufen zusaetzlich und spiegeln dieselben Ergebnisse — kein Konflikt, nur
   doppelte Sichtbarkeit.

## Step 4: Verify Workflow Status Checks

After setting up branch protection, verify that the workflow status checks are available:

1. Create a test PR to staging
2. Check the PR checks section
3. Ensure the required status check appears:
   - `ci gate`
4. Check the open promotion PR (`staging` → `main`) and ensure its required checks appear:
   - `verify-source`
   - `release gate` (gemeldet vom `staging-ci.yml`-Lauf auf dem Push-SHA des
     Promotion-Heads — erscheint erst, nachdem der Job auf diesem SHA gelaufen ist)

If any checks are missing:
1. Check that the workflow files are properly configured
2. Ensure workflows have run at least once (fuer `release gate`: auf dem Head-SHA des
   Promotion-PRs — siehe „Umstellungsreihenfolge")
3. Verify job `name:` values match the required status checks exactly (`ci gate`,
   `release gate` — der sichtbare Kontext kommt aus `name:`, nicht aus der Job-ID)

## Step 5: Test the Protection Rules

### Test Staging Protection

1. Create a feature branch: `git checkout -b test-protection`
2. Make a small change
3. Try to push directly to staging (should fail):
   ```bash
   git push origin staging
   ```
4. Create a PR to staging instead
5. Verify that you cannot merge without all checks passing

### Test Main Protection

1. Try to push directly to main (should fail):
   ```bash
   git push origin main
   ```
2. Try to create a PR to main
3. Verify that required checks are enforced
4. Test that only authorized users can push (if restricted)

## Step 6: Configure Additional Settings (Optional)

### CODEOWNERS File

Create a `.github/CODEOWNERS` file to specify required reviewers:

```
# Require team review for staging
* @your-team-name

# Require specific maintainers for main
/ @maintainer1 @maintainer2
```

### Required Reviewers

In branch protection settings, you can specify:
- Specific users who must review
- Teams that must review
- Number of required approvals

### Lock Branches

For additional security, you can temporarily lock branches:
- Useful during critical periods
- Prevents all pushes and PRs
- Can be done through GitHub UI or API

## Step 7: Document and Communicate

### Update Team Documentation

1. Update developer onboarding materials
2. Document the new branch protection rules
3. Share this guide with the team
4. Conduct a team walkthrough if needed

### Create Runbook

Create a quick reference guide for common scenarios:
- How to create a PR to staging
- What to do when checks fail
- Emergency procedures (if any)

## Troubleshooting

### Status Checks Not Appearing

**Problem**: Required status checks don't show up in PR checks

**Solutions**:
1. Ensure workflows have run successfully at least once
2. Check workflow syntax for errors
3. Verify workflow names match required checks exactly
4. Check GitHub Actions logs for workflow failures

### Can't Merge Despite Passing Checks

**Problem**: All checks pass but merge button is disabled

**Solutions**:
1. Verify branch is up to date with target branch
2. Check if additional approvals are required
3. Ensure branch protection rules are correctly configured
4. Check for any conflicting rules

### Force Push Protection

**Problem**: Need to force push but protection prevents it

**Solutions**:
1. Temporarily disable force push protection (not recommended)
2. Create a new branch instead
3. Contact repository admin for assistance
4. Use revert instead of force push when possible

### Emergency Access

**Problem**: Urgent fix needed but protection blocks it

**Solutions**:
1. Temporarily disable specific protection rules
2. Use admin override (if available)
3. Create emergency procedure with approval process
4. Plan ahead: add emergency contacts to branch protection

## Maintenance

### Regular Review

Review branch protection settings periodically:
- Update required reviewers as team changes
- Adjust status checks as workflows evolve
- Review and update CODEOWNERS file
- Audit protection rule effectiveness

### Audit Trail

Monitor branch protection effectiveness:
- Check GitHub audit logs for protection bypasses
- Review failed merge attempts
- Analyze protection rule violations
- Adjust rules based on team feedback

## Security Considerations

### Best Practices

1. **Never disable protection permanently** for production branches
2. **Use admin privileges sparingly** and document reasons
3. **Regularly review** who has push access to main
4. **Enable audit logging** for security monitoring
5. **Require 2FA** for repository admins

### Compliance

If you have compliance requirements:
- Document all protection rule changes
- Maintain audit logs of protection bypasses
- Regular security reviews of branch protection
- Incident response procedures for protection violations

## API Configuration

For automated setup, you can use GitHub API:

```bash
# Set staging branch protection via API
curl -X PUT \
  -H "Authorization: token $GITHUB_TOKEN" \
  -H "Accept: application/vnd.github.v3+json" \
  https://api.github.com/repos/OWNER/REPO/branches/staging/protection \
  -d '{
    "required_status_checks": {
      "strict": true,
      "contexts": ["ci gate"]
    },
    "enforce_admins": true,
    "required_pull_request_reviews": {
      "dismiss_stale_reviews": true,
      "require_code_owner_reviews": false
    },
    "restrictions": null,
    "allow_force_pushes": false,
    "allow_deletions": false
  }'

# Set main branch protection via API
curl -X PUT \
  -H "Authorization: token $GITHUB_TOKEN" \
  -H "Accept: application/vnd.github.v3+json" \
  https://api.github.com/repos/OWNER/REPO/branches/main/protection \
  -d '{
    "required_status_checks": {
      "strict": true,
      "contexts": ["verify-source", "release gate"]
    },
    "enforce_admins": true,
    "required_pull_request_reviews": {
      "dismiss_stale_reviews": true,
      "require_code_owner_reviews": false
    },
    "restrictions": null,
    "allow_force_pushes": false,
    "allow_deletions": false
  }'
```

Hinweis: Die Eintragung der Kontexte erst nach Einhaltung der oben dokumentierten
„Umstellungsreihenfolge" vornehmen — `ci gate`/`release gate` melden sonst auf
bestehenden PRs als „Expected" ohne je zu laufen.

## Summary

With these branch protection rules in place:
- ✅ All code changes go through proper review
- ✅ CI checks must pass before merging
- ✅ Main branch remains stable and release-ready
- ✅ Staging branch serves as proper integration point
- ✅ Team workflow is enforced and consistent
- ✅ Security and quality gates are maintained

## Next Steps

1. Configure the branch protection rules as described
2. Test the setup with a sample PR
3. Train team members on the new workflow
4. Monitor the first few staging cycles
5. Adjust rules based on team feedback and experience
