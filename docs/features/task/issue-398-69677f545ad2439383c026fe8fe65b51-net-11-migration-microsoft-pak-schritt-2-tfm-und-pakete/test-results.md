# Test-Ergebnisse

## Ergebnis

**Status:** Keine Fehler

Endstandskontrolle nach der dritten Nachbesserungsrunde und der anschließenden Untersuchung der parallelen
OsInterface-Instabilität. Code-relevanter Produktionsstand: `0f2e252`; spätere Produktionsänderungen gibt es nicht.
Die Änderungen vom 2026-12-16 betreffen ausschließlich E2E-Testinfrastruktur und Dokumentation. SDK `11.0.101`,
Windows 11. Diese Datei ersetzt die archivierten Iterationsergebnisse `test-results.1.md` und `test-results.2.md`
als aktueller, konsolidierter Endstandsbericht.

Wichtig zur Einordnung: Auch dieser Bericht wurde direkt durch den fortsetzenden Agenten erstellt, nicht durch einen
frischen Subagenten. Die aktuelle Devin-CLI-Umgebung darf Subagenten nur auf ausdrückliche Nutzeranweisung starten;
eine solche Anweisung lag nicht vor. Die projektseitige unabhängige Abnahme nach `AGENTS.md` §4 bleibt weiterhin
erforderlich.

Die am 2026-12-15 wiederholt fehlgeschlagene parallelisierte OsInterface-Lane ist testseitig geklärt und nachgebessert:

- Playlist-/Cover-Interaktionen konnten ihren ersten Klick oder Tastaturbefehl im Handover von Blazors vorgerendertem
  HTML zum verbundenen Circuit verlieren. Die betroffenen Tests führen solche Schritte jetzt zustandsgetrieben erneut
  aus, bis der beobachtbare Endzustand erreicht ist; nach spätestens 60 Sekunden scheitern sie mit dem echten
  Playwright-Fehler. Das ist keine abgeschwächte Assertion.
- Die On-Air-Tests seeden Sendeplätze ohne produzierende Regel. Der erste Hintergrundlauf des
  `ProgramScheduleWorker` konnte diese laufenden Slots unter voller Parallelität verdrängen, weil unbewertetes
  Material standardmäßig dem Jugendschutz-Nachtfenster unterliegt. Die Tests setzen diesen Orthogonalitätsfaktor
  jetzt ausdrücklich auf `Unrestricted`; der Worker und die produktive Running-Slot-Schutzregel laufen weiter.
- Der Backup-Navigationstest gab den künstlich blockierten Upload frei, bevor die erweiterte Navigation das
  Upload-Element tatsächlich entfernt hatte. Er wartet jetzt auf dieses DOM-Ende.
- Das Off-Air-Bild wird nicht mehr einmalig sofort nach dem Sichtbarwerden gelesen, sondern bis zur tatsächlich
  decodierten Bildantwort (`naturalWidth > 0`) abgewartet.

Nachweis nach der Stabilisierung:

- Vollständig parallelisierte OsInterface-Lane in Release: **431 bestanden, 2 übersprungen, 0 fehlgeschlagen,
  433 gesamt, Exit 0**, Dauer 7 min 23 s.
- Vollständiger ungefilterter Debug-Gesamtlauf: **3009 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3011 gesamt,
  Exit 0**, Dauer 8 min 24 s. Dieser Lauf umfasst die regulären Tests, E2E-Tests und OsInterface-Tests gemeinsam.
- In beiden Läufen bestanden ausdrücklich die fünf zuletzt relevanten Tests
  `Admin_TogglesBackOnAir_StreamAndPlayerResume`, `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage`,
  `PlaylistSkipLockedEntriesE2ETest`, `BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` und
  `CoverPanel_InvalidFile_ShowsTheServerValidationMessageInThePanel`.

Keine Blocker, aber zur Einordnung:

- Der vorbestehende `UX_Setups_SingleRow`-Parallelitätsbefund erscheint beim Start mit einer frischen Datenbank im
  Log. Er ist bereits in net10 und net11 nachgewiesen, verhindert den HTTP-Start nicht und gehört in einen separaten
  Auftrag.
- Eine kleinere UDP-Portbelegung (`UdpDiscoveryListener`, Port 5001) trat in einem kontrollierten Start auf, weil auf
  dem Arbeitsplatz weitere Instanzen/Testprozesse laufen können. Sie ist nicht Teil der Migration und verhinderte den
  HTTP-Start ebenfalls nicht.
