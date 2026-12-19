# Detail: Dokumentations- und Release-Notes-Konventionen

## Release Notes

- `docs/RELEASE_NOTES.md`: englischsprachige, nutzer- und betriebsrelevante Einträge. Beginnt mit dem Abschnitt `## Important Notes Before Update`; jeder Eintrag ist ein Aufzählungspunkt mit fettem Thema, Issue-Verweis `(Issue #N)` und Verweis auf die zugehörige Hilfedatei (`See docs/help/...`). Infrastruktur-/CI-only-Änderungen werden ausdrücklich als solche markiert, z. B. „(CI only, no application change, Issue #388)" oder „(infrastructure only, Issue #354)" — letzterer dokumentiert genau die Einführung der Review-Automatisierung inkl. `review-nuget-weekly.yml`.
- Paket-Update-PRs ohne Anwendungswirkung müssten dieser Konvention folgend entweder gar nicht oder als CI-/Infrastruktur-Eintrag erscheinen; sicherheitsrelevante Updates mit Betriebswirkung (z. B. native Assets, Verpackung) wären ein Kandidat für einen Eintrag. Keine Entscheidung, nur Konvention.

## Änderungsprotokoll

- `changes.log` (Projektwurzel, deutsch): chronologisches Entwicklerprotokoll mit Datumsüberschriften `## YYYY-MM-DD — Titel`. Der jüngste Eintrag (2026-12-09) dokumentiert die xunit.v3-4.x-Migration in genau dem für Paketupdates üblichen Duktus: alte/neue Versionen, Begründung der Plattform-Entscheidung, Verifikationsaussage zu Testlanes und Warnungs-Baseline.

## Hilfe- und Prozessdokumentation

- `docs/help/` enthält die Anwenderhilfe (deutsch, u. a. `index.md`, `einrichtung.md`, `tv-sender.md`, Unterverzeichnisse `stabilitaet/`, `medienquellen/` u. a.); `docs/help/stabilitaet/os-interface-tests.md` beschreibt die Test-Lane-Konvention.
- Prozess-/Betriebsdokumente direkt unter `docs/`: `STAGING_WORKFLOW.md` (Staging-/Promotionsprozess, Required-Checks), `BRANCH_PROTECTION_SETUP.md` (Branch-Schutz und Umstellungsreihenfolge bei neuen Aggregat-Checks `ci gate`/`release gate`), `REVIEW_AUTOMATION.md` (Review-Issue-Automatisierung), `SECRETS_MANAGEMENT.md`, `PUBLICATION_CHECKLIST.md` u. a.
- `docs/projects/` enthält projektbezogene Arbeitsstände inkl. `HANDOVER_VORLAGE.md` (AGENTS.md-Mehragentenprozess); für diese task-basierte Anforderung liegt kein Projektordner vor — der Auftrag folgt dem `docs/features/task/{branch}/`-Schema (requirement.md, inventory.md, ...).

## Commit-/PR-Konventionen (aus AGENTS.md und Historie)

- Commit-Messages deutsch, Präfixe wie `feat:`, `fix:`, `step:`; Closing-Keywords (`Closes #N`/`Fixes #N`) für Issue-Bezug (laut globaler Regel schließt das Issue erst bei Erreichen von `main`).
- Agenten-Commits mit `GIT_AUTHOR_NAME`/`GIT_COMMITTER_NAME` nach Muster `<Agent> (Softwareschmiede Bot)` plus `Co-Authored-By`-Zeile.
- Der letzte Paketupdate-PR (#409, xunit.v3) zeigt den etablierten Ablauf: Plan-/Umsetzungs-Commits, PR gegen `staging` mit Merge-M Commit.
