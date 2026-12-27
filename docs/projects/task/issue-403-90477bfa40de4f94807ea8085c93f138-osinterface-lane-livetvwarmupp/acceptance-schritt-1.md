# Abnahme Schritt 1 – OS-Interface-Collection-Race (Issue 403)

## Ergebnis

**Status:** Erfüllt

Unabhängige fachliche Testabnahme am 2026-12-27 durch Codex Ersatzprüfer im exklusiven Worktree `C:/Users/Martin/AppData/Local/Temp/issue403-tests`, Stand `cf66bc33`, Basis `cdc5b422`. Der Prüfer hat nicht implementiert. Die Übernahme nach Nutzungslimit des vorherigen Prüfers erfolgt ausdrücklich ohne dessen fehlenden Abschlussbericht als Nachweis zu behandeln.

## Abweichungen

- [x] Keine auftragsbezogenen Abweichungen im geprüften Testcode oder den selbst ausgeführten Gegenproben gefunden. Keine Nachbesserung offen.

## Hinweise

- Zuerst Projekthandover und AGENTS.md, danach Git-Historie, Issue, Anforderung, Plan/Planprüfung und tatsächlichen Diff gelesen. Warmup, Puffer, Regressionen, Playlistbilder, alle acht Diagnoseklassen, Bildbedingung, Traits und Hilfe selbst geprüft. Kein Produktcode und keine fachliche Assertion zur Fehlerverdeckung entfernt.
- Warmup erfasst URL und Status als Paar; gesperrte Snapshot-Kopie verhindert Live-Enumeration. Benannter Response-Handler, `finally`, geordneter Abschluss zugelassener Callbacks und finale 404-Assertion nach allen relevanten DOM-Prüfungen erhalten das vollständige Beobachtungsfenster. Frühe und beide späten tatsächlichen Browser-404 bleiben Fehler.
- Der eigene vollständige Fokus bestand 96/96 Tests, keine Skips, Exit 0: alle elf geänderten Browserklassen mit 61 Tests, sieben Pufferregressionen, zwei Flaky-Konventionen und 26 Chromium-Tests. Der eigene Prozessnachweis verfolgt testhost → Tests → Playwright Node → Chromium im eigenen Worktree; keine bloßen Setup-Returns als Browsernachweis gewertet.
- Vier gezielte eigene Schutzmutationen kompilierten erfolgreich und verursachten fünf erwartete Fehler: Live-List-Enumeration, fehlendes Callback-Warten, beide späten 404-Fälle bei entferntem finalen Check und fehlendes complete-Prädikat. Danach bytegenaue finally-Rücknahme, leerer Testcode-Diff, erneuter Solutionbuild sowie 45/45 grüne Tests, Exit 0. Es wurde keine Abweichung direkt repariert und kein Quellcode dauerhaft verändert.
- Nur der geforderte Warmup erhält neu methodisch Flaky. Die eigene Trait-Discovery zeigt genau diesen Test mit OsInterface UND Flaky. Bildpolling nutzt tatsächlich `complete && naturalWidth > 0`; reale verzögerte und defekte Bildantwort sowie gezielt isoliertes complete=false werden abgewiesen. Bestehende On-/Off-Air-/Wiederaufnahmeflüsse selbst ausgeführt.
- Übernommene Ausführung, aber Artefakte selbst geprüft: beide Buildlogs mit je 0 Fehlern/127 Warnungen; vollständige Hauptsuite 3111 gesamt, 3109 bestanden, 0 Fehler, zwei bestehende Skips; Markdown 6/6. Shell-Exit der übernommenen Läufe nicht separat erhalten und nicht erfunden. Die fertigen TRX-/Log-Ergebnisse wurden selbst geprüft, nicht nur der Selbstbericht. Zusätzlich alle drei Implementierer-Fokus-TRX selbst geprüft, jeweils 61/61 ohne Skips; diese drei Ausführungen sind übernommen.
- Die zwei Skips betreffen einen bereits dokumentierten Continue-Watching-500-Befund und Unix-Dateirechte unter Windows. Keine neue Deaktivierung. Lokale Cleanup-Hinweise über gesperrte temporäre SQLite-Dateien bleiben ehrlich im Bericht; eigene Fokus-/Grünläufe hatten keine Testfehler und keinen Flake-Retry.
- Geprüfte Coverage: Root 96,11 % Zeilen/71,44 % Branches; datei-/zeilenweise aggregiert 30 unveränderte Dateien mit 0 %. Alle Lücken und Auswertungsgrenzen stehen im Testbericht. Der neue Testhelfer wird durch sieben ausgeführte Regressionen und Mutationen abgesichert; der Produkt-Coveragewert wird dafür nicht als Beleg missbraucht.
- Reale Abnahme außerhalb des Frameworks und Screenshot-/Usabilityprüfung nicht erforderlich für reine Test-/Hilfedokumentationsänderungen ohne Produkt-UI, Layout oder neue Nutzerinteraktion. Tatsächlich gestartete Bestands-Browserflüsse innerhalb des Harness sind separat nachgewiesen. Keine zusätzliche manuelle Abnahme behauptet.
- Re-Entry bleibt offen als spätere Messung: zehn erfolgreiche enthaltene OS-Primärläufe; lokale Wiederholungen ersetzen diese nicht. Keine Produkt-, Paket-, Schema-, Backup-, CI-, Retry- oder auftragsfremden Änderungen im Diff.
- Vollständige Befehle, Zähler, lokale TRX-/Log-/Prozessartefakte, Coverage-Dateitabelle und Prüfgrenzen stehen in `docs/features/task/issue-403-90477bfa40de4f94807ea8085c93f138-osinterface-lane-livetvwarmupp/test-results.md`. Artefakte liegen lokal unter `TestResults/acceptance403/`. Keine Commits, Hooks, Merge oder sonstige Lifecycle-Abschlussfreigabe durch diesen Prüfer vorgenommen.
