# Bestandsaufnahme: Issue #399 xunit.v3 4.x-Migration

**Zweck:** Faktenbasierter Ist-Zustand der xunit-/Testinfrastruktur für die spätere Entscheidung und Migration. Dieses Dokument enthält keine Implementierung, keine Zielarchitektur und keine verbindliche Entscheidung zwischen VSTest und Microsoft.Testing.Platform (MTP) v2.

## Ausgangspunkt und Verfahren

- Repository: `D:\Repositories\softwareschmiede\10142045-4258-43cb-a713-b50e6e34ca95`
- Branch: `task/issue-399-10142045425843cba713b50e6e34ca95-xunitv3-4x-migration-322-403-r`
- Basis für die Aufgabe laut Branch-Namen: `staging`
- Commit zu Beginn der Inventur: `e13c1560f08c81aa684cd9118bf76c70996b24ef`
- Uncommitted zu Beginn: nur die untracked Aufgabendateien `issue.md` und `todo.md` im Aufgabenordner; während der Inventur kamen ausschließlich die hier dokumentierten Inventory-Artefakte hinzu
- Zeitraum der Befundaufnahme: 2026-12-09 ca. 05:49 bis 06:05 (+01:00)
- Lokale Umgebung: Windows, Rechner `DESKTOP-CM8OBSG`, Benutzer `Martin`
- Lokale SDK-Auswahl: .NET SDK **11.0.101**, weil keine `global.json` existiert; installiert sind außerdem SDK 10.0.404 und Runtime .NET 10.0.15/10.0.16. Die CI installiert ausdrücklich `10.0.x`.
- Quellenlage: Projektdateien, evaluierte MSBuild-Eigenschaften, `project.assets.json`, Workflows, Skripte, Hilfedateien, README/INDEX, Release Notes, frühere Abnahmeberichte und lokal ausgeführte Baseline-Läufe
- Nachweise: Rohlogs, Paketlisten, TRX-/Coverage-Dateien und Exitcode-Dateien unter `inventory/test-results/` (`inventory/test-results/`)

## Zusammenfassung

1. Beide Testprojekte (`VideoWebPlayer.Tests`, `tools/MarkdownLinkCheck.Tests`) sind .NET-10-xunit.v3-Testprojekte mit `xunit.v3` **3.2.2**, `xunit.runner.visualstudio` **3.1.5** und `Microsoft.NET.Test.Sdk` **18.12.0**.
2. Beide Testprojekte erzeugen ausführbare Testanwendungen: evaluiert `OutputType=Exe`, `UseAppHost=true`, `IsTestingPlatformApplication=true`; zugleich evaluiert `TestingPlatformDotnetTestSupport=False` und die aufgezeichneten `dotnet-test`-Läufe laufen über den **xUnit.net VSTest Adapter 3.1.5**.
3. `Microsoft.Testing.Platform`/`Microsoft.Testing.Platform.MSBuild` **1.9.1** ist bereits transitiv über `xunit.v3` → `xunit.v3.mtp-v1` → `xunit.v3.core.mtp-v1` vorhanden. Es ist kein separat bewusst konfigurierter MTP-Modus erkennbar.
4. Die operative Infrastruktur ist stark VSTest-/TRX-geprägt: CI verwendet `--filter`, `--collect:"XPlat Code Coverage"`, `--logger "trx;LogFileName=..."`; Retry- und Analyzer-Skripte parsen VSTest-TRX und die Textausgabe von `--list-tests`.
5. Es existieren drei zentrale CI-Lanes: regulär blockierend mit Coverage, best-effort OS-Interface ohne Coverage, Release-Gate mit Filter `Category!=OsInterface`. Alle wurden lokal in ihrer CI-Form ausgeführt und waren grün.
6. Baseline: regulärer Lane **2578/2578 bestanden** mit 94,39 % Line Coverage; OS-Interface-Lane **431 bestanden + 2 dokumentierte Nichtausführungen von 433**; Release-Gate **2578/2578 bestanden**. MarkdownLinkCheck: **6/6 bestanden**.
7. Die Trait-Infrastruktur nutzt xunit.v3-spezifische `Xunit.v3.ITraitAttribute`-Implementierungen. `FlakyConventionTests` erzwingt `Flaky ⇒ OsInterface` und `E2E ⇒ OsInterface`.
8. Von NuGet wurden am 2026-12-09 u. a. `xunit.v3` **4.0.4**, `xunit.v3.mtp-off` **4.0.4**, `xunit.runner.visualstudio` **4.0.2** und `Microsoft.NET.Test.Sdk` **18.13.0** als verfügbare neuere Versionen gemeldet. Das ist ein Versionsinventar, keine Zielwahl.

