# Tasks: Asset-Reparatur im Release-Workflow für Tags ohne `.github/actions`

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | CI-Workflow | `release.yml`: Neuen Schritt „Restore workflow tooling from trigger commit" direkt nach „Check out release tag for asset repair" einfügen (`if: steps.version.outputs.released == 'true' && steps.version.outputs.release_action == 'upload-existing'`; `git checkout "${{ github.sha }}" -- .github/actions` + Existenzprüfung `build-and-package/action.yml`, `set -euo pipefail`, Kommentar zur Trigger-/Tag-Trennung) | Offen | — |
| 2 | Composite Action | `.github/actions/build-and-package/action.yml`: `commitSha` im Schritt „Write release metadata" aus `git rev-parse HEAD` statt `$GITHUB_SHA` beziehen (eigener Commit: Provenienz-Fix); Kommentar zur `commitSha`-Semantik ergänzen | Offen | — |
| 3 | Dokumentation | `docs/STAGING_WORKFLOW.md`: Asset-Repair-Abschnitt um einen Satz zur Wiederherstellung von `.github/actions` aus dem auslösenden Commit ergänzen (Werkzeugstand = Trigger, Bauquelle = Tag) | Offen | — |
| 4 | Verifikation (lokal) | Scratch-Klon-Simulation: `git checkout --detach v1.12.0` → Restore-Befehl → `build-and-package/action.yml` vorhanden, `git rev-parse HEAD` == `63f3775` (Tag-Commit), `csproj` aus Tag-Stand; Negativprobe ohne Restore reproduziert den ursprünglichen Fehler | Offen | — |
| 5 | Qualitätssicherung | YAML-Parse beider geänderter YAML-Dateien; `dotnet build VideoPlayer.sln` Debug + Release fehlerfrei; volle Suite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (9 bekannte lokale `OsInterface`-Fehler als Baseline dokumentieren); `MarkdownLinkCheck` für `STAGING_WORKFLOW.md` | Offen | — |
| 6 | Verifikation (GitHub, nach Merge) | Realer Reparaturlauf: nächster `main`-Push löst Sweep auf `v1.12.0` aus → Lauf grün, alle drei Assets am bestehenden Release; `commitSha` in `release-metadata.json` == Tag-Commit `63f3775` | Offen | — |
