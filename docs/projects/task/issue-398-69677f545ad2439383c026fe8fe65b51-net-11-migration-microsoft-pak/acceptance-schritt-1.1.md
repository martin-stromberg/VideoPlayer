# Abnahmeprüfung – Entwicklungsschritt 1

Schritt: Build-Umgebung auf das .NET-11-SDK festlegen
Geprüfter Stand: Branch `task/issue-398-69677f545ad2439383c026fe8fe65b51-net-11-migration-microsoft-pak-schritt-1-sdk-festlegen`, HEAD `be2f54c`
Prüfer: Claude (eigener Lauf ohne Kontext des Implementierers, AGENTS.md §4), 2026-12-13
Prüfumgebung: Windows 11 Pro 10.0.26300, SDK 11.0.101 (`C:\Program Files\dotnet`), zusätzlich ein echtes .NET-10-SDK (10.0.100/10.0.103) unter `%USERPROFILE%\.dotnet` für Gegenproben. Alle Läufe in einem frischen Klon des Branches (kein `bin`/`obj`, keine untracked Dateien), `DOTNET_CLI_UI_LANGUAGE=en`.

## Ergebnis

**Status:** Abweichungen gefunden

## Abweichungen

- [ ] **Volle Testsuite nicht grün (Abnahmekriterium „Die volle Testsuite ist grün“, AGENTS.md §7): neuer, deterministischer Befund des 11er-SDK in Debug-Builds.**
  Der DoD-Befehl `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (ohne `-c`, also Debug) endet mit Exit 1: 3011 Tests, 3001 bestanden, 8 fehlgeschlagen, 2 übersprungen. 7 der 8 Fehlschläge sind keine Flackerer, sondern scheitern bei jeder Wiederholung:
  - `ProgramSettingsE2ETests.Admin_EntersInvalidDiscoveryPublicBaseUrl_ValidationBlocksSave`
  - `ProgramSettingsE2ETests.Admin_SavesDiscoveryPublicBaseUrl_AndSettingPersists`
  - `ProgramSettingsE2ETests.Admin_TogglesMdnsAdvertisement_AndSettingPersists`
  - `ProgramSettingsE2ETests.NonAdmin_GetsNotAuthorized_OnProgramSettings`
  - `UpdatesPageE2ETests.Updates_Page_Remains_Usable_On_Mobile_Viewport`
  - `MediaSourceSwitchE2ETests.User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles`
  - `UnlockedSourceE2ETests.Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown`

  Fehlerbild jeweils `Assert.Empty() Failure` mit `[response] 404 http://127.0.0.1:<port>/_framework/d…`. Ursache: Das SDK 11.0.101 erzeugt für Debug-Builds neue Hot-Reload-Browser-Tools-Assets (`Sdks/Microsoft.NET.Sdk.StaticWebAssets/targets/Microsoft.NET.Sdk.StaticWebAssets.HotReload.targets`, Zeile 31: `_HotReloadBrowserToolsEnabled` = `true`, wenn `Configuration` = `Debug`). Der dadurch eingebundene JS-Initializer `_framework/Microsoft.NET.Sdk.BlazorWeb.HotReload.lib.module.js` lädt `/_framework/dotnet-browser-tools/hot-reload-settings.json`. Ohne `dotnet watch` bzw. IDE-Host gibt es diesen Endpunkt nicht, die Antwort ist 404. Die Tests werten jede 4xx-Antwort als Fehler.
  Belege (alle mit identischem Code und demselben Filter auf diese 7 Tests):
  - SDK 11.0.101, Debug: 7/7 fehlgeschlagen (dreimal reproduziert: Gesamtlauf, Einzelwiederholungen, gefilterter Lauf).
  - SDK 11.0.101, Release: 7/7 bestanden.
  - Echtes SDK 10.0.103, Debug (Klon ohne `global.json`): 7/7 bestanden, im Endpunkt-Manifest keine HotReload-Routen.
  - SDK 11.0.101, Debug mit `-p:EnableHotReloadInRuntimeConfigDevFile=false` (nur als Diagnose im Prüfklon, schaltet die Browser-Tools-Assets ab): 7/7 bestanden.

  Die CI ist nicht betroffen, weil dort alle Tests in Release laufen. Ebenso wenig der Pre-Push-Hook (`--configuration Release`) und die Publish-Ausgabe (die Assets sind laut SDK-Target `AssetKind=Build` und `CopyToPublishDirectory=Never`). Der Befund ist aber eine Folge des festgelegten SDK. Er bricht die DoD-Testsuite, und weder Handover noch Release Notes nennen ihn. Der Selbstbericht beschreibt die „volle, ungefilterte Suite (AGENTS.md §7 DoD)“ als grün. Laut `test-results.md` (P6.3) lief sie aber mit `-c Release`, nicht mit dem DoD-Befehl. Die Behebung muss im Rahmen des Schritts erfolgen, ohne Tests zu deaktivieren oder abzuschwächen (z. B. 404-Filter in den Tests). Den Weg legt der Implementierer fest.

