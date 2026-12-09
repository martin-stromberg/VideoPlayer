# CI-Workflows: `dotnet test`, TRX und Coverage

Stand der Befundaufnahme: GitHub Actions auf `ubuntu-latest`; `.NET 10` wird in den relevanten Jobs mit `actions/setup-dotnet@v6` und `dotnet-version: '10.0.x'` installiert. Die Workflows verwenden einzeilige `run:`-Kommandos. `VideoWebPlayer.Tests` wird jeweils zuerst in Release gebaut; `dotnet test` läuft danach mit `--no-build -c Release`.

## `pr-staging-ci.yml`

### Blockierender regulärer Lane

Schritt „Run regular tests“, `.github/workflows/pr-staging-ci.yml` Zeilen 136–144:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"
```

Eigenschaften:

- blockierender Teil des Jobs `build-and-test`
- VSTest-Filter schließt `E2E` und `OsInterface` aus
- Coverage über `--collect:"XPlat Code Coverage"`
- TRX-Datei: `test-results.trx`
- zusätzlich normaler Konsolenlogger

Nach dem Testlauf:

- ReportGenerator 5.5.11 liest `VideoWebPlayer.Tests/TestResults/**/coverage.cobertura.xml` und erzeugt `coverage-report/Summary.txt` (Zeilen 148–151).
- Ein Coverage-Gate erzwingt mindestens 70% Line Coverage (Zeilen 153–171).
- Artifacts:
  - `coverage-report-pr`: Verzeichnis `coverage-report/`, 14 Tage (Zeilen 173–180)
  - `test-results-pr`: `VideoWebPlayer.Tests/TestResults/*.trx`, 14 Tage (Zeilen 182–186)

### Best-effort OS-Interface-Lane

Der Job `os-interface-tests` ist mit `continue-on-error: true` nicht blockierend (Zeilen 187–201). Er installiert vor dem Testlauf Browser über:

```bash
pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
```

Schritt „Run OS interface tests“, Zeile 219:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"
```

Danach:

- Bei einem Fehlschlag des Testschritts läuft `scripts/Retry-FlakyTests.ps1` mit `-TestProject VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, `-PrimaryTrx VideoWebPlayer.Tests/TestResults/test-results-os-interface.trx` und `-Configuration Release` (Zeilen 221–229).
- Immer danach läuft `scripts/Analyze-FlakyTestResults.ps1 -Path VideoWebPlayer.Tests/TestResults` (Zeilen 231–237).
- Artifact `test-results-os-interface-pr`: `VideoWebPlayer.Tests/TestResults/test-results-os-interface*.trx`, 14 Tage; der Glob nimmt auch die Retry-TRX `test-results-os-interface-flaky-retry.trx` mit (Zeilen 239–245).

## `staging-ci.yml`

Die Testlanes sind funktional dieselben wie in `pr-staging-ci.yml`, nur mit anderen Artifactnamen.

### Blockierender regulärer Lane

Schritt „Run regular tests“, `.github/workflows/staging-ci.yml` Zeilen 115–123:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"
```

Nach dem Testlauf werden ReportGenerator und das 70%-Coverage-Gate ausgeführt (Zeilen 125–148). Artifacts:

- `coverage-report-staging`: `coverage-report/`, 14 Tage (Zeilen 150–157)
- `test-results-staging`: `VideoWebPlayer.Tests/TestResults/*.trx`, 14 Tage (Zeilen 159–163)

### Best-effort OS-Interface-Lane

Der Job `os-interface-tests` ist best-effort (`continue-on-error: true`, Zeilen 164–178). Browserinstallation, Zeile 193:

```bash
pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
```

Testbefehl, Zeile 196:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"
```

Danach laufen `Retry-FlakyTests.ps1` bei Fehlschlag und `Analyze-FlakyTestResults.ps1` immer (Zeilen 198–214). Artifact `test-results-os-interface-staging`: `VideoWebPlayer.Tests/TestResults/test-results-os-interface*.trx`, 14 Tage (Zeilen 216–222).

## `release.yml`

Das Release-Gate baut das Testprojekt nur, wenn ein neues Release erzeugt wird. Schritt „Release gate - deterministic test suite“, `.github/workflows/release.yml` Zeilen 100–116:

```bash
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=OsInterface" --logger "trx;LogFileName=final-test-results.trx" --logger "console;verbosity=normal"
```

Eigenschaften:

- hartes Gate bei Release-Erzeugung (`if: steps.version.outputs.released == 'true' && steps.version.outputs.release_action == 'create'`, Zeile 115)
- kein `continue-on-error`
- kein Coverage-Collector
- Filter `Category!=OsInterface` statt des regulären Doppelausschlusses `Category!=E2E&Category!=OsInterface`; der Kommentar begründet das mit `E2E ⊆ OsInterface`, erzwungen durch `FlakyConventionTests` (Zeilen 106–114)
- keine Playwright-Installation im Release-Job, weil die Browser-E2E-Tests durch den OsInterface-Ausschluss nicht laufen sollen

Artifact, Zeilen 118–126:

- Name: `test-results-release`
- Pfad: `VideoWebPlayer.Tests/TestResults/*.trx`
- Aufbewahrung: 14 Tage

## TRX-/Coverage-Konventionen in CI

- Die Haupt-TRX heißt `test-results.trx`, die OS-TRX `test-results-os-interface.trx`, die Release-TRX `final-test-results.trx`.
- Flaky-Retry erzeugt nach aktuellem Skriptstand eine eigene TRX neben der OS-TRX; Uploads adressieren sie über den Präfix-Glob `test-results-os-interface*.trx`.
- Reguläre Lanes laden alle `*.trx` im `TestResults`-Wurzelverzeichnis hoch.
- Coverage liegt als `coverage.cobertura.xml` in GUID-Unterverzeichnissen unterhalb von `VideoWebPlayer.Tests/TestResults` und wird über `**/coverage.cobertura.xml` gefunden.
- TRX-Auswertung und Retry sind VSTest-TRX-basiert; Details in [skripte.md](skripte.md).

## Runner-Beobachtung

Die Testbinärdateien sind ausführbare xunit.v3/MTP-v1-Testanwendungen (`OutputType=Exe`, `IsTestingPlatformApplication=true`), die aufgezeichneten `dotnet-test`-Läufe starten aber über den xUnit.net VSTest Adapter 3.1.5. Es gibt keine Workflow-Variable oder Projekteinstellung, die bewusst zwischen VSTest und MTP umschaltet; `TestingPlatformDotnetTestSupport` evaluiert auf `False`. Alle CI-Aufrufe verwenden die VSTest-typischen Optionen `--filter`, `--collect` und `--logger trx` in einem einzigen `dotnet-test`-Aufruf.

Siehe außerdem [querschnitt.md](querschnitt.md) für alle Aufrufstellen des projektweiten `dotnet-test`-Musters.