## Details

Die folgenden Detaildokumente sind Bestandteil dieser Inventur und werden hier zentral verlinkt:

- [inventory/testprojekte.md](inventory/testprojekte.md) – Testprojekte, Paketreferenzen, transitive xunit/MTP/VSTest-Pakete, evaluierte MSBuild-Eigenschaften, SDK-/NuGet-Zustand
- [inventory/ci-workflows.md](inventory/ci-workflows.md) – exakte CI-Testbefehle, Lane-Eigenschaften, Artifacts, Coverage-Gate, Release-Gate
- [inventory/testinfrastruktur.md](inventory/testinfrastruktur.md) – xunit-Traits, Attribute, Konventionstests, Collections/Parallelisierung, Skip-/Plattform-Sonderfälle
- [inventory/skripte.md](inventory/skripte.md) – Retry-/Analyzer-Logik, TRX-Parsing, `--list-tests`-Parsing und deren Verifikation
- [inventory/dokumentation.md](inventory/dokumentation.md) – Release-Notes-/Doku-Konventionen und vorhandenes xunit-4-Vorwissen
- [inventory/querschnitt.md](inventory/querschnitt.md) – Querschnittsliste aller aktiven `dotnet-test`-Aufrufmuster in Workflows, Skripten und Betriebsdoku
- [inventory/tests.md](inventory/tests.md) – vollständige Testlauf-Baseline mit Befehlen, Exitcodes, TRX-/Coverage-Nachweisen und nicht durchgeführten Läufen

## Wesentliche Ist-Fakten

### Testprojekte und Pakete

| Projekt | TFM | xunit | VSTest-Adapter | Test SDK | Besondere Testpakete |
|---|---|---:|---:|---:|---|
| `VideoWebPlayer.Tests` | net10.0 | xunit.v3 3.2.2 | xunit.runner.visualstudio 3.1.5 | Microsoft.NET.Test.Sdk 18.12.0 | bunit 2.15.2, Playwright 1.65.1, Moq 4.21.0, EF Core 10.0.15, coverlet.collector 10.1.1 |
| `tools/MarkdownLinkCheck.Tests` | net10.0 | xunit.v3 3.2.2 | xunit.runner.visualstudio 3.1.5 | Microsoft.NET.Test.Sdk 18.12.0 | keine zusätzlichen Testframeworks |

Beide Projekte stehen in `VideoPlayer.sln`. Keine `global.json`, keine `xunit.runner.json` und keine RunSettings-Datei wurden gefunden. Details und transitive Paketlisten: [inventory/testprojekte.md](inventory/testprojekte.md).

### Runner- und Plattformzustand

Evaluierte MSBuild-Eigenschaften zeigen für beide Testprojekte denselben Zustand:

- `OutputType=Exe`
- `UseAppHost=true`
- `GenerateProgramFile=false`
- `GenerateTestingPlatformEntryPoint=false`
- `IsTestingPlatformApplication=true`
- `TestingPlatformDotnetTestSupport=False`
- `UseMicrosoftTestingPlatformRunner` leer

Der generierte Einstiegspunkt enthält sowohl einen MicrosoftTestingPlatform-Pfad für `--server`/`--internal-msbuild-node` als auch den xunit-InProc-ConsoleRunner. Die tatsächlichen aufgezeichneten `dotnet-test`-Ausführungen melden aber:

```text
xUnit.net VSTest Adapter v3.1.5+1b188a7b0a (64-bit .NET 10.0.16)
```

Damit ist der Ist-Zustand hybrid: xunit.v3/MTP-v1-fähige ausführbare Testassemblys, aber operative Ausführung über VSTest-Adapter und VSTest-Kommandozeilen.

### CI-Testbefehle

Kurzfassung (vollständige Zeilen und Kontext in [inventory/ci-workflows.md](inventory/ci-workflows.md)):

