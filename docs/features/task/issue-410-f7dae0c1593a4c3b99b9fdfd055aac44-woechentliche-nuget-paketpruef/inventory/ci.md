# Detail: CI-/Security-Scan-Workflows und Branch-/Staging-Kontext

## Branch-/Staging-Kontext (Prüfstand)

- Aktueller Branch: `task/issue-410-f7dae0c1593a4c3b99b9fdfd055aac44-woechentliche-nuget-paketpruef`, HEAD = `59dee0aa375185748bb2166a32f4cb472b2926f6` (`feat: xunit.v3-4.x-Migration auf dem VSTest-Weg (#409)`, 2026-12-09).
- Der Task-Branch steht exakt auf der Spitze von `origin/staging` (`git rev-list --left-right --count origin/staging...HEAD` → `0 0`).
- `origin/staging` ist **8 Commits vor** `origin/main` (`git rev-list --left-right --count origin/main...origin/staging` → `0 8`); `origin/main` steht auf `8eb0311` (`Automated promotion from staging to main (#395)`). `main` hat keine Commits, die nicht in `staging` wären — die Branches laufen also nicht auseinander, sondern `staging` ist schlicht voraus. Prüfstand dieser Bestandsaufnahme: **`staging`-Spitze `59dee0a`**.
- Staging-Prozess laut `docs/STAGING_WORKFLOW.md` und Workflows: Feature-/Task-Branches → PR gegen `staging` (`pr-staging-ci.yml`), Push auf `staging` (`staging-ci.yml`, „Pre-Release"), automatische Promotion `staging` → `main` (`staging-to-main-promotion.yml`), Back-Merge `main` → `staging` (`sync-staging-with-main.yml`). Zielbranch für den späteren PR ist damit `staging`.
- Uncommittete Änderungen zum Erhebungszeitpunkt: nur das untracked Verzeichnis `docs/features/task/issue-410-.../` (die Inventory-Artefakte selbst und die Auftragsdateien).

## CI-Workflows (`.github/workflows/`)

| Workflow | Trigger | Relevanz für die Paketprüfung |
|----------|---------|-------------------------------|
| `security-scan.yml` | schedule wöchentlich Mo 04:00 UTC + manuell | Eigenständiger Vulnerability-Scan der gesamten Solution (direkt + transitiv), nutzt die Composite-Action `.github/actions/security-scan`, Artefakt `vulnerable-packages-scan` (Retention 14 Tage). Läuft auf `main` (Scheduled Workflows nur vom Default-Branch). **Letzter Lauf 2026-12-14: failure.** |
| `review-nuget-weekly.yml` | schedule wöchentlich Mo 05:00 UTC + manuell | Erzeugt das wöchentliche Review-Issue (Label `automated-review-nuget`, max. ein offenes Issue), das diesem Auftrag zugrunde liegt (Issue #410). Erzeugt keine Paketdaten selbst. |
| `pr-staging-ci.yml` | PR gegen `staging` | Job `static-checks`: Gate 1 `dotnet format --verify-no-changes` (severity error), Gate 2 Security-Scan über die Composite-Action (Artefakt `vulnerable-packages-pr`), Gate 3 statische Analyse `dotnet build -c Debug -p:TreatWarningsAsErrors=true` mit `WarningsNotAsErrors`-Ausnahmeliste (enthält u. a. **NU1903** — d. h. die NU1903-Warnung von `Microsoft.Bcl.Cryptography` bricht die statische Analyse nicht, der Security-Scan-Gate 2 aber schon). Job `build-and-test` und `os-interface-tests` (siehe [testinfrastruktur.md](testinfrastruktur.md)). Back-merge-PRs von `main` werden per `detect-backmerge` komplett übersprungen. |
| `staging-ci.yml` („Pre-Release") | Push auf `staging` | Gleiche Gates wie `pr-staging-ci.yml`, zusätzlich `version`-/`prerelease`-Jobs und `release gate`. |
| `release.yml` | Push auf `main` u. a. | Baut und packt `release-win-x64.zip`/`release-linux-x64.zip` (plattformabhängige Verpackung — relevant für native Pakete wie `SkiaSharp.NativeAssets.*`/`SQLitePCLRaw.lib.e_sqlite3`), nutzt lokale Composite-Action `.github/actions/build-and-package`; finaler Testlauf mit Filter `Category!=OsInterface`. |
| `staging-to-main-promotion.yml`, `sync-staging-with-main.yml`, `verify-pr-source.yml`, `pages.yml`, `review-architecture-security.yml`, `review-compliance-yearly.yml` | div. | Prozessrahmen, keine direkte Paketrelevanz. |

## Composite-Action `.github/actions/security-scan/action.yml`

- Führt `dotnet list <sln> package --vulnerable --include-transitive` aus, schreibt `vulnerable-packages-scan.log` und **schlägt fehl (exit 1), wenn die Ausgabe `has the following vulnerable packages` oder `Severity` matcht**.
- Achtung: Der Regex matcht die **englische** CLI-Ausgabe. Ob der Scan auf deutsch lokalisierten Runnern greifen würde, ist unklar — in der GitHub-CI (ubuntu-latest, en) trifft das nicht zu; der Wochenlauf vom 2026-12-14 ist mit den NU1902/NU1903-Meldungen korrekt fehlgeschlagen.
- Wird sowohl in `security-scan.yml` (Artefakt `vulnerable-packages-scan`) als auch als Gate 2 in `pr-staging-ci.yml`/`staging-ci.yml` (Artefakt `vulnerable-packages-pr`) verwendet. Die Anforderung schließt eine Änderung dieser Action aus.

## Konsequenz der bestehenden Befunde für den CI-Zustand

Da `security-scan.yml` auf `main` bereits fehlschlägt und die gleiche Logik Gate 2 der PR-CI ist, **wird jeder PR gegen `staging` auf diesem Stand am Security-Gate scheitern**, solange die vier vulnerablen Paketbefunde (`Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15, `Microsoft.Bcl.Cryptography` 10.0.2, `Microsoft.Extensions.Identity.Core` 10.0.15, `Microsoft.Extensions.Validation` 10.0.13) bestehen — sofern die Befunde auf dem PR-Stand reproduzierbar sind. Das ist ein Fakt des Ausgangszustands, keine Bewertung.

## Weitere CI-relevante Fakten

- CI baut und testet in **Release** (`build-and-test` baut das Testprojekt mit `-c Release -p:NoWarn=NU1903`), die statische Analyse in **Debug**. AGENTS.md verlangt für „Fertig" fehlerfreie Builds in Debug **und** Release.
- Coverage-Gate: 70 % Zeilenabdeckung auf der deterministischen Lane (ReportGenerator 5.5.11).
- `tools/SecretScan` und `tools/MarkdownLinkCheck` werden in den geprüften Workflows nicht direkt referenziert (kein Treffer in `.github/workflows/*.yml`); sie sind Teil der Solution und damit Teil des Paketinventars.