- Ein einmalig grüner Volllauf ist noch kein statistischer Re-Entry-Nachweis für `[Flaky]`-Markierungen. Die Markierung
  von `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` bleibt bestehen, bis das im Testkonzept definierte
  Kriterium erreicht ist.

## Fehlgeschlagene Tests

Keine im aktuellen Endstand. Die folgenden früheren Fehlschläge bleiben als Ursachennachweis dokumentiert, zählen
aber nicht mehr als offene Testfehler.

### OsInterface-Lane, Erstlauf vor der Stabilisierung (Release, 2026-12-15)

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

### OsInterface-Lane, Kontrolllauf vor der Stabilisierung (Release, 2026-12-15)

Befehl wie oben, jedoch mit separatem TRX-Ergebnisverzeichnis. Ergebnis: Exit 1, 429 bestanden, 2 übersprungen,
2 fehlgeschlagen, 433 gesamt.

- `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` — derselbe Assertionsfehler wie im
  Erstlauf.
- `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest` — derselbe 30-s-Timeout wie im Erstlauf.

### Erste Nachweislane nach den ersten Härtungen (Release, 2026-12-16)

Ergebnis: Exit 1, 430 bestanden, 2 übersprungen, 1 fehlgeschlagen, 433 gesamt. Die ursprünglichen vier Flaky-Tests
waren bereits bestanden; neu fiel nur `CoverPanel_InvalidFile_ShowsTheServerValidationMessageInThePanel` beim noch
nicht geöffneten Cover-Panel beziehungsweise fehlenden Upload-Eingabefeld aus. Danach wurde auch das Öffnen des
Cover-Panels zustandsgetrieben gehärtet.

## Nachweise nach der Stabilisierung

### Finale OsInterface-Lane (Release, 2026-12-16)

