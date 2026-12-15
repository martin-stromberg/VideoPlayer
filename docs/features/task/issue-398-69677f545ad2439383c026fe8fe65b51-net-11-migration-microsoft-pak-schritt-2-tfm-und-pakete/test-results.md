# Test-Ergebnisse

## Ergebnis

**Status:** Fehler vorhanden

Endstandskontrolle nach der dritten Nachbesserungsrunde. Code-relevanter Stand: `0f2e252`; spätere Änderungen sind
ausschließlich Dokumentation. SDK `11.0.101`, Windows 11. Diese Datei ersetzt die archivierten Iterationsergebnisse
`test-results.1.md` und `test-results.2.md` als aktueller, konsolidierter Endstandsbericht.

Wichtig zur Einordnung: Auch dieser Bericht wurde direkt durch den fortsetzenden Agenten erstellt, nicht durch einen
frischen Subagenten. Die aktuelle Devin-CLI-Umgebung darf Subagenten nur auf ausdrückliche Nutzeranweisung starten;
eine solche Anweisung lag nicht vor. Die projektseitige unabhängige Abnahme nach `AGENTS.md` §4 bleibt weiterhin
erforderlich.

Blocker für `Keine Fehler`:

- Die vollständig parallelisierte OsInterface-Lane in Release ist im Endstand nicht grün. Zwei unabhängige Läufe am
  2026-12-15 endeten mit Exit 1:
  - Erstlauf: 428 bestanden, 2 übersprungen, 3 fehlgeschlagen, 433 gesamt, 7 min 3 s.
  - Kontrolllauf: 429 bestanden, 2 übersprungen, 2 fehlgeschlagen, 433 gesamt, 6 min 39 s.
- Die betroffenen Tests laufen einzeln wiederholt grün, und die Flaky-Auswertung meldet keine Quarantäne-Kandidaten.
  Die Lane selbst ist dennoch wörtlich nicht erfolgreich und wird deshalb hier nicht als grün behauptet.

Keine Blocker, aber zur Einordnung:

- Der vorbestehende `UX_Setups_SingleRow`-Parallelitätsbefund erscheint beim Start mit einer frischen Datenbank im
  Log. Er ist bereits in net10 und net11 nachgewiesen, verhindert den HTTP-Start nicht und gehört in einen separaten
  Auftrag.
- Eine kleinere UDP-Portbelegung (`UdpDiscoveryListener`, Port 5001) trat in einem kontrollierten Start auf, weil auf
  dem Arbeitsplatz weitere Instanzen/Testprozesse laufen können. Sie ist nicht Teil der Migration und verhinderte den
  HTTP-Start ebenfalls nicht.

## Fehlgeschlagene Tests

### OsInterface-Lane, Erstlauf (Release, Endstand, 2026-12-15)

Befehl:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-os-interface.trx"
```

Ergebnis: Exit 1, 428 bestanden, 2 übersprungen, 3 fehlgeschlagen, 433 gesamt.

- `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` — Timeout beim Warten auf den Live-TV-Player
  unter voller Parallelität.
- `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` — `PlaywrightAssertionException`:
  `#live-tv-now-title` enthält nach 5 s nicht `Off-Air-Film` (Ist `null`).
- `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest` — Timeout 30 s beim Warten auf
  `#playlist-detail-selected-entry`.

### OsInterface-Lane, Kontrolllauf (Release, Endstand, 2026-12-15)

Befehl wie oben, jedoch mit separatem TRX-Ergebnisverzeichnis. Ergebnis: Exit 1, 429 bestanden, 2 übersprungen,
2 fehlgeschlagen, 433 gesamt.

- `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` — derselbe 5-s-Assertionsfehler wie im
  Erstlauf.
- `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest` — derselbe 30-s-Timeout wie im Erstlauf.

`Admin_TogglesBackOnAir_StreamAndPlayerResume` fiel im Kontrolllauf nicht aus. Es gibt also keinen dauerhaften
Ausfall derselben kompletten Fehlermenge, wohl aber wiederkehrende Last-/Timing-Fehlschläge in der voll parallelisierten
Lane.

## Wiederholungen und Flaky-Auswertung

- `pwsh scripts/Retry-FlakyTests.ps1 -TestProject VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -PrimaryTrx
  VideoWebPlayer.Tests/TestResults/test-results-os-interface.trx -Configuration Release` → Exit 0. Der einzige formal
  `[Flaky]`-markierte Fehlschlag (`Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`) wurde im Retry bestanden.
