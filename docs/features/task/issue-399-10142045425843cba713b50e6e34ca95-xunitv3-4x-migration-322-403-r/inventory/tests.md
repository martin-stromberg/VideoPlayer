# Tests: Ausgangszustand und bestehende Testinfrastruktur

## Test-Ausgangszustand vor der Umsetzung

- Zeitpunkt der Testläufe: 2026-12-09 05:52:55 bis 06:03:13 (+01:00); Skriptprüfungen gegen die OS-TRX um 06:02:35 bis 06:02:38 (+01:00), zeitlich parallel zum bereits gestarteten Release-Gate-Lauf
- Branch: `task/issue-399-10142045425843cba713b50e6e34ca95-xunitv3-4x-migration-322-403-r`
- Commit-ID des getesteten Quellstands: `e13c1560f08c81aa684cd9118bf76c70996b24ef`
- Uncommittete Änderungen im getesteten Stand: keine Produktiv-/Testcodeänderungen; zu Beginn nur die untracked Aufgabendateien `issue.md` und `todo.md`, während der Läufe zusätzlich die hier abgelegten Inventory-Nachweise unter `docs/features/task/issue-399-10142045425843cba713b50e6e34ca95-xunitv3-4x-migration-322-403-r/`
- Arbeitsverzeichnis aller Läufe: Repository-Stamm `D:\Repositories\softwareschmiede\10142045-4258-43cb-a713-b50e6e34ca95`
- Testumgebung: Windows auf `DESKTOP-CM8OBSG`, Benutzer `Martin`; lokal installierte Playwright-Browser (u. a. `chromium-1255`), ffmpeg 9.0.2; keine CI-Umgebung
- Runtime/SDK: lokale SDK-Auswahl .NET SDK 11.0.101 wegen fehlender `global.json`; installiert außerdem SDK 10.0.404; Testruntime laut xunit-Log .NET 10.0.16; CI verwendet SDK 10.0.x
- Ermittelte Testsuiten und Quellen der Testbefehle: `VideoWebPlayer.Tests` mit drei CI-Lanes aus `.github/workflows/pr-staging-ci.yml`, `.github/workflows/staging-ci.yml`, `.github/workflows/release.yml`; `tools/MarkdownLinkCheck.Tests` aus `README.md`/`docs/INDEX.md`; Skriptbefehle aus `scripts/` bzw. `docs/help/stabilitaet/os-interface-tests.md`

Alle Testnachweise liegen unter `test-results/` (`test-results/`). Maschinell zusammengefasst sind Discovery- und Laufzahlen in `test-results/baseline-summary.json` (`test-results/baseline-summary.json`). Die gespeicherten Nachweise enthalten keine Zugangsdaten oder sonstigen Geheimnisse; sie enthalten lokale Maschinen-/Benutzerpfade als normale Testausgabe.

## Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen / nicht ausgeführt | Nachweis |
|---|---|---|---:|---:|---:|---:|---|
| regulärer Lane | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"` | Repository-Stamm | 0 | 2578 | 0 | 0 | `Log` (`test-results/test-regular-release.log`), `TRX` (`test-results/trx-regular/test-results.trx`) |
| OS-Interface-Lane | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"` | Repository-Stamm | 0 | 431 | 0 | 2 | `Log` (`test-results/test-osinterface-release.log`), `TRX` (`test-results/trx-osinterface/test-results-os-interface.trx`) |
| Release-Gate-Lane | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=OsInterface" --logger "trx;LogFileName=final-test-results.trx" --logger "console;verbosity=normal"` | Repository-Stamm | 0 | 2578 | 0 | 0 | `Log` (`test-results/test-releasegate-release.log`), `TRX` (`test-results/trx-releasegate/final-test-results.trx`) |
| MarkdownLinkCheck | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release --no-build --logger "console;verbosity=normal"` | Repository-Stamm | 0 | 6 | 0 | 0 | `Log` (`test-results/test-markdownlinkcheck-release.log`), `Exitcode` (`test-results/test-markdownlinkcheck-release.exitcode`) |
| Flaky-Retry-Skript | `scripts/Retry-FlakyTests.ps1 -TestProject VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -PrimaryTrx <inventory>/test-results/trx-osinterface/test-results-os-interface.trx -Configuration Release` | Repository-Stamm | 0 | nicht anwendbar, kein Testlauf ausgelöst | 0 | nicht anwendbar | `Log` (`test-results/retry-flaky-success-trx.log`), `Exitcode` (`test-results/retry-flaky-success-trx.exitcode`) |
| Flaky-Analyzer | `scripts/Analyze-FlakyTestResults.ps1 -Path <inventory>/test-results/trx-osinterface` | Repository-Stamm | 0 | 431 ausgewertet/stabil | 0 | 2 Nichtausführungen werden nicht als Beobachtung gezählt | `Log` (`test-results/analyze-flaky-os-trx.log`), `Exitcode` (`test-results/analyze-flaky-os-trx.exitcode`) |

## Nachgewiesene bestehende Testfehler

Es wurden **keine bestehenden Testfehler** nachgewiesen: In allen ausgeführten Baseline-Läufen war die Anzahl fehlgeschlagener Tests 0. Ein späterer Erfolg verdeckt hier keinen früheren Fehlschlag; es gab in dieser Inventur keinen fehlgeschlagenen Erstlauf.

## Testlücken und Ausführungsprobleme

- Zwei Tests der OS-Lane wurden nicht ausgeführt und stehen in TRX als `NotExecuted`: `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` (Windows-Skip über `Assert.SkipWhen`) und `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` (bewusster `[Fact(Skip = "...")]` wegen dokumentiertem HTTP-500-Bestandsbefund).
- Es wurde kein vollständig ungefilterter Einzellauf durchgeführt, weil die projektüblichen CI-Befehle lane-getrennt sind. Die drei relevanten Lanes wurden stattdessen exakt nachgestellt.
- Es wurde kein Linux-Lauf durchgeführt; lokale Ergebnisse stammen von Windows, die CI läuft auf Ubuntu.
- Build-, Setup- und Infrastrukturfehler traten nicht auf. Der Release-Build hatte 0 Fehler und 139 Bestandswarnungen.

## Build- und Restore-Basis

| Prüfung | Befehl | Ergebnis | Nachweis |
|---|---|---|---|
| Restore | `dotnet restore VideoPlayer.sln` | Exitcode 0 | `test-results/baseline-restore.log` (`test-results/baseline-restore.log`), `test-results/baseline-restore.exitcode` (`test-results/baseline-restore.exitcode`) |
| Release-Build | `dotnet build VideoPlayer.sln -c Release --no-restore` | Exitcode 0, **0 Fehler, 139 Warnungen**, Dauer ca. 21,67 s | `test-results/baseline-build-release.log` (`test-results/baseline-build-release.log`), `test-results/baseline-build-release.exitcode` (`test-results/baseline-build-release.exitcode`) |

Die 139 Warnungen sind vorhandene Bestandswarnungen, u. a. nullable/CS86xx, BL0008 in den ASP.NET-Core-Identity-Seiten und weitere bereits im Workflow-Kommentar genannte Kategorien. Sie wurden nicht verändert.

## Test-Discovery-Baseline

`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release --no-build --list-tests --filter ...` wurde für die relevanten Filter ausgeführt. Alle Discovery-Aufrufe endeten mit Exitcode 0.

| Filter | gezählte List-Test-Zeilen | eindeutige Anzeigenamen | Nachweis |
|---|---:|---:|---|
| kein Filter / alle | 2830 | 2827 | `test-results/list-tests-all.log` (`test-results/list-tests-all.log`), `test-results/list-tests-all.exitcode` (`test-results/list-tests-all.exitcode`) |
| `Category!=E2E&Category!=OsInterface` | 2397 | 2394 | `test-results/list-tests-regular.log` (`test-results/list-tests-regular.log`), `test-results/list-tests-regular.exitcode` (`test-results/list-tests-regular.exitcode`) |
| `Category=OsInterface` | 433 | 433 | `test-results/list-tests-osinterface.log` (`test-results/list-tests-osinterface.log`), `test-results/list-tests-osinterface.exitcode` (`test-results/list-tests-osinterface.exitcode`) |
| `Category!=OsInterface` | 2397 | 2394 | `test-results/list-tests-releasegate.log` (`test-results/list-tests-releasegate.log`), `test-results/list-tests-releasegate.exitcode` (`test-results/list-tests-releasegate.exitcode`) |
| `Category=Flaky` | 1 | 1 | `test-results/list-tests-flaky.log` (`test-results/list-tests-flaky.log`), `test-results/list-tests-flaky.exitcode` (`test-results/list-tests-flaky.exitcode`) |

Wichtig: Die List-Test-Zeilen der regulären/Releasegate-Discovery sind nicht identisch mit den später ausgeführten TRX-Ergebniszeilen. Das ist selbst ein Inventarbefund: Textbasierte Discovery-Zählung und Lauf-/TRX-Zählung sind keine austauschbare Quelle. Insbesondere `Retry-FlakyTests.ps1` verwendet die List-Ausgabe nur zur Ermittlung der Flaky-Methodenmenge, nicht zur Zählung ausgeführter Datenzeilen.

## Durchgeführte Testläufe

### 1. Regulärer Lane (CI-Form)

Befehl:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"
```