- [ ] **CI-äquivalenter Lauf nicht fehlerfrei (Abnahmekriterium 3, ebenso Kriterium 6 „NuGet-Audit-Befunde, die die statische Analyse brechen, sind behoben“): Gate 2 des Pflicht-Jobs `static checks` endet mit Exit 1. Dafür ist eine Entscheidung des Anwenders nötig, keine Nachbesserung im Code.**
  `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` mit der Grep-Logik von `.github/actions/security-scan` meldet 4 Pakete mit 4 Advisories: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15 (GHSA-47j5-f64q-w7xc), `Microsoft.Bcl.Cryptography` 10.0.2 (GHSA-jhxf-6qff-p2jg), `Microsoft.Extensions.Identity.Core` 10.0.15 (GHSA-47j5-f64q-w7xc, GHSA-fq9x-gv3c-8fxr) und `Microsoft.Extensions.Validation` 10.0.13 (GHSA-rqwp-67g9-2w53).
  Die Behauptung des Implementierers ist eigenständig bestätigt: Der Befund besteht schon vorher und hängt nicht vom SDK ab.
  - Mit dem echten SDK 10.0.103 (Klon ohne `global.json`) ist der Gate-2-Bericht zeilengleich mit dem unter SDK 11.0.101 (per `diff` geprüft).
  - `gh api advisories/<id>`: `published_at` 2026-12-10T01:02Z, 01:42Z, 01:31Z und 23:34Z.
  - Der letzte grüne Lauf, Staging-Lauf `48360396669` vom 2026-12-09 (Job „static checks“, SDK 10.0.405 laut `install-dotnet.sh … --channel 10.0` → `dotnet-sdk-10.0.405`), meldet „No vulnerable packages found“. Die vier betroffenen Microsoft-Pakete haben dort dieselben Versionen. Der Lauf unterscheidet sich vom Branch nur bei den xunit-Paketen der Testprojekte.

  Das Kriterium ist trotzdem wörtlich nicht erfüllt. Innerhalb des Schritts lässt es sich nicht erfüllen, weil Paketänderungen und NuGet-Audit-Ausnahmen ausdrücklich ausgeschlossen sind. Der Scope-Ausschluss 12 in `plan.md` („Gate 2 wird nicht grün gemacht“) ist nur durch die Plan-Prüfschleife als „bestätigt“ markiert. Eine Entscheidung des Anwenders ist nirgends dokumentiert. Zu entscheiden ist eine der beiden Möglichkeiten:
  - (a) Gate 2 für Schritt 1 als dokumentierte, vorbestehende Ausnahme akzeptieren. Die Behebung erfolgt in Schritt 2.
  - (b) Die Patch-Anhebung (≥ 10.0.16) vorziehen. Das ändert den Scope.

  Bis zu dieser Entscheidung soll der Implementierer nichts am Code ändern.

## Hinweise

### Erfüllt und eigenständig nachgeprüft

- **`global.json`**: gültiges JSON, `"version": "11.0.101"`, `"rollForward": "latestFeature"`, `"allowPrerelease": false`. 11.0.101 ist die neueste stabile 11.0.x-Version, keine Vorabversion:
  - `https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json`, abgerufen am 2026-12-13: Kanal 11.0 hat `latest-sdk` 11.0.101, `latest-release` 11.0.1 vom 2026-12-08, `support-phase` active, `release-type` sts.
  - `…/11.0/releases.json`: 11.0.1 → SDK 11.0.101, 11.0.0 → SDK 11.0.100. Ein neueres stabiles SDK gibt es nicht.
- **SDK wirksam**: `dotnet --version` im Repository und im Prüfklon liefert `11.0.101`. Echte Gegenprobe mit einem reinen 10er-Host (`%USERPROFILE%\.dotnet\dotnet.exe`, SDKs 10.0.100/10.0.103):
  - im Repository-Wurzelverzeichnis und im Unterordner `VideoWebPlayer.Tests`: Exit 155, „A compatible .NET SDK was not found. Requested SDK version: 11.0.101, global.json file: …\global.json“;
  - außerhalb des Repositorys: derselbe Host wählt 10.0.103.

  Ein 10er-SDK kann im Repository also nicht zum Bauen gewählt werden.
