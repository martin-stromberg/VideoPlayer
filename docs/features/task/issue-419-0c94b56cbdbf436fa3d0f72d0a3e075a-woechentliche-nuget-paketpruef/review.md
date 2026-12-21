# Plan-Review

## Ergebnis

**Status:** Vollständig umgesetzt

Geprüft am 2026-12-21 gegen Branch `task/issue-419-...` (HEAD `bb60f879`). Wartungsaufgabe ohne Produktivcode-Planelemente — die Planelemente sind die Programmabläufe des Plans (Scan-Sequenz, Registration-Abgleich, Kandidatenbewertung, Umsetzung, Qualitätsnachweise, Ergebnisdokumentation). Der volle Testlauf (`dotnet test VideoWebPlayer.Tests`), `changes.log`/`RELEASE_NOTES.md`-Pflege und die PR-Erstellung sind laut Plan/Orchestrierung späteren Schritten zugeordnet und wurden daher **nicht** als Lücke gewertet; sie stehen in der Tasks-Datei zutreffend auf „Offen" mit Verweis.

## Umgesetzte Planelemente

### Scan-Sequenz (Plan: Programmablauf „Scan-Sequenz", Schritte 1–7)

- [x] `dotnet restore VideoPlayer.sln` — `ergebnisse/scan-restore.txt` („auf dem neuesten Stand")
- [x] `--vulnerable --include-transitive` — `ergebnisse/scan-vulnerable.txt`: null Befunde in allen sechs Projekten (selbst nachgelesen)
- [x] `--deprecated` **und** `--deprecated --include-transitive` — `ergebnisse/scan-deprecated.txt` + `scan-deprecated-transitive.txt`, beide null Befunde (siehe Hinweis 1)
- [x] `--outdated` (direkt) — `ergebnisse/scan-outdated-direct.txt`: exakt die drei erwarteten Kandidaten (QRCoder, Serilog.Sinks.File, Microsoft.Playwright) plus `msTools.*` „Nicht in den Quellen gefunden" — deckt sich mit der Bestandsaufnahme
- [x] Werkzeugbefund-Nachweis `--outdated --include-transitive` — `ergebnisse/scan-outdated-transitive-toolbug.txt` enthält `error: Sequence contains no matching element`
- [x] Workaround-Lauf `--include-prerelease` — `ergebnisse/scan-outdated-transitive-workaround.txt`; selbst ausgewertet: 53 Paketzeilen, **35 eindeutige Pakete** — deckt sich mit der Planangabe „35 eindeutige Pakete" (die Tasks-Datei sagt ungenau „35 Paketzeilen", gemeint sind eindeutige Pakete; keine inhaltliche Lücke, siehe Hinweis 2)
- [x] Vollständige Auflistung `--include-transitive` — `ergebnisse/list-all-transitive.txt`; selbst ausgewertet: **231 Projektzeilen / 147 eindeutige Pakete**, exakt wie behauptet; zeigt Serilog.Sinks.File noch 7.0.0 (korrekt: Eingabe vor dem Update)

### Paketweiser Registration-Abgleich (Plan: eigener Programmablauf, Punkte 1–6)

- [x] Hilfsskript nicht committed — nachgewiesen: `git ls-files` und `git status` enthalten keinerlei Skriptdatei (Suchraum: gesamtes Repo, Muster `regcheck`/`abgleich` außerhalb `ergebnisse/`, untracked-Dateien); Commit `bb60f879` enthält nur Ergebnisartefakte
- [x] Vollständiger Abgleich aller Pakete — `ergebnisse/registration-abgleich.csv` selbst ausgewertet: **147 Datenzeilen, 147 eindeutige Paketnamen, 0 Abfragefehler** (Statusverteilung: 119 aktuell, 26 stabiler Nachfolger vorhanden, 2 scope-ausschluss — keine Fehlerzeilen); `msTools.*` korrekt als Scope-Ausschluss markiert, nicht als Fehler
- [x] Konsistenzprobe Scan ↔ Abgleich — **selbst maschinell nachvollzogen: alle 26 skriptseitig gemeldeten Veraltungen sind in der Workaround-Scan-Liste enthalten (26/26, keine fehlende)** — Behauptung in `entscheidungen.md` Abschnitt 4 zutreffend
- [x] Bewertungstabelle transitive Veraltungen gruppiert nach Familie — `entscheidungen.md` Abschnitt 4: SQLite, Nito.*, System.Composition* (Buildzeit-only gekennzeichnet), Microsoft.Bcl.AsyncInterfaces, Win32.SystemEvents/System.Drawing.Common, Microsoft.Build*/CodeAnalysis* (Buildzeit-only), AngleSharp* (Test-only) — jeweils mit Zuglinien-Begründung, wie im Plan gefordert
- [x] Entfernungsbedingungen der Pins geprüft und dokumentiert — `entscheidungen.md` Abschnitt 4: Bcl.Cryptography-Pin (nuspec IdentityModel.Tokens 8.25.0), elf bunit-Pins (nuspec bunit 2.15.2), IdentityModel-Familienpin — mit Registration-Fundstellen benannt

