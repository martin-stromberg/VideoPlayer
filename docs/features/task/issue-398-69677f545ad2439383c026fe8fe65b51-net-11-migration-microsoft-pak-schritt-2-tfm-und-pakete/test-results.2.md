# Test-Ergebnisse

## Ergebnis

**Status:** Fehler vorhanden

Prüfstand: frischer Checkout des Commits `5e45a2b` als eigener Worktree (`D:/rt398-iter2`, detached, ohne `bin`/`obj`), SDK `11.0.101`, Windows 11. Keine `DOTNET_ROLL_FORWARD*`-Variablen gesetzt. Das Arbeitsverzeichnis des Implementierers wurde nicht verändert, es wurden keine Commits erstellt. Rohprotokolle liegen außerhalb des Repositories im Sitzungs-Scratchpad (`C:/Users/Martin/AppData/Local/Temp/claude/s/006807547282/scratchpad/logs2/`, Dateien `01` bis `27`).

Blocker für `Keine Fehler`:
- Der Release-OsInterface-Lauf (Erstlauf) hat 1 Fehlschlag: `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`. Der Test ist einer der drei bekannten instabilen Tests. Die Einzelwiederholung (5×) war grün.

Keine Blocker, aber zur Einordnung:
- Der Gate-3-Befehl aus dem Auftrag (`-p:TreatWarningsAsErrors=true` ohne `WarningsNotAsErrors`) scheitert mit 139 Fehlern. Das ist erwartet, denn die Ausnahmeliste gehört nach `pr-staging-ci.yml` Zeile 117 und `plan.md` mit dazu. Mit der CI-Liste läuft Gate 3 fehlerfrei (Exit 0, 0 Fehler, 139 Warnungen). Siehe Gate-3-Abschnitt.
- Im Auftrag stand als Linkprüfer-Aufruf `-- .`. Das Programm kennt nur `--root`. `-- .` würde den Pfad still ignorieren und das aktuelle Verzeichnis prüfen. Der korrekte Aufruf ist `--root <Pfad>`. Der Pre-Commit-Hook übergibt zusätzlich `--solution`, das Programm ignoriert es.

## Fehlgeschlagene Tests

### OsInterface-Lane (Release, `dotnet test ... -c Release --no-build --filter "Category=OsInterface"`)

Gesamt 432, bestanden 429, übersprungen 2, fehlgeschlagen 1 (Dauer 6 m 38 s, Exit 1):

- **TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage:** `PlaywrightAssertionException`, Locator `#live-tv-now-title` erwartet Text `Off-Air-Film`, Ist `null`, Timeout 5000 ms. Kein 30-s-Timeout. Einzelwiederholung 5/5 bestanden (`logs2/15-instabil1-1.log` bis `-5.log`).

Hinweis: Iteration 1 zählte im OsInterface-Lauf 433 Tests, dieser Lauf 432. Die Differenz ist nicht geklärt. Die Bestanden-/Übersprungen-Zahlen (429/2) stimmen überein.

### Debug-Volllauf, Gate 3, Gate 4a, Publish und Linkprüfer

Keine Fehlschläge.

## E2E-Abdeckung

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| Gesamter bestehender E2E-Bestand (OsInterface-Lane, Release) | `Category=OsInterface`, 432 Tests | 1 Fehlschlag im Erstlauf (siehe oben), Einzelwiederholung 5/5 bestanden |
| Gesamter bestehender E2E-Bestand (ungefilterter Debug-Lauf) | `VideoWebPlayer.Tests`, Debug, 3011 Tests | Bestanden: 3009, übersprungen 2, fehlgeschlagen 0 (7 m 1 s, Exit 0) |
| Browserinstallation über neuen Pfad | `VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` | Exit 0 |
| Admin-Aktualisierungsseite (msTools.Updater) | `UpdatesPageE2ETests` | Im Debug-Volllauf ohne Fehlschlag |
| Backup-Upload (msTools.Backup) | `BackupUploadE2ETests` | Im Debug-Volllauf ohne Fehlschlag |
| Instabile Tests | drei Tests je 5 Einzelläufe, Release | Je 5/5 bestanden (15/15) |

## Reale End-to-End-Abnahme

Ablauf D aus `plan.md`. Die Alt-Datenbank wurde in dieser Iteration neu erzeugt, nicht aus Iteration 1 übernommen. Dafür lief die Vorgängerversion `7132dbd` (net10.0) als eigener Worktree `D:/rt398-old`, Debug-Build.