- **Verfügbarkeit in der Setup-Aktion** (Kriterium 4):
  - `actions/setup-dotnet@v6` zeigt auf Commit `0f4a354` (`gh api repos/actions/setup-dotnet/git/ref/tags/v6`).
  - Laut `src/installer.ts` am Tag wird `A.B.x` als `--channel A.B` an `install-dotnet` übergeben.
  - `https://builds.dotnet.microsoft.com/dotnet/Sdk/11.0/latest.version` liefert `11.0.101`.
  - Dass der Mechanismus so arbeitet, zeigt das CI-Log von Lauf `48360396669`: `install-dotnet.sh --skip-non-versioned-files --channel 10.0` → `dotnet-sdk-10.0.405` von `builds.dotnet.microsoft.com`.
  - Die Eingabeliste der Aktion am Tag `v6` enthält kein `dotnet-runtime`. Ein mehrzeiliges `dotnet-version` ist zulässig.
  - Einen echten CI-Lauf auf dem Branch gibt es nicht. Der Branch ist nicht gepusht, der Linux-Lauf ist laut Scope-Ausschluss erst beim PR des Projekt-Branches vorgesehen.
- **Workflows**: Alle 14 Workflow- und Action-Dateien lassen sich mit `yaml.safe_load` parsen. Es gibt genau 9 `actions/setup-dotnet@v6`-Schritte (`pr-staging-ci.yml` 3, `staging-ci.yml` 3, `release.yml` 1, `security-scan.yml` 1, `build-and-package/action.yml` 1). Jeder hat ausschließlich `with.dotnet-version` mit dem Wert `[11.0.x, 10.0.x]` und einen Übergangskommentar. Weitere Prüfungen:
  - Es gibt keine `DOTNET_*`/`MSBuild*`-Umgebungsüberschreibungen und kein `working-directory`.
  - Jedem Schritt mit `dotnet` geht im selben Job eine SDK-Einrichtung voraus (Staging-`prerelease` über die Composite Action).
  - `review-nuget-weekly.yml`, `.github/actions/security-scan/action.yml` und die übrigen Workflows ohne SDK-Einrichtung enthalten keine hart codierten .NET-10-Angaben.
  - Verbliebene `net10.0`-Treffer gibt es nur in den Playwright-Pfaden (`pr-staging-ci.yml:231`, `staging-ci.yml:208`). Sie hängen am Zielframework und sind bis Schritt 2 korrekt.
- **Zielframework und Pakete unverändert**: Alle 6 Projekte stehen weiter auf `net10.0`. Der Diff enthält keine `*.csproj`-, `*.props`- oder `*.cs`-Änderungen. `WarningsNotAsErrors` ist unverändert, es wurde nichts unterdrückt.
- **Analysatorbefunde** (Kriterium 6, Gate 3): Gate 3 endet mit Exit 0 und 0 Fehlern bei 146 Warnungen. Davon sind 139 Compilerwarnungen, je Code exakt so viele wie im Gate-3-Log von Lauf `48360396669` (SDK 10.0.405): BL0008 12, CS0414 1, CS0436 19, CS8601 9, CS8602 54, CS8603 2, CS8604 24, CS8618 16, CS8620 2. Dazu kommen 7 NuGet-Audit-Warnungen (3× NU1902, 4× NU1903) aus den Gate-2-Advisories. Sie werden mit `--no-restore` als Warnung aus `project.assets.json` wiedergegeben und brechen Gate 3 nicht. Neue Analysatorbefunde des 11er-SDK gibt es nicht.
- **Entwicklertexte**: Folgende Stellen nennen jetzt das .NET-11-SDK:
  - `.githooks/pre-push:56`
  - Beschreibung von `build-and-package/action.yml`
  - `README.md:56`
  - `docs/GUIDE_Installation.md` (Zeilen 6, 12, 13, 18)
  - Release Notes mit je einem EN- und DE-Eintrag

  Badge `README.md:7` und Laufzeitangaben sind wie gefordert unverändert. `docs/help/` enthält keine SDK-Angaben.
- **Commits**: Autor `Claude (Softwareschmiede Bot)`, deutsche Nachrichten, `Co-Authored-By`-Zeile vorhanden. Es gibt keine Änderungen außerhalb des Auftrags.

### CI-äquivalenter Lauf (Prüfklon, SDK 11.0.101)

