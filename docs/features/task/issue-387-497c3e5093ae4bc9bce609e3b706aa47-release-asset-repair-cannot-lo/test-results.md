# Test-Ergebnisse

## Ergebnis

**Status:** Fehler vorhanden

Hinweis zum Status: Es gibt **keine neue Regression** — alle 7 Fehlschläge des
Volllaufs stehen in der Baseline (`inventory/tests.md`, 9 dokumentierte lokale
`OsInterface`-E2E-Fehler) und zeigen exakt die dokumentierte Blazor-404-Signatur
(`Assert.Empty()` auf gesammelte `/_framework/d…`-404er der Browser-Konsole). Zwei
Baseline-Tests (`TvSenderOnAirE2ETests.*`, in der Baseline mit Playwright-Timeout
bzw. Assertion-Fehler) gingen in diesem Lauf sogar **grün**. Der Status folgt der
Regel aus `/run-tests`: Baseline-Fehler zählen als fehlgeschlagene Tests und werden
gelistet; zusätzlich ist der reale Reparaturlauf auf GitHub vor dem Merge nicht
auslösbar (externer Dienst erfordert den deployten Workflow auf `main`).

## Fehlgeschlagene Tests

### VideoWebPlayer.Tests (Volllauf — alle Baseline, Umgebungsmerkmal)

- **ProgramSettingsE2ETests.Admin_TogglesMdnsAdvertisement_AndSettingPersists** — `Assert.Empty() Failure: Collection was not empty` — `["[response] 404 http://127.0.0.1:60812/_framework/d"…]` (Baseline, Umgebungsmerkmal)
- **ProgramSettingsE2ETests.NonAdmin_GetsNotAuthorized_OnProgramSettings** — `Assert.Empty() Failure` — 404er auf `/_framework/d…` (Baseline, Umgebungsmerkmal)
- **ProgramSettingsE2ETests.Admin_SavesDiscoveryPublicBaseUrl_AndSettingPersists** — `Assert.Empty() Failure` — 404er auf `/_framework/d…` (Baseline, Umgebungsmerkmal)
- **ProgramSettingsE2ETests.Admin_EntersInvalidDiscoveryPublicBaseUrl_ValidationBlocksSave** — `Assert.Empty() Failure` — 404er auf `/_framework/d…` (Baseline, Umgebungsmerkmal)
- **UnlockedSourceE2ETests.Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown** — `Assert.Empty() Failure` — 404er auf `/_framework/d…` (Baseline, Umgebungsmerkmal)
- **MediaSourceSwitchE2ETests.User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles** — `Assert.Empty() Failure` — 404er auf `/_framework/d…` (Baseline, Umgebungsmerkmal)
- **UpdatesPageE2ETests.Updates_Page_Remains_Usable_On_Mobile_Viewport** — `Assert.Empty() Failure` — 404er auf `/_framework/d…` (Baseline, Umgebungsmerkmal)

**Neue Regressionen:** keine. Baseline-Tests, die in diesem Lauf **bestanden**:
`TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` (19 s) und
`TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` (14 s)
— in der Baseline mit Playwright-Timeout bzw. Assertion-Fehler dokumentiert, damit
als umgebungsabhängig/flaky bestätigt, kein neuer Befund.

## E2E-Abdeckung

