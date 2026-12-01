# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Reparaturpfad (`release_action=upload-existing`) läuft für Tags ohne `.github/actions` (19 stabile Tags `v1.0.0`–`v1.12.0`) bis zum Upload durch | Neuer Schritt „Restore workflow tooling from trigger commit" nach dem Tag-Checkout: `git checkout "${{ github.sha }}" -- .github/actions` + Existenzprüfung, identische `if`-Bedingung (Programmablauf Schritt 4, Umsetzungsreihenfolge 1) | Lokale Scratch-Klon-Simulation inkl. Negativprobe (Tests/E2E Stufe 2, Szenario 5); realer Reparaturlauf nach Merge (Stufe 3, Szenario 1) | Abgedeckt |
| Exakt der getaggte Commit wird gebaut (keine Bauquelle aus Trigger-`HEAD`) | Verify-Schritt `checked_out_commit == expected_commit` bleibt unverändert und läuft vor der Wiederherstellung; `git checkout <sha> -- <pfad>` bewegt HEAD nicht (Designentscheidung „Fix-Ansatz", Validierungsregeln) | Szenario 1 („gebaut aus dem exakt getaggten Commit"), Szenario 5 prüft `git rev-parse HEAD` == `63f3775` nach Restore | Abgedeckt |
| Nur fehlende Assets an das bestehende Release hochladen; `--clobber`-Verhalten unverändert | Upload-Schritt (Zeilen 146–153) bleibt unverändert; Scope-Tabelle „Umgang mit fehlenden Objekten" | Szenario 1 (`gh release view v1.12.0` listet alle drei Assets) | Abgedeckt |
| Kein neues Release und kein neuer Tag entsteht | Unverändert: Reparaturpfad endet beim Upload-Schritt, keine Release-Erzeugung im Pfad | Szenario 1 (sichtbare Wirkung explizit) | Abgedeckt |
| Trennung „Werkzeugstand des auslösenden Commits" vs. „Bauquelle des Tags" verbindlich festlegen (implizite Designanforderung) | Designentscheidungen „Fix-Ansatz" und „Werkzeugstand": immer Trigger-Stand, auch für Tags ≥ `v1.12.1-rc.1`; Kommentar im Workflow dokumentiert die Regel | Szenario 3 (Trigger-Action schlägt Tag-Action, `release-metadata.json` in ZIPs) | Abgedeckt |
| `create`-Pfad unverändert (Scope-Ausschluss) | Gleiche `if`-Bedingung greift nur bei `upload-existing`; `git rev-parse HEAD` ist im `create`-Pfad == `GITHUB_SHA` (Programmablauf „Erstell-/Normalpfad", Seiteneffekte) | Szenario 4 (Regression kontrolliert: Lauf grün, `commitSha` == Trigger-Commit) | Abgedeckt |
| `commitSha`-Provenienz in `release-metadata.json` (Nebenbefund): Entscheidung treffen | Entschieden: **Mitfixen** via `git rev-parse HEAD` statt `$GITHUB_SHA` in `action.yml` Zeile 64, eigener Commit (Designentscheidung, Umsetzungsreihenfolge 2) | Szenario 2 (`commitSha` == `63f3775…` im reparierten ZIP) | Abgedeckt |
| Keine Änderungen an Anwendungscode, `staging-ci.yml`, übrigen Workflows (Scope-Ausschluss) | Scope-Ausschluss 6; `staging-ci.yml`-`prerelease` bewusst mitgeprüft (HEAD == `GITHUB_SHA`, keine Verhaltensänderung) | Volle Testsuite als DoD-Gate (Umsetzungsreihenfolge 4); Baseline aus `inventory/tests.md` dokumentiert | Abgedeckt |
| Operatives (Wieder-)Auslösen des Reparaturlaufs außerhalb der Codeänderung | Scope-Ausschluss 2; Umsetzungsreihenfolge 5 als operativer Nach-Merge-Schritt (Sweep triggert automatisch beim nächsten `main`-Push bzw. Merge-Push selbst) | Szenario 1 ist der Nach-Merge-Nachweis | Abgedeckt |
| Fehlende Objekte benannt (`.github/actions` im Tag-Tree nicht vorhanden; getaggter Commit wiederverwenden; fehlende Assets erzeugen) | Scope-Tabelle „Umgang mit fehlenden Objekten" + Scope-Ausschluss 5 (überschüssige Tag-Dateien bleiben) | Ausgangszustände in Szenarien 1, 3, 5 explizit benannt | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Entfällt — Status: Plan vollständig.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Reparaturlauf eines Tags ohne `.github/actions` vom Auslöser (`main`-Push/Sweep) bis zur sichtbaren Wirkung (drei Assets am Release) | Dreistufige Ersatzkette: YAML-Parse → Scratch-Klon-Simulation (`git checkout --detach v1.12.0`, Restore, Negativprobe ohne Restore) → realer Reparaturlauf auf GitHub nach Merge (Szenario 1) | Abgedeckt |
| Korrekte Provenienz (`commitSha` = Tag-Commit) in reparierten Assets | Szenario 2: `unzip -p release-win-x64.zip release-metadata.json \| jq .commitSha` == `63f3775…` | Abgedeckt |
| Reparatur eines Tags ≥ `v1.12.1` (Trigger-Werkzeug statt Tag-Werkzeug) | Szenario 3: `release-metadata.json` in beiden ZIPs als Beleg der Trigger-Action-Version | Abgedeckt |
| `create`-Pfad ohne Verhaltensänderung | Szenario 4: grüner Lauf, `commitSha` == Trigger-Commit | Abgedeckt |
| Fail-fast bei verletzter Invariante (Restore-Quelle ohne `.github/actions`) | Szenario 6: Job bricht im Restore-Schritt ab, nicht erst am `uses:` | Abgedeckt |
| UI-Benutzerfluss | Keiner vorhanden — CI-/Workflow-Fix ohne UI-/Anwendungsänderung; Begründung im Plan nachvollziehbar (kein Anwendungscode, kein JS-Runner/actionlint im Repo, Beleg `inventory/tests.md`) | Nicht erforderlich mit Begründung |

## Fehlende oder unvollständige Planbestandteile

Entfällt — Status: Plan vollständig.

## Hinweise

- **Plan-Behauptungen verifiziert (keine Abweichung):** `release.yml` Zeilen 56–73 (Detach + Verify), 108–113 (`uses:` mit `if: released == 'true'`), 146–153 (`gh release upload --clobber`) und `action.yml` Zeilen 47–74 / `commitSha: $GITHUB_SHA` Zeile 64 stimmen exakt mit den Plan-/Inventory-Angaben überein. `git ls-tree v1.12.0` bestätigt: kein `.github/actions` im Tag-Tree (nur `ISSUE_TEMPLATE`, `agents`, `scripts`, `skills`, `workflows`), `v1.12.0` = `63f3775`, und der Tag enthält `main-release.yml` statt `release.yml`.
- **Invarianten-Argument belastbar:** Der Plan begründet korrekt, dass `release.yml` nur von Refs ausgelöst werden kann, deren Commit die Datei (und damit `.github/actions`) enthält — alte Tags triggern ihre eigene Workflow-Datei. Die verbleibende theoretische Verletzung ist durch den fail-fast-Restore-Schritt (Szenario 6) abgedeckt.
- **Simulation ausführbar wie geplant:** `git checkout <sha> -- <pfad>` auf detached HEAD ist Standard-Git-Verhalten (aktualisiert Index + Working Tree, bewegt HEAD nicht); `git rev-parse HEAD` liefert danach weiter den Tag-Commit — die Erwartungen in Szenario 5 sind korrekt. Die Negativprobe reproduziert den Originalbefund.
- **`commitSha`-Fix wirkungsgleich außerhalb des Reparaturpfads:** `git rev-parse HEAD` == `GITHUB_SHA` im `create`-Pfad und in `staging-ci.yml` (kein Detach) — die Behauptung „kein Verhaltensunterschied" ist zutreffend; `release-metadata.json` landet weiter in beiden ZIPs.
- **Offene Fragen der Anforderung alle entschieden:** Fix-Richtung (Kandidat a), Tooling-Umfang (nur `.github/actions`, durch Inventory belegt), Werkzeugstand (immer Trigger), `commitSha` (mitfixen), Verifikationsweg (realer Lauf, kein Test-Tag/Fork), Sweep-Verhalten (unverändert) — jeweils mit Begründung im Plan.
- **Scope-Ausschlüsse vollzählig:** Alle 7 Ausschlüsse tragen Begründung + Status `bestätigt (2026-11-29)`; die Requirement-Ausschlüsse sind abgedeckt bzw. durch den gewählten Ansatz präzisiert (Alternativen b/c, überschüssige Tag-Dateien, keine rückwirkende Provenienz-Korrektur).
- **Geringfügige Unschärfen (keine Lücken):** Die YAML-Parse-Methode ist nur beispielhaft benannt („z. B. Python/PowerShell-YAML"); der Sweep repariert das älteste unvollständige Release — nicht zwingend `v1.12.0` zuerst (Plan nennt das in Umsetzungsschritt 5 selbst); das DoD-Gate muss die 9 dokumentierten lokalen `OsInterface`-Baseline-Fehler gegen die Testnamen in `inventory/tests.md` abgleichen.
- `docs/STAGING_WORKFLOW.md` existiert mit Asset-Repair-Abschnitt (Zeilen 79, 227–229, 299) — die geplante Doku-Ergänzung hat ein reales Ziel; der benannte MarkdownLinkCheck/Pre-Commit-Hook ist als Seiteneffekt bedacht.
