# CI/CD-Kontext für die NuGet-Paketprüfung

Alle Workflows unter `.github/workflows/` (11 Dateien). Kein Dependabot, kein
Renovate (kein `.github/dependabot.yml`, keine `renovate.json` im Repo).

## Übersicht

| Workflow | NuGet-Relevanz |
|----------|----------------|
| `review-nuget-weekly.yml` | **Auslöser dieser Anforderung** — erzeugt wöchentlich (Mo 05:00 UTC, `0 5 * * 1`, plus `workflow_dispatch`) das Prüf-Issue mit Label `automated-review-nuget`, sofern kein offenes Issue mit diesem Label existiert. Läuft nur auf `main` (scheduled Workflows). Keine Paketaktion selbst. |
| `security-scan.yml` | Wöchentlicher Vulnerability-Scan (Mo 04:00 UTC, `0 4 * * 1`) über `dotnet restore VideoPlayer.sln` + Composite-Action `.github/actions/security-scan` (`dotnet list VideoPlayer.sln package --vulnerable --include-transitive`, schlägt bei Fund fehl, Artefakt `vulnerable-packages-scan`). .NET 10.0.x. |
| `pr-staging-ci.yml` | PR-Gate nach `staging`. NuGet-relevante Schritte: `dotnet restore VideoPlayer.sln`; `dotnet format --verify-no-changes --severity error`; **Gate 2 Security scan** (gleiche Composite-Action, Artefakt `vulnerable-packages-pr`); statische Analyse `dotnet build -c Debug -p:TreatWarningsAsErrors=true` mit `WarningsNotAsErrors=NU1903;CS8601;CS8602;CS8603;CS8604;CS8618;CS8620;CS8629;CS0436;CS0414;BL0008`; Release-Testbuild `-p:NoWarn=NU1903`; Tests + 70-%-Coverage-Gate. |
| `staging-ci.yml` | Push-Gate auf `staging` („Pre-Release"): dieselben NuGet-relevanten Schritte wie `pr-staging-ci.yml` (Artefakt `vulnerable-packages-staging`), danach Versionsermittlung via semantic-release und `build-and-package` (Publish win-x64 + linux-x64 self-contained, Release-ZIPs, `update.json`). |
| `release.yml` | Push auf `main`/Tags `v*.*.*`: `dotnet restore`, Testprojekt-Release-Build (`-p:NoWarn=NU1903`), Release-Gate-Tests `--filter "Category!=OsInterface"`, dann `build-and-package`. |
| `review-architecture-security.yml`, `review-compliance-yearly.yml` | andere Review-Zyklen, keine NuGet-Aktion |
| `pages.yml`, `staging-to-main-promotion.yml`, `sync-staging-with-main.yml`, `verify-pr-source.yml` | Doku-Publish bzw. Staging-Synchronisation, keine Paket-Schritte |

## Composite-Action `.github/actions/security-scan/action.yml`

- Führt `dotnet list {solution} package --vulnerable --include-transitive` aus
  und grept das Log auf `has the following vulnerable packages|Severity` →
  Exit 1 bei Fund.
- Wird dreifach genutzt: `security-scan.yml` (wöchentlich), `pr-staging-ci.yml`
  und `staging-ci.yml` (jeweils als Gate 2 der `static-checks`-Jobs).
- Konsequenz: **ein Update, das ein Paket mit Advisory ließe, würde den
  PR-Gate-Check `static-checks` rot machen** — der PR zu diesem Lauf muss also
  keine bekannten Schwachstellen einführen (offensichtlich), und verbleibende
  Schwachstellen zeigen sich sofort.

## Composite-Action `.github/actions/build-and-package/action.yml`

- `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r {win-x64|linux-x64}
  --self-contained true -p:Version=... -p:NoWarn=NU1903`
- Schreibt `release-metadata.json` (von `msTools.Updater` zur
  Laufzeit-Versionsbestimmung gelesen) und `update.json` (Update-Manifest, von
  `msTools.Updater` konsumiert).
- Relevanz für Paket-Updates: ein Paket mit Build-/Publish-Brüchen in Release
  (Präzedenzfall ImageSharp 4.x-Lizenzcheck) fällt **nicht** im Debug-CI-Build
  auf, sondern erst hier bzw. beim lokalen `dotnet build -c Release` —
  AGENTS.md §7 verlangt deshalb Debug **und** Release.

## NU190x-Behandlung

- `NU1903` (Vulnerability-Warnung „high") ist in allen statischen Analysen und
  Builds als Nicht-Fehler ausgenommen (`WarningsNotAsErrors=NU1903` bzw.
  `-p:NoWarn=NU1903`). Die eigentliche Fehlerschwelle ist der Security-Scan-Gate,
  nicht der Compiler.
- Konsequenz: Audit-Warnungen NU1901–NU1904 erscheinen im lokalen Build-Log,
  brechen aber weder CI-Build noch lokale Builds.

## Test-Lanes (Kontext für `tests.md`)

- Blockierend: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
  -c Release --filter "Category!=E2E&Category!=OsInterface"` (Coverage-Gate 70 %).
- Best-effort (`continue-on-error`): `--filter "Category=OsInterface"` mit
  Playwright-Installation, Flaky-Retry (`scripts/Retry-FlakyTests.ps1`) und
  Flake-Analyse (`scripts/Analyze-FlakyTestResults.ps1`). Doku:
  `docs/help/stabilitaet/os-interface-tests.md`.
- Release-Gate auf `main`: `--filter "Category!=OsInterface"`.