Keine automatisierbaren Repo-E2E-Tests einschlägig — CI-/Workflow-Fix ohne
Anwendungscode (kein JS-Testrunner, kein actionlint, keine Workflow-Tests im Repo;
Beleg `inventory/tests.md`). Die geplante dreistufige Ersatzkette aus plan.md
(„Tests/E2E") wurde ausgeführt:

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| Stufe 1: YAML-Validierung beider geänderter Dateien (`release.yml`, `action.yml`) | `python -c "yaml.safe_load(...)"` auf beide Dateien | Bestanden — beide parsen fehlerfrei |
| Stufe 2: Lokale Scratch-Simulation inkl. Negativprobe (Akzeptanzszenario 5) | `git worktree` detached auf `v1.12.0` (Commit `63f3775`) | Bestanden — siehe „Reale End-to-End-Abnahme" |
| Stufe 3: Realer Reparaturlauf auf GitHub (Akzeptanzszenarien 1–4) | GitHub Actions auf `main` | Vor Merge nicht auslösbar — manuelle Abnahme nach Merge zugesagt (Anwender, 2026-11-29) |

## Reale End-to-End-Abnahme

Erforderlich: Die Anforderung ist ein CI-/Workflow-Fix gegen den externen Dienst
GitHub Actions. Die Scratch-Simulation wurde real im eigenen Worktree ausgeführt;
der echte Reparaturlauf kann erst nach dem Merge (deployter Workflow) erfolgen.

| Szenario | Durchgeführt über | Ergebnis |
|----------|-------------------|----------|
| (a) Lokale Scratch-Simulation — Negativprobe + Restore (Akzeptanzszenario 5) | `git worktree add --detach ../497c3e50-scratch-v1.12.0 v1.12.0`; Negativprobe: `.github/actions` fehlt im Tag-Tree (Originalbefund reproduziert); dann `git checkout 7c774db… -- .github/actions` (Branch-HEAD als Stellvertreter für `github.sha`) + Arbeitsstand-Overlay der uncommitteten `action.yml` | **Bestanden** — `build-and-package/action.yml` wiederhergestellt und auflösbar; `git rev-parse HEAD` bleibt `63f3775db357f8571a99d674e0b22ffac79df642` (Tag-Commit unverändert); `git diff HEAD -- VideoWebPlayer/VideoWebPlayer.csproj` leer (Bauquelle = Tag-Stand); wiederhergestellte `action.yml` enthält den `commitSha`-Fix (`$(git rev-parse HEAD)`) |
| (b) Realer Reparaturlauf auf GitHub — Auto-Sweep auf `v1.12.0` (Akzeptanzszenarien 1–2) | GitHub Actions, nächster `main`-Push nach Merge | **Manuelle Abnahme nach Merge zugesagt (Anwender, 2026-11-29)** — vor Merge nicht auslösbar: externer Dienst erfordert den deployten Workflow; der Anwender verifiziert den Sweep-Lauf manuell nach dem Merge |
| Reparatur Tag ≥ `v1.12.1` — Trigger-Werkzeug schlägt Tag-Werkzeug (Akzeptanzszenario 3) | Nur nach Merge real beobachtbar (bedarf unvollständiges stabiles Release eines neueren Tags) | **Manuelle Abnahme nach Merge zugesagt (Anwender, 2026-11-29)** — bewusste Verhaltensfestlegung dokumentiert (Designentscheidung „Werkzeugstand") |
| `create`-Pfad unverändert (Akzeptanzszenario 4, Regression) | Code-Inspektion: identische `if`-Bedingung greift nur bei `upload-existing`; `git rev-parse HEAD` == `GITHUB_SHA` ohne Detach | Lokal verifiziert (kein Pfad-Eingriff möglich); realer `create`-Lauf = nächster regulärer Release |
| Fail-fast bei verletzter Invariante (Akzeptanzszenario 6) | Code-Inspektion: `set -euo pipefail` + Existenzprüfung auf `build-and-package/action.yml` mit `::error::` und `exit 1` | Verifiziert (theoretischer Fall: jeder Ref, der diese Workflow-Version auslöst, enthält `.github/actions` zwingend) |

## Sichtprüfung der Abnahme-Screenshots

(Nicht erforderlich — keine UI-Szenarien)

## Zusammenfassung

- Gesamt: 3004
- Bestanden: 2995
- Fehlgeschlagen: 7 — allesamt Baseline-Fehler (`inventory/tests.md`), Umgebungsmerkmal, keine neue Regression
- Übersprungen: 2

Vorausgehender Build (DoD-Gate): `dotnet build VideoPlayer.sln` (Debug) — 0 Fehler,
0 Warnungen. Testlauf: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
--logger "console;verbosity=normal"`, Gesamtzeit 7,53 Minuten, Log
`inventory/test-results/dotnet-test-run.log`.

## Testabdeckung

**Abdeckung:** 96,0 % Zeilen (71,04 % Branch) — `dotnet test ... --collect:"XPlat Code Coverage"`, Cobertura-Report `VideoWebPlayer.Tests/TestResults/da4ff28c-97c3-4214-a825-aa079cd9ab6a/coverage.cobertura.xml` (coverlet.collector 10.1.1 im Testprojekt konfiguriert).

Der Coverage-Lauf selbst zeigte 8 Fehlschläge (2994 bestanden, 2 übersprungen,
3004 gesamt): dieselben 7 Baseline-404er **plus**
`TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` mit
`System.TimeoutException` in `CapturePlaylistUrlAsync` (TvSenderOnAirE2ETests.cs:49)
— der Baseline-signaturgemäße Playwright-Timeout dieses in `inventory/tests.md`
dokumentierten Tests, der im Hauptlauf grün war. Damit als flaky/umgebungsabhängig
bestätigt, ebenfalls keine neue Regression.

Alle Abdeckungslücken sind preexisting — dieser Branch ändert keinen
Anwendungscode (nur `.github/workflows/release.yml`,
`.github/actions/build-and-package/action.yml`, `docs/STAGING_WORKFLOW.md` und
Feature-Dokumente; YAML/Markdown haben keine Coverage-Metrik).

## Fehlende Tests

- `.github/workflows/release.yml` (neuer Schritt „Restore workflow tooling from
  trigger commit") — **keine Testdatei möglich/vorhanden**: Es existiert keine
  CI-Testinfrastruktur im Repo (kein JS-Testrunner, kein actionlint, keine
  Workflow-Tests; Beleg `inventory/tests.md` „Testlücken"). Nachweis stattdessen
  über die dreistufige Ersatzkette (YAML-Parse, Scratch-Simulation, realer Lauf
  nach Merge).
- `.github/actions/build-and-package/action.yml` (`commitSha`-Provenienz) —
  **keine Testdatei möglich/vorhanden** (gleiche Begründung); die Semantik wurde
  in der Scratch-Simulation mitverifiziert (`git rev-parse HEAD` liefert dort den
  Tag-Commit `63f3775…`).
- Keine neuen Quelldateien → keine neuen Unit-/E2E-Tests erforderlich; die volle
  Suite diente als DoD-Gate gegen Nebenänderungen und zeigt keine Regression.
