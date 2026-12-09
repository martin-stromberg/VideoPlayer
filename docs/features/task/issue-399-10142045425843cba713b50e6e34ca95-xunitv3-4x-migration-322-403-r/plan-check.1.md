# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan lückenhaft

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Plattform-Entscheidung (VSTest vs. MTP v2) dokumentiert und konsistent umgesetzt | Designentscheidung „VSTest über `xunit.v3.mtp-off` 4.0.4" mit tragfähiger Begründung; Dokumentation in PR/Handover (Schritt 8 der Umsetzungsreihenfolge) | Szenario 1 (Adaptermeldung zeigt xunit VSTest Adapter 4.x), Szenario 6 (Paketgraph ohne xunit-3.x-/MTP-v1-Restbestände) | Abgedeckt |
| Beide Testprojekte versionsgleich auf xunit 4.x; Adapter >= 4.0.2 bei Core >= 4.0.3 | Schritt 2 der Umsetzungsreihenfolge; beide csproj-Dateien identisch auf `xunit.v3.mtp-off` 4.0.4 + `xunit.runner.visualstudio` 4.0.2 | Szenario 6 inkl. `dotnet list package --include-transitive` ohne 3.x-Restbestände | Abgedeckt |
| `dotnet build VideoPlayer.sln` in Debug und Release fehlerfrei | Schritt 3 der Umsetzungsreihenfolge | Szenario 7 (Build-Protokolle Debug + Release, Warnungsabgleich gegen Baseline 139) | Abgedeckt |
| `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` vollständig in Release erfolgreich; zusätzlich CI-Filter in Release erfolgreich | Die drei CI-Filter sind über Schritt 5 und Szenarien 1–3 abgedeckt. Der **ungefilterte Gesamtlauf** (`dotnet test` ohne `--filter` in Release) fehlt jedoch als ausführbarer Schritt und als Akzeptanzszenario: Szenario 5 prüft für „kein Filter" nur die Discovery (`--list-tests`), kein Lane-Lauf und kein Szenario führt die vollständige Suite ungefiltert aus. Die Union der Lanes 1+2 deckt zwar dieselbe Testmenge ab, weist aber den ungefilterten Aufruf selbst ( gemeinsame Ausführung/Parallelisierung aller Kategorien in einem Lauf) nicht nach — das Akzeptanzkriterium und die DoD in `AGENTS.md` nennen ausdrücklich den ungefilterten Befehl. | Lücke: kein Ausführungsnachweis für den ungefilterten Gesamtlauf in Release | Lücke |
| `dotnet test tools/MarkdownLinkCheck.Tests/...` erfolgreich | Schritt 5 der Umsetzungsreihenfolge | Szenario 6 (Exit 0, 6/6) | Abgedeckt |
| Entdeckte Testanzahlen je Lane vor/nach dokumentiert, kein unerklärter Testverlust | Schritt 4 (Discovery-Baseline-Vergleich), Verifikationsablauf Baseline-Vergleich; Baseline-Tabelle fixiert und mit Inventur-Werten übereinstimmend (2830/2827, 2397/2394, 433/433, 1/1; TRX 2578/433/2578/6) | Szenario 5 (Vergleichstabelle Discovery-vs-Baseline), Szenarien 1–3 (TRX-Vergleich); unerklärter Testverlust ausdrücklich Blocker | Abgedeckt |
| Kategorien/Traits erkannt; `FlakyConventionTests` grün; `OsInterface`-Attribute in erwarteten Filtern | Designentscheidung und „Änderungen an bestehenden Klassen" (Trait-Attribute, Konventionstest als Frühwarnsignal) | Szenario 5 (Konventionstest grün, Filter-Eindeutigkeitszahlen) | Abgedeckt |
| TRX erzeugt und von vorhandenen Skripten ausgewertet; Coverage in regulärer Lane erzeugt | Schritte 6–7 der Umsetzungsreihenfolge; Verifikationsstrategie synthetische Fehler-TRX (durchdacht und ohne Testmanipulation) | Szenario 1 (Coverage, line-rate, GUID-Unterordner), Szenario 4 (vollständiger Retry-Pfad inkl. `Analyze-FlakyTestResults.ps1`, TRX-Namespace-Prüfung) | Abgedeckt |
| CI-Pipelines grün; neue Warnungen behoben oder begründet | Schritte 3 und 9 der Umsetzungsreihenfolge | Szenario 7 (Warnungsabgleich), Szenario 8 (grüner Workflow, Coverage-Gate, Artifacts) | Abgedeckt |
| Bei VSTest-Wahl bleiben die VSTest-Pfade nachweisbar funktionsfähig | Querschnittsliste vollständig: alle 23 Fundstellen aus `inventory/querschnitt.md` (7 ausführbare + 16 dokumentarische) mit Entscheidung „bewusst unverändert" und nachvollziehbarer Begründung; funktionale Verifikation über Szenarien 1–4 | Szenarien 1–4, 8 | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

