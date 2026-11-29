# Umsetzungsplan: Aggregierte Gate-Checks `ci gate` / `release gate` (Issue #388)

## Übersicht

Die drei heute required Einzel-Checks auf `staging` (`no pending backmerge`, `static checks`, `build & test`) werden durch einen einzigen aggregierenden Job `ci-gate` (`name: ci gate`) in `.github/workflows/pr-staging-ci.yml` ersetzt, und auf `main` kommt zu `verify-source` ein zweiter aggregierender Check `release-gate` (`name: release gate`) aus `.github/workflows/staging-ci.yml` hinzu. Beide Jobs laufen mit `if: always()`, werten die `result`-Werte ihrer `needs:`-Vorgänger aus und melden so auf jedem Lauf ein eindeutiges Ergebnis — Vorbild ist die bereits umgesetzte Lösung im Schwesterprojekt Softwareschmiede (PRs #505/#506), von der in einem Punkt bewusst abgewichen wird (siehe Designentscheidungen). Ergänzt werden `docs/STAGING_WORKFLOW.md`, `docs/BRANCH_PROTECTION_SETUP.md` und ein neues SVG-Phasen-Diagramm unter `docs/images/`. Keine Anwendungs-Code-Änderungen.

## Scope-Klärung

Verbindliche fachliche Abgrenzung vor der Umsetzung — übernommen aus dem Abschnitt „Fachlicher Scope" der `requirement.md`:

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Ein „Merge-Kandidat" in zwei Ausprägungen: (1) ein Pull Request gegen `staging` (synthetischer Merge-Commit des PR-Events) — bewertet durch `ci gate`; (2) ein Push-Commit auf `staging` (identisch mit dem Head-SHA des automatischen Promotion-PRs `staging` → `main`, da GitHub Checks dem SHA zuordnet) — bewertet durch `release gate`. |
| Auslösende Ereignisse | `pull_request` auf Zielbranch `staging` (Types `opened`, `synchronize`, `reopened`) → `pr-staging-ci.yml`, Job `ci-gate`. `push` auf `staging` → `staging-ci.yml`, Job `release-gate`. |
| Erwartete Wirkung | Auf jedem staging-PR meldet genau ein required Check `ci gate`: Erfolg bei Backmerge-PR (`main` → `staging`) oder wenn `detect-backmerge`, `no-pending-backmerge`, `static-checks` und `build-and-test` alle `success` sind; Fehlschlag sonst — inklusive Fehlschlag von `detect-backmerge` und inklusive aus anderen Gründen übersprungener Pflichtjobs. Auf jedem staging-Commit meldet `release gate`: Erfolg bei Backmerge-Push oder wenn `version.outputs.changed != 'true'`; sonst nur Erfolg, wenn `static-checks`, `build-and-test` und `prerelease` `success` sind; ein `version`-Fehlschlag lässt das Gate fehlschlagen. |
| Umgang mit fehlenden Objekten | Required-Check-Kontexte `ci gate`/`release gate` in der Branch Protection: durch den Repo-Admin eintragen, mit vorgegebener Reihenfolge — `ci gate` auf `staging` erst nach Merge des Jobs und wenn keine älteren offenen PRs gegen `staging` existieren (deren Branches den Job nicht enthalten → Check würde nie melden); `release gate` auf `main` erst, nachdem der Job einmal auf dem aktuellen Promotion-Head-SHA gelaufen ist. Nicht im Code abbildbar → verbindliche Dokumentation in `docs/BRANCH_PROTECTION_SETUP.md`. Verzeichnis `docs/images/`: neu anlegen (für das Phasen-Diagramm). Job `ci gate` auf Branches älterer offener PRs: nicht vorhanden → Bestandteil der Umstellungsreihenfolge, keine Code-Maßnahme (aktuell: keine offenen PRs gegen `staging`, Stand Bestandsaufnahme). |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | `os-interface tests` bleibt außerhalb beider Gates (kein Eintrag in den `needs:`-Listen, keine Ergebnisbewertung) | Best-effort-Lane mit `continue-on-error: true`; Merge bzw. Promotion sollen nicht auf die ~30-minütige Laufzeit warten | bestätigt (Anforderung/Anwender) |
| 2 | Kein Auto-Merge — weder Repo-Setting noch Protection-Option aktivieren | Vom Anwender explizit entschieden; Auto-Merge ist nur für den Owner nach manueller Prüfung gedacht | bestätigt (Anwender-Entscheidung) |
| 3 | `verify-source` auf `main` bleibt unverändert required; `release gate` kommt zusätzlich hinzu und ersetzt es nicht | Laut Anforderung; `verify-source` prüft die Branch-Herkunft, `release gate` die Pipeline-Qualität — unterschiedliche Schutzrichtungen | bestätigt (Anforderung) |
| 4 | Keine Änderungen an `release.yml`, `verify-pr-source.yml`, `sync-staging-with-main.yml` und `staging-to-main-promotion.yml` | Der Promotion-PR wird weiterhin unabhängig vom Check-Stand als Draft erstellt — die Absicherung liegt ausschließlich im required `release gate` | bestätigt (Anforderung) |
| 5 | Keine Anwendungs-Code-Änderungen, keine EF-Migrationen, keine Erweiterung der Test-Suite | Reine CI-/Dokumentationsänderung; die DoD-Regeln zu Migrationen, `VideoWebPlayerBackupData` und SQLite-Tests sind hier nicht anwendbar | bestätigt (Anforderung) |
| 6 | Die Umstellung der Branch Protection selbst erfolgt nicht in diesem PR — geliefert wird nur die Dokumentation inkl. Reihenfolge | Admin-Aufgabe außerhalb des Codes; falsches Timing würde ältere PRs bzw. den offenen Promotion-PR #391 blockieren | bestätigt (Anwender-Vorgabe) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| Auswertungsreihenfolge `release-gate` | `result`-Werte werden **vor** `version.outputs.changed` geprüft: Backmerge-Shortcut → `detect-backmerge.result` → `static-checks`/`build-and-test` → `version.result` → erst dann `changed` → `prerelease.result` | `changed` ist leer, wenn `version` übersprungen oder fehlgeschlagen wurde — würde `changed != 'true'` zuerst geprüft, gingen `version`-Fehlschlag und indirektes Überspringen als „nichts zu releasen" durch (die in der Bestandsaufnahme markierte Lesart-Falle). Da die needs-Chain von `version` exakt `detect-backmerge`/`static-checks`/`build-and-test` ist, ist ein `version`-Result `skipped` bei intakten Vorgängern nicht legitim und wird über `!= 'success'` ebenfalls als Fehlschlag gewertet. Die Referenz prüft `version.result` nicht — bewusste Abweichung auf Anwender-Entscheidung („`version`-Fehlschlag lässt das Gate fehlschlagen"). |
| `detect-backmerge.result` in beiden Gates mitbewerten | `detect-backmerge` steht in beiden `needs:`-Listen; `result != 'success'` → Gate-Fehlschlag | Für `ci gate` explizit gefordert (inkl. `detect-backmerge`-Fehlschlag). Für `release gate` symmetrisch übernommen: Ein fehlgeschlagener Erkennungsjob darf nicht durch leere `is_backmerge`-/`changed`-Outputs als Erfolg durchrutschen. Die Referenz prüft ihn nicht — bewusste Abweichung, konsistent mit der Anwender-Entscheidung zu `version`. |
| `ci-gate` mit vier geprüften Jobs | `needs: [detect-backmerge, no-pending-backmerge, static-checks, build-and-test]`; alle vier `result`-Werte müssen `success` sein | `no-pending-backmerge` ist VideoPlayer-spezifisch (existiert in Softwareschmiede nicht) und ist heute required — das aggregierte Gate muss ihn mit absichern, sonst verliert die Protection den Backmerge-Vorrang-Schutz. |
| Bewertung als ein Bash-Step mit `::error::` + `exit 1` | Ein Step „Evaluate result", Kaskade von `if`-Abfragen mit klarer Fehlermeldung je Fall | Exakte Konvention der Referenzimplementierung und des Repos (z. B. `no-pending-backmerge`); `::error::` erzeugt eine Annotation im Actions-Log, `exit 1` bestimmt den Job- und damit Check-Status. Kein `timeout-minutes` nötig (trivialer Job, wie in der Referenz). |
| Check-Kontext über `name:` | Job-IDs `ci-gate`/`release-gate`, sichtbare Kontexte über `name: ci gate` / `name: release gate` | Repo-Konvention: required Check zählt der Job-`name:` (bzw. die Job-ID ohne `name:`); Bindestrich-IDs und Kleinschreibung mit Leerzeichen sind etabliert (`static checks`, `build & test`). |
| `back-merge-skip` beibehalten | Job bleibt unverändert in `pr-staging-ci.yml` | Entscheidung zu offener Frage 2 der `requirement.md`: Er ist reine Sichtbarkeitsmeldung, kostet nichts und harmoniert mit dem Gate (Backmerge → Gate trivial erfolgreich). Die Referenz behält ihn ebenfalls; ein Entfernen wäre unaufgetragene Verschlimmerung. |
| `os-interface tests` im Diagramm einzeichnen | Als `besteffort`-Box (gestrichelt) in Phase 1, nicht required | Entscheidung zu offener Frage 3: Die Lane existiert und läuft auf staging-PRs — weglassen würde das Diagramm verfälschen; der `besteffort`-Stil der Vorlage bildet genau diese Semantik ab. |
| Diagramm-Struktur | Drei Phasen-Panels wie die Vorlage (`PR → staging`, `PR → main (Draft)`, `PR Backmerge`), mit VideoPlayer-Anpassungen | Vorlage `inventory/pr-pipeline-checks-referenz.svg` direkt übernehmen und anpassen: Phase 1 zusätzlich `no pending backmerge`-Box, `os-interface tests`-Detail „Playwright / Prozesse / Ports / SQLite-Dateibanken", `ci gate`-needs-Zeile mit allen vier Jobs; Phase 2 `release gate`-needs-Zeile (`static checks`, `build & test`, `version`, `prerelease`); Phase 3 `no pending backmerge` zusätzlich als `skip`-Box. Gleiche CSS-Klassen, Farben, `aria-label`. |

## Programmabläufe

### `ci gate` — Bewertung eines staging-PRs (`pr-staging-ci.yml`)

1. `pull_request` auf `staging` startet den Workflow; `detect-backmerge` läuft zuerst und setzt `outputs.is_backmerge`.
2. `no-pending-backmerge`, `static-checks`, `build-and-test` laufen bei `is_backmerge != 'true'`, sonst `skipped`; `back-merge-skip` läuft nur bei `is_backmerge == 'true'` (unverändert).
3. `ci-gate` (`if: always()`, `needs` = alle vier) startet nach Abschluss aller Vorgänger — auch bei `skipped`/`failure`/`cancelled`.
4. Bewertung im Step „Evaluate result", in dieser Reihenfolge:
   - `needs.detect-backmerge.outputs.is_backmerge == 'true'` → Hinweis „Back-merge", `exit 0` (trivial erfolgreich).
   - `result` von `detect-backmerge`, `no-pending-backmerge`, `static-checks` oder `build-and-test` ≠ `success` (also `failure`, `skipped` oder `cancelled`) → `::error::` mit Angabe des/der betroffenen Jobs, `exit 1`.
   - sonst → `exit 0`.
5. Der Job-Status wird als Check-Kontext `ci gate` auf den Merge-SHA des PR gemeldet — nach Umstellung der Branch Protection der einzige required Check auf `staging`.

Beteiligte Artefakte: `.github/workflows/pr-staging-ci.yml` (neuer Job `ci-gate`)

### `release gate` — Bewertung eines staging-Pushs (`staging-ci.yml`)

1. `push` auf `staging` startet den Workflow; `detect-backmerge` läuft zuerst.
2. `static-checks`, `build-and-test` laufen bei `is_backmerge != 'true'`; `version` (needs: `detect-backmerge`, `static-checks`, `build-and-test`) setzt `outputs.changed`; `prerelease` läuft nur bei `is_backmerge != 'true' && changed == 'true'`.
3. `release-gate` (`if: always()`, `needs` = alle fünf) startet nach Abschluss aller Vorgänger.
4. Bewertung im Step „Evaluate result", in dieser Reihenfolge:
   - `is_backmerge == 'true'` → `exit 0` (Backmerge-Push, trivial).
   - `detect-backmerge.result != 'success'` → `::error::`, `exit 1`.
   - `static-checks.result != 'success'` oder `build-and-test.result != 'success'` → `::error::`, `exit 1` (deckt zugleich den Fall ab, dass `version` deshalb `skipped` ist).
   - `version.result != 'success'` → `::error::`, `exit 1` (Anwender-Entscheidung; fängt `failure`, `cancelled` und unerwartetes `skipped`).
   - `version.outputs.changed != 'true'` → `exit 0` („nichts zu releasen" ≠ „Merge unsicher" — erst hier ausgewertet, wenn `version` garantiert erfolgreich war).
   - `prerelease.result != 'success'` → `::error::`, `exit 1`.
   - sonst → `exit 0`.
5. Der Check-Kontext `release gate` wird auf den Push-SHA gemeldet. Da der automatische Promotion-PR (`staging-to-main-promotion.yml`) `staging` als Kopf-Branch hat, ist sein Head-SHA identisch — der Check erscheint auf dem Promotion-PR und kann dort required sein.

Beteiligte Artefakte: `.github/workflows/staging-ci.yml` (neuer Job `release-gate`)

### Operative Umstellung der Branch Protection (Dokumentation, kein Code)

1. Merge dieses PRs nach `staging` (Jobs existieren erst ab dann auf dem Branch).
2. `ci gate` auf `staging` als einzigen required Check eintragen — ersetzt `no pending backmerge`, `static checks`, `build & test`; erst wenn keine älteren offenen PRs gegen `staging` existieren, deren Branches den Job nicht enthalten (sonst meldet `ci gate` dort nie → „Expected"-Blockade).
3. `release gate` auf `main` zusätzlich zu `verify-source` eintragen — erst nachdem der Job einmal auf dem Head-SHA des aktuellen Promotion-PRs gelaufen ist (für den offenen Promotion-PR #391: erst nach dem nächsten Push auf `staging`, der einen neuen Head-SHA mit `release-gate`-Lauf erzeugt; ein auf dem alten SHA fehlender Kontext bliebe sonst „Expected").

Beteiligte Artefakte: `docs/BRANCH_PROTECTION_SETUP.md` (Dokumentation der Reihenfolge), GitHub-Admin-Einstellungen (außerhalb des Repos)

## Neue Klassen

Keine C#-Klassen — die Anforderung betrifft ausschließlich CI-Workflows und Dokumentation. Neu zu erstellende Artefakte:

| Artefakt | Typ | Zweck |
|----------|-----|-------|
| Job `ci-gate` in `.github/workflows/pr-staging-ci.yml` | Workflow-Job | Aggregierter required Check `ci gate` auf `staging`; `needs: [detect-backmerge, no-pending-backmerge, static-checks, build-and-test]`, `if: always()`, `name: ci gate`, ein Bash-Step „Evaluate result" |
| Job `release-gate` in `.github/workflows/staging-ci.yml` | Workflow-Job | Aggregierter required Check `release gate` auf `main`; `needs: [detect-backmerge, static-checks, build-and-test, version, prerelease]`, `if: always()`, `name: release gate`, ein Bash-Step „Evaluate result" |
| `docs/images/pr-pipeline-checks.svg` | Dokumentations-Diagramm | Drei-Phasen-Diagramm (PR → `staging`, Promotion-PR → `main` als Draft, Backmerge-PR) im Stil der Vorlage `inventory/pr-pipeline-checks-referenz.svg` |
| `docs/images/` | Verzeichnis | Existiert noch nicht im Repo — wird mit dem Diagramm neu angelegt |

## Änderungen an bestehenden Klassen

Keine C#-Klassen betroffen. Angepasste Dateien:

### `.github/workflows/pr-staging-ci.yml` (Workflow)

- **Neuer Job `ci-gate`** am Dateiende (nach `back-merge-skip`): `name: ci gate`, `needs: [detect-backmerge, no-pending-backmerge, static-checks, build-and-test]`, `if: always()`, `runs-on: ubuntu-latest`. Ausführlicher englischer Kommentarblock über dem Job mit Entscheidungsbegründung (warum `if: always()`, warum aggregiert, warum `os-interface-tests` außen vor, warum `detect-backmerge`-Fehlschlag das Gate scheitern lässt) — Konvention der bestehenden Jobs. Ein Step „Evaluate result" mit der in „Programmabläufe" beschriebenen Kaskade.
- Keine Änderung an bestehenden Jobs (`back-merge-skip` bleibt, siehe Designentscheidungen).

### `.github/workflows/staging-ci.yml` (Workflow)

- **Neuer Job `release-gate`** am Dateiende (nach `prerelease`): `name: release gate`, `needs: [detect-backmerge, static-checks, build-and-test, version, prerelease]`, `if: always()`, `runs-on: ubuntu-latest`. Ebenfalls Kommentarblock — inklusive Erklärung der SHA-Zuordnung (Promotion-PR-Head = Push-SHA), der Fallunterscheidung Backmerge / keine Versionserhöhung / echte Bewertung und der bewussten Abweichung von der Referenz (`version`- und `detect-backmerge`-Fehlschlag lassen das Gate fehlschlagen). Ein Step „Evaluate result" mit der beschriebenen Kaskade.
- Keine Änderung an bestehenden Jobs.

### `docs/STAGING_WORKFLOW.md` (Dokumentation)

- **„Stage 1: PR Validation" (Z. 28–43):** Check-Liste um `ci gate` als einzigen required Check ergänzen; „Blocking"-Absatz auf das Gate-Modell umstellen (`ci gate` aggregiert `detect-backmerge`, `no pending backmerge`, `static checks`, `build & test`; `os-interface tests` bleibt best-effort außerhalb).
- **„Stage 2: Staging Validation" (Z. 45–67):** `release gate` als aggregierenden Check beschreiben (meldet auf den Push-SHA, erscheint dadurch auf dem Promotion-PR).
- **Neuer/eigener Abschnitt „Required Status Checks"** (nahe „Branch Protection Rules", Z. 129–152): Einbindung des neuen Diagramms `images/pr-pipeline-checks.svg`, Auflistung der required Kontexte (`staging`: nur `ci gate`; `main`: `verify-source` + `release gate`), Begründung, warum die Einzeljobs nicht required sind, und kurze Falltabellen für beide Gates analog der Referenz (`referenz-sw-CI_CD.md` Z. 37–67).
- **„Branch Protection Rules" (Z. 129–152):** Veraltete generische Check-Namen (Build, Unit Tests, …) durch die realen ersetzen: `staging` → `ci gate`; `main` → `verify-source` + `release gate`; Verweis auf `BRANCH_PROTECTION_SETUP.md` für die Umstellungsreihenfolge.
- **„Back-Merge main → staging" (Z. 196–211):** Falsche Aussage in Z. 200 („Uebersprungene Jobs gelten fuer die Branch-Protection als erfolgreich") korrigieren: übersprungene Pflichtjobs führen ohne Backmerge-Erkennung zum Gate-Fehlschlag; Backmerge-Fall durch `if: always()` + `is_backmerge`-Auswertung beschreiben.
- Sprachlich im bisherigen englischen Stil des Dokuments (mit den bestehenden deutschen Einschüben konsistent weiterführen).

### `docs/BRANCH_PROTECTION_SETUP.md` (Dokumentation)

- **Step 2 / Staging (Z. 48–54):** Required-Liste auf den einzigen Check `ci gate` (Job `ci-gate`, `pr-staging-ci.yml`) umstellen — mit Hinweis, dass er die vier Einzeljobs aggregiert und was `if: always()` bewirkt.
- **Step 3 / Main (Z. 86–90):** Veraltete Checks `Build Release`/`Final Tests` (nicht mehr existierende `main-release.yml`) ersetzen durch `verify-source` (`verify-pr-source.yml`) und `release gate` (Job `release-gate`, `staging-ci.yml`; erklären, dass der Check über den Push-SHA auf dem Promotion-PR erscheint).
- **Neuer Abschnitt „Umstellungsreihenfolge"** (vor oder in Step 4): die in „Programmabläufe" beschriebene Reihenfolge als verbindliche Admin-Anleitung — `ci gate` erst nach Merge + keine älteren offenen staging-PRs; `release gate` erst nach erstem Lauf auf dem Promotion-Head-SHA; Übergangszeit: alte Einzelchecks bleiben bis zur Umstellung required.
- **Step 4 / Verifikationsliste (Z. 111–126):** Erwartete Kontexte aktualisieren (`ci gate` auf staging-PRs; `verify-source` + `release gate` auf dem Promotion-PR).
- **API-Beispiel (Z. 272–296):** `contexts` durch die realen Kontexte ersetzen (staging: `["ci gate"]`; main: `["verify-source", "release gate"]` bzw. entsprechendes zweites Beispiel).
- `Allow auto-merge` bleibt auf ❌ (bereits korrekt dokumentiert, Anwender-Entscheidung).

### `docs/RELEASE_NOTES.md` (Dokumentation)

- Infrastruktur-Hinweis im passenden Abschnitt: neue aggregierte required Checks `ci gate`/`release gate`; damit zugleich die vom `pre-push`-Hook geforderte `RELEASE_NOTES.md`-Änderung dieses Branches.

## Datenbankmigrationen

Keine.

## Validierungsregeln

Keine — die Gates verarbeiten keine Benutzereingaben. Als interne Robustheitsregel gilt: die `result`-Auswertung muss jeden Wert außer `success` (`failure`, `skipped`, `cancelled`) als Gate-Fehlschlag behandeln — ein `!= 'success'`-Vergleich statt positiver Einzelprüfungen; und `version.outputs.changed` darf erst nach bestätigtem `version.result == 'success'` ausgewertet werden (Lesart-Falle, siehe Designentscheidungen).

## Konfigurationsänderungen

Keine `appsettings`- oder Konfigurationsklassen-Änderungen. Das Verhalten ist fest in den Workflow-Dateien codiert. Die einzige „Konfiguration" sind die Branch-Protection-Regeln auf GitHub — nicht versionierbar, deshalb verbindlich in `docs/BRANCH_PROTECTION_SETUP.md` dokumentiert (Ziel-Zustand und Umstellungsreihenfolge).

## Seiteneffekte und Risiken

- **Ältere offene PRs gegen `staging`:** Deren Branches enthalten `ci-gate` nicht — der Kontext würde nach der Umstellung nie melden („Expected"). Deshalb die vorgegebene Reihenfolge (aktuell keine offenen staging-PRs laut Bestandsaufnahme; beim Merge neu prüfen: `gh pr list --base staging --state open`).
- **Offener Promotion-PR #391:** Sein Head-SHA hat noch keinen `release-gate`-Lauf — bei vorzeitiger Umstellung bliebe der Check „Expected". Deshalb `release gate` auf `main` erst nach dem nächsten Push auf `staging` mit neuem Promotion-Head-SHA eintragen. Übergangsweise kann der alte PR geschlossen/neu erzeugt werden — Admin-Entscheidung, dokumentiert.
- **Übergangsfenster:** Bis zur Protection-Umstellung laufen `ci gate`/`release gate` zusätzlich zu den alten required Einzelchecks — kein Konflikt, nur doppelte Sichtbarkeit; ein Gate-Fehlschlag ohne Einzel-Fehlschlag ist dabei nicht möglich (das Gate spiegelt dieselben Ergebnisse).
- **Cancelled-Läufe:** `cancel-in-progress: true` beider Workflows kann Vorgängerjobs mit `result: cancelled` hinterlassen — das Gate wertet das als Fehlschlag; wird der ganze Lauf abgebrochen, meldet der Gate-Job selbst `cancelled` → Check nicht grün. Beides korrekt: kein Merge auf halbem Stand.
- **Namenskollision in der Doku:** Der Schritt „Release gate - deterministic test suite" in `release.yml` (Prozess-Schritt, kein Check-Kontext) vs. neuer Check-Kontext `release gate` — bei den Doku-Formulierungen sauber trennen (Job-/Check-Name `release gate` vs. Schritt in `release.yml`).
- **MarkdownLinkCheck (pre-commit-Hook):** Der neue relative Link `images/pr-pipeline-checks.svg` in `STAGING_WORKFLOW.md` muss vom Tool auflösbar sein; das SVG liegt unter `docs/images/` → relativer Pfad von `docs/` korrekt angeben.
- **pre-push-Hook:** Verlangt eine `RELEASE_NOTES.md`-Änderung auf diesem Branch — eingeplant als eigener Schritt.
- **Fehl-Erkennung `is_backmerge`:** Fehlschlag von `detect-backmerge` lässt `is_backmerge` leer → `!= 'true'` → Downstream-Jobs laufen trotzdem (kein implizites `success()`-Gate im `if:`); die Gates fangen den Fall über die explizite `detect-backmerge.result`-Prüfung ab.
- **Keine neuen Permissions nötig:** `checks: write` ist in beiden Workflows bereits gesetzt; der Check-Status ergibt sich aus dem Job-Ergebnis selbst.

## Umsetzungsreihenfolge

1. **Job `ci-gate` in `.github/workflows/pr-staging-ci.yml` ergänzen**
   - Voraussetzungen: Keine (bestehender Workflow, alle `needs:`-Jobs vorhanden).
   - Beschreibung: Job am Dateiende anfügen: `name: ci gate`, `needs: [detect-backmerge, no-pending-backmerge, static-checks, build-and-test]`, `if: always()`, `runs-on: ubuntu-latest`; Kommentarblock mit Begründung; ein Bash-Step „Evaluate result" mit der Kaskade aus „Programmabläufe" (Backmerge-Shortcut → Vier-Jobs-`result`-Prüfung inkl. `detect-backmerge` → Erfolg).

2. **Job `release-gate` in `.github/workflows/staging-ci.yml` ergänzen**
   - Voraussetzungen: Keine.
   - Beschreibung: Job am Dateiende anfügen: `name: release gate`, `needs: [detect-backmerge, static-checks, build-and-test, version, prerelease]`, `if: always()`, `runs-on: ubuntu-latest`; Kommentarblock inkl. SHA-Erklärung und Referenz-Abweichung; Bash-Step „Evaluate result" mit der sechsstufigen Kaskade aus „Programmabläufe".

3. **Verzeichnis `docs/images/` anlegen und `docs/images/pr-pipeline-checks.svg` erstellen**
   - Voraussetzungen: Keine (Stilvorlage liegt in `inventory/pr-pipeline-checks-referenz.svg`).
   - Beschreibung: SVG aus der Vorlage ableiten — gleiche CSS-Klassen (`panel-box`, `job-box`, `required`, `skip`, `besteffort`, `pill`, `badge-circle`), weißer Hintergrund, `role="img"` + deutsches `aria-label`. Inhalte: Phase 1 `pr-staging-ci.yml` mit `detect-backmerge`, `static checks`, `build & test`, `no pending backmerge`, `os-interface tests` (`besteffort`, Detail „Playwright / Prozesse / Ports / SQLite-Dateibanken"), `ci gate` (`required`, Badge „!"); Phase 2 `PR → main (Draft)` mit `verify-source` + `release gate` (beide `required`); Phase 3 Backmerge mit `back-merge-skip`, `skip`-Boxen aller vier Pflichtjobs, `ci gate` trivial (`required`); Rückführungspfad „merge (Backmerge)".

4. **`docs/STAGING_WORKFLOW.md` aktualisieren**
   - Voraussetzungen: Schritt 3 (Diagramm-Datei existiert als Linkziel).
   - Beschreibung: Die unter „Änderungen" aufgelisteten Stellen: Stage-1-/Stage-2-Listen, neuer Required-Status-Checks-Abschnitt mit Diagramm-Einbindung und Falltabellen, Branch-Protection-Listen auf reale Kontexte, Korrektur der Back-Merge-Aussage (Z. 200).

5. **`docs/BRANCH_PROTECTION_SETUP.md` aktualisieren**
   - Voraussetzungen: Keine (inhaltlich unabhängig; sinnvoll parallel zu Schritt 4).
   - Beschreibung: Staging-Required-Liste → `ci gate`; Main-Required-Liste → `verify-source` + `release gate`; neuer Abschnitt „Umstellungsreihenfolge"; Step-4-Verifikationsliste und API-Beispiel-`contexts` aktualisieren.

6. **`docs/RELEASE_NOTES.md` ergänzen**
   - Voraussetzungen: Keine.
   - Beschreibung: Infrastruktur-Hinweis auf die beiden Gate-Checks (erfüllt zugleich die `pre-push`-Hook-Anforderung).

7. **Lokale Qualitätsprüfung und DoD-Nachweise**
   - Voraussetzungen: Schritte 1–6.
   - Beschreibung: Definition-of-Done-Gate gemäß `AGENTS.md` §7, auch wenn kein C#-Code geändert wird: (a) `dotnet build VideoPlayer.sln` in Debug **und** Release fehlerfrei; (b) volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün — einzelne Playwright-Flakes bei Ausfall einzeln wiederholen und im Bericht benennen (Ausgangslage laut `inventory/tests.md`: 2571/2571 grün); (c) `dotnet run --no-restore --project tools/MarkdownLinkCheck/MarkdownLinkCheck.csproj -- --root .` fehlerfrei (prüft u. a. den neuen SVG-Link); (d) YAML-Sichtprüfung der neuen Jobs (Einrückung, `needs:`-IDs exakt, `name:`-Werte exakt `ci gate`/`release gate` — der Kontextname muss zum späteren required-Check-Eintrag passen).

8. **Beobachtete Verifikation auf GitHub (kein Repo-Schritt)**
   - Voraussetzungen: Push des Branches und PR gegen `staging`.
   - Beschreibung: Auf dem implementierenden PR meldet `ci gate` bereits (der Job existiert auf diesem Branch): Erfolgspfad sichtbar. Ein künstlicher Fehlschlag-Nachweis ist nicht erforderlich — Akzeptanz erfolgt über die Falltabelle in den Akzeptanzszenarien und den späteren realen Betrieb. `release gate` meldet nach dem Merge erstmalig auf dem staging-Push-SHA; die Admin-Umstellung der Branch Protection folgt der dokumentierten Reihenfolge (Schritt „Operative Umstellung").

## Tests

### Neue Tests

Keine automatisierbaren Tests möglich — es existiert im Repo weder eine Workflow-Testsuite noch YAML-Lint-Infrastruktur (`inventory/tests.md`: kein Test bildet GitHub-Actions-YAML ab). Der Funktionsnachweis erfolgt über das beobachtete Check-Verhalten auf dem implementierenden PR und nachfolgenden Läufen (Akzeptanzkriterien des Issues). Unabhängig davon bleibt das DoD-Gate verbindlich: `dotnet build VideoPlayer.sln` (Debug und Release) und die volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` müssen weiterhin grün laufen — eingeplant als Umsetzungsschritt 7.

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| — | — | Keine neuen Tests (reine Workflow-/Doku-Änderung) |

### Betroffene bestehende Tests

Keine. Es werden weder Signaturen, Verhalten noch Datenstrukturen des Anwendungscodes geändert; die deterministische Lane stand bei Bestandsaufnahme bei 2571/2571 grün und bleibt unberührt.

### E2E-Tests (primärer Funktionsnachweis)

Keine E2E-Tests erforderlich. Begründung: Die Anforderung berührt keinen Anwendungs-Benutzerfluss — es gibt keine UI-Änderung, keine Nutzeraktion innerhalb der VideoPlayer-Anwendung und keinen Code-Pfad, den ein Playwright-/bUnit-Test erreichen könnte. Der einzige „Systemablauf" ist der GitHub-Actions-Lauf selbst; dessen Funktionsnachweis kann nur real auf GitHub (Check-Verhalten auf dem implementierenden PR bzw. nachfolgenden staging-Pushs) erbracht werden, nicht durch einen repo-internen Test. Diese Verifikation ist als Umsetzungsschritt 8 und in den Akzeptanzszenarien festgelegt.

Welche bestehenden E2E-Tests müssen angepasst werden?

Keine.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | Happy Path: Feature-PR mergebar | `pull_request` (opened/synchronize) gegen `staging` | Gates implementiert und gemergt; `ci gate` required auf `staging`; kein offener Backmerge-PR | `detect-backmerge` → `is_backmerge=false`; alle vier Pflichtjobs `success`; `ci-gate` wertet aus → `exit 0` | Check `ci gate` grün auf dem PR; Merge-Button frei (kein anderer required Check) | Beobachtetes Check-Verhalten auf dem implementierenden PR / nächstem Feature-PR |
| 2 | PR-Fehlschlag schlägt durch | Push auf Feature-Branch mit kaputtem Build/Test | wie Szenario 1 | `build-and-test` (oder `static-checks`/`no-pending-backmerge`) `failure`; `ci-gate` läuft trotzdem (`if: always()`) → `result != 'success'` → `exit 1` | `ci gate` rot mit `::error::`-Annotation; Merge blockiert — Skipped/Failure kann nicht als Erfolg durchgehen | Real-Lauf eines fehlschlagenden PRs (oder späterer Regressionsfall) |
| 3 | Backmerge-PR ohne CI-Lauf mergebar | `sync-staging-with-main.yml` erstellt PR `main` → `staging` | Gates aktiv; `ci gate` required | `detect-backmerge` → `is_backmerge=true`; Pflichtjobs `skipped`; `ci-gate` → Backmerge-Shortcut → `exit 0` | `ci gate` grün trotz aller übersprungenen Checks; Backmerge-PR sofort mergebar (kein „Expected" auf nie meldenden Kontexten) | Nächster realer Backmerge-PR nach Umstellung |
| 4 | `detect-backmerge`-Fehlschlag | Infrastrukturfehler im Erkennungsjob (z. B. `git fetch` scheitert) | wie Szenario 1 | `is_backmerge` leer → kein Shortcut; `detect-backmerge.result == 'failure'` → `exit 1` | `ci gate` rot — Erkennungsfehler geht nicht als Erfolg durch | Szenario in der Falltabelle dokumentiert; real nur bei Infrastrukturfehler |
| 5 | Promotion-PR mergebar nach grünem Pre-Release | `push` auf `staging` mit release-relevanten Commits | `release gate` required auf `main`; `version.changed='true'` | `staging-ci.yml` komplett grün inkl. `prerelease`; `release-gate` → `exit 0` auf Push-SHA | `release gate` grün auf dem Head-SHA des Promotion-PRs → mit `verify-source` mergebar | Nächster staging-Push + Promotion-PR nach Umstellung |
| 6 | Push ohne release-relevante Commits | `push` auf `staging` nur mit `docs:`/`chore:`-Commits | wie Szenario 5 | `version` `success` mit `changed='false'`; `prerelease` `skipped`; `release-gate` → `exit 0` | `release gate` grün — „nichts zu releasen" blockiert den Promotion-PR nicht | Beobachtung am nächsten solchen Push |
| 7 | `version`-Fehlschlag (Lesart-Falle, Anwender-Entscheidung) | `push` auf `staging`; Semantic-Release-Dry-Run scheitert | wie Szenario 5 | `version.result == 'failure'`, `changed` leer; `release-gate` prüft `result` vor `changed` → `exit 1` | `release gate` rot — Fehlschlag wird nicht als „nichts zu releasen" fehlinterpretiert | Szenario in der Falltabelle dokumentiert; real nur bei version-Fehlschlag |
| 8 | Gate-Fehlschlag vor `version` (Lesart-Falle) | `push` auf `staging`; `static-checks` oder `build-and-test` rot | wie Szenario 5 | `version` wird `skipped` (`changed` leer); `release-gate` fängt `result != 'success'` der Pflichtjobs vor der `changed`-Prüfung → `exit 1` | `release gate` rot | Szenario in der Falltabelle dokumentiert |
| 9 | `prerelease`-Fehlschlag | `push` auf `staging`; Packaging/Release-Erstellung scheitert | `changed='true'` | `prerelease.result == 'failure'` → `release-gate` → `exit 1` | `release gate` rot; Promotion-PR nicht mergebar | Szenario in der Falltabelle dokumentiert |
| 10 | Backmerge-Push auf `staging` | Merge des Backmerge-PRs mit „Create a merge commit" | wie Szenario 5 | `detect-backmerge` → `is_backmerge=true`; alle Pflichtjobs `skipped`; `release-gate` → `exit 0` | `release gate` grün auf dem Backmerge-SHA | Beobachtung beim nächsten Backmerge-Merge |

## Offene Punkte

Keine — der zuvor offene Punkt zur operativen Umstellung der Branch Protection ist entschieden: Die Umstellung erfolgt **nicht** in diesem PR (Scope-Ausschluss 6, bestätigt). Zeitpunkt ist durch die Anforderung zwingend vorgegeben (nach Merge, keine offenen staging-PRs, `release gate` muss einmal auf dem aktuellen Promotion-Head-SHA gelaufen sein) und kann damit in diesem Lauf gar nicht eingetreten sein; Ausführender ist der Anwender als Repo-Admin. Die verbindliche Reihenfolge wird in `docs/BRANCH_PROTECTION_SETUP.md` dokumentiert und im PR-Text hervorgehoben. Kein eigenes Follow-up-Ticket nötig.
