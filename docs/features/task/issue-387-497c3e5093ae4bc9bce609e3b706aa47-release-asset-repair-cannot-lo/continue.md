# Offene Aufgaben

Erstellt am: 2026-11-29
Abbruchgrund: Kein Fortschritt zwischen den letzten zwei Iterationen zu erwarten — der einzige offene Punkt ist per Design erst nach Merge nach `main` auslösbar (bestätigter Scope-Ausschluss #2, Anwender-Entscheidung 2026-11-29: „Nach Merge beobachten").

Die folgende Aufgabe konnte im automatisierten Zyklus nicht abgeschlossen werden,
weil sie den deployten Workflow auf GitHub voraussetzt, und muss nach dem Merge
verifiziert werden.

## Offene Planelemente

- [ ] Realer Reparaturlauf auf GitHub (Auto-Sweep findet `v1.12.0` oder ein anderes unvollständiges stabiles Release beim nächsten `main`-Push nach Merge): Lauf läuft inklusive Schritt „Restore workflow tooling from trigger commit" durch, alle drei Assets (`release-win-x64.zip`, `release-linux-x64.zip`, `update.json`) liegen am bestehenden Release, `commitSha` in `release-metadata.json` == Tag-Commit (`63f3775` für `v1.12.0`). Nachweis via `gh run list --workflow release.yml` / Release-Assets.

## Code-Review-Befunde

Keine.

## Usability-Befunde

Keine.

## Fehlgeschlagene Tests

Keine neuen — die 7–9 dokumentierten `OsInterface`-E2E-Fehler sind Baseline-Umgebungsfehler (Blazor-404-Signatur, `inventory/tests.md`), ohne Bezug zu dieser reinen YAML-/Doku-Änderung.
