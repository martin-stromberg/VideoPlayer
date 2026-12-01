# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Alle direkten `PackageReference` der Solution prüfen (40 Einträge in 4 `.csproj`: VideoWebPlayer 21, Client 3, Tests 13, MarkdownLinkCheck.Tests 3 — gegen die csproj-Dateien verifiziert) | Ablauf 1 (Inventur über `dotnet list package --outdated/--deprecated` auf `VideoPlayer.sln`), Scope-Klärung nennt alle vier Projekte, Ergebnistabelle je Paket | Ergebnistabelle mit Aktion „aktualisiert/dokumentiert/kein Befund" je Paket (Ablauf 4.1) | Abgedeckt |
| Transitive Pakete auf Schwachstellen prüfen | Ablauf 1.3 `--vulnerable --include-transitive` (identisch zum CI-Gate in `.github/actions/security-scan/action.yml` — verifiziert); Pin-Strategie für transitive Befunde (Ablauf 2.5, Offener Punkt 5) | Re-Scan nach Updates (Ablauf 3.7); CI-Security-Gate als externer Nachweis | Abgedeckt |
| Updates, Schwachstellen, Veraltung, Nachfolgepakete recherchieren | Ablauf 1.4 (`--deprecated`) + Ablauf 2.1 (nuget.org/Repo-Recherche: Pflegestatus, Nachfolger, Breaking Changes) | Dokumentierte Analyse je Paket im PR-Body + `ergebnis.md` (Designentscheidung) | Abgedeckt |
| Niedrig/mittel eingestufte Updates als PR umsetzen | Ablauf 3.1 (`Version`-Attribute in den vier `.csproj`), Umsetzungsreihenfolge Schritte 3–6; ein PR je Lauf | Verifikation: `dotnet restore`, Build Debug **und** Release, volle Testsuite gegen Baseline `inventory/tests.md` | Abgedeckt |
| Risikobewertung je Paket mit Begründung dokumentieren | Risikoheuristik in Ablauf 2.2 (niedrig/mittel/hoch, vom Anwender bestätigt in Offenem Punkt 1); strukturierte Tabelle im PR-Body | Ergebnistabelle als Nachweis; Akzeptanzszenario 3 | Abgedeckt |
| Risikoreiche Empfehlungen dokumentieren / Folge-Issue | Ablauf 4.3 (`gh issue create`), Kriterium in Offenem Punkt 3; Akzeptanzszenario 3 | Ergebnistabelle + ggf. Issue-Verweis im PR | Abgedeckt |
| AGENTS.md-§7-Pflichtprüfung bei Major-Updates (Lizenz, Release-Build, CI-Skripte) | Ablauf 2.3 als Pflichtschritt; Scope-Ausschluss 1 (bestätigt); Risiken-Abschnitt mit ImageSharp-Präzedenzfall | Release-Build-Verifikation (Ablauf 3.4) fängt Release-Brüche lokal ab | Abgedeckt |
| Lokaler Feed `lib/packages` korrekt behandeln (`msTools.*` nur bei vorliegendem `.nupkg`) | Ablauf 1.5 (Feed auf neuere Pakete prüfen), Scope-Klärung „Umgang mit fehlenden Objekten", Akzeptanzszenario 4; verifiziert: genau die beiden nupkg liegen vor | Ergebnistabelle vermerkt „kein Update verfügbar" statt erfundenem Update | Abgedeckt |
| Verifikation gemäß DoD: Debug + Release Build, volle Testsuite, kein Advisory-Restbefund | Ablauf 3.3–3.7 inkl. Vulnerability-Re-Scan; Baseline-Abgleich gegen `inventory/tests.md` (2577 grün + 1 Kalender-Fehlschlag; OS-Lane 431 + 2 Skips; MarkdownLinkCheck 6/6) | Akzeptanzszenario 1 (Happy Path) und 5 (Kalender-Fehlschlag) | Abgedeckt |
| Scope-Ausschlüsse eingehalten (keine npm-Pakete, kein Dependabot, keine Workflow-Änderungen, keine ungeprüften Majors, keine Code-Änderungen über das Nötige) | Scope-Ausschlüsse 1–6, alle mit Begründung und Status `bestätigt` | Ausschluss 6 (preexisting Kalender-Fehlschlag) mit Baseline-Nachweis gegen `test-results-inventory-baseline.trx` | Abgedeckt |
| PR-Prozess: ein PR, deutsche Commits, `Closes #396`, Checks mit Fail-fast überwachen | Ablauf 4.2 + 4.4, Umsetzungsreihenfolge Schritte 6–8 (inkl. `gh pr checks --watch --fail-fast` und `gh run view --log-failed` bei `fail`) | PR-Checks grün inkl. Security-Scan-Gate als Abschlussnachweis | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