### Kandidatenbewertung und -entscheidung (Plan: Punkte 1–8)

- [x] `Serilog.Sinks.File` 7.0.0 → 8.0.0: **umgesetzt** nach den verbindlichen Kriterien — `entscheidungen.md` Abschnitt 2 nennt alle sechs/sieben Kriterien einzeln. **Externe Kerndaten selbst an der nuget.org-Registration nachgeprüft: published 2026-12-04T06:31:58Z (zum Bewertungsdatum 2026-12-21 = 17 Tage > 7 Tage ✓), Lizenz Apache-2.0 ✓, listed ✓** — alle Angaben zutreffend
- [x] `QRCoder` 1.10.0: zurückgestellt wegen Reifezeit — selbst nachgeprüft: **published 2026-12-19**, Bewertungsdatum 2026-12-21 → nur 2 Tage, Zurückstellung plangemäß korrekt (Entscheidungsdatum vor 2026-12-26)
- [x] `Microsoft.Playwright` 1.66.1: zurückgestellt primär wegen Breaking Changes — selbst nachgeprüft: **published 2026-12-18** (unreif); Breaking-Change-Befund der 1.66-Linie in `entscheidungen.md` Abschnitt 3 konkret dokumentiert (dedizierter Handler-Thread/ExecutionContext, WaitForFunction-Semantik, Cookie-Pfad, Aria-Snapshots, entferntes `IPlaywrightAssertions`) mit nächstem Schritt
- [x] `msTools.*`: als Scope-Ausschluss geführt — Tabelle + CSV konsistent
- [x] `SharpCompress` 0.50.12: „kein Update erforderlich" — selbst nachgeprüft: **1.0.0 ist listed=false + deprecation gesetzt (published 1900-01-01), 0.50.12 vom 2026-11-25 ist neueste gelistete stabile Version** — Befund zutreffend
- [x] `SQLitePCLRaw.lib.e_sqlite3` 3.53.3: zurückgestellt, kein stabiler Nachfolger — selbst nachgeprüft: **3.53.3 (2026-07-06) ist die neueste gelistete stabile Version, 3.53.4.1-pre1 nur Pre-release**; Nebenbefund SQLite 3.55.0 > lib.e_sqlite3-Linie dokumentiert
- [x] Übrige direkte Zuglinien: „kein Update erforderlich" über vollständigen Registration-Abgleich — plausibilisiert durch die selbst ausgewertete CSV (119× „aktuell"); keine Zuglinie mit stabilem Nachfolger außer den dokumentierten
- [x] Transitive Pakete: jedes Paket hat genau eine Bewertungszeile (gruppiert nach Familie, Begründung identisch) — CSV + Abschnitt 4

### Umsetzung der Updates (Ausgang (a))