- [ ] Nachweis des ungefilterten Gesamtlaufs `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release` (ohne `--filter`) als ausführbarer Schritt in der Umsetzungsreihenfolge und als Akzeptanzszenario, inklusive Vergleich der Gesamt-TRX-Zahlen gegen die Summe der Baseline (erwartbar 2578 + 433 minus Schnittmengen bzw. dokumentierte Erklärung der Zählweise). Bezug: Akzeptanzkriterium „`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` ist vollständig in Release erfolgreich" sowie DoD in `AGENTS.md` (volle Testsuite grün).

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Kein Benutzerfluss betroffen (reine Build-/CI-Infrastruktur-Migration ohne UI, Dialog oder Nutzerinteraktion) | Keine neuen E2E-Tests; Begründung im Plan-Abschnitt „E2E-Tests" ausführlich und nachvollziehbar; die vorhandenen Browser-E2E-Tests der OS-Lane laufen als indirekter Nachweis unverändert mit (Szenario 2) | Nicht erforderlich mit Begründung |

## Fehlende oder unvollständige Planbestandteile

- [ ] Ungefilterter Gesamtlauf der Testsuite in Release fehlt in der Umsetzungsreihenfolge (Schritt 5 führt nur die drei gefilterten CI-Lanes plus MarkdownLinkCheck aus) und in den Akzeptanzszenarien (Szenario 5 prüft für „kein Filter" nur `--list-tests`-Discovery, keine Ausführung).

## Hinweise

- Der Plan ist ansonsten ungewöhnlich vollständig und qualitativ hochwertig: Scope-Klärung vollständig gefüllt, alle vier Scope-Ausschlüsse mit Status und Begründung, vollständiger Happy Path (Szenario 1), Ausgangszustände in allen Szenarien benannt, Baseline-Zahlen stimmen exakt mit `inventory/tests.md` überein, die Querschnittsliste deckt alle 23 Fundstellen aus `inventory/querschnitt.md` mit begründeten Entscheidungen ab, die Verifikationsstrategie für den Flaky-Retry über eine synthetische Fehler-TRX durchläuft den realen Pfad ohne Testmanipulation, und die `Microsoft.NET.Test.Sdk`-Festlegung enthält eine sinnvolle Eskalationsregel.
- Die Lücke lässt sich klein schließen: entweder den ungefilterten Lauf als eigenen Schritt/Szenario ergänzen oder — falls bewusst darauf verzichtet wird, weil die Lane-Union dieselbe Menge abdeckt — dies als begründete Abweichung vom Akzeptanzkriterium ausweisen; letzteres wäre jedoch eine inhaltliche Änderung der Abnahmebasis und bedürfte der Klärung mit dem Anwender, da das Kriterium wörtlich den ungefilterten Befehl verlangt.
- Nebenbefund (keine Lücke): Die erwarteten `NotExecuted`-Zahlen und die Discovery-/TRX-Ungleichwertigkeit (Theory-Datenzeilen) sind im Plan korrekt als spaltenweiser Vergleich adressiert.
