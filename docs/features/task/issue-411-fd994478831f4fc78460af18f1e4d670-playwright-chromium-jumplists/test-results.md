# Test-Ergebnisse

## Ergebnis

**Status:** Keine Fehler

Unabhängige Prüfung im eigenen Worktree ci411-test. Der vollständige Lauf auf 87ab3472 hatte zwei Ausfälle; beide wurden anschließend auf dem finalen Stand 6b37fdf568d468f324420cd5740c7bbe43949ad3 dreimal unverändert isoliert erfolgreich wiederholt. Keine Tests abgeschwächt/deaktiviert, keine Produktkorrekturen vorgenommen. Die Vollsuite war ausdrücklich nicht durchgehend grün; die Bewertung berücksichtigt die nach AGENTS zulässigen dokumentierten Wiederholungen.

## Fehlgeschlagene Tests im ursprünglichen Volllauf

- PlaylistReorderE2ETests.E2E_SortModeChange_Manual_ToByReleaseDate_Cancel_KeepsManualMode: Timeout 30000 ms beim Warten auf #cancel-sortmode-change-button. Danach dreimal isoliert bestanden.
- ChromiumJumpListWindowsTests.ProtectedLaunch_OnWindows_DoesNotCreateProfileJumpLists: Shellmanifest änderte sich, Zuordnung zunächst uneindeutig. Danach dreimal isoliert bestanden, jeweils drei identische Nachmanifeste.

## E2E-Abdeckung

| Szenario | Test / Nachweis | Ergebnis |
|---|---|---|
| Geschützter headed temporärer Chromium lädt Seite und endet regulär | ChromiumJumpListWindowsTests, drei finale Läufe | Bestanden |
| Bestehende fachliche Browserabläufe aller 19 Migrationen | vollständige Suite, Playlist-Timeout anschließend 3x isoliert | Bestanden mit dokumentiertem einmaligem Timeout |
| Neuer direkter / aliasbasierter Start und verschachtelte Interpolation | ChromiumLaunchConventionTests | Bestanden |
| Pflichtargument und unabhängige Optionen | ChromiumTestLauncherTests | Bestanden |
| Uneindeutige Shellaktivität wird nicht als Erfolg gewertet | tatsächlicher Vollsuitefehler, Manifestprüfung und isolierte Wiederholungen | Bestanden |

## Reale End-to-End-Abnahme

Der Infrastrukturablauf wurde tatsächlich auf Windows ausgeführt: reales headed Chromium 159.0.8154.6 über geschützten Launcher, echtes temporäres Profil, data:-Seite mit geprüftem Titel, CDP-Browser-PID, dessen effektive CIM-Kommandozeile, reguläres Close und Profilcleanup, drei zeitlich getrennte Shellnachaufnahmen. Der Test dient hier als Treiber des realen Betriebssystemablaufs; keine Mocks oder simulierten Browser. Es gibt keinen eigenständigen fachlichen Benutzerfluss oder CLI-Aufruf außerhalb dieses Infrastrukturablaufs.

| Lauf | Browser-PID | Pflichtargument | Profil entfernt | before = after-0 = after-1 = after-2 |
|---|---|---|---|---|
| windows-20261220T194513718 | 50232 | vorhanden | ja | ja |
| windows-20261220T194632678 | 31664 | vorhanden | ja | ja |
| windows-20261220T194714020 | 47880 | vorhanden | ja | ja |

Die sieben Dateien je Lauf unter TestResults/chromium-jumplists/windows-* wurden selbst gelesen und verglichen. Kein ungeschützter Baselinelauf; keine fremden Prozesse, Profile oder Sprunglisten verändert.

Die eigene Vollsuite erzeugte evidence/windows-20261220T194309690: neu 776cd11da28abfa9.customDestinations-ms, geändert ccba5a5986c77e43.customDestinations-ms (Hash und Zeit), nichts entfernt. Beide Dateien wurden nur lesend untersucht: msedge.exe mit --edge-jumplist-new-window/--inprivate und Profilen aCIqp9 bzw. LZUGIX. Das eigene Chromiumprofil bTSWIS (PID65904) wurde entfernt und war in diesen Inhalten nicht vorhanden. Damit ist kein profilspezifischer Eintrag des geprüften Browsers belegt; der strenge Test hat die Differenz dennoch korrekt abgelehnt. Die drei isolierten finalen Läufe weisen dagegen vollständig unveränderte Shellzustände nach.

## Sichtprüfung der Abnahme-Screenshots

**Status:** Nicht erforderlich

Infrastrukturänderung ohne neue UI, Dialoge oder Layouts. Keine Screenshots erzeugt; Geometrieprüfung nicht anwendbar.

## Ausführungsnachweise

Alle Befehle wurden im eigenen Worktree C:/Users/Martin/AppData/Local/Temp/ci411-test ausgeführt. Log-/TRX-Pfade relativ zu diesem Featureordner; Windowsmanifeste relativ zum Worktreeroot.

