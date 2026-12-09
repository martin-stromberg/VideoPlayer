# Testskripte und TRX-Verarbeitung

## `scripts/Retry-FlakyTests.ps1`

Zweck laut Kopfkommentar (`scripts/Retry-FlakyTests.ps1` Zeilen 3–21): fehlgeschlagene, als `Flaky` markierte Tests genau einmal wiederholen. Der Aufruf in CI ist in [ci-workflows.md](ci-workflows.md) dokumentiert.

Ablauf im aktuellen Stand:

1. Primär-TRX einlesen (`Get-TrxTestResults`, Zeilen 55–60).
2. Alle TRX-Ergebnisse mit Outcome `Failed` einsammeln und Theory-Datenzeilen per `ConvertTo-MethodName` auf Methoden-FQNs normalisieren (Zeilen 62–69).
3. Die Flaky-Menge des Projekts über `Get-FlakyTestNames` ermitteln (Zeilen 71–74).
4. Nur die Schnittmenge „fehlgeschlagen im Primärlauf“ ∩ „Flaky-markiert“ wird wiederholt (Zeilen 74–78).
5. Genau ein gefilterter Re-Run (Zeilen 83–99):

```powershell
dotnet test $TestProject -c $Configuration --no-build `
    --filter "(Category=Flaky)&($nameFilter)" `
    --logger "trx;LogFileName=$RetryTrxFileName" `
    --results-directory $resultsDirectory `
    --logger "console;verbosity=normal"
```

`$nameFilter` besteht aus mit `|` verbundenen `FullyQualifiedName~<method>`-Teilen. Der Standardname der Retry-TRX ist `<primaername>-flaky-retry.trx` im selben Verzeichnis wie die Primär-TRX (Zeilen 84–92).

Ergebnisbewertung:

- Nur `Passed` im Retry gilt als recovered (Zeilen 101–115).
- Kein Ergebnis oder erneutes `Failed` gilt als persistent (Zeilen 117–119).
- Andere Outcomes wie `NotExecuted` gelten als nicht recovered/indeterminate (Zeilen 120–122).
- Persistente oder indeterminate Flaky-Fehlschläge erzeugen Exit 1 (Zeilen 132–135); in CI bleibt der Job wegen Job-level `continue-on-error` trotzdem nicht blockierend.
- Fehlendes/unauswertbares Primär-TRX oder keine Flaky-Schnittmenge erzeugen Exit 0, damit der `if: failure()`-Schritt keine zusätzliche Ursache vortäuscht (Zeilen 56–69, 74–78).

## `scripts/lib/TestDiscovery.ps1`

`Get-FlakyTestNames` (Zeilen 13–32) ruft aus:

```powershell
dotnet test $ProjectPath -c $Configuration --no-build --list-tests --filter "Category=Flaky"
```

und parst die Textausgabe zeilenweise. Jede getrimmte Zeile, die dem Regex `^([A-Za-z0-9_]+(\.[A-Za-z0-9_]+)+)` entspricht, wird als Testname in ein `HashSet[string]` übernommen. Es gibt kein JSON-/XML-Ausgabeformat für Discovery; die Logik hängt damit an der aktuellen Konsolenformatierung von `dotnet test`/xunit/VSTest.

`ConvertTo-MethodName` (Zeilen 34–41) normalisiert Theory-Datenzeilen der Form `Namespace.Class.Method(arg: 1)` auf `Namespace.Class.Method`.

## `scripts/lib/Trx.ps1`

Dieses Hilfsskript ist explizit VSTest-TRX-basiert:

- Namespace: `http://microsoft.com/schemas/VisualStudio/TeamTest/2010` (Zeile 14)
- `Get-TrxDocument`: lädt XML oder liefert `$null` bei fehlender/unauswertbarer Datei (Zeilen 16–29)
- `New-TrxNamespaceManager`: registriert Präfix `t` (Zeilen 31–39)
- `Get-TrxTestResults`: liest `//t:UnitTestResult` und bildet `testName -> outcome` (Zeilen 41–54)
- `Get-TrxRunStartTime`: liest `//t:Times/@start` als UTC-Laufzeitpunkt, mit `$null` bei Fehlern (Zeilen 56–72)

Damit hängen Retry und Analyzer direkt am VSTest-TRX-Schema.

## `scripts/Analyze-FlakyTestResults.ps1`

Zweck laut Kopfkommentar (Zeilen 3–35): TRX-Dateien auf Flake-Ereignisse auswerten, Quarantäne- und Re-Entry-Kandidaten melden. Der Exitcode ist immer 0.

