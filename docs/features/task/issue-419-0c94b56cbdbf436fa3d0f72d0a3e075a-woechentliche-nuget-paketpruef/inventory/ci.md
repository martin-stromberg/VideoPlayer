# CI-Workflows, soweit sie NuGet/Build/Tests betreffen

## `.github/workflows/security-scan.yml` (wöchentlicher Vulnerability-Scan)

- Trigger: Schedule montags 04:00 UTC (`cron: '0 4 * * 1'`) plus `workflow_dispatch`; läuft auf `main` (Scheduled Workflows laufen nur vom Default-Branch).
- Ablauf: checkout, setup-dotnet 11.0.x, `dotnet restore VideoPlayer.sln`, dann Composite Action `./.github/actions/security-scan` mit Artefaktname `vulnerable-packages-scan`.
- Die Composite Action `.github/actions/security-scan/action.yml` führt `dotnet list <sln> package --vulnerable --include-transitive` aus, schreibt `vulnerable-packages-scan.log` und schlägt fehl (exit 1), wenn die Ausgabe „has the following vulnerable packages" oder „Severity" enthält. Upload des Logs als Artefakt (retention 14 Tage).
- **Befund des aktuellen Wochenlaufs:** Run 50792500030 vom 2026-12-21T11:39:44Z, Status `success`. Artefakt `vulnerable-packages-scan` ist verfügbar und wurde eingesehen: alle sechs Projekte „has no vulnerable packages given the current sources". Damit ist die offene Frage 3 der Anforderung beantwortet: Das Artefakt existiert und zeigt null Befunde.
- Vorangegangene Läufe: 2026-12-14 failure, 2026-12-07 success.

## `.github/workflows/review-nuget-weekly.yml`

- Schedule montags 05:00 UTC (eine Stunde nach dem Security-Scan) plus manuell; erzeugt das wöchentliche Review-Issue (Label `automated-review-nuget`), maximal ein offenes Issue dieser Art. Ersetzt ausdrücklich nicht den Vulnerability-Scan.

## `.github/workflows/pr-staging-ci.yml` (PR-Gate gegen staging)

Jobs (Auszug, NuGet/Build/Test-bezogen):

- `detect-backmerge`: erkennt reine Back-merge-PRs von main und überspringt dann die übrigen Checks.
- `static-checks` (blockierend): `dotnet format VideoPlayer.sln --verify-no-changes --severity error` (Gate 1), Security-Scan über dieselbe Composite Action mit Artefakt `vulnerable-packages-pr` (Gate 2), statische Analyse (Gate 3): `dotnet build VideoPlayer.sln -c Debug -p:TreatWarningsAsErrors=true` mit `WarningsNotAsErrors=NU1903;CS8601;CS8602;CS8603;CS8604;CS8618;CS8620;CS8629;CS0436;CS0414` — d. h. jede andere neue Warnung bricht den Build; NU1903 (NuGet-Vulnerability-Warnung als Warning) ist in dieser Liste enthalten, wird aber durch Gate 2 separat hart geprüft.
- `build-and-test` (blockierend): Release-Build des Testprojekts mit `-p:NoWarn=NU1903`, dann `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface"` mit Coverage (XPlat Code Coverage, TRX). Coverage-Gate: 70 % Zeilenabdeckung Minimum (ReportGenerator 5.6.3).
- `os-interface-tests` (**nicht blockierend**, `continue-on-error: true`): Playwright-Chromium-Installation (`playwright.ps1 install --with-deps chromium`), Lauf `--filter "Category=OsInterface"`, danach `scripts/Retry-FlakyTests.ps1` (einmalige Wiederholung fehlgeschlagener Tests anhand der TRX) und `scripts/Analyze-FlakyTestResults.ps1` (Sichtbarkeitsreport, immer exit 0).
- `no-pending-backmerge` und abschließendes Aggregat `ci gate` (branch protection context); die OS-Lane ist bewusst keine Abhängigkeit des Gates.

## `.github/workflows/staging-ci.yml` (Pre-Release auf Push nach staging)

Gleiche Gate-Struktur wie pr-staging-ci.yml (Format, Security-Scan mit Artefakt `vulnerable-packages-staging`, statische Analyse mit zusätzlich `BL0008` in der Ausschlussliste, build & test).

## `.github/workflows/release.yml` (Push nach main / Tags)

- Buildt und publiziert Release-Assets; Release-Gate „deterministic test suite": `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=OsInterface"` (OsInterface/E2E absichtlich nicht release-blockierend, da dort die Flakes liegen).
- Publish erfolgt RID-spezifisch (`win-x64`/`linux-x64`, self-contained) über die Composite Action `.github/actions/build-and-package` — im Vorzyklus wurde der Publish-Nachweis mit nativen SkiaSharp-Assets (`libSkiaSharp.so`, FileVersion 4.159.0.0) geführt. Relevant für Paketupdates mit nativen Assets (SkiaSharp, SQLitePCLRaw).

## Weitere Workflows

`sync-staging-with-main.yml`, `staging-to-main-promotion.yml`, `verify-pr-source.yml`, `pages.yml`, `review-architecture-security.yml`, `review-compliance-yearly.yml` — nicht unmittelbar NuGet-/Test-bezogen, hier nicht weiter aufgeschlüsselt.
