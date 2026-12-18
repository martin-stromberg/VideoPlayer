# CI-Workflows, Publish, README und Release Notes

Stand Ausgangszustand. CI-Läufe werden durch Schritt-Branches nicht ausgelöst (Anforderung); die Angaben dienen der Anpassung in Schritt 2 und dem lokalen CI-äquivalenten Lauf.

## SDK-Pinning in den Workflows

Alle Workflows und die Composite Action installieren bereits `11.0.x` zum Bauen und `10.0.x` als Laufzeitträger (Schritt 1, Übergang):

| Datei | Zeile (dotnet-version) | Jobs / Schritte |
|-------|------------------------|-----------------|
| `.github/workflows/pr-staging-ci.yml` | 81–83, 135–137, 220–222 | `static-checks`, `build-and-test`, `os-interface-tests` |
| `.github/workflows/staging-ci.yml` | 75–77, 115–117, 197–199 | `static-checks`, `build-and-test`, `os-interface-tests` |
| `.github/workflows/release.yml` | 42–44 | `release` (Release-Gate, Build-and-Package) |
| `.github/workflows/security-scan.yml` | 35–37 | `security-scan` |
| `.github/actions/build-and-package/action.yml` | 24–29 | Composite Action für Publish |

Die Kommentare an diesen Stellen sagen: „Remove together with the TFM switch“. Beim TFM-Wechsel ist `10.0.x` damit zu entfernen.

## Harte Pfade auf `net10.0`

| Datei | Zeile | Inhalt |
|-------|-------|--------|
| `.github/workflows/staging-ci.yml` | 208 | `pwsh VideoWebPlayer.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium` |
| `.github/workflows/pr-staging-ci.yml` | 231 | gleicher Befehl mit `net10.0` |

Diese Pfade müssen auf den neuen Ausgabepfad `net11.0` umgestellt werden, damit der Playwright-Installer gefunden wird (Anforderung, offene Frage 8).

## Jobs (PR nach staging: `pr-staging-ci.yml`)

- `detect-backmerge` (Zeile 22)
- `static-checks` (Zeile 62, Name „static checks“): Format (`dotnet format … --verify-no-changes`, Zeile 88), Sicherheitsscan (Zeile 95, Composite Action `security-scan`), statische Analyse (Zeile 102; Debug-Build mit `-p:TreatWarningsAsErrors=true`, Zeile 96)
- `build-and-test` (Zeile 119, Name „build & test“): Testbau `-c Release -p:NoWarn=NU1903` (Zeile 142), reguläre Tests mit `Category!=E2E&Category!=OsInterface` und Abdeckung (Zeile 145), Abdeckungsbericht über `dotnet-reportgenerator-globaltool 5.5.11` (Zeile 156), Schwellenprüfung 70 % (Zeile 162), Upload
- `os-interface-tests` (Zeile 197): Browserinstallation (Zeile 230), `Category=OsInterface`-Lauf (Zeile 233), Wiederholung flakiger Tests (`scripts/Retry-FlakyTests.ps1`, Zeile 236), Analyse (`scripts/Analyze-FlakyTestResults.ps1`, Zeile 245)
- `no-pending-backmerge` (Zeile 261), `back-merge-skip` (Zeile 286)

Der `staging-ci.yml`-Push-Pfad hat dieselben Jobs (`static-checks` Zeile 59, `build-and-test` Zeile 99, `os-interface-tests` Zeile 174) plus `version` (Zeile 238) und Node-Schritte für die Versionsermittlung.

## Release-Workflow und Publish

- `release.yml`: Schritte „Release gate - deterministic test suite“ (Zeile 106, Test-Build), „Build and package“ (Zeile 131, ruft die Composite Action auf), GitHub-Release-Schritte (Zeilen 138–169).
- Composite Action `.github/actions/build-and-package/action.yml`:
  - `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o publish/win-x64 -p:Version=… -p:NoWarn=NU1903` (Zeile 34)
  - `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r linux-x64 --self-contained true -o publish/linux-x64 -p:Version=… -p:NoWarn=NU1903` (Zeile 38)
- Die Publish-Befehle enthalten keinen hart codierten TFM-Pfad. Die Ausgabe (`publish/…`) enthält im Verzeichnis `artifacts/ci-local/publish/linux-x64/` ältere Laufzeitmetadaten mit `net10.0` (aus früheren lokalen Läufen; nicht Teil dieses Repositorys, ignoriert durch `artifacts/`).
- Release-Gate im Workflow nutzt den deterministischen Lauf (ohne `OsInterface`), kein Browser.

## Security-Scan

`.github/workflows/security-scan.yml` und die Composite Action `security-scan` führen `dotnet list <solution> package --vulnerable --include-transitive` aus. Ergebnis im Ausgangszustand: keine anfälligen Pakete.

## Abdeckungsbericht

- Werkzeug: `dotnet-reportgenerator-globaltool` in Version `5.5.11` (Installation `dotnet tool install -g`). Lokal ist es als globales Tool vorhanden. Laufzeitabhängigkeit auf .NET 10 ist nach Anforderung auf .NET 11 umzustellen; die Pakete des Tools selbst sind in dieser Bestandsaufnahme nicht geprüft.
- Eingabe: `VideoWebPlayer.Tests/TestResults/**/coverage.cobertura.xml`; Ausgabe `coverage-report/Summary.txt`.
- Ausgangszustand: Zeilenabdeckung 94,39 % im regulären Lauf (siehe [tests.md](tests.md)).

## Entwicklerlauf (Befehle aus der Dokumentation)

`README.md` (Zeilen 61–63, 118–121) und `docs/GUIDE_Installation.md` (Zeile 215 ff.):

- `dotnet restore VideoPlayer.sln`, `dotnet build VideoPlayer.sln`, `dotnet run --project VideoWebPlayer/VideoWebPlayer.csproj`
- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`
- `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`
- `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --filter ApiDocumentationContractTests` (Zeile 222 der Installationsanleitung)

## README.md

- Badge Zeile 7: `[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)` → auf .NET 11 umzustellen.
- Zeile 56: Voraussetzungen nennen das .NET 11 SDK (≥ 11.0.101) und übergangsweise die .NET-10-Laufzeit, „weil Tests, Hook-Werkzeuge und Anwendung noch auf `net10.0` zielen“. Dieser Satz ist nach dem TFM-Wechsel anzupassen.

## Release Notes (`docs/RELEASE_NOTES.md`)

- Abschnitt „Important Notes Before Update“ (Zeile 3 ff.) beschreibt Schritt 1 (SDK-Wechsel, Hot-Reload-Korrektur, Sicherheits-Bump auf `10.0.16`).
- Abschnitt „Wichtige Hinweise vor dem Update“ (Zeile 184) auf Deutsch in gleicher Struktur.
- Schritt 2 (TFM `net11.0`, Paketlinie `11.0.x`) ist noch nicht eingetragen; die Anforderung verlangt einen Eintrag.

## Weitere Befunde

- `docs/features.md` (Verweis der Übersetzungsanleitung) existiert nicht.
- `.github/workflows/review-*.yml` und `verify-pr-source.yml` enthalten keine .NET-Versionsangaben (nicht geprüft im Detail; per Suche nach `net10`/`10.0.` nicht gefunden).