— (Status `Plan vollständig`; keine neuen Tests gefordert, Verifikation über bestehende Suite ist in der Anforderung selbst so festgelegt.)

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Paketprüflauf (Auslöser: automatisiertes Issue #396, kein UI-/Nutzerfluss; Wirkung: geänderte `Version`-Attribute + PR) | Keine neuen E2E-Tests; bestehende Playwright-OsInterface-Lane läuft regressionsprüfend im vollen `dotnet test` mit | Nicht erforderlich mit Begründung — Plan begründet nachvollziehbar: kein über UI/Nutzeraktion erreichbarer Ablauf, kein neuer Benutzerfluss; §4-Kriterium „nachvollziehbare Begründung" ist erfüllt |

## Fehlende oder unvollständige Planbestandteile

— (Status `Plan vollständig`.)

## Hinweise

1. **`dotnet-reportgenerator-globaltool` 5.5.11:** In `pr-staging-ci.yml`/`staging-ci.yml` versionsgepinntes NuGet-Tool außerhalb der `.csproj` (inventory/packages.md §„Weitere NuGet-relevante Pakete"). Kein `PackageReference`, Workflow-Änderungen sind ausgeschlossen — kein Planbestandteil nötig. Optional: in der Ergebnistabelle als „out of scope (CI-Tool-Pin)" listen, damit der Bericht vollständig wirkt.
2. **Volle Testsuite — Wortlaut beachten:** Umsetzungsreihenfolge Schritt 5 sagt „mindestens die blockierende reguläre Lane", Ablauf 3.5 schreibt aber `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` **ungefiltert** vor (deckt reguläre + OsInterface/E2E-Lane ab). Bei der Ausführung den ungefilterten Befehl aus Ablauf 3.5 verwenden — lokale Playwright-Browser sind installiert (chromium-1255 für Playwright 1.65.1).
3. **NU190x-Falle im Compile-Gate:** In `WarningsNotAsErrors` steht nur `NU1903`; NU1901/NU1902/NU1904 würden den `TreatWarningsAsErrors`-Debug-Build (`pr-staging-ci.yml` Z. 111–112) zusätzlich zum Security-Scan-Gate rot machen. Der geplante `--vulnerable`-Re-Scan deckt das inhaltlich ab; beim PR-Check-Monitoring beide Gates im Blick behalten.
4. **PR-Basis:** Repo-Konvention ist Task-Branch → `staging` → `main` (`verify-pr-source.yml` erzwingt `staging` als Quelle für main-PRs; `pr-staging-ci.yml` gated PRs nach `staging`). Die Plan-Formulierung „PR auf dem Task-Branch" stammt aus der Anforderung — bei Erstellung als Ziel `staging` wählen, damit die genannten Gates (Security-Scan, TreatWarningsAsErrors) greifen.
5. **Commit-Autor (AGENTS.md §6):** `GIT_AUTHOR_NAME`/`GIT_COMMITTER_NAME` auf `Devin (Softwareschmiede Bot)` setzen und `Co-Authored-By`-Zeile behalten — im Plan nicht explizit erwähnt, bei den Commits berücksichtigen.
6. **gh-Authentifizierung:** In dieser Prüfumgebung liefert `gh` HTTP 401 (Bad credentials) — die Existenz von Issue #396 konnte nicht verifiziert werden. Der Plan nennt „`gh`-CLI authentifiziert" bereits als Voraussetzung in Schritt 6; vor PR-/Issue-Erstellung sicherstellen.
7. **Release Notes / `docs/help/`:** Bei reinen Patch-/Minor-Bumps entfällt die Doku-Pflicht üblicherweise (§7 „bei Bedarf"); falls ein Update Verhaltens-/Betriebsrelevanz hat (z. B. Serilog-Sink-Konfiguration), im PR-Body kurz begründen, warum keine Doku-Änderung nötig ist.
