# Umsetzungsplan: Migration der Testprojekte auf xunit.v3 4.x (VSTest-Weg)

## Übersicht

Die beiden Testprojekte `VideoWebPlayer.Tests` und `tools/MarkdownLinkCheck.Tests` werden versionsgleich von `xunit.v3` 3.2.2 auf die xunit.v3-4.x-Linie migriert. Der Orchestrator hat verbindlich den konservativen VSTest-Weg festgelegt: Das Metapaket `xunit.v3` wird durch `xunit.v3.mtp-off` 4.0.4 ersetzt, `xunit.runner.visualstudio` wird auf 4.0.2 aktualisiert, `Microsoft.NET.Test.Sdk` bleibt unverändert auf 18.12.0. CI-Workflows, Skripte, Filter, TRX-/Coverage-Verarbeitung und Dokumentation bleiben syntaktisch unverändert und werden nach der Migration nachweisbar gegen die neue Version verifiziert; die entdeckten und ausgeführten Testanzahlen je Lane werden gegen die in der Inventur erhobene Baseline verglichen.

## Scope-Klärung

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Eine vollständige, versionsgleiche Migration beider Testprojekte (`VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck.Tests`) auf `xunit.v3.mtp-off` 4.0.4 + `xunit.runner.visualstudio` 4.0.2 — keine gemischten xunit-3.x-/4.x-Referenzen, kein Projekt bleibt zurück. |
| Auslösende Ereignisse | Ergebnis der wöchentlichen NuGet-Paketprüfung 2026-W49 (#396); einmalige, kontrollierte Infrastruktur-Migration ohne Laufzeitablauf in der Anwendung. |
| Erwartete Wirkung | Weiterhin vollständig grüne, funktional unveränderte Testinfrastruktur auf xunit.v3 4.x: alle CI-Lanes laufen mit unveränderten Kommandozeilen, die vollständige Suite ist zusätzlich als tatsächlich ausgeführter ungefilterter Release-Gesamtlauf grün, TRX-/Coverage-Artefakte entstehen in denselben Formaten und Pfaden, der Flaky-Retry und der Analyzer funktionieren, entdeckte/ausgeführte Testanzahlen je Lane sind dokumentiert und ohne unerklärten Testverlust. |
| Umgang mit fehlenden Objekten | Nicht zutreffend (Infrastruktur-Migration ohne fachliche Laufzeitobjekte). Versionsstände werden unmittelbar vor Umsetzung erneut gegen nuget.org geprüft; erscheint bis dahin eine neuere stabile 4.x-Kombination, wird sie gemäß derselben Regeln (Core >= 4.0.3 ⇒ Adapter >= 4.0.2) gewählt und die Entscheidung im Handover dokumentiert. |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Keine Umstellung auf Microsoft.Testing.Platform (MTP) v2: keine `global.json`, keine MTP-Argumente in Workflows/Skripten, kein Entfernen von `xunit.runner.visualstudio`/`Microsoft.NET.Test.Sdk` | Verbindliche Steuerung des Orchestrators: Die Issue-Beschreibung empfiehlt den kleinen Migrationsumfang und erklärt die vollständige MTP-Infrastrukturmigration zum Nichtziel, sofern sie nicht ausdrücklich gewählt wird; die Zuweisung erfolgte ohne abweichende Weisung. MTP v2 ist ggf. eigenes Folgevorhaben. | bestätigt (Orchestrator-Weisung zur Planung, 2026-12) |
| 2 | Keine fachliche Um- oder Abschwächung vorhandener Tests, keine Deaktivierung flaky wirkender Tests | Aus der Anforderung übernommenes Nichtziel. | bestätigt (aus requirement.md übernommen) |
| 3 | Keine Parallelisierungs- oder Native-AOT-Umstellung; neue 4.x-Themen werden nur insoweit geprüft, wie sie die bestehende Suite beeinflussen | Aus der Anforderung übernommenes Nichtziel. | bestätigt (aus requirement.md übernommen) |
| 4 | Die in der Wochenprüfung genannte Zahl von 231 Testdateien wird nicht als Abnahmemenge verwendet | Aus der Anforderung übernommen; maßgeblich sind die protokollierten entdeckten Testanzahlen je Lane (Inventur-Baseline). | bestätigt (aus requirement.md übernommen) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| Testplattform | **VSTest über `xunit.v3.mtp-off` 4.0.4** (statt MTP v2 über `xunit.v3` 4.x) | Vom Orchestrator verbindlich festgelegt. Die Entscheidung ist gegen die Inventory-Fakten tragfähig: (1) Die gesamte operative Infrastruktur ist VSTest-/TRX-geprägt — `--filter`, `--collect:"XPlat Code Coverage"`, `--logger trx`, TRX-Namespace-Parsing in `scripts/lib/Trx.ps1`, zeilenbasiertes `--list-tests`-Parsing in `scripts/lib/TestDiscovery.ps1` (inventory/skripte.md). (2) Der xunit-Maintainer selbst nennt `xunit.v3.mtp-off` als den offiziell unterstützten Weg, VSTest auf .NET 10+ beizubehalten (xunit-Release-Notes 4.0.0: „we will continue to offer packages to turn off Microsoft Testing Platform support … for those who wish to be able to use VSTest on .NET 10+ SDK"). (3) Die Inventur zeigt, dass ohne `mtp-off` auf .NET 10 SDK der VSTest-Fallback entfällt und die bestehenden `dotnet test`-Aufrufe brechen können — `mtp-off` ist damit genau die für diesen Ist-Zustand vorgesehene Paketvariante. (4) `xunit.v3.mtp-off` 4.0.4 ist auf nuget.org verfügbar (inventory/testprojekte.md, Nachweis `nuget-version-check.txt`). |
| Zielversion Core Framework | **`xunit.v3.mtp-off` 4.0.4** für beide Testprojekte identisch | Neueste stabile 4.x-Version laut NuGet-Inventar vom 2026-12-09 (inventory/testprojekte.md). Die Versionsangaben im Issue-Titel (3.2.2 → 4.0.3) beschreiben nur den Stand der Wochenprüfung. Die konkrete Zielversion bleibt damit nicht offen; vor Umsetzung erfolgt nur eine formale erneute Prüfung auf inzwischen erschienene neuere stabile 4.x-Patches (Schritt 1 der Umsetzungsreihenfolge). |
| Zielversion VSTest-Adapter | **`xunit.runner.visualstudio` 4.0.2** | Bei Core Framework >= 4.0.3 ist Adapter >= 4.0.2 erforderlich, weil ältere Kombinationen ein JSON-Parsing-Problem haben, das Testergebnisse unabhängig vom Ausgang unterschlägt (requirement.md, zentraler Befund). 4.0.2 ist die neueste stabile Adapterversion laut NuGet-Inventar. Die ursprünglich im Issue genannte Kombination Core 4.0.3 + Adapter 4.0.1 ist damit ausdrücklich verworfen. |
| `Microsoft.NET.Test.Sdk` | **Unverändert 18.12.0** | Orchestrator-Vorgabe, sofern keine Kompatibilitätsnotwendigkeit besteht. Die Inventur enthält keinen belastbaren Hinweis auf eine Inkompatibilität von Test.Sdk 18.12.0 mit xunit 4.x/Adapter 4.0.2; die xunit-Dokumentation beschreibt die Kombination `xunit.v3.mtp-off` + `xunit.runner.visualstudio` 4.x + `Microsoft.NET.Test.Sdk` als regulären VSTest-Stack, ohne Mindestversion des Test SDK über die vorhandene hinaus. 18.13.0 ist zwar verfügbar, aber nicht Gegenstand dieses Issues. Eskalationsregel: Erst wenn Build, Restore oder Testläufe einen nachweisbaren Konflikt zeigen, wird 18.12.1/18.13.0 als separate, begründete Entscheidung im Handover dokumentiert. |
| `OutputType`/`UseAppHost`-Eigenschaften | Keine neuen expliziten MSBuild-Eigenschaften in den csproj-Dateien | Die xunit-BuildTransitive-Dateien steuern `OutputType=Exe`, `UseAppHost=true` etc. bereits implizit (inventory/testprojekte.md). Der Plan folgt dem Paketdesign statt redundanter Projekteigenschaften. Nur falls die Migration empirisch abweichendes Verhalten zeigt, werden Eigenschaften explizit gesetzt und das im Handover begründet. |
| Verifikationsstrategie Flaky-Retry | Synthetische Fehler-TRX statt Testmanipulation | Der Retry-Pfad wird verifiziert, indem eine Kopie der echten OS-Interface-TRX erzeugt wird, in der genau der eine Flaky-markierte Test (`TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`) als `Failed` umgeschrieben ist; `Retry-FlakyTests.ps1` wird mit `-PrimaryTrx` auf diese Kopie angesetzt. So wird der komplette Pfad (TRX-Parsing, Flaky-Discovery, gefilterter Re-Run, Retry-TRX, Ergebnisbewertung) real durchlaufen, ohne einen Test zu verändern oder abzuschwächen. |

## Programmabläufe

### Migrationsablauf (einmalig, Build-/CI-Ebene)

1. Erneute Versionsprüfung auf nuget.org für `xunit.v3.mtp-off`, `xunit.runner.visualstudio` (und dokumentarisch `Microsoft.NET.Test.Sdk`): Bestätigung oder — bei neuerer stabiler 4.x — dokumentierte Wahl der neueren Kombination unter Beibehaltung der Regel Core >= 4.0.3 ⇒ Adapter >= 4.0.2.
2. Lektüre der xunit-Release-Notes 4.0.0 bis zur Zielversion sowie der Adapter-Release-Notes 4.x auf Breaking Changes, insbesondere: Extensibility-APIs (`Xunit.v3.ITraitAttribute`, `FactAttribute`-Konstruktor mit `sourceFilePath`/`sourceLineNumber`), `Xunit.TestContext.Current.CancellationToken` (87 Verwendungen), Trait-/Discovery-Verhalten, `[CollectionDefinition(DisableParallelization = true)]`, Parallelisierungs-Defaults, Konsolenformat von `--list-tests`.
3. In beiden csproj-Dateien: `xunit.v3` 3.2.2 → `xunit.v3.mtp-off` <Zielversion>; `xunit.runner.visualstudio` 3.1.5 → 4.0.2 (bzw. neuere bestätigte Version). `Microsoft.NET.Test.Sdk` bleibt 18.12.0.
4. `dotnet restore`, dann vollständiger Build in Debug und Release.
5. Compiler- und xunit-Analyzer-Warnungen (`xunit.analyzers` wird transitiv mitaktualisiert) auswerten; neue Warnungen beheben oder ausdrücklich begründen.
6. Bei Breaking Changes in den xunit-APIs: betroffene Testinfrastruktur (`OsInterfaceFactAttribute`, `OsInterfaceTheoryAttribute`, `OsInterfaceAttribute`, `FlakyAttribute`, `FlakyConventionTests`, `MediaSourceClassifierCollection`, `TestContext`-Nutzungen) minimal anpassen — ohne fachliche Teständerung.
7. Post-Migrations-Verifikation aller Lanes, des ungefilterten Gesamtlaufs, der Filter, Skripte und Artefakte gemäß Abschnitt „Tests" und „Akzeptanzszenarien" inklusive Baseline-Vergleich.
8. Dokumentation: zweisprachige Release-Notes-Einträge, Plattform-Entscheidung in den Lifecycle-Artefakten (handover/PR) dokumentiert; Hilfedokumentation nur dort anpassen, wo sich tatsächliches Verhalten ändert.

Beteiligte Komponenten: `VideoWebPlayer.Tests.csproj`, `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`, `scripts/Retry-FlakyTests.ps1`, `scripts/lib/TestDiscovery.ps1`, `scripts/lib/Trx.ps1`, `scripts/Analyze-FlakyTestResults.ps1`, Workflows `pr-staging-ci.yml`/`staging-ci.yml`/`release.yml`.

### Verifikationsablauf Baseline-Vergleich

1. Baseline aus der Inventur übernehmen (unten im Abschnitt „Tests" als Tabelle fixiert).
2. Nach der Migration für jeden der drei CI-Filter `--list-tests` ausführen und die Zeilen-/Eindeutigkeitszahlen gegen die Baseline vergleichen.
3. Jede Lane in exakter CI-Form ausführen; TRX-Resultatzahlen, Passed/Failed/NotExecuted gegen die Baseline vergleichen. Die zwei erwarteten `NotExecuted` der OS-Lane (Windows-Skip, dokumentierter `[Fact(Skip)]`) bleiben erwartet; jede weitere Abweichung ist zu erklären.
4. Vergleich als Tabelle im Abnahme- bzw. Handover-Artefakt dokumentieren; unerklärter Testverlust ist ein Blocker.

## Neue Klassen

Keine.

## Änderungen an bestehenden Klassen

### Testinfrastruktur-Attribute und -Klassen (nur bei Bedarf durch Breaking Changes)

Die folgenden Klassen sind die einzigen Kandidaten für codebezogene Anpassungen. Ob eine Anpassung nötig ist, entscheidet sich erst nach Lektüre der Release-Notes und dem ersten Build; der Plan legt fest, dass Anpassungen minimal und verhaltensgleich bleiben:

- `OsInterfaceAttribute`, `FlakyAttribute` (`VideoWebPlayer.Tests/Infrastructure/Testing/`) — implementieren `Xunit.v3.ITraitAttribute`; bei Signaturänderung des Interfaces anpassen, Trait-Werte (`Category`/`OsInterface`/`Flaky`) unverändert lassen.
- `OsInterfaceFactAttribute` — erbt `Xunit.FactAttribute` und reicht `[CallerFilePath]`/`[CallerLineNumber]` durch; bei Konstruktor-Änderungen in xunit 4.x anpassen.
- `OsInterfaceTheoryAttribute` — analog für `Xunit.TheoryAttribute`; bleibt reserviert/unbenutzt.
- `FlakyConventionTests` — reflektive Prüfung der Trait-Konvention; muss ohne Anpassung grün bleiben, wird als Frühwarnsignal für Trait-Verhaltensänderungen gewertet.
- `MediaSourceClassifierCollection` — `[CollectionDefinition(DisableParallelization = true)]`; bei geändertem Parallelisierungsverhalten in 4.x prüfen, ob die Collection weiterhin wirksam ist (Laufzeitverhalten der zugehörigen Tests, kein neuer Flake).
- 87 Verwendungen von `Xunit.TestContext.Current.CancellationToken` — bei API-Änderung mechanisch anpassen; keine fachliche Änderung.

### Projektdateien (keine Klassen, aber zentrale Änderungsartefakte)

- `VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`: `xunit.v3` 3.2.2 → `xunit.v3.mtp-off` 4.0.4; `xunit.runner.visualstudio` 3.1.5 → 4.0.2.
- `tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj`: dieselbe Paketänderung versionsgleich.

## Datenbankmigrationen

Keine.

## Validierungsregeln

Keine.

## Konfigurationsänderungen

| Eintrag | Typ | Standardwert | Zweck |
|---------|-----|--------------|-------|
| `xunit.v3.mtp-off` 4.0.4 in beiden Testprojekten | NuGet-Paketreferenz | — | xunit-Kern ohne MTP, VSTest-fähig auf .NET 10+ |
| `xunit.runner.visualstudio` 4.0.2 in beiden Testprojekten | NuGet-Paketreferenz | — | VSTest-Adapter, pflicht bei Core >= 4.0.3 (JSON-Parsing-Fix) |

Keine `appsettings`- oder Anwendungskonfiguration betroffen. Es wird ausdrücklich **keine** `global.json` angelegt (gehört zum ausgeschlossenen MTP-Weg).

## Seiteneffekte und Risiken

- **xunit-Analyzer-Versionssprung:** `xunit.analyzers` steigt transitiv mit; neue Analyzer-Warnungen können den Build mit Warnungen versehen. Mitigation: Auswertung nach erstem Build, Behebung oder ausdrückliche Begründung (Abnahmekriterium).
- **Parallelisierungs-/Timeout-Verhalten in 4.x:** xunit 4.x bringt neue Parallelisierungsoptionen; die Suite nutzt Standardparallelisierung plus eine `DisableParallelization`-Collection. Risiko: geänderte Defaults verändern Laufzeit oder Flake-Verhalten der OS-Lane. Mitigation: Lane-Laufzeiten gegen Baseline vergleichen (regulär ~1,2 min, OS-Lane ~6,5 min, Release-Gate ~52 s als grobe Referenz), Auffälligkeiten dokumentieren.
- **`--list-tests`-Konsolenformat:** `TestDiscovery.ps1` parst die Textausgabe zeilenweise. Ändert der Adapter 4.x das Format, bricht die Flaky-Discovery still oder laut. Mitigation: explizite Verifikation der Flaky-Discovery (Akzeptanzszenario 5).
- **TRX-Schema/-Dateinamen:** `Trx.ps1` erwartet den VSTest-Namespace `http://microsoft.com/schemas/VisualStudio/TeamTest/2010`. Da der Adapter weiterhin VSTest-TRX erzeugt, ist keine Änderung zu erwarten; Nachweis über Akzeptanzszenarien 2 und 3.
- **Coverage:** `--collect:"XPlat Code Coverage"` mit `coverlet.collector` 10.1.1 muss weiterhin `coverage.cobertura.xml` in GUID-Unterordnern erzeugen; Risiko gering, aber Verifikation Pflicht (Coverage-Gate 70 %, Baseline 94,39 %).
- **Lizenz:** xunit.v3-Pakete stehen unter Apache-2.0, kein Copyleft-Risiko absehbar; endgültige Prüfung erfolgt wie vorgesehen in `/license-check`.
- **Keine Auswirkung auf Produktivcode:** Die Migration betrifft ausschließlich Testprojekte und deren Infrastruktur; `VideoWebPlayer` selbst bleibt unverändert.

### Querschnittsliste

Alle Fundstellen aus `inventory/querschnitt.md`, jeweils mit Entscheidung. Grundprinzip: Da der VSTest-Weg gewählt wurde, bleibt die VSTest-Kommandozeilen-Syntax (`--filter`, `--collect`, `--logger trx`, `--list-tests`) gültig; kein Aufruf muss syntaktisch migriert werden. Jede ausführbare Stelle wird dennoch funktional gegen die neue Version verifiziert.

| Fundstelle | Entscheidung | Begründung |
|------------|-------------|------------|
| `.github/workflows/pr-staging-ci.yml:144` (regulärer Lane) | Bewusst unverändert | VSTest-Filter/Coverage/TRX-Syntax bleibt unter `xunit.v3.mtp-off` + Adapter 4.x gültig; funktionale Verifikation über CI-Lauf und lokale Nachstellung (Akzeptanzszenario 1) |
| `.github/workflows/pr-staging-ci.yml:219` (OS-Lane) | Bewusst unverändert | Gleiche Begründung; Verifikation über Akzeptanzszenario 2 |
| `.github/workflows/staging-ci.yml:123` (regulärer Lane) | Bewusst unverändert | Identisches Muster zu pr-staging-ci.yml:144 |
| `.github/workflows/staging-ci.yml:196` (OS-Lane) | Bewusst unverändert | Identisches Muster zu pr-staging-ci.yml:219 |
| `.github/workflows/release.yml:116` (Release-Gate) | Bewusst unverändert | Gleiche VSTest-Syntax; Verifikation über Akzeptanzszenario 3 |
| `scripts/lib/TestDiscovery.ps1:23` (Flaky-Discovery) | Bewusst unverändert | `--list-tests --filter` bleibt VSTest-gültig; das Konsolenformat wird empirisch verifiziert (Akzeptanzszenario 5). Nur bei nachgewiesener Formatänderung wird das Parsing minimal angepasst und die Anpassung im Handover begründet |
| `scripts/Retry-FlakyTests.ps1:94-98` (Flaky-Re-Run) | Bewusst unverändert | Filter-, Logger- und `--results-directory`-Syntax bleibt VSTest-gültig; vollständige Pfadverifikation über synthetische Fehler-TRX (Akzeptanzszenario 5) |
| `AGENTS.md:81` (DoD-Testsuite) | Bewusst unverändert | Beschreibt nur den ungefilterten Standardaufruf; bleibt gültig |
| `README.md:120` | Bewusst unverändert | Ungefilterter Standardaufruf, runner-neutral formuliert |
| `README.md:121` | Bewusst unverändert | Ungefilterter Standardaufruf des MarkdownLinkCheck-Projekts |
| `README.md:124` | Bewusst unverändert | Lane-Beschreibung mit VSTest-Filtern bleibt korrekt, da VSTest beibehalten wird |
| `docs/INDEX.md:45` | Bewusst unverändert | Wie README.md:120 |
| `docs/INDEX.md:46` | Bewusst unverändert | Wie README.md:121 |
| `docs/help/projektstruktur.md:21` | Bewusst unverändert | Ungefilterter Standardaufruf |
| `docs/help/stabilitaet/os-interface-tests.md:78` | Bewusst unverändert | VSTest-Filter bleiben gültig; die Hilfedatei beschreibt weiterhin zutreffend den VSTest-/TRX-Workflow |
| `docs/help/stabilitaet/os-interface-tests.md:81` | Bewusst unverändert | Wie Zeile 78 |
| `docs/help/stabilitaet/os-interface-tests.md:84` | Bewusst unverändert | Wie Zeile 78 |
| `docs/help/stabilitaet/os-interface-tests.md:87` | Bewusst unverändert | `--list-tests` bleibt gültig |
| `docs/help/stabilitaet/os-interface-tests.md:102` | Bewusst unverändert | Flaky-Discovery-Beschreibung bleibt zutreffend |
| `docs/help/stabilitaet/os-interface-tests.md:120` | Bewusst unverändert | TRX-Logger-Aufruf bleibt zutreffend |
| `docs/help/stabilitaet/os-interface-tests.md:213` | Bewusst unverändert | CI-Beschreibung bleibt zutreffend |
| `docs/api/seasonal-genres.md:51` | Bewusst unverändert | Namensbasierter VSTest-Filter (`FullyQualifiedName~`) bleibt gültig |
| `docs/API.md:1172` | Bewusst unverändert | Kurzfilter-Beispiel bleibt gültig |

Zusätzlich zur Querschnittsliste: `docs/RELEASE_NOTES.md` erhält zweisprachige Einträge (Konvention laut inventory/dokumentation.md), und die Plattform-Entscheidung wird im PR/Handover dokumentiert.

## Umsetzungsreihenfolge

1. **Versions- und Release-Notes-Prüfung**
   - Voraussetzungen: Keine (Internetzugriff auf nuget.org/xunit.net vorhanden).
   - Beschreibung: `xunit.v3.mtp-off` und `xunit.runner.visualstudio` auf nuget.org erneut prüfen. Erwartetes Ergebnis: Bestätigung von 4.0.4/4.0.2; falls neuere stabile 4.x vorhanden, diese wählen (Adapter-Regel >= 4.0.2 bei Core >= 4.0.3 beachten) und Entscheidung dokumentieren. Release-Notes xunit 4.0.0 bis Zielversion und Adapter 4.x auf Breaking Changes lesen; Befundliste für Trait-APIs, `TestContext`, Discovery-Format und Parallelisierung anlegen.

2. **Paketmigration beider Testprojekte**
   - Voraussetzungen: Schritt 1 abgeschlossen; Zielversion fixiert.
   - Beschreibung: In beiden csproj-Dateien `xunit.v3` 3.2.2 durch `xunit.v3.mtp-off` <Zielversion> ersetzen und `xunit.runner.visualstudio` auf 4.0.2 (bzw. gewählte Version) heben. `Microsoft.NET.Test.Sdk` bleibt 18.12.0. `dotnet restore VideoPlayer.sln`; transitive Paketauflösung prüfen: kein `xunit.v3`/`xunit.v3.mtp-v1`/`xunit.v3.core.mtp-v1`/`Microsoft.Testing.Platform*` mehr im Paketgraph der Testprojekte (`dotnet list package --include-transitive`), keine gemischten 3.x-Referenzen.

3. **Builds und Analyzer-Befunde**
   - Voraussetzungen: Schritt 2.
   - Beschreibung: `dotnet build VideoPlayer.sln` in Debug und Release. Kompilierfehler durch Breaking Changes minimal beheben (Kandidaten siehe „Änderungen an bestehenden Klassen"). Neue Warnungen gegen die Baseline von 139 Bestandswarnungen abgleichen; neue Analyzer-/Build-/NuGet-Warnungen beheben oder ausdrücklich begründen.

4. **Discovery-Baseline-Vergleich**
   - Voraussetzungen: Schritt 3.
   - Beschreibung: `--list-tests` für die Filter „kein Filter", `Category!=E2E&Category!=OsInterface`, `Category=OsInterface`, `Category!=OsInterface`, `Category=Flaky` ausführen und Zeilen-/Eindeutigkeitszahlen gegen die Baseline-Tabelle (Abschnitt „Tests") vergleichen. Gleichzeitig empirisch prüfen, ob das Konsolenformat weiterhin dem Regex in `TestDiscovery.ps1` entspricht.

5. **Lane-Läufe in CI-Form**
   - Voraussetzungen: Schritt 3; lokal Playwright-Browser und ffmpeg vorhanden (in der Inventur bestätigt).
   - Beschreibung: Die drei Lanes exakt mit den CI-Kommandozeilen ausführen (regulär mit Coverage, OS-Interface, Release-Gate) plus `MarkdownLinkCheck.Tests`. TRX-Zahlen, Outcomes, Coverage-Datei und Laufzeiten gegen die Baseline vergleichen; Abweichungen erklären.

6. **Ungefilterter Gesamtlauf in Release**
   - Voraussetzungen: Schritt 3; lokal Playwright-Browser und ffmpeg vorhanden (in der Inventur bestätigt).
   - Beschreibung: Die vollständige Suite als einen einzigen ungefilterten Lauf ausführen: `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --logger "trx;LogFileName=test-results-unfiltered.trx" --logger "console;verbosity=normal"` — ausdrücklich ohne `--filter` und ohne `--list-tests`. Dieser tatsächlich ausgeführte Gesamtlauf ist ein eigenständiger Pflichtnachweis und darf weder durch die Union der gefilterten Lanes noch durch Discovery ersetzt werden, weil nur er die gemeinsame Ausführung und Parallelisierung aller Kategorien in einem Lauf prüft. TRX-Gesamtmenge und Outcomes gegen die abgeleitete Erwartung aus der disjunkten Lane-Union vergleichen (2578 regulär + 433 OS-Interface = 3011 Resultate; auf Windows erwartbar 3009 Passed und genau die zwei dokumentierten `NotExecuted`); jede Abweichung ist zu erklären.

7. **TRX-/Retry-/Analyzer-Verifikation**
   - Voraussetzungen: Schritt 5.
   - Beschreibung: TRX-Namespace und `adapterTypeName` in den neuen TRX-Dateien prüfen; synthetische Fehler-TRX erzeugen (Kopie der OS-TRX mit umgeschriebenem Outcome des Flaky-Tests) und `Retry-FlakyTests.ps1` dagegen laufen lassen — erwartet: echter gefilterter Re-Run, Retry-TRX `*-flaky-retry.trx`, sinnvolle Ergebnisbewertung. `Analyze-FlakyTestResults.ps1` über dem Ergebnisverzeichnis ausführen (Exit 0, Tests erkannt).

8. **Coverage-Verifikation**
   - Voraussetzungen: Schritt 5.
   - Beschreibung: `coverage.cobertura.xml` im GUID-Unterordner der regulären Lane prüfen (Existenz, `line-rate` in Baseline-Größenordnung, deutlich über 70 %-Gate); ReportGenerator-Aufruf der CI bleibt unverändert anwendbar.

9. **Dokumentation und Lifecycle-Artefakte**
   - Voraussetzungen: Schritte 5–8 grün.
   - Beschreibung: Zweisprachige Release-Notes-Einträge in `docs/RELEASE_NOTES.md` (EN + DE, mit Issue-/PR-Bezug); Plattform-Entscheidung (VSTest via `xunit.v3.mtp-off`, Begründung, Zielversionen) im PR-Text und Handover dokumentieren; Baseline-/Vergleichstabelle inklusive des ungefilterten Gesamtlaufs ablegen. Hilfedateien nur anpassen, falls Schritte 4–8 tatsächliche Verhaltensänderungen gezeigt haben.

10. **CI-Verifikation auf dem Branch**
   - Voraussetzungen: Schritte 1–9 committed und gepusht.
   - Beschreibung: PR gegen `staging`; `pr-staging-ci.yml` grün (blockierende reguläre Lane inkl. Coverage-Gate; OS-Lane best-effort ohne neue Flake-Auffälligkeiten). Fail-fast-Überwachung der Checks gemäß den globalen Regeln.

## Tests

### Baseline (fixiert aus der Inventur, Commit `e13c1560`, Windows lokal)

| Lane / Prüfung | Entdeckt (`--list-tests`-Zeilen / eindeutig) | Ausgeführt (TRX) | Passed | Failed | NotExecuted | Nachweis-Inventur |
|---|---:|---:|---:|---:|---:|---|
| regulär (`Category!=E2E&Category!=OsInterface`) | 2397 / 2394 | 2578 | 2578 | 0 | 0 | inventory/tests.md |
| OS-Interface (`Category=OsInterface`) | 433 / 433 | 433 | 431 | 0 | 2 | inventory/tests.md |
| Release-Gate (`Category!=OsInterface`) | 2397 / 2394 | 2578 | 2578 | 0 | 0 | inventory/tests.md |
| alle (kein Filter, nur Discovery; kein Baseline-Ausführungslauf) | 2830 / 2827 | — | — | — | — | inventory/tests.md |
| `Category=Flaky` (nur Discovery) | 1 / 1 | — | — | — | — | inventory/tests.md |
| MarkdownLinkCheck (ungefiltert) | — | 6 | 6 | 0 | 0 | inventory/tests.md |

Erwartete `NotExecuted` in der OS-Lane: `FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit` (Windows-Skip) und `DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads` (dokumentierter Skip). Coverage-Baseline regulär: `line-rate` 0,9439; Laufzeiten ca. 1,2 min / 6,5 min / 52 s.

Für den verbindlichen ungefilterten Gesamtlauf existiert in der Inventur bewusst keine eigene Ausführungs-Baseline. Die Erwartung wird deshalb aus der disjunkten Lane-Union abgeleitet: `Category!=E2E&Category!=OsInterface` (2578 TRX-Resultate) plus `Category=OsInterface` (433 TRX-Resultate) erfasst wegen der erzwungenen Konvention `E2E ⊆ OsInterface` alle Tests genau einmal, also erwartbar **3011 TRX-Resultate**; auf Windows entsprechen dem erwartbar **3009 Passed** und genau die zwei dokumentierten `NotExecuted`. Diese 3011 sind keine gemessene Baseline, sondern die dokumentierte Zählweisen-Ableitung; jede Abweichung im tatsächlichen ungefilterten Lauf ist zu erklären. Der Nachweis gilt nur durch die reale Ausführung ohne `--filter`, nicht durch die Lane-Union und nicht durch `--list-tests`.

Hinweis aus der Inventur: Discovery-Zeilen und TRX-Resultate sind nicht gleichwertig (Theory-Datenzeilen); der Vergleich erfolgt daher spaltenweise innerhalb derselben Quelle (Discovery gegen Discovery, TRX gegen TRX), niemals quer.

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| — | — | Keine neuen Testmethoden: Die Anforderung ist eine Infrastruktur-Migration; der Nachweis erfolgt über die bestehende Suite, die Lane-/Discovery-Vergleiche und die Skript-Verifikationen. |

### Betroffene bestehende Tests

| Test / Testklasse | Grund der Anpassung |
|-------------------|---------------------|
| `FlakyConventionTests` | Keine fachliche Anpassung geplant; dient als reflektiver Nachweis, dass `Flaky ⇒ OsInterface` und `E2E ⇒ OsInterface` unter xunit 4.x weiterhin gelten. Nur bei Breaking Changes der Trait-API minimale technische Anpassung. |
| `OsInterfaceFactAttribute` / `OsInterfaceTheoryAttribute` / `OsInterfaceAttribute` / `FlakyAttribute` | Nur bei Signaturänderungen von `ITraitAttribute`/`FactAttribute`/`TheoryAttribute` in xunit 4.x minimal anpassen. |
| Gesamte Suite (445 Dateien) | Keine fachliche Anpassung; einzelne Tests dürfen weder deaktiviert noch abgeschwächt werden. Einzelne flaky Ausfälle unter Last werden gemäß AGENTS.md einzeln wiederholt und ehrlich berichtet. |

### E2E-Tests (primärer Funktionsnachweis)

Keine E2E-Tests erforderlich: Die Anforderung berührt keinen über UI oder Nutzeraktion erreichbaren Ablauf — es gibt keine neue oder geänderte Benutzerinteraktion, keinen Dialog und keinen Anwendungsfluss. Der „Benutzer" dieser Änderung ist die CI/das Buildsystem; der Funktionsnachweis wird daher über die lane-getrennten Testläufe in exakter CI-Form, den zusätzlichen tatsächlich ausgeführten ungefilterten Gesamtlauf, die Discovery-/TRX-Vergleiche, die TRX-/Coverage-Artefaktprüfung und die Skript-Verifikationen erbracht (Akzeptanzszenarien). Die bereits vorhandenen Browser-E2E-Tests der OS-Lane laufen unverändert mit und dienen als indirekter Nachweis, dass die Ausführungsumgebung unter xunit 4.x intakt ist.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | Happy Path reguläre Lane mit Coverage | Entwickler führt exakt den CI-Befehl aus bzw. CI-Job `build-and-test` läuft | Migration committed; TestResults-Verzeichnis leer | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=normal"` | Exit 0; `test-results.trx` im VSTest-Namespace mit 2578 Resultaten (Passed 2578, Failed 0) oder jede Abweichung dokumentiert erklärt; `coverage.cobertura.xml` im GUID-Unterordner mit `line-rate` in Baseline-Größenordnung (> 70 %-Gate); Adaptermeldung zeigt xunit VSTest Adapter 4.x | Lokaler Lauf + grüner CI-Lauf; TRX/Coverage als Dateinachweis; Vergleichstabelle gegen Baseline |
| 2 | OS-Interface-Lane inkl. erwarteter Skips | CI-Job `os-interface-tests` bzw. lokale Nachstellung | Wie Szenario 1; Playwright-Browser installiert | `dotnet test ... --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx" --logger "console;verbosity=normal"` | Exit 0; 433 TRX-Resultate, 431 Passed, genau die zwei dokumentierten `NotExecuted`; keine neue Fehlschlagssignatur; Laufzeit in Baseline-Größenordnung (~6,5 min, keine explosive Abweichung) | TRX-Vergleich gegen Baseline; Protokoll im Handover/Abnahmeartefakt |
| 3 | Release-Gate-Lane | Release-Workflow bzw. lokale Nachstellung | Wie Szenario 1 | `dotnet test ... --filter "Category!=OsInterface" --logger "trx;LogFileName=final-test-results.trx" --logger "console;verbosity=normal"` | Exit 0; 2578/2578; keine Coverage-Datei (diese Lane hat bewusst keine) | TRX-Vergleich; Nachweis identischer Ergebnismenge zur regulären Lane wie in der Baseline |
| 4 | Ungefilterter Gesamtlauf in Release | Entwickler führt den vollständigen Suite-Aufruf als einen einzigen Lauf aus | Migration committed; Release-Build vorhanden; Playwright-Browser und ffmpeg lokal vorhanden; TestResults-Verzeichnis leer | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --logger "trx;LogFileName=test-results-unfiltered.trx" --logger "console;verbosity=normal"` — ausdrücklich ohne `--filter` und ohne `--list-tests`; alle Kategorien laufen gemeinsam in einem einzigen VSTest-Lauf | Exit 0; `test-results-unfiltered.trx` im VSTest-Namespace; Gesamtmenge und Outcomes werden gegen die abgeleitete Erwartung von 3011 Resultaten (2578 regulär + 433 OS-Interface) verglichen, auf Windows erwartbar 3009 Passed und genau die zwei dokumentierten `NotExecuted`; jede Abweichung ist erklärt; keine Testausfälle durch die gemeinsame Parallelisierung aller Kategorien | Ungefiltertes Konsolenprotokoll und `test-results-unfiltered.trx`; Vergleichstabelle gegen die dokumentierte Zählweisen-Ableitung im Handover/Abnahmeartefakt |
| 5 | Flaky-Retry-Gesamtpfad (Wartesituation/Fehlerfall) | Entwickler startet `Retry-FlakyTests.ps1` mit `-PrimaryTrx` auf eine synthetische TRX-Kopie, in der der eine Flaky-Test als `Failed` markiert ist | Echte OS-TRX aus Szenario 2 liegt vor; synthetische Kopie ist erzeugt | (1) `Get-FlakyTestNames` führt `--list-tests --filter "Category=Flaky"` aus — Konsolenformat muss zum Regex passen, genau 1 Methode erkannt; (2) Skript erkennt den simulierten Fehlschlag als Flaky-Schnittmenge; (3) genau ein gefilterter Re-Run `(Category=Flaky)&(FullyQualifiedName~...)` läuft real; (4) Retry-TRX `*-flaky-retry.trx` entsteht; (5) Ergebnisbewertung meldet recovered/persistent korrekt | Vollständiger Retry-Pfad real durchlaufen, ohne einen Test zu verändern; Ausgabe und Exitcodes plausibel | Skriptprotokoll, Retry-TRX im VSTest-Namespace, dokumentierter Exitcode; anschließend `Analyze-FlakyTestResults.ps1` über dem Verzeichnis mit Exit 0 und erkannter Testmenge |
| 6 | Discovery-/Trait-Integrität | Entwickler führt `--list-tests` je Filter aus und lässt `FlakyConventionTests` laufen | Migration committed | `--list-tests` für alle fünf Baseline-Filter; regulärer Lane enthält `FlakyConventionTests` | Zeilen-/Eindeutigkeitszahlen entsprechen der Baseline (2830/2397/433/2397/1) oder Abweichungen sind erklärt; `FlakyConventionTests` grün — `OsInterface`-Attribute landen weiterhin in den erwarteten Filtern | Vergleichstabelle Discovery-vs-Baseline; grüner Konventionstest |
| 7 | MarkdownLinkCheck-Projekt versionsgleich | Entwickler führt `dotnet test tools/MarkdownLinkCheck.Tests/MarkdownLinkCheck.Tests.csproj` aus | Migration committed | Ungefilterter Lauf | Exit 0, 6/6 bestanden; Paketgraph zeigt xunit-4.x ohne 3.x-Restbestände | Konsolenprotokoll; `dotnet list package --include-transitive` beider Projekte ohne xunit-3.x-/MTP-v1-Pakete |
| 8 | Build-Integrität | Entwickler/CI baut die Solution | Migration committed | `dotnet build VideoPlayer.sln` Debug, dann Release | Beide Builds fehlerfrei; Warnungszahl nicht über der Baseline von 139 bzw. jede neue Warnung behoben oder ausdrücklich begründet | Build-Protokolle Debug + Release |
| 9 | CI-End-to-End des Branches | Push/PR gegen `staging` | Schritte 1–9 der Umsetzung committed | GitHub Actions `pr-staging-ci.yml` läuft | Blockierende reguläre Lane grün inkl. Coverage-Gate 70 %, Artefakte `coverage-report-pr` und `test-results-pr` vorhanden; OS-Lane best-effort ohne neue Flake-Auffälligkeiten; Artifact `test-results-os-interface-pr` enthält TRX im erwarteten Namensschema | Grüner Workflow-Lauf; Artifact-Inspektion |

## Offene Punkte

Keine. Die beiden in der Anforderung genannten offenen Fragen sind entschieden: Die Plattform-Frage ist durch die verbindliche Orchestrator-Weisung zugunsten des konservativen VSTest-Wegs (`xunit.v3.mtp-off`) beantwortet und als Designentscheidung dokumentiert. Die Zielversionsfrage ist anhand der in der Inventur erhobenen NuGet-Daten festgelegt (`xunit.v3.mtp-off` 4.0.4 + `xunit.runner.visualstudio` 4.0.2; `Microsoft.NET.Test.Sdk` unverändert 18.12.0); die verbleibende erneute Versionsprüfung unmittelbar vor Umsetzung ist als Schritt 1 der Umsetzungsreihenfolge verankert und keine offene inhaltliche Frage.
