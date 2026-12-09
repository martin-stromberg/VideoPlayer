# Plan-Gegenprüfung

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Plattform-Entscheidung (VSTest via `xunit.v3.mtp-off` oder MTP v2) dokumentiert und konsistent umgesetzt | Designentscheidung „Testplattform" mit tragfähiger Begründung gegen die Inventory-Fakten; Scope-Ausschluss 1 mit Status „bestätigt (Orchestrator-Weisung)"; Dokumentation in PR/Handover als Schritt 9 der Umsetzungsreihenfolge | Szenario 9 (CI) + Schritt 9 (Lifecycle-Artefakte); Paketgraph-Nachweis ohne MTP-v1-Restbestände in Schritt 2 und Szenario 7 | Abgedeckt |
| Beide Testprojekte versionsgleich auf xunit 4.x; bei Core >= 4.0.3 Adapter `xunit.runner.visualstudio` >= 4.0.2 | Schritt 2 der Umsetzungsreihenfolge: `xunit.v3.mtp-off` 4.0.4 + Adapter 4.0.2 in beiden csproj; Regel Core >= 4.0.3 ⇒ Adapter >= 4.0.2 explizit verankert (auch für neuere Zielversionen) | `dotnet list package --include-transitive` beider Projekte ohne xunit-3.x-/MTP-v1-Pakete (Schritt 2, Szenario 7) | Abgedeckt |
| `dotnet build VideoPlayer.sln` in Debug und Release fehlerfrei | Schritt 3 der Umsetzungsreihenfolge | Akzeptanzszenario 8 inkl. Abgleich gegen Baseline von 139 Bestandswarnungen | Abgedeckt |
| `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` vollständig in Release erfolgreich; CI-Filter laufen in Release erfolgreich | Schritt 5 (drei Lanes exakt in CI-Form) und Schritt 6 (ungefilterter Gesamtlauf als eigenständiger Pflichtnachweis, ausdrücklich nicht durch Lane-Union oder Discovery ersetzbar) | Akzeptanzszenarien 1–4; Szenario 4 mit abgeleiteter Erwartung 3011 TRX-Resultate / 3009 Passed / 2 dokumentierte `NotExecuted` und Erklärungspflicht für jede Abweichung | Abgedeckt |
| `dotnet test tools/MarkdownLinkCheck.Tests` erfolgreich | Schritt 5 der Umsetzungsreihenfolge | Akzeptanzszenario 7 (Exit 0, 6/6) | Abgedeckt |
| Entdeckte Testanzahlen je Lane vor/nach dokumentiert, kein unerklärter Testverlust | Verifikationsablauf Baseline-Vergleich; Baseline-Tabelle im Abschnitt „Tests" fixiert (Discovery- und TRX-Zahlen getrennt, korrekte Behandlung der Nicht-Gleichwertigkeit beider Quellen) | Akzeptanzszenario 6 (Discovery-Vergleich je Filter: 2830/2397/433/2397/1), Vergleichstabelle im Handover/Abnahmeartefakt, unerklärter Testverlust als Blocker benannt | Abgedeckt |
| Kategorien/Traits werden erkannt; `FlakyConventionTests` grün; `OsInterface`-Attribute in erwarteten Filtern | Breaking-Change-Prüfung der Trait-APIs in Schritt 1; Anpassungskandidaten in „Änderungen an bestehenden Klassen" benannt | Akzeptanzszenario 6 (`FlakyConventionTests` als reflektiver Nachweis, Lane-Zahlen als empirischer Nachweis der Filterwirkung) | Abgedeckt |
| TRX-Artefakte werden erzeugt und von den Skripten ausgewertet; Coverage in der regulären Lane | Schritte 7 und 8 der Umsetzungsreihenfolge: TRX-Namespace/`adapterTypeName`-Prüfung, synthetische Fehler-TRX für den kompletten Retry-Pfad, Analyzer-Lauf, Cobertura-Prüfung | Akzeptanzszenarien 1 (Coverage, `line-rate` in Baseline-Größenordnung über 70 %-Gate) und 5 (vollständiger Retry-Gesamtpfad inkl. `Analyze-FlakyTestResults.ps1`) | Abgedeckt |
| CI-Pipelines grün; neue Warnungen behoben oder begründet | Schritt 3 (Warnungsabgleich gegen Baseline) und Schritt 10 (PR gegen `staging`, Fail-fast-Überwachung) | Akzeptanzszenario 9 (grüner Workflow, Artefakte `coverage-report-pr`, `test-results-pr`, `test-results-os-interface-pr`) | Abgedeckt |
| Bei Wahl von VSTest bleiben die VSTest-Pfade nachweisbar funktionsfähig | Grundprinzip der Querschnittsliste: keine syntaktische Migration nötig, aber jede ausführbare Stelle wird funktional verifiziert | Akzeptanzszenarien 1–6 decken sämtliche ausführbaren VSTest-Pfade (Filter, Coverage, TRX, `--list-tests`, Retry, Analyzer) ab | Abgedeckt |

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Kein UI-/Nutzerfluss betroffen (reine Build-/CI-Infrastruktur-Migration; auslösendes Ereignis ist die NuGet-Wochenprüfung, nicht eine Nutzerinteraktion) | Keine E2E-Tests vorgesehen; der Plan begründet dies nachvollziehbar im Abschnitt „E2E-Tests (primärer Funktionsnachweis)": Der „Benutzer" ist die CI, der Funktionsnachweis erfolgt über die Lanes in exakter CI-Form, den tatsächlich ausgeführten ungefilterten Gesamtlauf, Discovery-/TRX-Vergleiche und Skript-Verifikationen. Die vorhandenen Browser-E2E-Tests der OS-Lane laufen unverändert mit und dienen als indirekter Nachweis der intakten Ausführungsumgebung. | Nicht erforderlich mit Begründung |

