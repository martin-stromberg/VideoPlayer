# Bestandsaufnahme: Dokumentation und Bilder

## `docs/STAGING_WORKFLOW.md` (319 Zeilen)

Beschreibt den Zwei-Stufen-Workflow Feature → `staging` → `main`. Relevante Abschnitte:

- **„Stage 1: PR Validation"** (Z. 28–43): listet die Checks von `pr-staging-ci.yml`,
  darunter `no pending backmerge` (Z. 41) und den Hinweis, dass alle Checks außer
  `os-interface tests` bestanden sein müssen („All checks must pass", Z. 43).
  Kein `ci gate` erwähnt.
- **„Stage 2: Staging Validation"** (Z. 45–67): `staging-ci.yml` mit den Lanes,
  Version-Bumping, Pre-Release-Artefakten, Promotion-PR. Kein `release gate` erwähnt.
- **„Branch Protection Rules"** (Z. 129–152): **deutlich veraltet.** Für `staging`
  werden generische Check-Namen genannt (Build, Unit Tests, Integration Tests,
  Security Scan, Code Quality, Lint Check) — weder die realen Kontexte noch die
  in `BRANCH_PROTECTION_SETUP.md` genannten drei. Für `main`: `Build Release` /
  `Final Tests` der nicht mehr existierenden `main-release.yml`.
- **„Back-Merge main → staging"** (Z. 196–211): beschreibt `detect-backmerge`,
  `sync-staging-with-main.yml` und `no pending backmerge`. Z. 200 enthält die
  heute gültige (und durch die Anforderung aufgebrochene) Annahme:
  „Uebersprungene Jobs gelten fuer die Branch-Protection als erfolgreich."
- **„CI Workflow Files"** (Z. 246–260): vollständige Liste aller Workflow-Dateien.
- Keine Bilder/Diagramme eingebunden.

## `docs/BRANCH_PROTECTION_SETUP.md` (314 Zeilen)

Schritt-für-Schritt-Anleitung für die Branch-Protection-Einrichtung.

- **Step 2 / Staging** (Z. 35–66): required Checks `static checks`, `build & test`,
  `no pending backmerge` (Z. 51–54) — entspricht dem **Ist-Zustand** laut Issue.
- **Step 3 / Main** (Z. 75–109): required Checks `Build Release`, `Final Tests`
  „(from main-release.yml)" (Z. 89–90) — **veraltet**, `main-release.yml` existiert
  nicht mehr; der tatsächlich required `verify-source` fehlt.
- **Step 4** (Z. 111–126): Verifikationsliste der drei Staging-Checks.
- **API-Beispiel** (Z. 272–296): PUT `branches/staging/protection` mit generischen
  `contexts` (Build, Unit Tests, …) — veraltet, entspricht keinem realen Check-Namen.
- Keine Umstellungsreihenfolge für das Hinzufügen neuer required Checks dokumentiert.
- `Allow auto-merge` steht in beiden Regeln auf „❌ (recommended for safety)"
  (Z. 46, 84) — konsistent mit der Anwender-Entscheidung „kein Auto-Merge".

## `docs/REVIEW_AUTOMATION.md` (71 Zeilen)

Beschreibt die drei Review-Issue-Workflows und `security-scan.yml` — kein Bezug zu
required Checks; voraussichtlich nicht änderungsbedürftig.

## `docs/INDEX.md` (49 Zeilen)

Index der Doku. `STAGING_WORKFLOW.md` und `BRANCH_PROTECTION_SETUP.md` sind dort
**nicht** gelistet (nur `REVIEW_AUTOMATION.md`, `GITHUB_PAGE.md` u. a.). Abschnitt
„Lokale Qualitätsprüfungen" (Z. 41–46) nennt die lokalen Befehle:

```bash
dotnet build VideoPlayer.sln
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj
dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -- --root .
```

## `README.md`

- Z. 5: Badge auf `staging-ci.yml` („Pre-Release").
- Z. 126: Hinweis auf den `.githooks/pre-commit`-Hook (Übersetzungsprüfung,
  Secret-Scan, Markdown-Linkcheck).
- Kein weiterer Bezug auf required Checks / Branch Protection.

## `docs/help/stabilitaet/os-interface-tests.md`

Konventionsdokument der Test-Lane-Trennung (`OsInterface`/`E2E`/`Flaky`-Traits,
best-effort OS-Lane, `Retry-FlakyTests.ps1`/`Analyze-FlakyTestResults.ps1`).
In beiden CI-Workflows als Referenz verlinkt; kein Bezug zu required Checks.

## `docs/images/` und Diagramme

- `docs/images/` **existiert nicht** (geprüft: `ls docs/images` → Fehler).
- Es gibt **kein** `*.svg` im gesamten Repo (`find -iname "*.svg"` → 0 Treffer).
- Kein Markdown-Dokument referenziert `docs/images/` oder `.svg` (Treffer nur in
  den Aufgabendateien dieses Features).
- `Images/` (Repo-Root, Großschreibung) enthält ausschließlich Anwendungs-Icons/PNGs
  für VideoWebPlayer — kein Dokumentationsbild; SVG-Stilvorlagen fehlen dort.
- Die Softwareschmiede-Referenz `docs/images/pr-pipeline-checks.svg` ist per
  `gh api` erreichbar und liegt als Kopie vor:
  [pr-pipeline-checks-referenz.svg](pr-pipeline-checks-referenz.svg).

## GitHub-seitiger Zustand (per `gh` ermittelt, 2026-11-29)

- Offene PRs gegen `staging`: **keine** (`gh pr list --base staging --state open` → `[]`).
- Offene PRs gegen `main`: **1** — PR `#391` „Automated promotion from staging to main",
  Kopf-Branch `staging` (`gh pr list --base main --state open`).
- `branches/staging` und `branches/main` melden `protected: true`.
- Die eingerichteten `required_status_checks` sind über die API **nicht lesbar**
  (`GET branches/{branch}/protection` → HTTP 404 ohne Admin-Rechte). Die Ist-Liste
  stammt aus dem Issue-Text (staging: `no pending backmerge`, `static checks`,
  `build & test`; main: `verify-source`) und kann nicht unabhängig verifiziert werden.

## Repo-Hooks, die Dokumentations-/Push-Schritte betreffen

- `.githooks/pre-commit`: blockiert Commits auf `main`/`staging`; führt u. a.
  Übersetzungscheck, SecretScan und **MarkdownLinkCheck** (`tools/MarkdownLinkCheck`)
  aus — neue/umbenannte `docs/`-Links (z. B. auf `docs/images/pr-pipeline-checks.svg`)
  müssen deren Prüfung bestehen.
- `.githooks/pre-push`: blockiert Pushes nach `main`/`staging` und verlangt für jeden
  gepushten Branch eine Änderung an `docs/RELEASE_NOTES.md` seit `merge-base main`,
  plus Stub-/Razor-Usage-/Enum-Coverage-Checks und lokale Coverage
  (`dotnet test --filter "Category!=E2E"`, umgehbar mit `SKIP_COVERAGE_HOOK=1`).
  Hintergrund für spätere Schritte: auch ein reiner CI-/Doku-Branch benötigt für den
  Push eine `RELEASE_NOTES.md`-Änderung.
- `docs/RELEASE_NOTES.md` existiert (nicht weiter analysiert — Inhalt für die
  Bestandsaufnahme nicht relevant).