Ergebnis:

| Kennzahl | Wert |
|---|---:|
| Exitcode | 0 |
| TRX-Resultate | 2578 |
| Passed | 2578 |
| Failed | 0 |
| NotExecuted/Skipped in TRX | 0 |
| Konsolen-Gesamtzeit | 1,2213 Minuten |
| TRX-Zeitfenster | 2026-12-09 05:52:55,465 bis 05:54:08,747 (+01:00) |

Nachweise:

- Konsole: `test-results/test-regular-release.log` (`test-results/test-regular-release.log`), Exitcode: `test-results/test-regular-release.exitcode` (`test-results/test-regular-release.exitcode`)
- TRX: `test-results/trx-regular/test-results.trx` (`test-results/trx-regular/test-results.trx`)
- Coverage: `test-results/trx-regular/d0677f86-d047-4286-8ba3-78d2c068a4f6/coverage.cobertura.xml` (`test-results/trx-regular/d0677f86-d047-4286-8ba3-78d2c068a4f6/coverage.cobertura.xml`)

Coverage aus `coverage.cobertura.xml`:

| Kennzahl | Wert |
|---|---:|
| `line-rate` | 0.9439 (94,39 %) |
| `branch-rate` | 0.5647 (56,47 %) |
| `lines-covered` / `lines-valid` | 167609 / 177561 |

Die CI verwendet nur Line Coverage mit Schwelle 70 %. Die lokale Baseline liegt deutlich darüber.

### 2. OS-Interface-Lane (CI-Form)

Befehl:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"
```

Ergebnis:

| Kennzahl | Wert |
|---|---:|
| Exitcode | 0 |
| TRX-Resultate | 433 |
| Passed | 431 |
| Failed | 0 |
| NotExecuted/Skipped in TRX | 2 |
| Konsolen-Gesamtzeit | 6,4666 Minuten |
| TRX-Zeitfenster | 2026-12-09 05:54:09,849 bis 06:00:37,849 (+01:00) |

Nachweise:

- Konsole: `test-results/test-osinterface-release.log` (`test-results/test-osinterface-release.log`), Exitcode: `test-results/test-osinterface-release.exitcode` (`test-results/test-osinterface-release.exitcode`)
- TRX: `test-results/trx-osinterface/test-results-os-interface.trx` (`test-results/trx-osinterface/test-results-os-interface.trx`)

Die zwei `NotExecuted`-Ergebnisse:

1. `VideoWebPlayer.Tests.Services.FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` — erwarteter Windows-Skip über `Assert.SkipWhen(OperatingSystem.IsWindows(), ...)`.
2. `VideoWebPlayer.Tests.DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` — bewusst dokumentierter `[Fact(Skip = "...")]` wegen bekanntem HTTP-500-Befund bei Film ohne Sammlung.

Im Konsolenlog erscheinen mehrere `TempDirectoryCleanup`-Meldungen zu gesperrten temporären `.db`-Dateien. Sie verhindern keinen bestandenen Test und der Gesamtlauf ist erfolgreich; sie bestätigen aber die OS-/Dateisystem-Abhängigkeit dieser Lane.

### 3. Release-Gate-Lane (CI-Form)

Befehl:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=OsInterface" --logger "trx;LogFileName=final-test-results.trx" --logger "console;verbosity=normal"
```