- Zusätzliche isolierte Wiederholungen nach dem Testkonzept:
  - `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`: 5/5 bestanden.
  - `Admin_TogglesBackOnAir_StreamAndPlayerResume`: 3/3 bestanden.
  - `PlaylistSkipLockedEntriesE2ETest`: 3/3 bestanden.
- Die drei ursprünglich als instabil bekannten Tests nach dem Testkonzept:
  - `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`: 5/5 bestanden.
  - `LiveTv_ClipRun_RendersAggregatedBlockRow_WithInlineDetail`: 5/5 bestanden.
  - `Sendeplan_ClipFillBlock_ShowsBlockCardAndDetailOverlay`: 5/5 bestanden.
  - Insgesamt 15/15 bestanden.
- `pwsh scripts/Analyze-FlakyTestResults.ps1 -Path VideoWebPlayer.Tests/TestResults` → Exit 0. Auswertung von 3212
  Tests im verfügbaren Zeitfenster: 0 Quarantäne-Kandidaten, 0 Re-Entry-Kandidaten, 4× „beobachten":
  `BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack`, `PlaylistSkipLockedEntriesE2ETest`,
  `Admin_TogglesBackOnAir_StreamAndPlayerResume` und `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`.
- Kein Test wurde deaktiviert, entfernt oder abgeschwächt.

## E2E-Abdeckung

| Szenario | Nachweis | Ergebnis |
|---|---|---|
| Gesamter bestehender E2E-/OsInterface-Bestand in Release | `Category=OsInterface`, 433 Tests | Nicht grün im Volllauf; siehe fehlgeschlagene Tests oben |
| Browserinstallation über den Endstandspfad | `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` | Exit 0 |
| Reguläre Lane in Release mit Abdeckung | `Category!=E2E&Category!=OsInterface` | 2578/2578 bestanden, Exit 0 |
| Volle ungefilterte Debug-Suite auf `0f2e252` (aus der unabhängigen dritten Plan-Review) | 3011 Tests | 3007 bestanden, 2 übersprungen, 2 fehlgeschlagen; beide Fehlschläge einzeln grün wiederholt |
| Instabile Tests nach dem Testkonzept | je fünf isolierte Release-Läufe | 15/15 bestanden |
| msTools.Updater-/msTools.Backup-Belegklassen | reguläre und OsInterface-Testklassen laut Paketmatrix §9/9a | grün, soweit nicht von den oben genannten parallelen Lane-Ausfällen betroffen |

## Reale End-to-End-Abnahme

Ablauf D aus `plan.md` wurde am Endstand mit der Release-Ausgabe kontrolliert durchgespielt:

| Szenario | Durchführung | Ergebnis |
|---|---|---|
| Bestandsdatenbank aus dem Altstand | `dotnet bin/Release/net11.0/VideoWebPlayer.dll` im Verzeichnis `VideoWebPlayer`, Development-Umgebung, eigene Datenbankkopie und eigener HTTP-Port | Verifikations-Exit 0; `Datenbank-Upgrade abgeschlossen.`, `Now listening on`, `Application started.`; keine `PendingModelChangesWarning`, keine unbehandelte Startausnahme |
| Frische, vorher nicht vorhandene Datenbank | gleiche kontrollierte Startweise mit neuem Datenbankpfad | Verifikations-Exit 0; Datenbank wurde angelegt, Migrationen angewendet, HTTP-Start erreicht. Vorbestehender `UX_Setups_SingleRow`-Logbefund wie oben eingeordnet |
| Migrationsliste gegen Alt-Datenbank | `dotnet ef migrations list --connection "Data Source=D:/scratch398/alt.db"` im Verzeichnis `VideoWebPlayer` | Exit 0, 87 Migrationen, letzte `20261108204836_AddSetupTvSenderOnAir`, keine `(Pending)`-Markierung |
| Migrationsliste gegen neue Datenbank | `dotnet ef migrations list --connection "Data Source=D:/scratch398/neu.db"` im Verzeichnis `VideoWebPlayer` | Exit 0, 87 Migrationen, letzte `20261108204836_AddSetupTvSenderOnAir`, keine `(Pending)`-Markierung |
| Modellvergleich | `dotnet ef migrations has-pending-model-changes` | Exit 0, keine ausstehende Modelländerung; daher keine neue EF-Migration |

