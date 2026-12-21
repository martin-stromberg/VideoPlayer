# Ergänzungsabnahme Schritt 1 – CI-Korrektur

## Ergebnis

**Status:** Erfüllt

Unabhängige gezielte Nachabnahme von 12111dec gegenüber e2b9407b am 2026-12-21 durch Codex CI-Nachabnahme im eigenen isolierten Worktree. Tatsächlichen Diff selbst geprüft: neun explizite CancellationToken-Übergaben und zwei semantisch äquivalente Assert.Single-Prädikat-Overloads ausschließlich im neuen Windows-Test. Keine Launcher-, Guard-, Produktcode- oder Assertionstärkenänderung; keine Warnungsunterdrückung.

## Abweichungen

Keine offenen Abweichungen.

## Hinweise

Selbst ausgeführt: Restore Exit 0; frischer strenger Debug-Rebuild mit TreatWarningsAsErrors=true und der vorgegebenen CI-Ausnahmeliste (127 Bestandswarnungen, 0 Fehler); Release-Build (127 Bestandswarnungen, 0 Fehler). Selektive Tests: 25 Schutztests und ein echter headed Windows-Test, insgesamt 26 bestanden, 0 Fehler, 0 Skips. Keine Codekorrekturen durch den Prüfer.

Windows-Evidenz selbst ausgewertet: tatsächliche PID 4284/CIM-Kommandozeile enthält --disable-custom-jumplist und kein --headless; Seite geladen; eigenes temporäres Profil entfernt und dessen Abwesenheit zusätzlich geprüft. Drei nachfolgende Manifeste jeweils exakt gleich zum Vormanfest mit 204 Dateien (Pfad, Zeit, Länge, SHA256). Keine Shellambiguität oder Wiederholung. Keine fremden Prozesse, Profile oder Sprunglisten verändert.

Eigene vollständige Protokolle und Manifeste wurden unter ci-verification-logs erzeugt: restore.log, debug-rebuild.log, release.log, guard-tests.log, windows-test.log, manifest-evaluation.json sowie windows-20261221T025354952. Sie sind vor Archivierung durch die Koordination dauerhaft zu sichern. Der ergänzende Bericht heißt ci-verification.md. Diese Bezeichnungen sind bewusst Klartext, damit nach Featurearchivierung keine toten Links verbleiben.

Die frühere unabhängige Vollsuite und Abnahme sind historische übernommene Evidenz, keine eigene Ausführung dieses Laufs: 3100 gesamt, 3096 bestanden, 2 Ausfälle, 2 Skips; beide Ausfälle anschließend jeweils dreimal grün, dazu drei erfolgreiche Windows-Läufe. Der Gesamtlauf war nicht durchgehend grün. Die aktuelle Nachprüfung beschränkt sich wegen der ausschließlich analyzerbedingten Korrektur auf frische Builds und die betroffenen 26 Tests. Frühere Mutationstests und Analyzer-Repro werden historisch übernommen; in dieser Nachprüfung keine Mutation oder Vollsuite erneut durchgeführt.