| Schritt | Befehl | Exit | Ergebnis |
|---|---|---|---|
| Restore | `dotnet restore VideoPlayer.sln` | 0 | 7 NU1902/NU1903-Warnungen |
| Gate 1 | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | 0 | keine Änderungen |
| Gate 2 | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` + Grep der Action | **1** | 4 Pakete / 4 Advisories, siehe Abweichung 2 |
| Gate 3 | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3B…%3BBL0008"` | 0 | 0 Fehler, 146 Warnungen (vollständige Kompilierung im frischen Klon) |
| Testbuild | `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903` | 0 | – |
| Reguläre Tests | `dotnet test … --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` | 0 | 2578/2578 bestanden |
| Abdeckung | `reportgenerator` 5.5.11 (`--tool-path`), TextSummary | 0 | Line coverage 94,3 % (Schwelle 70 %) |
| Playwright | `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install chromium` | 0 | ohne `--with-deps` (Windows) |
| OsInterface (best effort) | `dotnet test … --no-build -c Release --filter "Category=OsInterface"` | 1 | 429 bestanden, 2 übersprungen, 2 fehlgeschlagen; beide Einzelwiederholungen je 3/3 bestanden (siehe unten) |
| Publish win-x64 | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o <scratch>/publish/win-x64 -p:Version=0.0.0-acceptance -p:NoWarn=NU1903` | 0 | 405 Dateien; `runtimeconfig`: `net10.0`, `Microsoft.NETCore.App`/`Microsoft.AspNetCore.App` 10.0.16 |
| Publish linux-x64 | analog `-r linux-x64` | 0 | 402 Dateien; Laufzeit 10.0.16 |
| DoD Build Debug | `dotnet build VideoPlayer.sln -c Debug --no-incremental` | 0 | 0 Fehler |
| DoD Build Release | `dotnet build VideoPlayer.sln -c Release --no-incremental` | 0 | 0 Fehler |
| DoD volle Suite | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` (Debug) | **1** | 3001/3011 bestanden, 8 fehlgeschlagen, 2 übersprungen, siehe Abweichung 1 |
| Tool-Tests | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release` | 0 | 6/6 |

Abweichungen der Prüfumgebung von der CI: Windows statt Linux, Playwright ohne `--with-deps`, ReportGenerator über `--tool-path` statt `-g`, Publish-Ziel im Scratchpad und `-p:Version=0.0.0-acceptance` statt des Release-Werts.

### Wiederholungen instabiler Tests (je einzeln, 3×)

- `TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay` (OsInterface, Release; einer der drei bekannt instabilen Tests): 3/3 bestanden.
- `PlaylistPlaybackE2ETests.PlaylistSkipCollectionEntriesE2ETest` (OsInterface, Release; **nicht** unter den drei bekannt instabilen Tests, Timeout beim Warten auf `#playlist-detail-selected-entry`): 3/3 bestanden. Er lief parallel zu einer Gegenprobe mit dem 10er-SDK, also unter zusätzlicher Last.
- `LiveTvE2ETests.LiveTv_ViaNavMenu_ShowsPlayerAndProgram` (volle Suite, Debug; Timeout bei `#live-tv-next`): 3/3 bestanden.
- Die 7 Tests aus Abweichung 1 sind keine Flackerer, siehe dort.

Kein Test wurde deaktiviert oder abgeschwächt.

### Sonstige Beobachtungen

- README und Installationsleitfaden nennen „11.0.101 oder neuer“. Mit `rollForward: latestFeature` wird aber nur ein 11.0.x-SDK ab 11.0.101 akzeptiert, ein späteres 12er-SDK nicht. Die Release Notes formulieren das korrekt („pins the SDK to the 11.0 line“). Das ist eine kleine Ungenauigkeit und keine Abweichung.
- Im Reparaturpfad von `release.yml` (`upload-existing`) werden ältere Tags ohne `global.json` gebaut. Dort wählt der Host das höchste installierte SDK, also ebenfalls 11.0.x. Auch dieser Pfad baut damit nicht mit einem 10er-SDK.
- Hinweis für Schritt 2: Die Advisories führen die 11er-Pakete in Version `11.0.0` als verwundbar, behoben erst ab `11.0.1`. Der Projekttitel „10.0.15 → 11.0.0“ reicht deshalb nicht aus, um Gate 2 grün zu bekommen. Das Handover nennt 11.0.1 bereits richtig. Die ausgelieferte Laufzeit 10.0.16 liegt außerhalb der verwundbaren Laufzeit-Bereiche (< 10.0.16).
- `steps.md` führt Schritt 1 weiterhin als „In Arbeit“, `handover.md` als „fertig“. Das passt, solange die Abnahme offen ist.
- Untracked Dateien unter `docs/features/…-schritt-1-sdk-festlegen/` und `.claude/` stammen nicht vom Prüfer. Sie wurden nicht verändert (AGENTS.md §8). Alle Prüfläufe fanden in Klonen im Scratchpad statt, das Arbeitsverzeichnis des Repositorys blieb bis auf diesen Bericht unverändert.