| Lane | Dateien | Filter | Coverage/TRX | Blockierung |
|---|---|---|---|---|
| regulär | `pr-staging-ci.yml:144`, `staging-ci.yml:123` | `Category!=E2E&Category!=OsInterface` | `--collect:"XPlat Code Coverage"`, `test-results.trx` | blockierend, Coverage-Gate 70 % |
| OS-Interface | `pr-staging-ci.yml:219`, `staging-ci.yml:196` | `Category=OsInterface` | `test-results-os-interface.trx`, Retry-TRX möglich | best-effort, `continue-on-error` |
| Release-Gate | `release.yml:116` | `Category!=OsInterface` | `final-test-results.trx`, keine Coverage | blockierend bei Release-Erzeugung |

Alle verwenden `--no-build -c Release` und den xunit/VSTest-Konsolenlogger. Die CI läuft auf Ubuntu mit .NET 10.0.x. In den OS-Lanes wird vorher Chromium über `playwright.ps1` installiert.

### Traits und Testtopologie

- `VideoWebPlayer.Tests` enthält 445 C#-Quelldateien außerhalb `bin/`/`obj/`.
- Zentrale Kategorien: `E2E`, `OsInterface`, `Flaky`.
- `[OsInterface]`: 87 Klassen + 1 Methode.
- `[Trait("Category", "E2E")]`: 57 Klassen + 32 Methoden.
- `[Flaky]`: 1 Methode.
- `[OsInterfaceFact]`: 1 Methode; `[OsInterfaceTheory]` existiert nur als reserviertes Attribut.
- `MediaSourceClassifierCollection` ist die einzige gefundene CollectionDefinition und setzt `DisableParallelization=true`.
- 87 Quelltextvorkommen von `Xunit.TestContext.Current.CancellationToken` nutzen eine xunit.v3-spezifische API.
- `MarkdownLinkCheck.Tests` enthält eine Datei mit 6 Facts und keinerlei eigener Trait-Infrastruktur.

Details: [inventory/testinfrastruktur.md](inventory/testinfrastruktur.md).

### TRX-, Coverage- und Skriptabhängigkeiten

Die Folgeverarbeitung ist nicht neutral gegenüber dem Testrunner:

- `scripts/lib/Trx.ps1` parst explizit den VSTest-TRX-Namespace `http://microsoft.com/schemas/VisualStudio/TeamTest/2010`.
- `scripts/lib/TestDiscovery.ps1` parst die Konsolenausgabe von `dotnet test --list-tests --filter "Category=Flaky"` zeilenweise per Regex.
- `scripts/Retry-FlakyTests.ps1` erzeugt einen einmaligen gefilterten Re-Run mit `--filter "(Category=Flaky)&(FullyQualifiedName~...)"` und eigener Retry-TRX.
- `scripts/Analyze-FlakyTestResults.ps1` gruppiert Primär- und Retry-TRX über Dateinamenskonventionen und berechnet Quarantäne-/Re-Entry-Statistiken.
- ReportGenerator liest `coverage.cobertura.xml` aus GUID-Unterordnern und das CI-Gate erzwingt 70 % Line Coverage.

Beide Skripte wurden auf der Baseline erfolgreich verifiziert. Details: [inventory/skripte.md](inventory/skripte.md).

## Testlauf-Nachweis im Überblick

| Lane/Projekt | Ergebnis | Besonderheiten | Detailnachweis |
|---|---|---|---|
| regulärer Lane | 2578 Passed / 2578, Exit 0 | Cobertura-Coverage, line-rate 0.9439 | [inventory/tests.md](inventory/tests.md) |
| OS-Interface-Lane | 431 Passed + 2 NotExecuted / 433, Exit 0 | 1 Windows-Skip, 1 dokumentierter fachlicher Skip; Temp-DB-Cleanup-Meldungen | [inventory/tests.md](inventory/tests.md) |
| Release-Gate-Lane | 2578 Passed / 2578, Exit 0 | keine Coverage | [inventory/tests.md](inventory/tests.md) |
| MarkdownLinkCheck.Tests | 6 Passed / 6, Exit 0 | keine Traits/Filter | [inventory/tests.md](inventory/tests.md) |
| Retry-Skript | Exit 0, keine Flaky-Fehlschläge | kein Retry-Lauf nötig | [inventory/skripte.md](inventory/skripte.md) |
| Analyzer-Skript | Exit 0, 431 stabil, 0 Kandidaten | 1 Flaky-markierter Test bekannt | [inventory/skripte.md](inventory/skripte.md) |

