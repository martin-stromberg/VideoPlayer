# Test-Ergebnisse

## Ergebnis

**Status:** Fehler vorhanden

Prüfstand: frischer Checkout des Commits `ed599a0` als eigener Worktree (detached, ohne `bin`/`obj`, ohne ignorierte Dateien), SDK `11.0.101`, Windows 11. Keine `DOTNET_ROLL_FORWARD*`-Variablen gesetzt. Das Arbeitsverzeichnis des Implementierers wurde nicht verändert, es wurden keine Commits erstellt. Die Rohprotokolle liegen außerhalb des Repositories im Sitzungs-Scratchpad (`C:/Users/Martin/AppData/Local/Temp/claude/s/006807547282/scratchpad/logs/`).

Blocker für `Keine Fehler`:
- Gate 3 (statische Analyse) scheitert im frischen Checkout mit 46 Fehlern. Der Selbstbericht „Exit 0" war durch Build-Artefakte bedingt und wird hiermit widerlegt.
- Linkprüfer scheitert mit 16 toten Links in den Inventar-Dokumenten.
- Der Debug-Volllauf hat einen Timeout-Fehlschlag (Einzelwiederholung bestanden).
- Der Release-OsInterface-Erstlauf hat zwei Timeouts (Einzelwiederholung bestanden).

## Fehlgeschlagene Tests

### Gate 3: Statische Analyse (`dotnet build VideoPlayer.sln -c Debug --no-restore -p:TreatWarningsAsErrors=true` mit unveränderter `WarningsNotAsErrors`-Liste)

Exit 1, 46 eindeutige Fehler, alle im Projekt `VideoWebPlayer`:

- **BL0016:** 17 Stellen
- **BL0013:** 24 Stellen, z. B. `MediaSourceDetailsViewModel.cs(46)`, `GetAuthenticationStateAsync` ohne Abo auf `AuthenticationStateChanged`
- **BL0012:** 3 Stellen
- **CS0618:** 2 Stellen, z. B. `TVShowDetails.razor(553)` und `MovieCollectionDetails.razor(463)`, `EditContext.Validate()` ist veraltet

Die Fehler sind nicht durch die Warnungsliste abgedeckt. Die Liste wurde nicht verändert.

### Linkprüfer (`MarkdownLinkCheck` auf dem sauberen Checkout)

Exit 1, 16 ungültige lokale Links:

- `inventory/models.md:26`: 1 Link
- `inventory/pakete.md:140`: 2 Links
- `inventory/tests.md:24–34, 37, 88`: 13 Links

Alle 16 verweisen auf `test-results/*.log`. Dieses Verzeichnis fehlt im Checkout und auch im Arbeitsverzeichnis. Die Dateien sind durch `.gitignore` (Zeile 93, `*.log`) ausgeschlossen. Die Unit-Tests des Tools `tools/MarkdownLinkCheck.Tests` sind dagegen 6/6 grün. Der Fehler liegt also im Dokumentinhalt, nicht im Werkzeug.

### Debug-Volllauf (`dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj`, Debug)

Gesamt 3011, bestanden 3008, übersprungen 2 (dokumentiert), fehlgeschlagen 1:

- **PlaylistPlaybackE2ETests.PlaylistSkipCollectionEntriesE2ETest:** `Timeout 30000ms exceeded`, wartet auf Locator. Einzelwiederholung 3/3 bestanden. Ausfall ist nicht als dauerhaft belegt, wird aber im Lauf als Fehler geführt.

### OsInterface-Lane (Release, `Category=OsInterface`)

Gesamt 433, bestanden 429, übersprungen 2, fehlgeschlagen 2 im Erstlauf:

- **PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest:** `Timeout 30000ms exceeded`, wartet auf `#playlist-detail-selected-entry`. Einzelwiederholung 3/3 bestanden.
- **TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume:** `Timeout 30000ms exceeded`, wartet auf `#live-tv-video`. Einzelwiederholung 3/3 bestanden.

Das Retry-Skript (`scripts/Retry-FlakyTests.ps1`) hat keinen der beiden Tests als flaky markiert. Die Analyse (`Analyze-FlakyTestResults.ps1`) meldet 0 Quarantäne-Kandidaten.

### Instabile E2E-Tests (Plan: je 5 Einzelläufe, Release)

Alle drei Tests sind 15/15 grün:

- `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`: 5/5
- `LiveTvClipBlocksE2ETests.LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`: 5/5
- `TVSenderAdminClipBlocksE2ETests.Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`: 5/5

Kein Test wurde deaktiviert oder abgeschwächt.

