# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

Geprüft gegen `requirement.md`, `inventory.md` samt Detaildokumenten (inkl. Referenz-Workflows
und SVG-Stilvorlage aus Softwareschmiede) sowie gegen die tatsächlichen Dateien
`.github/workflows/pr-staging-ci.yml` (277 Z.), `.github/workflows/staging-ci.yml` (318 Z.),
`.github/workflows/staging-to-main-promotion.yml`, `docs/STAGING_WORKFLOW.md` und
`docs/BRANCH_PROTECTION_SETUP.md` auf dem aktuellen Branch.

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| `ci gate` (Job `ci-gate`, `name: ci gate`) als einziger aggregierender required Check auf staging-PRs; meldet auf jedem Lauf ein Ergebnis | Schritt 1 der Umsetzungsreihenfolge: Job am Dateiende von `pr-staging-ci.yml`, `needs: [detect-backmerge, no-pending-backmerge, static-checks, build-and-test]`, `if: always()` — Job-IDs gegen den Workflow verifiziert (Z. 22, 246, 62, 114), alle existieren | Akzeptanzszenario 1 (Happy Path) + Schritt 8 (beobachteter `ci gate`-Lauf auf dem implementierenden PR selbst — der `pull_request`-Event nutzt die Workflow-Datei des Merge-Commits, der Job existiert also dort schon) | Abgedeckt |
| Backmerge-PR (`main` → `staging`, erzeugt von `sync-staging-with-main.yml`) ohne CI-Lauf mergebar: Gate trivial erfolgreich, kein „Expected" auf nie meldenden Kontexten | Backmerge-Shortcut als erster Zweig der Kaskade (`is_backmerge == 'true'` → `exit 0`); `if: always()` sorgt dafür, dass der Gate-Job selbst trotz übersprungener Vorgänger meldet | Akzeptanzszenario 3; `detect-backmerge`-Logik (Merge-Parent-Test + Baum-Identität) gegen `pr-staging-ci.yml` Z. 38–60 verifiziert | Abgedeckt |
| Erfolg nur, wenn `detect-backmerge`, `no pending backmerge`, `static checks` und `build & test` `success` sind | Kaskade prüft `result != 'success'` aller vier `needs:`-Jobs; `no-pending-backmerge` ist korrekt als vierter geprüfter Job ergänzt (existiert in der SW-Referenz nicht, ist heute required — Designentscheidung begründet) | Akzeptanzszenario 1 | Abgedeckt |
| Fehlschlag propagiert: `failure`, `skipped`, `cancelled` — inkl. `detect-backmerge`-Fehlschlag und inkl. aus anderen Gründen übersprungener Pflichtjobs („Fehlschlag maskiert als Erfolg" unmöglich) | `!= 'success'`-Vergleich statt Einzelprüfungen (als interne Robustheitsregel unter „Validierungsregeln" festgehalten); `detect-backmerge.result` ist Teil der Vierer-Prüfung; Seiteneffekt „Cancelled-Läufe" benennt `cancel-in-progress`-Konstellation ausdrücklich | Akzeptanzszenarien 2 und 4 (Falltabelle); realer Nachweis nur bei echtem Fehlschlag möglich — korrekt benannt | Abgedeckt |
| `release gate` (Job `release-gate`, `name: release gate`) meldet auf jedem staging-Commit; erscheint über den Push-SHA auf dem Promotion-PR `staging` → `main` | Schritt 2: Job am Dateiende von `staging-ci.yml`, `needs: [detect-backmerge, static-checks, build-and-test, version, prerelease]`, `if: always()` — Job-IDs gegen Workflow verifiziert (Z. 20, 59, 94, 223, 292); SHA-Argument gegen `staging-to-main-promotion.yml` verifiziert (`--head staging`, Z. 70 → Head-SHA = Push-SHA) | Akzeptanzszenario 5 | Abgedeckt |
| `release gate` trivial erfolgreich bei Backmerge-Push und bei `version.outputs.changed != 'true'`; sonst nur bei `success` von `static-checks`, `build-and-test`, `prerelease` | Sechsstufige Kaskade in „Programmabläufe"; `changed` wird erst nach bestätigtem `version.result == 'success'` ausgewertet | Akzeptanzszenarien 6, 10 (Backmerge-Push) | Abgedeckt |
| `version`-Fehlschlag lässt `release gate` fehlschlagen (Anwender-Entscheidung, bewusste Abweichung von der SW-Referenz) | `version.result != 'success'` → `exit 1` steht **vor** der `changed`-Prüfung; behebt die in der Bestandsaufnahme korrekt markierte Lesart-Falle der Referenz (Referenz-Gate würde bei leerem `changed` trivial passieren); analog `detect-backmerge.result`-Prüfung vor den Downstream-Prüfungen | Akzeptanzszenarien 7 und 8; `version`-`needs`-Chain (`detect-backmerge`, `static-checks`, `build-and-test`, `staging-ci.yml` Z. 225) und `prerelease`-`if:` (Z. 295) gegen Workflow verifiziert — ein `skipped` von `version` bei intakten Vorgängern ist tatsächlich nicht legitim und wird über `!= 'success'` ebenfalls als Fehlschlag gewertet | Abgedeckt |
| Umstellungsreihenfolge Branch Protection dokumentiert: `ci gate` erst nach Merge + keine älteren offenen staging-PRs; `release gate` erst nach Lauf auf dem aktuellen Promotion-Head-SHA; Umstellung selbst ist Admin-Aufgabe | Programmablauf „Operative Umstellung" (drei Schritte, inkl. konkreter Lage zu Promotion-PR #391); Umsetzungsreihenfolge Schritt 5 legt neuen Abschnitt „Umstellungsreihenfolge" in `BRANCH_PROTECTION_SETUP.md` an; Scope-Ausschluss 6 (bestätigt) grenzt sauber ab | Dokumentation als Liefergegenstand; Seiteneffekt-Abschnitt verlangt Re-Check `gh pr list --base staging --state open` beim Merge (aktuell keine offenen staging-PRs laut Bestandsaufnahme) | Abgedeckt |
| Doku-Updates: required-Check-Listen und Backmerge-/Promotion-Beschreibung in `STAGING_WORKFLOW.md` und `BRANCH_PROTECTION_SETUP.md` auf realen Stand bringen | Schritte 4 und 5 listen alle betroffenen Stellen; Zeilenverweise gegen die Dateien verifiziert und plausibel (`STAGING_WORKFLOW.md`: Stage 1 Z. 28–43, Stage 2 Z. 45–67, Branch Protection Z. 129–152 mit generischen Namen, falsche Aussage „Uebersprungene Jobs gelten … als erfolgreich" exakt Z. 200 im Abschnitt Z. 196–211; `BRANCH_PROTECTION_SETUP.md`: Staging-Checks Z. 48–54, veraltete `Build Release`/`Final Tests` Z. 86–90, Step-4-Verifikationsliste Z. 111–126, API-`contexts` Z. 272–296) | Review-Gegenstand der Doku-Schritte; MarkdownLinkCheck-Lauf als Schritt 7(c) prüft den neuen SVG-Link maschinell | Abgedeckt |
| Neues SVG-Diagramm der drei PR-Phasen unter `docs/images/` (neu anzulegen), Stil analog SW-Vorlage | Schritt 3: Vorlage `inventory/pr-pipeline-checks-referenz.svg` liegt als Kopie vor; VideoPlayer-Anpassungen benannt (`no pending backmerge`-Box Phase 1 + `skip`-Box Phase 3, OS-Lane-Detail „Playwright / Prozesse / Ports / SQLite-Dateibanken", `ci gate`-/`release gate`-needs-Zeilen); CSS-Klassen der Vorlage stimmen mit den geplanten überein | Doku-Artefakt; Linkziel existiert vor Verlinkung (Reihenfolge Schritt 3 → 4) — verifiziert: `docs/images/` existiert nicht, kein `*.svg` im Repo-Bestand | Abgedeckt |
| Scope-Ausschlüsse: `os-interface tests` außerhalb beider Gates, kein Auto-Merge, `verify-source` bleibt zusätzlich required, keine Änderungen an `release.yml`/`verify-pr-source.yml`/`sync-staging-with-main.yml`/`staging-to-main-promotion.yml`, keine Code-/Migrations-/Test-Suite-Änderungen | Sechs Ausschlüsse, alle mit Begründung und Status `bestätigt`; `os-interface-tests` steht in keiner der geplanten `needs:`-Listen (verifiziert gegen beide Workflows: `ubuntu-latest`, `continue-on-error: true` Z. 197/174); Gate-Kommentarblöcke sollen die Ausschlüsse begründen | — | Abgedeckt |
| DoD-Regeln des Repos (Build Debug+Release, volle Testsuite, Release Notes, Linkcheck) | Umsetzungsreihenfolge Schritt 7: `dotnet build` Debug **und** Release, volle `dotnet test`-Suite mit ehrlicher Flake-Behandlung, MarkdownLinkCheck-Lauf, YAML-Sichtprüfung der `name:`-Werte (Kontextname muss zum Protection-Eintrag passen); Schritt 6 `RELEASE_NOTES.md` erfüllt den `pre-push`-Hook | Schritt 7 selbst ist der DoD-Nachweis; Ausgangslage 2571/2571 grün per TRX dokumentiert | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

— (Status: Plan vollständig)

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Alle Akzeptanzkriterien (CI-Gate-Verhalten) | Keine E2E-Tests geplant; Begründung im Plan-Abschnitt „E2E-Tests": Die Anforderung berührt keinen Anwendungs-Benutzerfluss — keine UI-Änderung, keine Nutzeraktion in VideoWebPlayer, kein per Playwright/bUnit erreichbarer Code-Pfad. Der „Systemablauf" ist der GitHub-Actions-Lauf selbst, dessen Verhalten nur real auf GitHub verifiziert werden kann | Nicht erforderlich mit Begründung — stattdessen: beobachtetes Check-Verhalten auf dem implementierenden PR (`ci gate`) und nach dem Merge auf dem staging-Push-SHA (`release gate`), festgelegt als Schritt 8 und in den Akzeptanzszenarien 1/3/5/6/10 |

## Fehlende oder unvollständige Planbestandteile

— (Status: Plan vollständig)

## Hinweise

- **Theoretischer Restfall in der Kaskaden-Reihenfolge (kein Planmangel):** In beiden Gates steht der
  `is_backmerge == 'true'`-Shortcut vor der `detect-backmerge.result`-Prüfung. Hypothetisch könnte ein
  `true`-Output bei trotzdem fehlgeschlagenem Job das Gate trivial passieren lassen — praktisch nicht
  erreichbar, da der Output im selben `run`-Block gesetzt wird und nach `echo is_backmerge=true` nur noch
  ein `::notice`-Echo folgt; die Reihenfolge ist zudem identisch zur SW-Referenz. Wer maximal defensiv
  implementieren will, prüft `detect-backmerge.result` vor dem Shortcut — gefordertes Verhalten bleibt gleich.
- **Fehlschlag-Nachweise sind bewusst nur dokumentarisch:** Die Akzeptanzszenarien 2, 4, 7, 8 und 9
  (Gate-Fehlschlag-Pfade) können repo-intern nicht empirisch nachgewiesen werden — es existiert keine
  Workflow-Testsuite (verifiziert: keine YAML-Tests im Repo). Der Plan legt sie als Falltabellen fest und
  verzichtet nachvollziehbar begründet auf einen künstlichen Fehlschlag-Lauf (Schritt 8). Falls die Abnahme
  einen realen Fehlschlag-Nachweis verlangt, wäre ein absichtlich kaputter Test-PR oder ein temporär
  gebrochener staging-Push der einzige Weg — Anwender-Entscheidung, kein Planmangel.
- **Kleinere Doku-Stellen außerhalb der benannten Zeilen:** `STAGING_WORKFLOW.md` Z. 110–113
  (Developer-Workflow „All checks must pass before merge") und `BRANCH_PROTECTION_SETUP.md` Step 5
  (Z. 127–148, generische „all checks"-Formulierungen) bleiben unter dem Gate-Modell inhaltlich richtig
  (das Gate muss passieren) — bei Gelegenheit mit harmonisieren, keine Lücke. `docs/INDEX.md` listet beide
  Doku-Dateien ohnehin nicht → kein Index-Update nötig. `README.md` enthält keinen Bezug zu required
  Checks (nur den `staging-ci`-Badge) → keine Änderung nötig, DoD-„bei Bedarf" erfüllt.
- **Namenskollision beachtet:** Der Plan benennt im Seiteneffekt-Abschnitt korrekt die Kollision zwischen
  dem neuen Check-Kontext `release gate` und dem Prozess-Schritt „Release gate - deterministic test suite"
  in `release.yml` (Z. 83–98, verifiziert) — bei den Doku-Formulierungen sauber zu trennen.
- **Syntax-Verifikation der geplanten Expressions:** `if: always()` auf Job-Ebene hebt das implizite
  `success()`-Gate der `needs:`-Kette korrekt auf; `${{ needs.<job-id>.result }}` und
  `${{ needs.<job-id>.outputs.<name> }}` sind für beide Jobs valide, da alle referenzierten Job-IDs in den
  geplanten `needs:`-Listen stehen (gegen beide Workflow-Dateien verifiziert). Die beschriebene Bash-Kaskade
  (`[[ "${{ ... }}" != "success" ]]` mit `::error::` + `exit 1`) folgt exakt der funktionierenden
  Referenzsyntax (`referenz-sw-pr-staging-ci.yml` Z. 290–300, `referenz-sw-staging-ci.yml` Z. 374–393).
