# Dokumentations-, Release-Notes- und Bestandswissen-Konventionen

## Release-Notes-Konvention

`docs/RELEASE_NOTES.md` ist zweisprachig aufgebaut:

1. Englischer Abschnitt oben:
   - `## Important Notes Before Update`
   - `## What's New`
2. Deutscher Abschnitt weiter unten:
   - `## Wichtige Hinweise vor dem Update`
   - `## Neuerungen`

Einträge sind lange, vollständige Aufzählungspunkte mit Issue-/PR-Bezug, Auswirkung, ggf. manuellen Schritten und Dokumentationsverweisen. Wartungs-/Testinfrastruktur-Einträge werden dort ebenfalls aufgeführt, auch wenn keine Anwendungsfunktion geändert wurde.

Beispiele:

- Zeilen 3–15: englische „Important Notes Before Update“; darunter auch der Testinfrastruktur-Eintrag zu Issue #368 (Lane-Trennung, Retry, TRX-Statistik, Release-Gate).
- Zeilen 56–62: englische „What's New“; die W49-Nuget-Notiz in Zeile 58 nennt das bewusst aufgeschobene `xunit.v3`-Ökosystem 4.x und verweist auf Issue #399.
- Zeilen 227–233: deutsche „Neuerungen“; die entsprechende deutsche W49-Notiz steht in Zeile 229.
- Die W48-Nuget-Notiz (englisch Zeile 61, deutsch Zeile 232) nennt die damaligen Test-Tooling-Updates (`Microsoft.NET.Test.Sdk` 18.12.0, Playwright 1.65.1, Moq 4.21.0, bunit 2.15.2, coverlet.collector 10.1.1) und die bewusste Zurückstellung von xunit 4.x als hohes Risiko.

Für eine spätere xunit-4-Umsetzung ist daher zu erwarten, dass Release Notes in beiden Sprachabschnitten gepflegt werden müssen. Das ist eine Konventionsfeststellung, keine Umsetzungsentscheidung.

## README und Dokumentationsindex

`README.md` Zeilen 117–121 enthält als Standardbefehle:

```bash
dotnet restore VideoPlayer.sln
dotnet build VideoPlayer.sln
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj
```

`README.md` Zeile 124 beschreibt die zwei Lanes mit den VSTest-Filtern:

- regulär: `--filter "Category!=E2E&Category!=OsInterface"`
- OS-Lane: `--filter "Category=OsInterface"`

`docs/INDEX.md` Zeilen 43–47 enthält dieselbe ungefilterte Standardform der beiden Testprojektaufrufe:

```bash
dotnet build VideoPlayer.sln
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj
dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj
```

Damit existieren projektweit Dokumentationsaufrufe ohne Filter und Lane-spezifische Aufrufe mit VSTest-Filter-Syntax.

## Hilfedokumentation zur OS-Lane

Datei: `docs/help/stabilitaet/os-interface-tests.md`

Die Datei dokumentiert ausführlich:

- welche Tests als OS-Schnittstellen-Tests gelten (Zeilen 1–27)
- Kategorien und Tagging (Zeilen 28–39)
- erlaubte Kombinationen `[Trait("Category", "E2E")]` + `[OsInterface]`, `[OsInterface]` allein, `[Flaky]` nur mit `[OsInterface]` (Zeilen 30–36)
- zentrale Attribute und Konstanten in `Infrastructure/Testing` (Zeilen 37–60)
- Konventionstests `Flaky ⇒ OsInterface` und `E2E ⇒ OsInterface` (Zeilen 62–67)
- Hinweis, dass eine `Integration`-Kategorie nicht existiert und der frühere `Category=Integration`-Schritt 0 Tests matchte (Zeilen 68–72)
- lokale Befehle mit VSTest-Filtern und `--list-tests` (Zeilen 74–88)
- automatischen Retry über TRX + gefilterten Re-Run (Zeilen 90–122)
- Flake-Statistik und Quarantäne über TRX-Dateien (Zeilen 124–163)
- manuelle Quarantäne-/Re-Entry-Regeln (Zeilen 165–201)
- CI-Verhalten der zwei Jobs und des Release-Gates (Zeilen 203–226)
- Job-Rerun-Konvention (Zeilen 228–237)
- Cleanup-Konvention `TempDirectoryCleanup` (ab Zeile 239)