## E2E-Abdeckung

| Szenario | Test / Testklasse | Ergebnis |
|----------|-------------------|----------|
| Gesamter bestehender E2E-Bestand (OsInterface-Lane, Release) | `Category=OsInterface`, 433 Tests | Fehlgeschlagen im Erstlauf (2 Timeouts), beide in Einzelwiederholung 3/3 bestanden |
| Gesamter bestehender E2E-Bestand (ungefilterter Debug-Lauf) | `VideoWebPlayer.Tests`, Debug, 3011 Tests | Fehlgeschlagen (1 Timeout), Einzelwiederholung 3/3 bestanden |
| Hot-Reload-Ausnahme ohne 404 auf `hot-reload-settings.json` | Debug-Volllauf | Bestanden, im Log kein Treffer für `hot-reload-settings` |
| Admin-Aktualisierungsseite (msTools.Updater) | `UpdatesPageE2ETests` | In der Lane ohne Fehlschlag. Die Lane-Zuordnung wurde nicht per TRX geprüft |
| Backup-Upload (msTools.Backup) | `BackupUploadE2ETests` | Nicht per TRX-Lane geprüft, kein Fehlschlag im Lauf erkennbar |
| Browserinstallation über neuen Pfad | `playwright.ps1 install --with-deps chromium` (Exit 0) | Bestanden |
| Instabile Tests | drei Tests je 5 Einzelläufe | Bestanden (15/15) |

## Reale End-to-End-Abnahme

Die Anforderung berührt Persistenz (Datenbank-Migration beim Start) und den Anwendungsstart. Die reale Abnahme ist daher erforderlich. Die Schritte folgen Ablauf D aus `plan.md`.

| Szenario | Durchgeführt über | Ergebnis |
|----------|-------------------|----------|
| D.1 Altstand erzeugen: alte Version (`7132dbd`, net10.0) mit neuer `alt.db` starten | `start-app.ps1`, `ASPNETCORE_ENVIRONMENT=Development`, Port 5199 | Bestanden. `Now listening on` erscheint, Migrationen wurden angewendet. Siehe Hinweis 1 |
| D.2 Neue Version (net11.0) mit Alt-Datenbank starten | Debug-Build aus dem Worktree, dieselbe `alt.db` | Bestanden. Log: `Starte Datenbank-Upgrade` / `Datenbank-Upgrade abgeschlossen` / `Now listening on`. Keine Ausnahme, keine `PendingModelChangesWarning` |
| D.3 `dotnet ef migrations list` gegen Alt-Datenbank | `dotnet ef migrations list --no-build --connection "Data Source=alt.db"` | Bestanden. 0 Migrationen `(Pending)`. Letzte angewendete Migration `20261108204836_AddSetupTvSenderOnAir` |
| D.4 Neue Version mit nicht vorhandener Datenbank `neu.db` | Start, dann `migrations list` | Bestanden. Datenbank angelegt, alle Migrationen angewendet, `Now listening on`, 0 Pending. Siehe Hinweis 1 |
| Modellvergleich | `dotnet ef migrations has-pending-model-changes` | Bestanden. `No changes have been made to the model since the last migration.`, Exit 0 |
| E.10 Publish win-x64 | `dotnet publish ... -r win-x64 --self-contained true` | Bestanden. Exit 0, `"tfm": "net11.0"`, `includedFrameworks` Microsoft.NETCore.App und Microsoft.AspNetCore.App je `11.0.1`. `runtimepack` je `11.0.1`. `msTools.Updater 1.0.0-rc.1`, `msTools.Backup 1.1.0-RC.4` |
| E.10 Publish linux-x64 | wie oben, `-r linux-x64` | Bestanden. Gleiche Werte wie win-x64 |
| Sichtprüfung der Abnahme-Screenshots | – | Nicht erforderlich. In dieser Iteration gibt es keine UI-Änderung (`review-usability.md`) und keine UI-Szenarien |

Hinweise:

1. **Vorbestehender Befund, nicht durch diese Umstellung verursacht:** Beim Start mit einer frischen Datenbank protokolliert die Anwendung in der Altversion (`7132dbd`, net10.0) und in der neuen Version denselben Fehler: `SQLite Error 19: UNIQUE constraint failed: index 'UX_Setups_SingleRow'`. Das passiert beim Setup-Zeilen-Anlegen nach der Datenbankinitialisierung. Die Anwendung läuft trotzdem weiter und meldet `Now listening on`. Für das Akzeptanzszenario 3 („Start fehlerfrei") ist das relevant, es ist aber kein Migrationsproblem dieses Schritts. Empfehlung: als eigener Befund erfassen.
2. Der Start mit der Alt-Datenbank in der neuen Version hat diesen Fehler nicht ausgelöst. Die Alt-Datenbank hatte die Setup-Zeile bereits.

## Zusammenfassung

Die Zahlen beziehen sich auf die jeweiligen Läufe. Die Läufe überschneiden sich zum Teil, deshalb werden sie nicht addiert.

| Lauf | Gesamt | Bestanden | Übersprungen | Fehlgeschlagen |
|------|--------|-----------|--------------|----------------|
| Release, Unit/Integration mit Coverage (Gate 4a) | 2578 | 2578 | 0 | 0 |
| Release, OsInterface-Lane (E.9) | 433 | 429 | 2 | 2 (im Erstlauf, beide wiederholt bestanden) |
| Debug, ungefiltert (Volllauf) | 3011 | 3008 | 2 | 1 (wiederholt bestanden) |
| Instabile Tests, Einzelläufe | 15 | 15 | 0 | 0 |
| Linkprüfer-Unit-Tests (`tools/MarkdownLinkCheck.Tests`) | 6 | 6 | 0 | 0 |

Gates:

| Gate | Befehl | Ergebnis |
|------|--------|----------|
| Gate 1 | `dotnet format VideoPlayer.sln --verify-no-changes --no-restore --severity error` | Exit 0 |
| Gate 2 | `dotnet list VideoPlayer.sln package --vulnerable --include-transitive` | Exit 0, 6× `has no vulnerable packages` |
| Gate 3 | `dotnet build ... -p:TreatWarningsAsErrors=true` (Debug, frischer Checkout) | **Exit 1, 46 Fehler** |
| Build Debug (ohne Warnungsprüfung) | `dotnet build VideoPlayer.sln -c Debug` | Exit 0, 0 Fehler |
| Build Release | `dotnet build VideoPlayer.sln -c Release` | Exit 0, 0 Fehler |
| Gate 4a | `dotnet test ... -c Release --filter "Category!=E2E&Category!=OsInterface" --collect:"XPlat Code Coverage"` | Exit 0, 2578/2578 |
| Gate 4b | ReportGenerator 5.6.3 im Scratch-Tool-Pfad, mit `COREHOST_TRACE=1` | Exit 0, Zeilenabdeckung 94,3 % |
| Linkprüfer (Dokumente) | `MarkdownLinkCheck --root <Checkout>` | **Exit 1, 16 tote Links** |

Gate 4b Laufzeit-Nachweis (aus der Trace-Datei): Das Asset `tools/net11.0/any` wird geladen, das Framework `Microsoft.NETCore.App` wird auf `11.0.1` aufgelöst, die `ReportGenerator.runtimeconfig.json` nennt `"tfm": "net11.0"` mit Framework `11.0.0`. Ein Roll-Forward über die Hauptversion auf das net10-Asset findet nicht statt.

## Testabdeckung

**Abdeckung:** 94,3 % (Zeilen, Release-Unit/Integration-Lauf, Gate 4b). Schwelle laut Plan 70 %, Ausgangswert 94,39 %.

Dateien unter 80 % wurden nicht einzeln ausgewertet. Die Gesamtübersicht steht in `coverage-report/Summary.txt` des Worktrees.

## Fehlende Tests

Quelle: `Coverage-Daten` (Cobertura, Release-Unit-Lauf).

165 Klassen mit 0 % Zeilenabdeckung, davon 148 im Projekt `VideoWebPlayer` und 17 in `VideoWebPlayer.Client`. Die vollständige Liste liegt unter `C:/Users/Martin/AppData/Local/Temp/claude/s/006807547282/scratchpad/logs/zero-coverage-files.txt`. Beispiele:

- `VideoWebPlayer.Client/Models/DtoMovie.cs`, `DtoSource.cs`, `FavoriteEntry.cs` (Modelle ohne eigene Logik)
- `VideoWebPlayer.Client/VideoWebPlayerClient.Playlists.cs`, `.ProgramGuide.cs`, `.Pairing.cs` (HTTP-Client-Partials)
- `VideoWebPlayer/Components/Account/Pages/*.razor` und `Manage/*.razor` (ASP.NET-Core-Identity-Seiten)
- `VideoWebPlayer/Components/Account/IdentityRedirectManager.cs`, `IdentityNoOpEmailSender.cs`, `IdentityUserAccessor.cs`

Diese Liste gibt nur den Stand der Coverage wieder. Ob die fehlenden Tests für diesen Schritt relevant sind, wurde nicht bewertet.