## Hinweise

- Der in der vorherigen Prüfrunde (plan-check.1.md) monierte fehlende ungefilterte Release-Gesamtlauf ist jetzt vollständig verankert: als Schritt 6 der Umsetzungsreihenfolge, als Akzeptanzszenario 4, in der Scope-Klärung (erwartete Wirkung) und in der Erwartungsableitung des Abschnitts „Tests". Die Ableitung von 3011 Resultaten aus der disjunkten Lane-Union ist korrekt begründet (`E2E ⊆ OsInterface` erzwungen durch `FlakyConventionTests`, daher `!E2E & !OsInterface` ≡ `!OsInterface`; Komplementbildung vollständig und überlappungsfrei) und ehrlich als Ableitung statt Messung gekennzeichnet.
- Die Erwartung von 3009 Passed im ungefilterten Lauf setzt voraus, dass die gemeinsame Parallelisierung aller Kategorien (inkl. der `DisableParallelization`-Collection `MediaSourceClassifierCollection`) kein neues Flake-Verhalten erzeugt — genau das ist der Prüfzweck des Laufs, und der Plan verlangt die Erklärung jeder Abweichung statt blindem Bestehen. Das Risiko ist im Abschnitt „Seiteneffekte und Risiken" benannt.
- Die synthetische Fehler-TRX für den Retry-Pfad (Designentscheidung) ist eine saubere Lösung: Der Flaky-Test `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` liegt in der OS-Lane (erzwungen durch `Flaky ⇒ OsInterface`), der Parameter `-PrimaryTrx` existiert im Skript, und der Re-Run läuft real — der komplette Pfad wird durchlaufen, ohne einen Test zu verändern (konform zum Scope-Ausschluss 2).
- Querschnittsliste: vollständig — alle 7 ausführbaren Fundstellen und alle 17 Dokumentationsfundstellen aus `inventory/querschnitt.md` erscheinen je mit Entscheidung („bewusst unverändert") und nachvollziehbarer, fundstellenspezifischer Begründung samt Verifikationsweg.
- `Microsoft.NET.Test.Sdk` bleibt bewusst auf 18.12.0; die Eskalationsregel für den Fall eines nachweisbaren Konflikts ist dokumentiert. Zulässige, begründete Entscheidung.
- Hinweis ohne Lückencharakter: `staging-ci.yml` und `release.yml` können auf dem Branch nicht verifiziert werden (laufen erst nach Merge/Promotion); der Plan verifiziert deren Kommandozeilen lokal in exakter CI-Form (Szenarien 1–3) und die PR-Pipeline echt (Szenario 9). Das ist die maximal erreichbare Vorab-Abdeckung.