Die Hilfedatei ist damit selbst stark an den aktuellen VSTest-/TRX-Workflow gekoppelt: Sie nennt konkrete `--filter`-Ausdrücke, `--list-tests`, TRX-Dateinamen und Artefakt-Globs.

## Vorhandenes xunit-4-Wissen aus früheren Aufgaben

Datei: `docs/projects/task/issue-207-fd729906880143ee8539fa3e046c88f4-playlists-fuer-serien-staffeln/acceptance-korrektur-nuget-aktualisierung.md`

Relevante Feststellungen dort:

- Zeilen 36–37: `xunit.v3` 3.2.2 und `xunit.runner.visualstudio` 3.1.5 blieben damals unverändert; keine halbe Migration.
- Zeilen 95–106: Die Nicht-Migration auf xunit v4 wurde damit begründet, dass die Workflows `dotnet test` mit `--collect:"XPlat Code Coverage"` und `--logger "trx;LogFileName=…"` aufrufen. Der Bericht bezeichnet diese Flags als VSTest-spezifisch und führt aus, dass sie unter Microsoft.Testing.Platform in dieser Form nicht mehr funktionieren.
- Zeilen 97–99 behaupten zugleich „keine `Microsoft.Testing.Platform`-Pakete“. Das ist im heutigen NuGet-Sinn nur als „keine direkt referenzierten Zusatzpakete“ zu verstehen: Die aktuelle transitive Paketauflösung enthält bereits `Microsoft.Testing.Platform`/`Microsoft.Testing.Platform.MSBuild` 1.9.1 über `xunit.v3` 3.2.2 (siehe [testprojekte.md](testprojekte.md)).

Das frühere Wissen bestätigt also die zentrale Reibungsstelle an den CI-Flags, ist aber in der Formulierung zur transitiven MTP-Präsenz nicht wörtlich auf den heutigen Paketgraph übertragbar.

## Vorabinformation aus der aktuellen Anforderung

Die Aufgabenbeschreibung enthält bereits recherchierte, noch nicht implementierte Hinweise:

- xunit.v3 4.x entfernt MTP v1.
- MTP v2 ist der neue Standard.
- Der bisherige VSTest-Fallback über MTP entfällt auf .NET 10+.
- Das Paket `xunit.v3.mtp-off` soll VSTest weiterhin ermöglichen.
- `xunit.runner.visualstudio` >= 4.0.2 wird zusammen mit xunit core >= 4.0.3 benötigt, weil ältere Kombinationen einen JSON-Parsing-Fehler haben.
- Die Entscheidung VSTest vs. MTP v2 ist ausdrücklich noch offen und muss vor Implementierung getroffen werden.

Diese Punkte wurden in dieser Inventur nicht als Implementierungsentscheidung bewertet. Als neue externe Tatsache wurde lediglich festgehalten, dass `xunit.v3.mtp-off` auf nuget.org in Versionen 4.0.0 bis 4.0.4 existiert (siehe [testprojekte.md](testprojekte.md)).

## Sonstige Dokumentationsberührungspunkte

- `docs/help/stabilitaet/os-interface-tests.md` ist die fachlich wichtigste betroffene Dokumentation, weil sie Filter, Retry, TRX-Namen und CI-Verhalten konkret beschreibt.
- `README.md` und `docs/INDEX.md` beschreiben die Basisbefehle.
- `docs/RELEASE_NOTES.md` verlangt zweisprachige Pflege.
- In den aktuellen Workflows stehen zusätzlich ausführliche erklärende Kommentare direkt an den Testschritten; diese Kommentare dokumentieren die Lane-Logik und Coverage-Gate-Zusammenhänge bereits in der CI-Datei selbst.