| Behauptung | Selbst ausgeführter Befehl / Artefakt | Ergebnis |
|---|---|---|
| Debug | dotnet build VideoPlayer.sln -c Debug; evidence/acceptance-debug.log | Exit0, 138 Warnungen, 0 Fehler; 87ab3472 |
| Release | dotnet build VideoPlayer.sln -c Release; evidence/acceptance-release.log | Exit0, 138 Warnungen, 0 Fehler; 87ab3472 |
| Volle Suite + Coverage | dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --collect:"XPlat Code Coverage" --logger "console;verbosity=normal" --logger "trx;LogFileName=acceptance-full.trx" --results-directory [evidence/acceptance-full]; evidence/acceptance-full.log und acceptance-full/acceptance-full.trx | Exit1; Gesamt3100, Bestanden3096, Nicht bestanden2, Übersprungen2; 10,1264 Minuten |
| Finaler Code | git diff 87ab3472 6b37fdf; git checkout --detach 6b37fdf568d468f324420cd5740c7bbe43949ad3 | Selbst geprüft: ausschließlich eine Path.Combine-Codezeile für Runtimeartefakte plus implementation/handover-Dokumentation. Keine Browser-/Assertionänderung. Daher kein zweiter Volllauf allein für Ablagepfad. |
| Finaler Solutionbuild | dotnet build VideoPlayer.sln -c Debug; evidence/acceptance-final-debug.log | Exit0, vor finalen Tests |
| Finale Schutztests + Windows1 | dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --filter "FullyQualifiedName~ChromiumJumpListWindowsTests\|FullyQualifiedName~ChromiumLaunchConventionTests\|FullyQualifiedName~ChromiumTestLauncherTests" --logger "console;verbosity=normal" --logger "trx;LogFileName=acceptance-final-protected.trx" --results-directory [evidence/acceptance-final-protected] | Exit0,26/26,0 Skips; evidence/acceptance-final-protected.log |
| Windows2/3 | Je dotnet build VideoPlayer.sln -c Debug, dann dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --filter FullyQualifiedName~ChromiumJumpListWindowsTests --logger "console;verbosity=normal" --logger "trx;LogFileName=windows-N.trx" --results-directory [evidence/acceptance-windows-N] | Je Exit0,1/1,0 Skips; evidence/acceptance-windows-2.log und -3.log, zugehörige TRX/Buildlogs |
| Playlist1/2/3 | Je dotnet build VideoPlayer.sln -c Debug, dann dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj --no-build --filter FullyQualifiedName~E2E_SortModeChange_Manual_ToByReleaseDate_Cancel_KeepsManualMode --logger "console;verbosity=normal" --logger "trx;LogFileName=playlist-N.trx" --results-directory [evidence/acceptance-playlist-N] | Je Exit0,1/1,0 Skips; evidence/acceptance-playlist-1.log bis -3.log und zugehörige TRX/Buildlogs |

[N] bezeichnet die ausdrücklich genannten Wiederholungen; eckige Pfadnotation dient der Lesbarkeit. Der Filter enthält echte Pipezeichen ohne Backslash im ausgeführten Befehl.

## Zusammenfassung

- Vollsuite: Gesamt3100, Bestanden3096, Nicht bestanden2, Übersprungen2.
- Finale Schutz-/Windowsprüfung:26/26 plus2x1/1 erfolgreich.
- Playlistwiederholungen:3x1/1 erfolgreich.
- Bestehende Skips: FfmpegToolDownloadServiceTests_Install.Run_OnUnix_SetsExecutableBit (Windows); DevicePlaylistE2ETests_Playback.PairedDevice_ReportsProgressForMovieWithoutCollection_ContinueWatchingListStillLoads (bereits bestehender Skip). Windows-Pflichtabnahme wurde nicht übersprungen.
- TempDirectoryCleanup meldete mehrfach gesperrte SQLite-Testdateien; keine daraus abgeleiteten Testfehler und keine fremde Bereinigung.

## Testabdeckung

**Abdeckung:** 96,10 % Zeilen (176943/184105); 71,55 % Branches (8632/12063).

Quelle: selbst ausgewertetes evidence/acceptance-full/a28708dc-67ac-4113-a5b8-92115b14651e/coverage.cobertura.xml. Produktmodule: VideoWebPlayer 96,17 %, VideoWebPlayer.Client 82,08 %. Der Collector instrumentiert Produktmodule, nicht die neuen Testhilfen selbst; deren Funktionsnachweis liefern die 25 Schutztests plus echter Windowslauf. Die Collector-Kopie im TRX-In-Verzeichnis ist identisch und wurde nicht doppelt gezählt.

## Fehlende Tests

Quelle: Coverage-Daten. 82 eindeutige Dateipfade besitzen mindestens eine Klasse mit 0 % Zeilenabdeckung, einschließlich generierter/teilweise anderweitig abgedeckter Klassen; Rohauflistung evidence/acceptance-zero-coverage.txt. Keine neu eingeführte Produktdatei betroffen; geändert wurden Testinfrastruktur und Startstellen. Diese Rohklasse-Liste darf nicht als 82 vollständig ungetestete Produktdateien interpretiert werden.