Ergebnis:

| Kennzahl | Wert |
|---|---:|
| Exitcode | 0 |
| TRX-Resultate | 2578 |
| Passed | 2578 |
| Failed | 0 |
| NotExecuted/Skipped in TRX | 0 |
| Konsolen-Gesamtzeit | 52,3848 Sekunden |
| TRX-Zeitfenster | 2026-12-09 06:02:21,058 bis 06:03:13,450 (+01:00) |

Nachweise:

- Konsole: `test-results/test-releasegate-release.log` (`test-results/test-releasegate-release.log`), Exitcode: `test-results/test-releasegate-release.exitcode` (`test-results/test-releasegate-release.exitcode`)
- TRX: `test-results/trx-releasegate/final-test-results.trx` (`test-results/trx-releasegate/final-test-results.trx`)

Die Resultatzahl ist identisch mit dem regulären Lane, obwohl der Filter nur `OsInterface` ausschließt. Das passt zur Konvention `E2E ⊆ OsInterface`: Es gibt keine E2E-Tests ohne OsInterface. Es ist dennoch ein eigenes CI-Muster, weil der Filtertext und der TRX-Dateiname abweichen und kein Coverage-Collector aktiv ist.

### 4. MarkdownLinkCheck-Tests

Befehl:

```bash
dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj -c Release --no-build --logger "console;verbosity=normal"
```

Ergebnis: Exitcode 0, **6/6 bestanden**, Gesamtzeit 0,9368 Sekunden. Nachweise: `test-results/test-markdownlinkcheck-release.log` (`test-results/test-markdownlinkcheck-release.log`), `test-results/test-markdownlinkcheck-release.exitcode` (`test-results/test-markdownlinkcheck-release.exitcode`).

## Skript-Verifikation auf der Baseline

| Prüfung | Ergebnis | Nachweis |
|---|---|---|
| `Retry-FlakyTests.ps1` gegen die erfolgreiche OS-TRX | Exitcode 0; „Keine Flaky-Fehlschlaege: Der Primaerlauf hat keine fehlgeschlagenen Tests.“; kein Retry-Lauf nötig | `test-results/retry-flaky-success-trx.log` (`test-results/retry-flaky-success-trx.log`), `test-results/retry-flaky-success-trx.exitcode` (`test-results/retry-flaky-success-trx.exitcode`) |
| `Analyze-FlakyTestResults.ps1` über der OS-TRX | Exitcode 0; 431 Tests ausgewertet, 0 Quarantäne-Kandidaten, 0 beobachten, 431 stabil; 1 Flaky-markierter Test, 0 Re-Entry-Kandidaten | `test-results/analyze-flaky-os-trx.log` (`test-results/analyze-flaky-os-trx.log`), `test-results/analyze-flaky-os-trx.exitcode` (`test-results/analyze-flaky-os-trx.exitcode`) |

## Beobachtungen zu TRX und Coverage