Befehl:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build -c Release --filter "Category=OsInterface" --logger "trx;LogFileName=test-results-osinterface-final-stabilized.trx" --results-directory <scratch>/osinterface-final-stabilized
```

Ergebnis: Exit 0, 431 bestanden, 2 übersprungen, 0 fehlgeschlagen, 433 gesamt, Dauer 7 min 23 s. TRX-Zähler:
`total=433`, `executed=431`, `passed=431`, `failed=0`.

Gezielte Auswertung der TRX-Datei:

| Test | Ergebnis | Dauer |
|---|---|---:|
| `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` | Passed | 15,96 s |
| `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` | Passed | 15,96 s |
| `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest` | Passed | 18,96 s |
| `BackupUploadE2ETests.BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` | Passed | 18,13 s |
| `PlaylistDetailInteractionE2ETests.CoverPanel_InvalidFile_ShowsTheServerValidationMessageInThePanel` | Passed | 17,85 s |

### Vollständiger ungefilterter Debug-Gesamtlauf (2026-12-16)

Befehl:

```text
dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj -c Debug --logger "trx;LogFileName=test-results-debug-final.trx" --results-directory <scratch>/full-debug-final
```

Ergebnis: Exit 0, 3009 bestanden, 2 übersprungen, 0 fehlgeschlagen, 3011 gesamt, Dauer 8 min 24 s. TRX-Zähler:
`total=3011`, `executed=3009`, `passed=3009`, `failed=0`.

Gezielte Auswertung der TRX-Datei:

| Test | Ergebnis | Dauer |
|---|---|---:|
| `TvSenderOnAirE2ETests.Admin_TogglesBackOnAir_StreamAndPlayerResume` | Passed | 25,34 s |
| `TvSenderOnAirE2ETests.Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` | Passed | 25,29 s |
| `PlaylistPlaybackE2ETests.PlaylistSkipLockedEntriesE2ETest` | Passed | 19,06 s |
| `BackupUploadE2ETests.BackupUpload_NavigatingAwayDuringUpload_AbortsWithoutRedirectBack` | Passed | 17,91 s |
| `PlaylistDetailInteractionE2ETests.CoverPanel_InvalidFile_ShowsTheServerValidationMessageInThePanel` | Passed | 14,98 s |

### Wiederholungen und Flaky-Auswertung vor der Stabilisierung

Diese Nachweise stammen aus dem Endstand vor der Testinfrastruktur-Korrektur und bleiben als historische Einordnung
erhalten:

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
| Gesamter bestehender OsInterface-Bestand in Release | `Category=OsInterface`, 433 Tests | Final grün: 431 bestanden, 2 übersprungen, 0 fehlgeschlagen |
| Browserinstallation über den Endstandspfad | `pwsh VideoWebPlayer.Tests/bin/Release/net11.0/playwright.ps1 install --with-deps chromium` | Exit 0 |
| Reguläre Lane in Release mit Abdeckung | `Category!=E2E&Category!=OsInterface` | 2578/2578 bestanden, Exit 0 |
| Vollständiger ungefilterter Debug-Gesamtlauf nach der Stabilisierung | 3011 Tests | 3009 bestanden, 2 übersprungen, 0 fehlgeschlagen |
| Volle ungefilterte Debug-Suite vor der Stabilisierung auf `0f2e252` (aus der unabhängigen dritten Plan-Review) | 3011 Tests | 3007 bestanden, 2 übersprungen, 2 fehlgeschlagen; beide Fehlschläge waren die später analysierten On-Air-Flakes |
| Instabile Tests nach dem Testkonzept | je fünf isolierte Release-Läufe vor der Stabilisierung | 15/15 bestanden |
| msTools.Updater-/msTools.Backup-Belegklassen | reguläre und OsInterface-Testklassen laut Paketmatrix §9/9a | grün in den finalen Lanes |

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
| OsInterface-Lane Release nach der Stabilisierung | **Exit 0**, 431 bestanden, 2 übersprungen, 0 fehlgeschlagen |
| Vollständiger Debug-Gesamtlauf nach der Stabilisierung | **Exit 0**, 3009 bestanden, 2 übersprungen, 0 fehlgeschlagen |
| Publish `win-x64`/`linux-x64` | je Exit 0, Runtime/Frameworks `11.0.1`, erwartete native Assets und msTools-Pakete enthalten |
| `tools/MarkdownLinkCheck.Tests` | 6/6 bestanden |
| `tools/SecretScan` | Exit 0 |
| Markdown-Linkprüfer | Exit 0 über die jeweils gefundenen lokalen Links |

## Zusammenfassung

| Lauf | Gesamt | Bestanden | Übersprungen | Fehlgeschlagen |
|---|---:|---:|---:|---:|
| Release, reguläre Lane mit Coverage | 2578 | 2578 | 0 | 0 |
| Release, finale OsInterface-Lane nach der Stabilisierung | 433 | 431 | 2 | 0 |
| Debug, vollständiger Gesamtlauf nach der Stabilisierung | 3011 | 3009 | 2 | 0 |
| Release, OsInterface-Erstlauf vor der Stabilisierung (historisch) | 433 | 428 | 2 | 3 |
| Release, OsInterface-Kontrolllauf vor der Stabilisierung (historisch) | 433 | 429 | 2 | 2 |
| Debug, ungefilterter Volllauf vor der Stabilisierung auf `0f2e252` (historisch) | 3011 | 3007 | 2 | 2 |
| Instabile Tests, Einzelläufe vor der Stabilisierung (historisch) | 15 | 15 | 0 | 0 |

## Testabdeckung

94,3 % Zeilenabdeckung in der regulären Release-Lane (Schwelle 70 %). Der ReportGenerator-Nachweis verwendet das
native `net11.0`-Asset und die installierte Runtime `11.0.1`, nicht das `net10.0`-Asset per Roll-Forward.

## Fehlende Tests

Keine neuen fehlenden Tests für diesen Schritt festgestellt. Da keine EF-Modelländerung entstand, waren auch keine
neuen SQLite-Migrationstests erforderlich. Die bestehende Testinfrastruktur deckt die relevanten Paket-, msTools- und
Start-/Migrationspfade ab.

## Offene Punkte für die Freigabe

- Testseitig gibt es im aktuellen Endstand keine offenen Fehler mehr. Die formale Entscheidung zur dritten
  Plan-Review steht weiterhin aus: Annahme mit dokumentierter Auflage beziehungsweise nachgezogener Dokumentation oder
  formale Blockade. Sie darf nicht stillschweigend vom Bearbeiter getroffen werden.
- Die projektseitige unabhängige Abnahme nach `AGENTS.md` §4 steht noch aus und ist nicht durch diesen Bericht ersetzt.
- Der vorbestehende `UX_Setups_SingleRow`-Befund sollte als separates Issue verfolgt werden.