| Szenario | Durchgeführt über | Ergebnis |
|----------|-------------------|----------|
| D.1 Altstand erzeugen | Start der Vorgängerversion (`7132dbd`, net10.0), `ASPNETCORE_ENVIRONMENT=Development`, `alt2.db`, Port 5299 | „Now listening“ erscheint, Migrationen angewendet. Befund 1 (vorbestehend) |
| D.2 Neue Version (net11.0) mit Alt-Datenbank | `D:/rt398-iter2/VideoWebPlayer/bin/Debug/net11.0`, dieselbe `alt2.db` | Bestanden. Log: `Starte Datenbank-Upgrade.` / `Datenbank-Upgrade abgeschlossen.` / „Now listening“. Keine Ausnahme, keine `PendingModelChangesWarning` |
| D.3 `dotnet ef migrations list` gegen Alt-Datenbank | `dotnet ef migrations list --no-build --connection "Data Source=alt2.db"` | Bestanden, Exit 0, 87 Migrationen, 0 `(Pending)`. Letzte Migration `20261108204836_AddSetupTvSenderOnAir` |
| D.4 Neue Version mit nicht vorhandener Datenbank `neu2.db` | Start, dann `migrations list` | Datenbank angelegt, alle Migrationen angewendet, „Now listening“, Exit 0 von `migrations list`, 87 Migrationen, 0 `(Pending)`. Befund 1 tritt auf |
| Modellvergleich | `dotnet ef migrations has-pending-model-changes --no-build` | Exit 0, `No changes have been made to the model since the last migration.` Das Kommando kennt kein `--connection`, es vergleicht nur das Modell mit dem Snapshot |

Alle gestarteten Anwendungsprozesse wurden über ihre Prozess-ID beendet (PIDs 42768, 35036, 8800, 19948).

Hinweise:

1. **Vorbestehender Befund, nicht durch diese Umstellung verursacht:** Beim Start mit einer frischen Datenbank wird in beiden Versionen (`7132dbd`, net10.0, und `5e45a2b`, net11.0) geloggt: `SQLite Error 19: UNIQUE constraint failed: index 'UX_Setups_SingleRow'`. Das passiert beim Anlegen der Setup-Zeile nach der Datenbankinitialisierung. Die Anwendung läuft weiter und meldet „Now listening“. Derselbe Befund steht in Iteration 1. Für das Akzeptanzszenario 3 („Start fehlerfrei“) ist das relevant. Es ist kein Migrationsproblem dieses Schritts. Empfehlung: als eigenen Befund erfassen.
2. Der Start mit der Alt-Datenbank in der neuen Version hat diesen Fehler nicht ausgelöst.

## Gates

