# Bestandsaufnahme: Test-Ausgangszustand

## Rahmendaten

- Zeitpunkt: 2026-11-29, Baseline-Lauf ~22:00–22:12 Uhr (`W. Europe Standard Time`,
  UTC+01:00), Retry ~22:20 Uhr
- Branch: `task/issue-387-497c3e5093ae4bc9bce609e3b706aa47-release-asset-repair-cannot-lo`
- Commit: `44211411a6a515fdd4e4b95a7ba251545b38415c` („Backmerge from main to staging (#393)")
- Uncommittete Änderungen: nur untracked — das Feature-Verzeichnis
  `docs/features/task/issue-387-.../` (requirement.md, inventory). Keine Codeänderungen.
- `dotnet --version`: `11.0.100` (lokal; CI provisioniert `10.0.x` — lokale Abweichung,
  für den Workflow-Befund ohne Belang)
- Befehl: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` im Repo-Root
  (Default-Konfiguration Debug, volle Suite inkl. `OsInterface`/Playwright-Tests)

## Testläufe

| Lauf | Befehl | Ergebnis | Dauer | Log |
|---|---|---|---|---|
| Baseline | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` | **Fehler: 9, erfolgreich: 2993, übersprungen: 2, gesamt: 3004** — Exitcode 1 | 9 m 51 s | `test-results/dotnet-test-baseline.log` |
| Retry (1 Test) | `dotnet test ... --filter "FullyQualifiedName=VideoWebPlayer.Tests.UpdatesPageE2ETests.Updates_Page_Remains_Usable_On_Mobile_Viewport"` | **1 Fehler** — identische Signatur, Exitcode 1 | ~10 s | `test-results/dotnet-test-retry-single-e2e.log` |

## Nachgewiesene Fehler

Alle 9 Fehlschläge sind E2E-Tests (`[OsInterface]` / `Trait("Category","E2E")`), also
genau die Kategorie, die das Release-Gate in `release.yml` per `--filter
"Category!=OsInterface"` bewusst ausschließt:

| Test | Fehlersignatur |
|---|---|
| `ProgramSettingsE2ETests.Admin_TogglesMdnsAdvertisement_AndSettingPersists` | `Assert.Empty() Failure` — Browser-Konsole: 404er auf `/_framework/d…` |
| `ProgramSettingsE2ETests.NonAdmin_GetsNotAuthorized_OnProgramSettings` | gleiche Signatur |
| `ProgramSettingsE2ETests.Admin_SavesDiscoveryPublicBaseUrl_AndSettingPersists` | gleiche Signatur |
| `ProgramSettingsE2ETests.Admin_EntersInvalidDiscoveryPublicBaseUrl_ValidationBlocksSave` | gleiche Signatur |
| `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` | Playwright-Timeout (`InnerSendMessageToServerAsync`) |
| `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` | `PlaywrightAssertionException`: Locator expected to contain text |
| `UnlockedSourceE2ETests.Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown` | gleiche 404-Signatur |
| `MediaSourceSwitchE2ETests.User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles` | gleiche 404-Signatur |
| `UpdatesPageE2ETests.Updates_Page_Remains_Usable_On_Mobile_Viewport` | gleiche 404-Signatur |

Einordnung: 7 der 9 Fehlschläge teilen exakt dieselbe Signatur — `Assert.Empty()` auf der
gesammelten Browser-Fehlerliste schlägt fehl, weil `/_framework/d…`-URLs (Blazor-WASM-
Laufzeitdateien, mutmaßlich fingerprintete `dotnet.*`-Assets) im test-gehosteten Server
404 liefern. Der Einzeltest-Retry schlägt **deterministisch** mit identischer Signatur
fehl — das ist kein Flackern, sondern ein systematisches Merkmal dieser lokalen
Umgebung (Debug-Build, lokale Static-Web-Assets; die Suite läuft seit Build auf dem
unveränderten Commit ohne Codeänderungen). Mit den betroffenen CI-Artefakten hat das
nichts zu tun; es ist der ehrliche Ausgangszustand dieser Arbeitskopie.

## Testlücken bezogen auf die betroffenen CI-Artefakte

Für die betroffenen Artefakte existiert **keinerlei** Testinfrastruktur — gesucht und
nichts gefunden:

- Kein JS-Testrunner im Repo: `package.json` enthält nur das Skript `release`
  (semantic-release), keine `test`-Scripts, keine Vitest/Jest/Mocha-Abhängigkeiten, keine
  `*.test.mjs`/`*.spec.*`-Dateien. `resolve-release-version.mjs` ist zwar mit exportierten
  Funktionen und injizierbaren Dependencies (`dependencies = {}` in
  `resolveReleaseVersion`) testbar strukturiert, hat aber keine Tests.
- Keine C#-Tests zu CI-Artefakten: keine Treffer für `release.yml`,
  `resolve-release-version`, `build-and-package` unter `VideoWebPlayer.Tests/`.
- Kein Workflow-Linting: weder `actionlint` noch `yamllint` in irgendeinem Workflow.
- Konsequenz: die Wirkung des Reparaturpfads (Detach → `uses: ./` schlägt fehl) ist
  lokal nur durch manuelle Nachstellung prüfbar, nicht durch die Testsuite.
