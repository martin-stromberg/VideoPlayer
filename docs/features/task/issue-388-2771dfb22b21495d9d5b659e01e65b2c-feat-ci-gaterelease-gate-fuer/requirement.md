# Übersetzte Anforderung – Issue #388: Aggregierte Gate-Checks `ci gate` / `release gate`

## Fachliche Zusammenfassung

Die heutigen required Status-Checks auf `staging` (`no pending backmerge`, `static checks`, `build & test` aus `.github/workflows/pr-staging-ci.yml`) werden durch einen einzigen aggregierenden Job `ci gate` ersetzt, und auf `main` wird zusätzlich zu `verify-source` ein neuer aggregierender Check `release gate` aus `staging-ci.yml` required. Beide Gates laufen mit `if: always()`, werten die `result`-Werte ihrer `needs:`-Vorgänger aus und melden dadurch auf jedem Lauf ein eindeutiges Ergebnis — ein per `if:` übersprungener Job kann nicht mehr als stiller Erfolg durchgehen (Problem „Fehlschlag maskiert als Erfolg"), und ein einzelner required Check verhindert die Blockade durch nie meldende Kontexte (Problem „Expected" bei Backmerge-PRs). Der Mechanismus folgt der bereits umgesetzten Lösung im Schwesterprojekt Softwareschmiede (PRs #505/#506 im Repo martin-stromberg/Softwareschmiede).

## Fachlicher Scope

- **Verarbeitungseinheit:** Ein „Merge-Kandidat" in zwei Ausprägungen:
  1. ein Pull Request gegen `staging` (synthetischer Merge-Commit des PR-Events) — bewertet durch `ci gate`;
  2. ein Push-Commit auf `staging` (identisch mit dem Head-SHA des automatischen Promotion-PRs `staging` → `main`, da GitHub Checks dem SHA zuordnet, nicht dem auslösenden Workflow-Lauf) — bewertet durch `release gate`.
- **Auslösende Ereignisse:**
  - `pull_request` auf Zielbranch `staging` (Types `opened`, `synchronize`, `reopened`) → Workflow `pr-staging-ci.yml`, Job `ci-gate`.
  - `push` auf `staging` → Workflow `staging-ci.yml`, Job `release-gate`.
- **Erwartete Wirkung:**
  - Auf jedem staging-PR meldet genau ein required Check `ci gate`: Erfolg bei Backmerge-PR (`main` → `staging`, erzeugt von `sync-staging-with-main.yml`) oder wenn `detect-backmerge`, `no pending backmerge`, `static checks` und `build & test` alle `success` sind; Fehlschlag in allen anderen Fällen — inklusive Fehlschlag von `detect-backmerge` und inklusive aus anderen Gründen übersprungener Pflichtjobs.
  - Auf jedem staging-Commit meldet `release gate`: Erfolg bei Backmerge-Push oder wenn `version.outputs.changed != 'true'` („nichts zu releasen" ≠ „Merge unsicher"); sonst nur Erfolg, wenn `static checks`, `build & test` und `prerelease` `success` sind. Ein `version`-Fehlschlag lässt das Gate fehlschlagen (ausdrücklich vom Anwender so entschieden).
  - Folge: Ein normaler PR kann nicht mehr ungeprüft gemergt werden (Skipped ≠ Erfolg), ein Backmerge-PR ist ohne CI-Lauf mergebar (Gate meldet trivial erfolgreich), und der Promotion-PR `staging` → `main` ist nur mergebar, wenn die Pre-Release-Pipeline für dessen Head-SHA erfolgreich war.
- **Umgang mit fehlenden Objekten:**
  - Required-Check-Kontexte `ci gate`/`release gate` existieren in der Branch Protection noch nicht → durch den Repo-Admin eintragen, mit vorgegebener Reihenfolge: `ci gate` auf `staging` erst nach Merge des Jobs und wenn keine älteren offenen PRs gegen `staging` existieren (deren Branches den Job nicht enthalten → Check würde nie melden); `release gate` auf `main` erst, nachdem der Job einmal auf dem aktuellen Promotion-Head-SHA gelaufen ist. Diese Umstellung ist nicht im Code abbildbar, sondern in `docs/BRANCH_PROTECTION_SETUP.md` zu dokumentieren.
  - Verzeichnis `docs/images/` existiert im Repo noch nicht → für das Phasen-Diagramm neu anlegen.
  - Der Job `ci gate` fehlt auf den Branches älterer offener PRs → Bestandteil der oben genannten Umstellungsreihenfolge, keine Code-Maßnahme.
- **Scope-Ausschlüsse:**
  - `os-interface tests` bleibt bewusst außerhalb beider Gates (best-effort, `continue-on-error`; Merge bzw. Auto-Merge soll nicht auf die ~30-minütige Laufzeit warten).
  - Es wird **kein** Auto-Merge aktiviert (vom Anwender explizit entschieden; Auto-Merge ist nur für den Owner nach manueller Prüfung gedacht).
  - `verify-source` auf `main` bleibt unverändert required; `release gate` kommt zusätzlich dazu und ersetzt es nicht.
  - Keine Änderungen an `release.yml`, `verify-pr-source.yml`, `sync-staging-with-main.yml` und `staging-to-main-promotion.yml`; der Promotion-PR wird weiterhin unabhängig vom Check-Stand als Draft erstellt — die Absicherung liegt ausschließlich im required `release gate`.
  - Keine Anwendungs-Code-Änderungen, keine EF-Migrationen, keine Erweiterung der Test-Suite — reine CI-/Dokumentationsänderung (die DoD-Regeln zu Migrationen, `VideoWebPlayerBackupData` und SQLite-Tests sind hier nicht anwendbar).
  - Die Umstellung der Branch Protection selbst ist Admin-Aufgabe außerhalb des Codes; geliefert wird die aktualisierte Dokumentation inkl. Reihenfolge.

## Betroffene Klassen und Komponenten

Reine Workflow-/Dokumentationsänderung; keine Datenmodellklassen, Services, Interfaces, Enums oder UI-Komponenten betroffen.

- `.github/workflows/pr-staging-ci.yml` — neuer Job `ci-gate` mit `name: ci gate` (der `name:`-Wert ist der required-Check-Kontext, nicht die Job-ID).
- `.github/workflows/staging-ci.yml` — neuer Job `release-gate` mit `name: release gate`.
- `docs/STAGING_WORKFLOW.md` — Aktualisierung der required-Check-Listen und der Backmerge-/Promotion-Beschreibung; Einbindung des neuen Diagramms.
- `docs/BRANCH_PROTECTION_SETUP.md` — Aktualisierung: für `staging` ein einziger required Check `ci gate` (statt der drei Einzel-Contexts); für `main` `verify-source` + `release gate` (dort stehen noch die veralteten `Build Release`/`Final Tests` der nicht mehr existierenden `main-release.yml`); Dokumentation der Umstellungsreihenfolge.
- `docs/images/pr-pipeline-checks.svg` (Arbeitsname) — neues SVG-Diagramm der drei PR-Phasen (PR → `staging`, Promotion-PR → `main` als Draft, Backmerge-PR), visueller Stil analog Softwareschmiedes `docs/images/pr-pipeline-checks.svg`: umrandete Phasen-Flächen, Rechtecke je Check, kleines rundes „!"-Badge oben rechts bei required Checks, gestrichelt/blass bei per Backmerge übersprungenen Checks.
- Branch-Protection-Einstellungen auf GitHub (außerhalb des Repos): `staging` erhält `ci gate` als einzigen required Check; `main` erhält `release gate` zusätzlich zu `verify-source`.
- Tests: nicht anwendbar (kein ausführbarer Code); Verifikation erfolgt über beobachtetes Check-Verhalten auf dem implementierenden PR selbst und nachfolgenden Läufen (siehe Akzeptanzkriterien des Issues).

## Implementierungsansatz

- **`ci-gate` in `pr-staging-ci.yml`:** `needs: [detect-backmerge, no-pending-backmerge, static-checks, build-and-test]` und `if: always()` — läuft also auch bei übersprungenen oder fehlgeschlagenen Vorgängern. Bewertung im Step:
  - `needs.detect-backmerge.outputs.is_backmerge == 'true'` → trivial erfolgreich (Backmerge-PR: keinerlei Pflichtjobs nötig).
  - Sonst: `result` aller vier `needs`-Jobs muss `success` sein; jeder andere Wert (`failure`, `skipped`, `cancelled`) → `::error::` + `exit 1`. Damit schlägt das Gate auch bei `detect-backmerge`-Fehlschlag und bei aus anderen Gründen übersprungenen Pflichtjobs fehl.
- **`release-gate` in `staging-ci.yml`:** `needs: [detect-backmerge, static-checks, build-and-test, version, prerelease]` und `if: always()`. Bewertung:
  - Backmerge-Push (`is_backmerge == 'true'`) → trivial erfolgreich.
  - `version.outputs.changed != 'true'` → trivial erfolgreich.
  - Sonst: `static-checks`, `build-and-test` und `prerelease` müssen `success` melden; `version`-Fehlschlag lässt das Gate ebenfalls fehlschlagen (Anwender-Entscheidung).
- Die Gates benötigen keine zusätzlichen Permissions (`checks: write` ist in beiden Workflows bereits gesetzt; der Check-Status ergibt sich aus dem Job-Ergebnis selbst).
- Reihenfolge der Protection-Umstellung wie im Issue beschrieben einhalten und dokumentieren.
- Namenskonventionen des Repos beibehalten: Job-IDs mit Bindestrich (`ci-gate`, `release-gate`), sichtbare Check-Namen über `name:` (`ci gate`, `release gate`), ausführliche Kommentarblöcke mit Entscheidungsbegründung wie bei den bestehenden Jobs.

## Konfiguration

Keine Anwendungs- oder Benutzerkonfiguration. Das Verhalten ist fest in den Workflow-Dateien codiert. Die einzige „Konfiguration" sind die Branch-Protection-Regeln auf GitHub — nicht versionierbar, deshalb verbindlich in `docs/BRANCH_PROTECTION_SETUP.md` dokumentiert (Ziel-Zustand und Umstellungsreihenfolge).

## Offene Fragen

1. **`release gate` bei Vorgänger-Fehlschlag vor `version`:** Wörtlich gelesen würde „`version.outputs.changed != 'true'` → trivial erfolgreich" auch dann greifen, wenn `version` wegen fehlgeschlagenem `static checks`/`build & test` übersprungen wurde (Output bleibt leer) — das würde denselben Fehlschlag-maskiert-als-Erfolg-Fall wieder eröffnen. Annahme zur Klärung: Das Gate wertet zuerst die `result`-Werte der `needs`-Jobs aus (Fehlschlag oder unerwartetes Überspringen → Gate fehl) und honoriert `changed != 'true'` erst bei erfolgreichem `version`-Lauf — symmetrisch zu `ci gate`, wo der `detect-backmerge`-Fehlschlag explizit als Gate-Fehlschlag gefordert ist.
2. **Job `back-merge-skip` in `pr-staging-ci.yml`:** Er ist nicht Gegenstand des Issues. Annahme: bleibt unverändert als reine Sichtbarkeitsmeldung bestehen (der `ci gate` deckt den Backmerge-Fall funktional ab); im Planungsschritt zu entscheiden, ob er entfällt.
3. **Diagramm-Darstellung von `os-interface tests`:** als nicht-required/best-effort-Check mit eigenem Stil einzeichnen oder weglassen — im Dokumentationsschritt festlegen.
4. **Operative Umstellung:** Zeitpunkt und Ausführender der Branch-Protection-Änderungen (Reihenfolge ist vorgegeben); Abstimmung mit dem Repo-Admin erforderlich.
