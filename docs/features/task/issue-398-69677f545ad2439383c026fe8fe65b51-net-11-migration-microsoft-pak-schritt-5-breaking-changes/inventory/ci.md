# CI-Bestand: PR nach `staging`

Quelle ist `.github/workflows/pr-staging-ci.yml` auf dem untersuchten Branch. Workflow läuft für Pull Requests nach `staging` bei opened/synchronize/reopened. Er erkennt reine Back-Merges (`detect-backmerge`) und überspringt dann redundante Gates. Für normale PRs sind `no-pending-backmerge`, `static-checks` und `build-and-test` Pflichtbestandteile des aggregierten `ci-gate`; `os-interface-tests` ist ausdrücklich best-effort und nicht dessen Abhängigkeit.

## Pflichtjobs und Befehle

| Job | Schritte/Fakten |
|---|---|
| `detect-backmerge` | Ubuntu, `actions/checkout@v7` mit vollständiger Historie; lädt `origin/main`, prüft Merge-Parent und Tree-Diff gegen `HEAD`. |
| `static-checks` | Checkout, `actions/setup-dotnet@v6` mit `11.0.x`, `dotnet restore VideoPlayer.sln`; Format: `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error`; Composite Security Scan `./.github/actions/security-scan` mit Solution `VideoPlayer.sln`; statische Analyse: `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414%3BBL0008"`. |
| `build-and-test` | Checkout, SDK 11, Restore; Build: `dotnet build VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-restore -c Release -p:NoWarn=NU1903`; Tests: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"`; Tool: `dotnet tool install -g dotnet-reportgenerator-globaltool --version 5.6.3`; ReportGenerator liest `VideoWebPlayer.Tests/TestResults/**/coverage.cobertura.xml` und schreibt `coverage-report/Summary.txt`; Schwelle 70% Line Coverage. TRX und Coverage werden auch bei Fehler hochgeladen. |
| `no-pending-backmerge` | `gh pr list -R <repo> --base staging --head main --state open --json number --jq 'length'`; Job scheitert, wenn ein offener Back-Merge existiert. |
| `ci-gate` | `if: always()` prüft Resultate der vier verpflichtenden Jobs und bildet einen stabilen Gesamtstatus. Bei Back-Merge ist der Gate erfolgreich, weil die eigentlichen Prüfjobs dann absichtlich übersprungen werden. |

## Best-effort OS-/E2E-Lauf

`os-interface-tests` läuft unter Ubuntu mit `continue-on-error: true`, Timeout 30 Minuten. Nach Restore und demselben Release-Testprojekt-Build installiert es Chromium über `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium`, führt `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"` aus, wiederholt bei fehlgeschlagenem Primärlauf markierte Flaky-Tests einmal über `scripts/Retry-FlakyTests.ps1` und wertet die TRX per `scripts/Analyze-FlakyTestResults.ps1 -Path VideoWebPlayer.Tests/TestResults` aus. Die Analyse läuft `always()` und liefert Report-only; beide TRX-Arten werden hochgeladen.

## Wiederverwendete Actions und Skripte

- `.github/actions/security-scan/action.yml`: Composite Action für `dotnet list <solution> package --vulnerable --include-transitive`; Ergebnis/Artifact-Upload laut Action-Konfiguration.
- `.github/actions/build-and-package/action.yml` ist in diesem PR-Workflow nicht aufgerufen und gehört zum Release-Workflow, nicht zu den PR-Pflichtjobs.
- `scripts/Retry-FlakyTests.ps1` liest Primär-TRX, entdeckt fehlgeschlagene Methoden, filtert auf `[Flaky]`-markierte und führt exakt einen gefilterten Retry aus; nur alle `Passed`-Outcomes gelten als recovered.
- `scripts/Analyze-FlakyTestResults.ps1` gruppiert Primär-/Retry-TRX, klassifiziert Flakiness und gibt Sichtbarkeitsannotationen; in der Workflowverwendung bleibt es best-effort.

Lokal nachstellbare Runner-unabhängige Kommandos liegen in den Zeilen des Workflows oben. `gh`-Abfrage und Browser-Installation hängen von externer GitHub-/Runner-Umgebung ab; dieser Inventarbeleg führt diese Läufe nicht aus. Der volle lokale Debug-Ausgangslauf ist gesondert in [tests.md](tests.md) dokumentiert. Schritt-4-Projektbericht enthält bereits Ausführungsergebnisse der dortigen CI-Pflichtläufe; dieser Abschnitt wiederholt deren Resultate nicht.