Datei-/Laufmodell:

- `<name>.trx` ist der Primärlauf.
- `<name>-flaky-retry.trx` im selben Verzeichnis ist der zugehörige Retry (Zeilen 7–9).
- Rekursive Suche nach `*.trx` in den übergebenen Pfaden (Zeilen 106–112).
- Dateien mit Basename `*-flaky-retry` werden als Retry klassifiziert, alle anderen als Primär (Zeilen 114–123).
- Reihenfolge der Primärläufe über `Get-TrxRunStartTime`, Fallback `LastWriteTimeUtc`; Fenster standardmäßig letzte 20 Läufe (Zeilen 124–130).

Flake-Definition:

- Fehlschlag im Primär-TRX + `Passed` im gepaarten Retry desselben Laufs, oder
- Fehlschlag im Primär-TRX eines Laufs und grünes effektives Ergebnis im nächsten Primärlauf (Zeilen 11–15, 185–205)

Outcome-Behandlung:

- Nur `Passed`/`Failed` zählen als Primär-Beobachtungen.
- `NotExecuted` und andere Outcomes erhöhen weder Ausführungszähler noch Fehlrate und unterbrechen Sequenzen nicht (Zeilen 163–171).
- Ein vom Retry geretteter Lauf gilt für die Primär-zu-Primär-Sequenz als effektiv grün, damit kein doppeltes Flake-Ereignis entsteht (Zeilen 196–205).
- Re-Entry zählt nur echte Primär-`Passed`-Beobachtungen; ein primärer Fehlschlag setzt die Serie zurück, auch wenn der Retry recovered (Zeilen 207–217).

Klassifikation, Defaults aus den Parametern (Zeilen 86–98) bzw. Auswertung (Zeilen 221–241):

| Klassifikation | Kriterium |
|---|---|
| `Quarantaene-Kandidat` | `FlakeEvents >= 2` oder `FailureRate >= 0.2` bei `Executions >= 5` |
| `beobachten` | mindestens 1 Flake-Ereignis oder `FailureRate >= 0.1` |
| `stabil` | sonst |

Der Report wird als Markdown-Tabelle in die Konsole geschrieben (Zeilen 247–257). In GitHub Actions werden Quarantäne-Kandidaten als `::warning::` und Re-Entry-Kandidaten als `::notice::` ausgegeben. Für die Re-Entry-Menge wird erneut `Get-FlakyTestNames` per `dotnet test --list-tests --filter "Category=Flaky"` verwendet (Zeilen 264–281).

## Weitere betroffene Skriptaufrufe

Die Workflows rufen keine weiteren selbstgeschriebenen Testfilter- oder TRX-Skripte auf. Es gibt jedoch Dokumentations-/Hilfsskripte und README-Aufrufe mit `dotnet test`; die vollständige Aufrufstellenliste steht in [querschnitt.md](querschnitt.md).

## Lokale Verifizierung der Skripte während der Inventur

- `Retry-FlakyTests.ps1` wurde nach dem erfolgreichen OS-Lane gegen die Baseline-TRX ausgeführt. Ergebnis: keine Flaky-Fehlschläge, Exitcode 0; es wurde keine Retry-TRX erzeugt. Nachweis: `test-results/retry-flaky-success-trx.log` (`test-results/retry-flaky-success-trx.log`) und `test-results/retry-flaky-success-trx.exitcode` (`test-results/retry-flaky-success-trx.exitcode`).
- `Analyze-FlakyTestResults.ps1` wurde über dem Verzeichnis der OS-Lane-TRX ausgeführt. Ergebnis: 431 ausgewertete Tests, davon 1 Flaky-markiert in der Re-Entry-Grundmenge, keine Fehlschläge, Exitcode 0. Nachweis: `test-results/analyze-flaky-os-trx.log` (`test-results/analyze-flaky-os-trx.log`) und `test-results/analyze-flaky-os-trx.exitcode` (`test-results/analyze-flaky-os-trx.exitcode`).

Beide Verifikationen zeigen, dass die aktuellen Skripte mit den von VSTest/xunit 3.2.2 erzeugten TRX-Dateien funktionieren. Sie sagen nichts darüber aus, ob MTP v2 dasselbe TRX-Schema, dieselben Dateinamen oder dieselbe `--list-tests`-Konsolenform erzeugt; das ist eine offene Migrationsfrage, keine getroffene Entscheidung.