- Alle drei TRX-Dateien verwenden den VSTest-Namespace `http://microsoft.com/schemas/VisualStudio/TeamTest/2010` und enthalten `UnitTestResult`-Knoten mit `testName`/`outcome`.
- Die TestMethoden verweisen auf `adapterTypeName="executor://xunit/VsTestRunner3/netcore/"` und damit direkt auf den xunit-VSTest-Adapter.
- Coverage entsteht nur im regulären Lane mit `--collect:"XPlat Code Coverage"` als Cobertura-XML in einem GUID-Unterordner des TRX-Ergebnisverzeichnisses.
- In der lokalen Baseline erzeugt dieselbe Kommandozeile also genau die Dateiforme, die CI-Uploads und Skripte erwarten.

## Nicht durchgeführte Läufe

- Kein vollständig ungefilterter Windows-Lauf als einzelner `dotnet test`-Aufruf: Die geforderten drei CI-Lanes wurden stattdessen exakt nachgestellt. Die Summe der regulären und OS-Lane überschneidet sich konventionsgemäß nicht.
- Kein paralleler Vergleichslauf mit xunit 4.x oder MTP v2: Das wäre bereits eine Implementierungs-/Evaluierungsänderung und war nicht Teil dieser Bestandsaufnahme.
- Kein Linux-Lauf: Die CI läuft auf Ubuntu, die lokale Bestandsaufnahme lief unter Windows. Die zwei bekannten Skip-/Plattformunterschiede sind oben dokumentiert.

## Testklassen

Für diese Anforderung sind vor allem die infrastrukturbezogenen Testklassen relevant, nicht alle 445 Testdateien im Einzelnen.

### `FlakyConventionTests`

- `FlakyMarkedTests_AlwaysCarryOsInterface` — prüft, dass jede Methode/Klasse mit `Category=Flaky` zusätzlich `Category=OsInterface` trägt.
- `E2eMarkedTests_AlwaysCarryOsInterface` — prüft, dass jede Methode/Klasse mit `Category=E2E` zusätzlich `Category=OsInterface` trägt.

### `TempDirectoryCleanupTests`

- Enthält OS-nahe Tests der Cleanup-Hilfsinfrastruktur; darunter `DeleteBestEffort_KillsRegisteredProcessTree` als einzige Verwendung von `[OsInterfaceFact]`.

### `MarkdownLinkCheckerTests`

- `ExistingRelativeLinkPasses` — gültiger relativer Markdown-Link wird akzeptiert.
- `FragmentIsChecked` — Fragmentziele werden geprüft.
- `NodeModulesIsIgnored` — `node_modules` wird ignoriert.
- `MissingFileFailsWithLine` — fehlende Datei erzeugt Fehler mit Zeilenbezug.
- `ExternalLinksAreSkipped` — externe Links werden nicht lokal geprüft.
- `CasingMismatchFailsEvenOnWindows` — abweichende Groß-/Kleinschreibung schlägt auch unter Windows fehl.

## Hilfsmethoden und Attribute

### `TestCategories`

- `E2E` — zentraler Kategorienname für Browser-/Server-E2E-Tests.
- `OsInterface` — zentraler Kategorienname für OS-Schnittstellentests.
- `Flaky` — zentraler Kategorienname für retry-berechtigte flaky Tests.

### `OsInterfaceAttribute`

- `GetTraits()` — liefert `Category=OsInterface` für Klassen oder Methoden.

### `OsInterfaceFactAttribute`

- Konstruktor — leitet `CallerFilePath`/`CallerLineNumber` an `FactAttribute` weiter.
- `GetTraits()` — liefert `Category=OsInterface`.

### `OsInterfaceTheoryAttribute`

- Konstruktor — leitet `CallerFilePath`/`CallerLineNumber` an `TheoryAttribute` weiter.
- `GetTraits()` — liefert `Category=OsInterface`; derzeit keine Verwendung.

### `FlakyAttribute`

- `GetTraits()` — liefert `Category=Flaky`; derzeit eine Verwendung.

### `MediaSourceClassifierCollection`

- CollectionDefinition mit `DisableParallelization=true`; verhindert Parallelisierung der zugehörigen Tests.