- [x] Versionsänderung in `VideoWebPlayer/VideoWebPlayer.csproj` — Zeile 61: `Serilog.Sinks.File` Version `8.0.0` (selbst gelesen); QRCoder 1.9.0 und Playwright 1.65.2 unverändert (konsistent mit den Zurückstellungen)
- [x] Eigener Commit je Paket mit deutscher Nachricht (Paket, alt/neu, Grund) — `b534ccc1` „deps: Serilog.Sinks.File 7.0.0 -> 8.0.0 (Issue #419)", betrifft **ausschließlich** die csproj (1 Datei, 1 Zeile), Begründung im Body
- [x] Restore + transitive Auflösungsprüfung nach dem Update — selbst nachgewiesen an `VideoWebPlayer/obj/project.assets.json`: `Serilog.Sinks.File/8.0.0` aufgelöst, Kette unverändert (`Serilog/4.4.2`, `Extensions.Hosting/Logging 11.0.1`, `Formatting.Compact/3.1.0`, `Sinks.Debug/3.0.1`, `Sinks.Console/6.1.2`) — keine unerwarteten Auflösungsänderungen
- [x] Keine EF-Migration — korrekt, kein EF-Core-Paket verändert
- [x] Anwendungsbezug File-Sink — selbst verifiziert: `appsettings.json` (Zeilen 75–97) konfiguriert die Senke rein deklarativ (`rollingInterval: Day`, `retainedFileCountLimit: 3`), kein direkter API-Bezug im Code

### Qualitätsnachweise (implementierungsseitige Teile)

- [x] `dotnet build` Debug — `ergebnisse/build-debug.txt`: 0 Fehler, 127 Warnungen (selbst gelesen)
- [x] `dotnet build` Release — `ergebnisse/build-release.txt`: 0 Fehler, 127 Warnungen (selbst gelesen)
- [x] `dotnet test tools/MarkdownLinkCheck.Tests` — `ergebnisse/mdlc-tests.txt`: 6/6 bestanden, 0 Fehler
- [x] `--vulnerable --include-transitive` final ohne Befund — `ergebnisse/scan-vulnerable-final.txt`: null Befunde in allen sechs Projekten
- [x] RID-Publish-Nachweis — entfällt begründet: Serilog.Sinks.File ist rein verwaltet, kein Nativ-Asset-Kandidat umgesetzt; Begründung in der Tasks-Datei nachvollziehbar
- [x] `dotnet format --verify-no-changes` — als ausgeführt dokumentiert, jedoch siehe Hinweis 3 (schwacher Beleg)
- [x] Voller Testlauf — **dem Testschritt zugeordnet** (Tasks #19 „Offen" mit korrektem Verweis auf Schritt 10); laut Vorgabe nicht als Lücke gewertet. Der Vorbehalt ist in `entscheidungen.md` Abschnitt 2 Punkt 7 und Abschnitt 5 ehrlich ausgewiesen (bei regression dortigem Befund ist der Kandidat zurückzunehmen)

### Ergebnisdokumentation

- [x] Ergebnistabelle mit Entscheidung/Grund/Quelle/Veröffentlichungsdatum/Bewertungsdatum/nächstem Schritt, transitive Gesamtbewertung (Anzahl, Familienbefunde, Konsistenzprobe), Rahmendaten (Branch/Commit `35a6fd66` = origin/staging, SDK 11.0.101, Werkzeugbefund, Restrisiken) — `ergebnisse/entscheidungen.md` vollständig
- [x] SDK-Werkzeugbefund samt Workaround-Verweis und Restrisiko dokumentiert — Abschnitt 4
- [x] `changes.log`/`RELEASE_NOTES.md`/PR — späteren Schritten zugeordnet (Tasks #25/#26), keine Lücke der Implementierung

## Offene Aufgaben

Keine — alle der Implementierung zugeordneten Planelemente sind vollständig umgesetzt und mit selbst ausgeführten Nachweisen belegt.

## Hinweise

1. **Deprecated-Scan-Logs nicht unterscheidbar:** `scan-deprecated.txt` und `scan-deprecated-transitive.txt` sind byteweise identisch. Da bei null Befunden keine Paketdetails ausgegeben werden und das Kommando nicht im Log steht, ist aus den Logs allein nicht erkennbar, dass die `--include-transitive`-Variante tatsächlich separat lief. Inhaltlich plausibel (beide Male null Befunde), aber schwacher Beleg — für künftige Zyklen empfiehlt sich eine Kommandozeile/Exit-Code-Zeile je Log.
2. **Kleinigkeit Wortlaut:** Die Tasks-Datei nennt für den Workaround-Lauf „35 Paketzeilen"; tatsächlich sind es 53 Zeilen mit **35 eindeutigen Paketen** (so steht es im Plan). Keine inhaltliche Lücke — die transitiven Zeilen wiederholen sich projektübergreifend.
3. **`format-verify.txt` ist leer (0 Bytes):** Bei Erfolg erzeugt `dotnet format --verify-no-changes` keine Ausgabe, aber der Nachweis enthält weder Exit-Code noch Kommandozeile — er ist damit nicht von einer nicht ausgeführten Prüfung unterscheidbar. Plausibel im Gesamtkontext (alle übrigen Behauptungen verifiziert zutreffend), aber ebenfalls schwacher Beleg; das CI-Gate (Format-Check) wird es im PR ohnehin erzwingen.
4. **Nicht selbst nachgeprüfte externe Nebenbehauptungen:** Die inhaltliche Rekonstruktion der Serilog-Sinks.File-8.0.0-Release-Notes (Monorepo-Umzug, Flush-Änderungen) und der Playwright-1.66-Breaking-Changes wurde nicht erneut an den GitHub-Releases verifiziert — sie ist aber konkret, quellenbenannt und mit den verifizierten Registration-Daten konsistent. Die harten quantitativen Behauptungen (Veröffentlichungsdaten, Lizenzen, listed/deprecated-Status von fünf Stichproben-Paketen) sind allesamt selbst an der nuget.org-Registration nachgeprüft und zutreffend.
5. Die Tasks-Datei (`issue-419-...-tasks.md`) ist bereits aktuell und mit dem Review-Ergebnis konsistent — keine Zeilenänderung erforderlich: alle Implementierungsaufgaben „Fertig" mit benanntem Nachweis, die drei späteren Schritten zugeordneten Aufgaben (#19, #25, #26) zutreffend „Offen".
