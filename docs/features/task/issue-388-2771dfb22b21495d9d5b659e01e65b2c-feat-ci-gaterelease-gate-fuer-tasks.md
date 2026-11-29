# Tasks: Aggregierte Gate-Checks `ci gate` / `release gate` (Issue #388)

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | CI `pr-staging-ci.yml` | Job `ci-gate` anlegen (`name: ci gate`, `needs: [detect-backmerge, no-pending-backmerge, static-checks, build-and-test]`, `if: always()`, `runs-on: ubuntu-latest`) | Offen | — |
| 2 | CI `pr-staging-ci.yml` | Step „Evaluate result" in `ci-gate`: Backmerge-Shortcut (`is_backmerge == 'true'` → `exit 0`), dann `result != 'success'` aller vier Needs (inkl. `detect-backmerge`) → `::error::` + `exit 1` | Offen | — |
| 3 | CI `pr-staging-ci.yml` | Englischen Kommentarblock über `ci-gate` schreiben (Begründung `if: always()`, Aggregation, `os-interface-tests` außen vor, `detect-backmerge`-Fehlschlag → Gate-Fehlschlag) | Offen | — |
| 4 | CI `staging-ci.yml` | Job `release-gate` anlegen (`name: release gate`, `needs: [detect-backmerge, static-checks, build-and-test, version, prerelease]`, `if: always()`, `runs-on: ubuntu-latest`) | Offen | — |
| 5 | CI `staging-ci.yml` | Step „Evaluate result" in `release-gate`: Kaskade Backmerge → `detect-backmerge.result` → `static-checks`/`build-and-test` → `version.result` → `changed != 'true'` (trivial) → `prerelease.result` | Offen | — |
| 6 | CI `staging-ci.yml` | Englischen Kommentarblock über `release-gate` schreiben (SHA-Zuordnung Promotion-PR, drei Fälle, Abweichung von der SW-Referenz: `version`-/`detect-backmerge`-Fehlschlag → Gate-Fehlschlag) | Offen | — |
| 7 | Diagramm | Verzeichnis `docs/images/` anlegen und `docs/images/pr-pipeline-checks.svg` im Stil der Vorlage `inventory/pr-pipeline-checks-referenz.svg` erstellen (drei Phasen-Panels, `required`/`skip`/`besteffort`-Klassen, Badge „!", `aria-label`) | Offen | — |
| 8 | Diagramm | VideoPlayer-Anpassungen im SVG: `no pending backmerge`-Box in Phase 1 + `skip`-Box in Phase 3; `os-interface tests` mit Detail „Playwright / Prozesse / Ports / SQLite-Dateibanken" als `besteffort`; needs-Zeilen der Gates korrekt beschriften | Offen | — |
| 9 | Doku `STAGING_WORKFLOW.md` | „Stage 1: PR Validation" (Z. 28–43): `ci gate` als einzigen required Check ergänzen, „Blocking"-Absatz auf Gate-Modell umstellen | Offen | — |
| 10 | Doku `STAGING_WORKFLOW.md` | „Stage 2: Staging Validation" (Z. 45–67): `release gate` als aggregierenden Check beschreiben (meldet auf Push-SHA → erscheint auf Promotion-PR) | Offen | — |
| 11 | Doku `STAGING_WORKFLOW.md` | Abschnitt „Required Status Checks" neu/ergänzt: SVG `images/pr-pipeline-checks.svg` einbinden, required Kontexte (`staging`: `ci gate`; `main`: `verify-source` + `release gate`) + Falltabellen beider Gates analog Referenz | Offen | — |
| 12 | Doku `STAGING_WORKFLOW.md` | „Branch Protection Rules" (Z. 129–152): generische Check-Namen durch reale ersetzen (`staging` → `ci gate`; `main` → `verify-source` + `release gate`), Verweis auf `BRANCH_PROTECTION_SETUP.md` | Offen | — |
| 13 | Doku `STAGING_WORKFLOW.md` | „Back-Merge main → staging" (Z. 196–211): falsche Aussage „übersprungene Jobs gelten als erfolgreich" (Z. 200) korrigieren, Gate-Semantik bei Backmerge beschreiben | Offen | — |
| 14 | Doku `BRANCH_PROTECTION_SETUP.md` | Step 2 / Staging (Z. 48–54): Required-Liste auf `ci gate` umstellen inkl. Erklärung der Aggregation | Offen | — |
| 15 | Doku `BRANCH_PROTECTION_SETUP.md` | Step 3 / Main (Z. 86–90): veraltete `Build Release`/`Final Tests` durch `verify-source` + `release gate` ersetzen inkl. SHA-Erklärung | Offen | — |
| 16 | Doku `BRANCH_PROTECTION_SETUP.md` | Abschnitt „Umstellungsreihenfolge" dokumentieren: `ci gate` erst nach Merge + keine älteren offenen staging-PRs; `release gate` erst nach Lauf auf Promotion-Head-SHA | Offen | — |
| 17 | Doku `BRANCH_PROTECTION_SETUP.md` | Step-4-Verifikationsliste (Z. 111–126) und API-Beispiel-`contexts` (Z. 272–296) auf die realen Kontexte aktualisieren | Offen | — |
| 18 | Doku `RELEASE_NOTES.md` | Infrastruktur-Hinweis auf die Gate-Checks eintragen (erfüllt zugleich die `pre-push`-Hook-Anforderung) | Offen | — |
| 19 | Qualität | DoD-Lauf: `dotnet build VideoPlayer.sln` Debug + Release fehlerfrei; volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün | Offen | — |
| 20 | Qualität | `tools/MarkdownLinkCheck` über Repo laufen lassen (u. a. neuer SVG-Link in `STAGING_WORKFLOW.md`) und YAML der neuen Jobs sichtprüfen (`name:`-Werte, `needs:`-IDs exakt) | Offen | — |
| 21 | Verifikation | Check-Verhalten auf dem implementierenden PR beobachten (`ci gate` meldet und ist grün); `release gate`-Meldung nach Merge auf dem staging-Push-SHA dokumentieren | Offen | — |
