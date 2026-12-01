# Plan-Review

**Geprüft am:** 2026-12-01 (Nachprüfung — zweite Runde; Vorrunde `review.1.md`
mit 4 offenen Punkten) · **Plan:** `plan.md` (Umsetzungsplan 2026-W49) ·
**Ergebnisdokumente:** `ergebnis.md`, `test-results.md` (mit TRX-/Log-Nachweisen
unter `test-results/`)

## Ergebnis

**Status:** Vollständig umgesetzt

## Umgesetzte Planelemente

- [x] **Ablauf 1 — Paketinventur:** Alle 40 direkten `PackageReference`-Einträge
      analysiert (21 `VideoWebPlayer`, 3 `VideoWebPlayer.Client`,
      13 `VideoWebPlayer.Tests`, 3 `MarkdownLinkCheck.Tests`) — deckungsgleich mit
      den Zeilen der Ergebnistabelle in `ergebnis.md`. Lokaler Feed `lib/packages`
      geprüft, kein neueres `msTools.*`-`.nupkg` (Befund korrekt dokumentiert).
      (Bereits in `review.1.md` verifiziert, unverändert gültig.)
- [x] **Ablauf 2 — Recherche und Risikobewertung je Paket:** `ergebnis.md` enthält
      je Paket alt/neu, Update-Typ, Advisory, Pflegestatus/Nachfolger,
      Breaking-Change-Hinweis, Risikostufe und Aktion. Heuristik der entschiedenen
      Offenen Punkte eingehalten; §7-Pflichtprüfung für Major-Kandidaten
      dokumentiert (TFM `net11.0`-Voraussetzung, CI-SDK 10.0.x, Lizenz unverändert).
- [x] **Kopplungsregeln:** `SkiaSharp` + `SkiaSharp.NativeAssets.Linux.NoDependencies`
      versionsgleich auf 4.158.0 (verifiziert im Commit-Diff und in
      `VideoWebPlayer/VideoWebPlayer.csproj:33-35`); Microsoft-Stack konsistent
      auf der 10.0.15-Servicelinie, kein Mischstand; `msTools.*` unverändert.
- [x] **Ablauf 3 — Unbedenkliche Updates angewendet:** Commit `12a1b4b` ändert
      exakt drei `Version`-Attribute: `SharpCompress` 0.50.11→0.50.12 (mittel,
      Advisory GHSA-5rmx-wmjg-v3rg), `SkiaSharp`-Paar 4.157.0→4.158.0 (niedrig).
      Keine weiteren `.csproj`-/Code-Änderungen.
- [x] **Build-Verifikation Debug + Release (Ablauf 3, Schritte 3–4):**
      `test-results/build-debug.log` und `test-results/build-release.log` weisen
      jeweils **0 Fehler** aus — artefaktgestützt nachgewiesen.
- [x] **Testsuite gegen Baseline (Ablauf 3, Schritt 5):**
      `test-results/test-results-full-release.trx` (Release, ungefiltert, beide
      Lanes): `<Counters total="3011" executed="3009" passed="3008" failed="1">` —
      einziger Fehlschlag ist exakt der dokumentierte preexisting Kalender-Test
      `GetGenreMaterialOptions_OutOfSeasonGenre_ListedWithWindowLabel`; 2 Skips
      Baseline-identisch. `test-results-markdownlinkcheck.trx`: 6/6 grün.
      Kein Test abgeschwächt oder deaktiviert. (In der Vorrunde nur behauptet,
      jetzt mit TRX-Artefakten belegt.)
- [x] **Vulnerability-Re-Scan (Ablauf 3, Schritt 7):**
      `test-results/vulnerability-scan.log` — keine anfälligen Pakete in allen
      6 Projekten (inkl. transitive).
- [x] **Ergebnistabelle + PR (Ablauf 4, Schritte 1–2):** Commit `12a1b4b` mit
      deutscher Commit-Message und `Closes #396` (Autor `Devin (Softwareschmiede
      Bot)` + `Co-Authored-By`-Zeile, konform §6). **PR #402** per
      `gh api repos/martin-stromberg/VideoPlayer/pulls/402` verifiziert: `open`,
      head = Task-Branch, **base = `staging`**; Body enthält die vollständige
      40-Pakete-Ergebnistabelle plus begründete Liste risikoreicher Empfehlungen.
      `ergebnis.md` sichert die Tabelle zusätzlich im Repo (siehe Hinweis 1).