| Gate | Befehl | Ergebnis |
|------|--------|----------|
| Restore | `dotnet restore VideoPlayer.sln` | Exit 0 |
| Gate 1 | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | Exit 0 |
| Gate 2 | `DOTNET_CLI_UI_LANGUAGE=en dotnet list VideoPlayer.sln package --vulnerable --include-transitive` | Exit 0, 6× `has no vulnerable packages` |
| Gate 3 (CI-Äquivalent) | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true "-p:WarningsNotAsErrors=NU1903%3BCS8601%3BCS8602%3BCS8603%3BCS8604%3BCS8618%3BCS8620%3BCS8629%3BCS0436%3BCS0414%3BBL0008"` | Exit 0, 0 Fehler, 139 Warnungen. Alle Codes stehen auf der Ausnahmeliste: BL0008 (24), CS0414 (2), CS0436 (38), CS8601 (18), CS8602 (108), CS8603 (4), CS8604 (48), CS8618 (32), CS8620 (4), gezählt über die eindeutigen Meldungszeilen (137 eindeutige Zeilen, Build-Zusammenfassung 139) |
| Gate 3 (Befehl aus dem Auftrag, ohne Ausnahmeliste) | `dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true` | Exit 1, 139 Fehler, dieselben Codes wie oben. Erwartet, weil die Ausnahmeliste fehlt. Nicht der Gate-Befehl nach `plan.md` |
| Build Debug | `dotnet build VideoPlayer.sln -c Debug --no-restore` | Exit 0, 0 Warnungen, 0 Fehler |
| Build Release | `dotnet build VideoPlayer.sln -c Release --no-restore` | Exit 0, 139 Warnungen, 0 Fehler (vorbestehend) |
| Gate 4a | `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Release --no-build --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` | Exit 0, 2578/2578 bestanden, 44 s |
| Gate 4b | ReportGenerator 5.6.3 (`<scratch>/rgtool/reportgenerator.exe`, voller Pfad), `COREHOST_TRACE=1` | Exit 0, `Summary.txt` erzeugt, Zeilenabdeckung 94,3 % |
| Linkprüfer | `dotnet <scratch>/mlc/MarkdownLinkCheck.dll --root D:/rt398-iter2` | Exit 0, 255 Dateien, 310 lokale Links, keine toten Links |
| Browserinstallation | `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` | Exit 0 |
| Publish win-x64 | `dotnet publish VideoWebPlayer/VideoWebPlayer.csproj -c Release -r win-x64 --self-contained true -o <scratch>/publish2/win-x64 -p:Version=0.0.0-iter2 -p:NoWarn=NU1903` | Exit 0 |
| Publish linux-x64 | wie oben, `-r linux-x64` | Exit 0 |

Gate-4b-Nachweis (aus der Trace-Datei, `<scratch>/rg-corehost-trace.txt`): Das Asset `tools/net11.0/any/ReportGenerator.dll` wird geladen. Das Framework `Microsoft.NETCore.App` wird als `11.0.1` aufgelöst (`found version='11.0.1'`, `hostpolicy` aus `shared\Microsoft.NETCore.App\11.0.1`). Die `ReportGenerator.runtimeconfig.json` nennt `"tfm": "net11.0"` und `Microsoft.NETCore.App` `11.0.0`. Das `net10.0`-Asset wird nicht verwendet.

Publish-Nachweis (aus den `runtimeconfig.json`- und `deps.json`-Dateien): Beide RIDs melden `"tfm": "net11.0"`, `includedFrameworks` `Microsoft.NETCore.App` `11.0.1` und `Microsoft.AspNetCore.App` `11.0.1`. `runtimepack` für `Microsoft.AspNetCore.App.Runtime` liegt vor. `msTools.Updater/1.0.0-rc.1` und `msTools.Backup/1.1.0-RC.4` sind enthalten.

## Zusammenfassung

Die Zahlen beziehen sich auf die jeweiligen Läufe. Die Läufe überschneiden sich zum Teil, deshalb werden sie nicht addiert.

| Lauf | Gesamt | Bestanden | Übersprungen | Fehlgeschlagen |
|------|--------|-----------|--------------|----------------|
| Release, Unit/Integration mit Coverage (Gate 4a) | 2578 | 2578 | 0 | 0 |
| Release, OsInterface-Lane | 432 | 429 | 2 | 1 (Erstlauf, Einzelwiederholung 5/5 bestanden) |
| Debug, ungefiltert (Volllauf) | 3011 | 3009 | 2 | 0 |
| Instabile Tests, Einzelläufe (je 5) | 15 | 15 | 0 | 0 |

Wiederholungen nach Regel (mindestens 3×, nicht deaktiviert): Der Fehlschlag im OsInterface-Erstlauf wurde 5× einzeln wiederholt, alle bestanden. Der Fehler ist eine Assertion mit 5-s-Timeout auf `#live-tv-now-title`, kein reiner Timeout. Im Debug-Volllauf gab es keinen Fehlschlag, daher keine Wiederholung nötig.

## Testabdeckung

**Abdeckung:** 94,3 % (Zeilen, Release-Unit/Integration-Lauf, Gate 4b). Schwelle laut Plan 70 %, Ausgangswert 94,39 %. Die Abdeckungsdaten wurden in dieser Iteration nicht neu auf Dateiebene ausgewertet.

## Fehlende Tests

Nicht neu bewertet. Die Liste der Klassen mit 0 % Abdeckung aus Iteration 1 bleibt unverändert gültig, ihre Relevanz für diesen Schritt wurde nicht geprüft.

## Offene Punkte für die Freigabe

- Der OsInterface-Erstlauf-Fehlschlag (`TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`) ist nicht reproduzierbar im Einzellauf. Das bleibt als Flakiness im Lauf zu führen.
- Der Befund `UX_Setups_SingleRow` beim Start mit frischer Datenbank (vorbestehend, in beiden Versionen) sollte als eigener Befund erfasst werden.
- Die Anzahl im OsInterface-Lauf (432 gegenüber 433 in Iteration 1) ist nicht geklärt.
