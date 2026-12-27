# Plan-Review

## Ergebnis

**Status:** Offene Aufgaben vorhanden

Geprüfter Stand: `cf66bc33`, Implementierungsdiff gegen `cdc5b422`.
Unabhängige statische Prüfung von Plan, Anforderung, Audit-Inventar, tatsächlichem
Diff und den betroffenen Erfassungs-/Auswertungspfaden. Keine Implementierung,
keine Quelltextmutation und keine eigenen Testläufe in diesem Review.
Die funktionalen Änderungen sind im Code vorhanden; der vollständige
Verifikations-/Abnahmeteil des Plans ist noch nicht abgeschlossen.

## Umgesetzte Planelemente

Alle folgenden Pfade beginnen mit `VideoWebPlayer.Tests/`, sofern nicht anders angegeben.

- [x] `Helpers/SynchronizedEventBuffer.cs:3–50`: Testinterner generischer Puffer;
  `_gate`, `_items`, `_drained`, `_closed`, `_inFlight` vorhanden. `Add`, `Capture`,
  `Snapshot`, `CompleteAsync` implementiert. Zulassung und Abschluss verwenden
  dasselbe Gate; Snapshot kopiert unter diesem Gate; Abschluss schließt vor
  Detach und wartet auf bereits zugelassene Aufnahmen. TCS-Fortsetzungen sind asynchron.
- [x] `LiveTvE2ETests.cs:228–303`, `ObserveWarmupAsync`: benannter synchroner
  Response-Handler, atomare `(Url, Status)`-Erfassung; Playlist-TCS enthält das
  bereits gespeicherte Paar. Seed/Login/Navigation, Authentifizierung,
  Sofort-Hintprüfung, Standby-200 und drei Sekunden bleiben erhalten.
- [x] Derselbe Pfad `:274–302`: Aufnahme bleibt bis nach Count-/Attribut-/native
  Fehlerabfrage offen. Native Codes 3/4 und erlaubte Medienfehler erhalten.
  Geordneter Abschluss, finaler Snapshot und abschließende Playlist-200,
  Standby-200 sowie Standby-404-Ausschluss vorhanden; `finally` schließt auch bei
  Assertion/Timeout/Cancellation. Ein früher Snapshot ersetzt den Endcheck nicht.
- [x] `PlaylistDetailE2ETests.cs:373–412`,
  `PlaylistDetail_DisplaysImageForEachEntry`: benannter Handler, gepaarte Daten,
  try/finally und geordneter Abschluss erst nach beiden Bild-/src-Prüfungen;
  ursprünglicher Fehlerfilter `Status >= 400 && /api/pictures/` erhalten.
- [x] Acht Diagnoseklassen: gemeinsame synchronisierte Schreiber,
  benannte Console/PageError/Response-Handler und Abschluss im `DisposeAsync`
  vor Page-/Context-/Browser-Abbau vorhanden. Snapshot-Leser:
  `MediaSourceSwitchE2ETests.cs:140`, `UnlockedSourceE2ETests.cs:151`,
  `ProgramSettingsE2ETests.cs:226` (`SevereErrors`, Aufrufe :146/:174/:194/:209),
  `UpdatesPageE2ETests.cs:512` (`SevereErrors`, mobiler Aufruf :370),
  `MediaSourceLocalDirectoryE2ETests.cs:287`,
  `MediaSourceDeleteE2ETests.cs:160`,
  `MediaSourceHiddenInMenuE2ETests.cs:201`, `BackupUploadE2ETests.cs:454`.
  Zusätzliche API-Diagnosen bleiben in `UnlockedSourceE2ETests.OnResponse`
  erhalten; Filter und bestehende Assertion-Inhalte sind unverändert.
- [x] Audit-Abgrenzung anhand repositoryweiter Suche nach Page-Events und
  `_consoleMessages`: `MovieCollectionEditE2ETests` und `UnlockedMediaE2ETests`
  haben weiterhin ausschließlich Schreiber dieser Listen. Request-TCS und
  Interlocked-Zähler bleiben unverändert. Kein weiterer Collection-Leser in
  den im Plan benannten Basispfaden; Audit-Anhang enthält die Einzelentscheidungen.
