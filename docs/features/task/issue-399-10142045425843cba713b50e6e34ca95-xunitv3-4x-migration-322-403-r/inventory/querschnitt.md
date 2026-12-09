# Querschnitt: Alle aktiven `dotnet-test`-Aufrufmuster

Diese Datei listet die projektweite Konvention bzw. alle aktiven Verwendungsstellen des `dotnet-test`-Musters. Historische Aufgabendokumente unter `docs/features/task/*-tasks.md` und alte Projekt-Inventare wurden nicht als operative Aufrufstellen gewertet; sie enthalten viele Protokollzitate früherer Läufe.

## Ausführbare Aufrufe in CI und Skripten

| Datei:Zeile | Kontext | Aufrufmuster | VSTest-/TRX-/Coverage-Bindung |
|---|---|---|---|
| `.github/workflows/pr-staging-ci.yml:144` | blockierender regulärer Lane | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"` | Filter, Coverage, TRX |
| `.github/workflows/pr-staging-ci.yml:219` | best-effort OS-Lane | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"` | Filter, TRX |
| `.github/workflows/staging-ci.yml:123` | blockierender regulärer Lane | wie PR-CI Zeile 144 | Filter, Coverage, TRX |
| `.github/workflows/staging-ci.yml:196` | best-effort OS-Lane | wie PR-CI Zeile 219 | Filter, TRX |
| `.github/workflows/release.yml:116` | Release-Gate | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=OsInterface" --logger "trx;LogFileName=final-test-results.trx" --logger "console;verbosity=normal"` | Filter, TRX |
| `scripts/lib/TestDiscovery.ps1:23` | Flaky-Discovery | `dotnet test $ProjectPath -c $Configuration --no-build --list-tests --filter "Category=Flaky"` | Filter und textbasierte `--list-tests`-Ausgabe |
| `scripts/Retry-FlakyTests.ps1:94-98` | einmaliger Flaky-Re-Run | `dotnet test $TestProject -c $Configuration --no-build --filter "(Category=Flaky)&($nameFilter)" --logger "trx;LogFileName=$RetryTrxFileName" --results-directory $resultsDirectory --logger "console;verbosity=normal"` | Filter, TRX, Ergebnisverzeichnis |

## Aktive Dokumentationsaufrufe

| Datei:Zeile | Aufrufmuster / Zweck |
|---|---|
| `AGENTS.md:81` | DoD: volle Testsuite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün |
| `README.md:120` | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` |
| `README.md:121` | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` |
| `README.md:124` | beschreibt reguläre Lane `--filter "Category!=E2E&Category!=OsInterface"` und OS-Lane `--filter "Category=OsInterface"` |
| `docs/INDEX.md:45` | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` |
| `docs/INDEX.md:46` | `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` |
| `docs/help/projektstruktur.md:21` | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` |
| `docs/help/stabilitaet/os-interface-tests.md:78` | regulärer Lane: `-c Release --filter "Category!=E2E&Category!=OsInterface"` |
| `docs/help/stabilitaet/os-interface-tests.md:81` | OS-Lane: `-c Release --filter "Category=OsInterface"` |
| `docs/help/stabilitaet/os-interface-tests.md:84` | Flaky-Tests: `-c Release --filter "Category=Flaky"` |
| `docs/help/stabilitaet/os-interface-tests.md:87` | Übersicht: `-c Release --list-tests --filter "Category=OsInterface"` |
| `docs/help/stabilitaet/os-interface-tests.md:102` | beschreibt Flaky-Discovery per `--no-build --list-tests --filter "Category=Flaky"` |
| `docs/help/stabilitaet/os-interface-tests.md:120` | lokaler OS-Lauf mit `--logger "trx;LogFileName=test-results-os-interface.trx"` |
| `docs/help/stabilitaet/os-interface-tests.md:213` | CI-Beschreibung `dotnet test --filter "Category=OsInterface"` |
| `docs/api/seasonal-genres.md:51` | Beispiel `dotnet test ... --filter "FullyQualifiedName~SeasonalHomeServiceTests\|FullyQualifiedName~SeasonalGenresE2ETests"` |
| `docs/API.md:1172` | Beispiel `dotnet test ... --filter ApiDocumentationContractTests` |

## Musterüberblick

Aktiv verwendete Filterformen:

- Trait-Filter: `Category!=E2E&Category!=OsInterface`, `Category=OsInterface`, `Category!=OsInterface`, `Category=Flaky`
- kombinierter Trait-/Namefilter in Retry: `(Category=Flaky)&(FullyQualifiedName~... [| ...])`
- namensbasierte Doku-Filter: `FullyQualifiedName~...` und kurzer Filter `ApiDocumentationContractTests`

Aktiv verwendete Nicht-Filter-Optionen:

- `--no-build`
- `-c Release` bzw. `--configuration Release` in älteren Feature-Protokollen
- `--list-tests`
- `--collect:"XPlat Code Coverage"`
- `--logger "trx;LogFileName=..."`
- `--logger "console;verbosity=normal"`
- `--results-directory <dir>` nur im Retry-Skript

## Betroffene Testprojekte

- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`: alle Lanes, Filter, Coverage, TRX, Retry
- `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`: nur einfache ungefilterte Suite in README/INDEX und DoD-Prozessen; kein eigener CI-Lane in den drei genannten Workflows gefunden

## Abhängigkeiten außerhalb der Kommandozeile

Das Muster hängt nicht nur an den sichtbaren Optionen, sondern auch an Folgeverarbeitung:

- `coverage.cobertura.xml` wird von ReportGenerator gelesen.
- `*.trx` wird als GitHub-Artifact hochgeladen.
- `test-results-os-interface*.trx` wird von Retry/Analyzer als zusammengehörige Primär-/Retry-Gruppe interpretiert.
- `--list-tests` wird in `TestDiscovery.ps1` zeilenbasiert regulär geparst.
- Die Filterbedeutung hängt an xunit-Traits aus `[Trait]`, `[OsInterface]` und `[Flaky]` sowie an der xunit-Discovery im VSTest-Adapter.