Die kontrollierten Anwendungsprozesse wurden nach Erreichen von `Now listening on` über ihre eigenen Prozess-IDs
beendet.

## Sichtprüfung der Abnahme-Screenshots

Nicht anwendbar. Dieser Migrationsschritt führt keinen neuen Benutzerfluss und keine neue Oberfläche ein; die reale
End-to-End-Abnahme betrifft Anwendungsstart und EF-Core-Migrationen, nicht einen screenshotbasierten UI-Dialog. Es
wurden keine Abnahme-Screenshots erzeugt. Die seltene sichtbare Auth-Status-Folge des BL0013-Fixes ist in den Release
Notes, im Handover und im Usability-Endstandsbericht dokumentiert und wurde in der dritten Plan-Review durch
bUnit-Gegenproben abgesichert.

## Gates

| Gate | Ergebnis |
|---|---|
| Restore | Exit 0, keine NU-Warnungen |
| Build Debug | Exit 0, 139 Warnungen, 0 Fehler |
| Build Release | Exit 0, 139 Warnungen, 0 Fehler |
| Statische Prüfung mit CI-Ausnahmeliste (Gate 3) | Exit 0, 0 Fehler, 139 Warnungen |
| `dotnet format --verify-no-changes` | Exit 0 |
| Paket-Sicherheitsaudit | Exit 0, keine verwundbaren Pakete gemeldet |
| Reguläre Lane Release mit Coverage | Exit 0, 2578/2578 |
| ReportGenerator 5.6.3 | Exit 0, 94,3 % Zeilenabdeckung, natives `net11.0`-Asset, Runtime `11.0.1` laut `COREHOST_TRACE` |
| OsInterface-Lane Release | **Exit 1 in beiden Endstandsläufen**, siehe oben |
| Publish `win-x64`/`linux-x64` | je Exit 0, Runtime/Frameworks `11.0.1`, erwartete native Assets und msTools-Pakete enthalten |
| `tools/MarkdownLinkCheck.Tests` | 6/6 bestanden |
| `tools/SecretScan` | Exit 0 |
| Markdown-Linkprüfer | Exit 0 über die jeweils gefundenen lokalen Links |

## Zusammenfassung

| Lauf | Gesamt | Bestanden | Übersprungen | Fehlgeschlagen |
|---|---:|---:|---:|---:|
| Release, reguläre Lane mit Coverage | 2578 | 2578 | 0 | 0 |
| Release, OsInterface-Erstlauf | 433 | 428 | 2 | 3 |
| Release, OsInterface-Kontrolllauf | 433 | 429 | 2 | 2 |
| Debug, ungefilterter Volllauf auf `0f2e252` | 3011 | 3007 | 2 | 2 |
| Instabile Tests, Einzelläufe | 15 | 15 | 0 | 0 |

## Testabdeckung

94,3 % Zeilenabdeckung in der regulären Release-Lane (Schwelle 70 %). Der ReportGenerator-Nachweis verwendet das
native `net11.0`-Asset und die installierte Runtime `11.0.1`, nicht das `net10.0`-Asset per Roll-Forward.

## Fehlende Tests

Keine neuen fehlenden Tests für diesen Schritt festgestellt. Da keine EF-Modelländerung entstand, waren auch keine
neuen SQLite-Migrationstests erforderlich. Die bestehende Testinfrastruktur deckt die relevanten Paket-, msTools- und
Start-/Migrationspfade ab.

## Offene Punkte für die Freigabe

- Die OsInterface-Lane ist unter voller Parallelität wiederholt nicht grün. Die betroffenen Tests sind einzeln stabil,
  aber die Lane erfüllt das wörtliche Kriterium einer grünen vollständigen Suite nicht. Das ist eine Prozess- und
  Bewertungsfrage, keine dokumentierte Produktregression.
- Die formale Entscheidung zur dritten Plan-Review steht noch aus: Annahme mit dokumentierter Auflage beziehungsweise
  nachgezogener Dokumentation oder formale Blockade. Sie darf nicht stillschweigend vom Bearbeiter getroffen werden.
- Der vorbestehende `UX_Setups_SingleRow`-Befund sollte als separates Issue verfolgt werden.