- [x] **Folge-Issues (Ablauf 4, Schritt 3):** Per `gh api` verifiziert, alle
      `open` und im PR-Body verlinkt: **#398** (.NET-11-Migration
      `Microsoft.* 10.0.15 → 11.0.0` inkl. Serilog 11.0.0), **#399**
      (xunit.v3 4.x + Runner 4.0.1), **#400** (`Makaretu.Dns.Multicast.New`-Ersatz),
      **#401** (kalenderabhängiger Testfehlschlag) — deckungsgleich mit den vier
      „Folge-Issue empfohlen: ja"-Befunden aus `ergebnis.md`.
- [x] **PR-Checks-Überwachung (Ablauf 4, Schritt 4):** Check-Runs an HEAD
      `12a1b4b` per `gh api .../check-runs` verifiziert — alle `completed` mit
      `success`: `ci gate`, `build & test`, `static checks`, `os-interface tests`,
      `detect-backmerge`, `no pending backmerge`. `back-merge-skip` ist
      `skipped` — erwartbar und korrekt: der Job läuft laut
      `.github/workflows/pr-staging-ci.yml:271-273` nur bei
      `is_backmerge == 'true'`; `detect-backmerge` meldet success (kein
      Backmerge-PR). Security-Scan-Gate (`static checks`) und
      TreatWarningsAsErrors-Build grün.
- [x] **Scope-Ausschlüsse eingehalten:** Keine Major-Updates angewendet, keine
      npm-/Workflow-Änderungen, keine Code-/UI-/Migrationsänderungen, der
      Kalender-Test wurde nicht angefasst (Folge-Issue #401 stattdessen).

## Offene Aufgaben

Keine. Alle vier offenen Punkte aus `review.1.md` wurden nachgezogen und
konnten diesmal selbstständig verifiziert werden:

1. ~~Commit fehlt~~ → `12a1b4b deps: SharpCompress 0.50.12, SkiaSharp-Paar
   4.158.0 (Issue #396)` vorhanden, enthält `Closes #396`.
2. ~~PR nicht erstellt~~ → PR #402 `open`, Basis `staging`, Tabelle im Body.
3. ~~Folge-Issues nicht angelegt~~ → #398, #399, #400, #401 vorhanden.
4. ~~PR-Checks-Überwachung~~ → alle Checks an HEAD grün; der einzige `skipped`-
   Check (`back-merge-skip`) ist workflow-bedingt korrekt übersprungen.

## Hinweise

1. **Untracked Lifecycle-Artefakte:** `ergebnis.md`, `test-results.md` samt
   `test-results/` (TRX, Build-/Scan-Logs, Coverage), `review.1.md`,
   `review-code.md`, `review-usability.md`, diese `review.md` sowie die
   aktualisierte `todo.md` liegen noch uncommittet im Arbeitsverzeichnis. Der
   Abschluss-Commit dieser Dokumentationsdateien ist Aufgabe des
   Orchestrator-Abschlussschritts (`todo.md` Schritt „Commit durchführen" noch
   offen) — kein Planelement dieser Review, aber vor dem finalen Stand
   einzuplanen, damit die Prüfdokumentation den PR überlebt.
2. **PR `mergeable_state` = `behind`:** Der Task-Branch hinkt `staging` hinterher
   — für einen Docs-/Deps-PR unproblematisch, ggf. vor dem Merge ein Rebase/
   Update in Betracht ziehen (Orchestrator-Entscheidung).
3. **Testzahlen divergieren dokumentiert:** `ergebnis.md` berichtet den
   Debug-Lauf (3000/3011, 8 Konfigurationsartefakt-Fehlschläge, alle in Release
   grün), `test-results.md` den unabhängigen Release-Lauf (3008 bestanden,
   1 preexisting Fehlschlag, 2 Skips). Beide Angaben sind artefaktbelegt und
   Baseline-konform — kein Widerspruch.
4. **`back-merge-skip`-Skip legitimiert:** Workflow-Bedingung
   `is_backmerge == 'true'` (`pr-staging-ci.yml:273`) — bei regulären PRs wird
   der Job designbedingt übersprungen.