## Bestehendes Wissen und Dokumentationskonventionen

- `docs/help/stabilitaet/os-interface-tests.md` beschreibt die Lane-/Trait-/Retry-/TRX-Konventionen sehr konkret und ist eine Hauptberührungsstelle.
- `README.md` und `docs/INDEX.md` enthalten ungefilterte Standard-`dotnet test`-Befehle beider Testprojekte.
- `docs/RELEASE_NOTES.md` ist zweisprachig (EN/DE) und enthält bereits die Zurückstellung des xunit.v3-Ökosystems 4.x in W48/W49 sowie den Verweis auf Issue #399.
- Ein früherer Abnahmebericht zu NuGet-Updates begründete die damalige xunit-4-Nichtmigration mit den VSTest-spezifischen CI-Flags `--collect` und `--logger trx`. Dieselbe Datei formulierte „keine Microsoft.Testing.Platform-Pakete“; heute ist MTP 1.9.1 bereits transitiv vorhanden, daher ist diese Aussage nur als „keine direkt hinzugefügten MTP-Pakete/kein bewusster MTP-Modus“ zu lesen.

Details: [inventory/dokumentation.md](inventory/dokumentation.md).

## Abweichungen und besondere Beobachtungen

1. **SDK-Abweichung lokal vs. CI:** lokal SDK 11.0.101 wegen fehlender `global.json`, CI SDK 10.0.x. Die Tests liefen lokal dennoch auf .NET 10.0.16 grün.
2. **Discovery-Zählung ≠ TRX-Zählung:** `--list-tests` zeigt im regulären/Releasegate-Filter 2397 Zeilen, während der tatsächliche Lauf 2578 TRX-Resultate enthält. Für Theory-/Datenzeilen sind Konsolen-Discovery und TRX daher nicht gleichwertig.
3. **Release-Filtertext:** `Category!=OsInterface` und regulärer `Category!=E2E&Category!=OsInterface` liefern in der aktuellen Topologie dieselbe Ausführungsmenge, weil `E2E ⊆ OsInterface` erzwungen wird. Der Unterschied bleibt trotzdem sichtbar in Kommandozeile, Coverage und TRX-Dateiname.
4. **Kein `Playwright=true`-Trait:** In aktueller Quelle und CI ist kein solcher Filter mehr aktiv; Browser-E2E ist über `E2E` + `OsInterface` organisiert.
5. **TRX-Adapterverweis:** Die TRX-Dateien verweisen auf `executor://xunit/VsTestRunner3/netcore/` und bestätigen damit die aktuelle VSTest-Adapter-Ausführung.
6. **Build-Warnungen:** Der Release-Baseline-Build endet mit 0 Fehlern und 139 vorhandenen Warnungen; sie wurden nicht verändert.
7. **Lokale Umgebung:** Playwright-Browser waren lokal installiert; CI installiert Chromium explizit in den OS-Lanes. ffmpeg 9.0.2 war lokal verfügbar.

## Grenzen dieser Inventur

- Keine Paketaktualisierung, keine Codeänderung, keine Workflowänderung und keine Dokumentationsänderung außerhalb dieses Aufgabenordners.
- Keine experimentelle Ausführung mit xunit 4.x, MTP v2 oder `xunit.v3.mtp-off`; die Kompatibilität dieser Optionen ist nicht empirisch getestet.
- Kein Linux-Lauf; OS-abhängige Unterschiede sind nur aus Code/CI und dem Windows-Lauf bekannt.
- Keine Entscheidung zwischen VSTest und MTP v2. Diese Entscheidung ist laut Aufgabe bewusst offen und muss vor der Implementierung getroffen werden.
- Die verfügbaren NuGet-Versionsstände sind eine Momentaufnahme vom 2026-12-09.

## Ergebnis der Inventur

Die Ausgangsbasis ist stabil und vollständig genug dokumentiert, um die offene Runner-Entscheidung faktenbasiert vorzubereiten. Die wichtigste strukturelle Feststellung ist die doppelte Kopplung des Ist-Zustands: Die Testassemblys sind bereits xunit.v3/MTP-v1-artige ausführbare Anwendungen, während Ausführung, Filterung, Coverage, TRX-Uploads, Retry, Flake-Statistik und Dokumentation aktuell konsistent um den VSTest-Adapter und VSTest-Formate herum organisiert sind.