- [x] `TvSenderOnAirE2ETests.cs:101/181`,
  `OffAirImageReadyPredicate`: `complete && naturalWidth > 0`, bestehender
  On-Air/Off-Air-UI-/API-Fluss und 30-s-Polling erhalten.
- [x] `LiveTvE2ETests.cs:194–198`: ausschließlich Warmup neu methodisch `[Flaky]`;
  Klassen-`[OsInterface]` erhalten. Diff enthält eine neue Flaky-Markierung,
  bestehende Off-Air-Markierung bleibt. Keine Retry-/CI-/Paket-/Produktänderung.
- [x] `Infrastructure/Testing/SynchronizedEventBufferTests.cs:6–126`:
  alle fünf geplanten Regressionstestmethoden vorhanden, einschließlich
  deterministischer Mutation während Assertion, Paarung, stabiler Kopie,
  in-flight-404 und Exception-/Timeout-/Cancellation-Abmeldung.
- [x] `LiveTvE2ETests.cs:200–225`: echte Browser-HTTP404 vor erster200, nach200
  und im finalen Hint-Prüfabschnitt über denselben Warmup-Prüfpfad; erwarteter
  fachlicher Assertionfehler wird geprüft, fehlender Browser führt zu Fehler.
- [x] `TvSenderOnAirE2ETests.cs:135–179`:
  `OffAirImage_IncompleteOrBroken_IsNotAccepted` prüft verzögertes echtes PNG,
  defekte404 und isoliert `complete=false` bei positiver Breite; derselbe
  Prädikatsstring wird im ursprünglichen Off-Air-Test verwendet.
- [x] `docs/help/stabilitaet/os-interface-tests.md:375–409`: kompakter Audit,
  unveränderte Fälle, Quarantänegrund und zehn erfolgreiche enthaltene
  OS-Primärläufe als Re-Entry dokumentiert. README-/Release-Notes-Belassen ist
  in `implementation.md`, Abschnitt Umsetzung, begründet.

## Offene Aufgaben

- [ ] Plan-Verifikation / Tasks23–24: vollständige Hauptsuite und unabhängige
  Schlussabnahme fehlen im geprüften Stand. `implementation.md`, Abschnitt
  „Noch ausstehende unabhängige Prüfung“, weist sie ausdrücklich als offen aus;
  dieser Review führt sie gemäß eigenem Auftrag nicht durch. Die berichteten
  Fokusläufe, Builds, Mutationen und Markdown-Tests ersetzen diese Nachweise nicht.
- [ ] Sichtbarkeitsdokument: `{feature}-tasks.md` führt sämtliche24 Aufgaben
  weiterhin als `Offen`, auch die oben konkret nachgewiesenen Codeänderungen.
  Status/Testnachweise müssen nach Abschluss der jeweiligen unabhängigen Prüfung
  aktualisiert werden. Auf ausdrücklichen Auftrag wurden hier ausschließlich
  dieser Bericht und keine Plan-/Tasks-Dateien geändert.

## Hinweise

Die Timingnachweise sind präzise einzuordnen: Der Nach200-Browserhook läuft
unmittelbar **vor** `Task.Delay` (`LiveTvE2ETests.cs:266/274`); der finale Hook
läuft **nach** `CountAsync`, innerhalb des letzten Hint-Prüfabschnitts (:276/277).
Ein bereits zugelassener, beim Abschluss noch laufender404 wird deterministisch
im Puffer-Test `Complete_AdmittedCallbackStillRunning_IncludesResponse` geprüft,
nicht durch Anhalten eines echten Browsercallbacks. Task7 formuliert diese
Kombination enger als die konkret vorhandenen Browser-Gegenfälle. Die
Fensterimplementierung selbst bleibt bis nach allen relevanten DOM-Abfragen offen.

Die sieben Helferfälle und Browserregressionen sind anhand ihres tatsächlichen
Quellcodes bewertet. Aus `implementation.md` übernommene Laufzahlen werden hier
nicht als selbst verifiziert bestätigt. `TestResults/issue403` ist in diesem
frischen Review-Worktree nicht vorhanden; Laufartefakte sind gesondert zu prüfen.
Zehn OS-Primärläufe sind spätere Re-Entry-Arbeit und keine offene Voraussetzung
für die gegenwärtige gezielte Quarantäne.
