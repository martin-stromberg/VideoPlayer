# Testlogik und Event-/Collection-Zustände

Alle Quellenangaben beziehen sich auf Commit `4311f53e`; Pfade beginnen mit `VideoWebPlayer.Tests/`. Dies ist ein statischer Befund. Keine Race-Reproduktion wurde ausgeführt; die Testlaufgrenze steht in tests.md.

## Fachliche Netzwerkprüfungen

| Fundstelle | Vorhandener Zustand | Befund / betroffene Korrekturstelle |
|---|---|---|
| `LiveTvE2ETests.cs:197–280`, `LiveTv_Warmup_PlaysStandbyWithoutErrorHint` | `Response +=` ab 208; `playlistUrls`, `playlistStatuses`, `standbySegmentStatuses` sind `List<T>` ohne lock. Callback schreibt URL/Status separat, löst TCS bei 200 aus. `playlistStatuses.IndexOf(200)` und Indexzugriff lesen lebende Listen (242), `DoesNotContain(404, standbySegmentStatuses)` enumeriert (248). | Struktur erlaubt Mutation während Assertion und falsche URL-/Status-Paarung. Kein benannter Handler/kein `finally`/kein Abmelden. Snapshot/Synchronisation betrifft Erfassung UND alle Leser. |
| derselbe Test, 239–280 | Sofort nach Playlist-200 kein Fehlerhinweis; danach Standby-200 und 404-Ausschluss, anschließend 3 Sekunden Delay und Fehlerartprüfung. Zulässig sind native Codes 3/4 bzw. `mediaError`, `keySystemError`, `muxError`. | Aktueller 404-Listencheck findet vor dem Delay statt, obwohl Handler weiter aktiv bleibt. Fehlende nachgelagerte 404-Auswertung ist unabhängig von Enumeration zu beachten. Callback-/Fenster-Ende werden derzeit nicht festgelegt. |
| `PlaylistDetailE2ETests.cs:373–406`, `PlaylistDetail_DisplaysImageForEachEntry` | Anonymer `Response`-Handler ab 379 schreibt fehlgeschlagene `/api/pictures/`-Responses (Status >=400) nach `failedImageResponses`; `Assert.Empty` ab 406 liest ohne Synchronisation. | Snapshot/Synchronisation; Handler nicht abgemeldet. Bildprüfung kontrolliert Anzahl/src nach 1500 ms, nicht decode/complete. |
| `LiveTvE2ETests.cs:110–139`, `LiveTv_ViaNavMenu_ShowsPlayerAndProgram` | `Request` -> `TaskCompletionSource<string>`, `TrySetResult`, nach await Prüfung des resultierenden Strings. | Kein mutable Collection-Leser. Anonymer Handler bleibt bis Seitenabbau; kein nachgewiesener Collection-Race. |
| `TvSenderOnAirE2ETests.cs:45–64`, `CapturePlaylistUrlAsync` | Benannter `Request`-Handler -> TCS mit `RunContinuationsAsynchronously`; in `finally` abgemeldet. | Sicherer Einzelergebnis-Pfad ohne Collection. Beide On-Air-Testmethoden nutzen diesen Helfer. |
| `TvSenderOnAirE2ETests.cs:66–105`, `Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage` | Bereits methodisch `Flaky`; direkte API-Requests prüfen On-Air 200, Off-Air Playlist/Standby 404 und Guide 200. Polling ab 101 prüft nur `naturalWidth > 0` (30 s). | `complete` fehlt gegenüber Anforderung; keine veraltete Einzelmessung vorhanden. Dieser Test ist bewusst außerhalb der nicht-Flaky-Auditmenge, aber explizit Auftragsgegenstand. |
| `LiveTvE2ETests.cs:182–185` | Der andere Off-Air-Test pollt ebenfalls `naturalWidth > 0`. | Paralleler vorhandener Bildwartepfad, kein Event-Listen-Race. |

## Kompakte Audit-Tabelle: gemeinsame Diagnose-Erfassung

Jede folgende Klasse schreibt in `InitializeAsync` über anonyme `Console`, `PageError`, `Response`-Handler in ein ungeschütztes `List<string> _consoleMessages`. Kein explizites Abmelden; `DisposeAsync` schließt Page/Context/Browser. Alle effektiven Testmethoden einschließlich Klassen-/Basistraits stehen einzeln in [querschnitt.md](querschnitt.md). Ein `ToList` nach `Where` schützt die vorherige Live-Enumeration nicht.

| Klasse (Datei gleichnamig) | Schreibstellen | Leser / tatsächlich betroffene Tests | Zustand / Bewertung |
|---|---|---|---|
| `MediaSourceSwitchE2ETests` | 84–89 | 136–140, einziger Test `User_Can_Switch_Source_From_Menu_And_Sees_Only_Selected_Source_Titles` | `Where(...).ToList()` -> `Assert.Empty`, aktiver Handler: Snapshot/Synchronisation. |
| `UnlockedSourceE2ETests` | 82–90 | 150–154, einziger Test `Regular_User_Can_Open_Unlock_Source_And_Only_Unlocked_Entries_Are_Shown` | `Where(...).ToList()` -> `Assert.Empty`, aktiver Handler: Snapshot/Synchronisation. Zusätzlich API-Diagnoseeinträge. |
| `ProgramSettingsE2ETests` | 81–86 | `SevereErrors` 222–226, Aufrufe 142/170/190/205; alle vier Testmethoden | Wiederholte Assertion-Enumeration mit aktivem Handler: Snapshot/Synchronisation. |
| `UpdatesPageE2ETests` | 90–95 | `SevereErrors` 508–512, einziger Aufruf 366 in `Updates_Page_Remains_Usable_On_Mobile_Viewport` | Mobile-Test: Snapshot/Synchronisation. Andere sechs Tests haben keine Listenleser; kein Assertion-Race an dieser Liste. |
| `MediaSourceLocalDirectoryE2ETests` | 80–85 | `LoginAsAdminAsync` 283, `string.Join` über `TakeLast(10)` im interpolierten Assert-Text | **Bei jedem Login ausgewertet, auch wenn Assert.True gelingt**; betrifft die vier Testmethoden über gemeinsamen Login. Diagnose-Enumeration bei aktiven Events: Snapshot/Synchronisation. |
| `MediaSourceDeleteE2ETests` | 80–85 | 156–158, Fehlerzweig im einzigen Test `Admin_Can_Delete_MediaSource_And_It_Disappears` | Count + Range / originale Liste + `string.Join`; unsynchronisierter Diagnose-Leser kann Ursprungsfehler verdecken: Snapshot/Synchronisation. |
| `MediaSourceHiddenInMenuE2ETests` | 89–94 | 197 `EnsureBrowserAvailable`, nur bei `_skipBrowser` (Setup fehlgeschlagen) | Kein Leser im normalen Browser-/Assertion-Pfad. Fehlerdiagnose verbleibender Events bei partieller Initialisierung möglich; kein reproduzierter Assertion-Race, separat härten/bewerten. |
| `BackupUploadE2ETests` | 92–97 | 450 `EnsureBrowserAvailable`, nur bei `_skipBrowser` | Entspricht vorheriger Zeile; keine Live-Listenassertion im Erfolgsablauf. `Request` 193/220 erhöht `chunkRequests` per `Interlocked.Increment`; keine Collection. Route-Callbacks 227/308/398 nutzen Interlocked bzw. TCS; keine List-Enumeration. |
| `MovieCollectionEditE2ETests` | 79–84 | Keine Leser von `_consoleMessages` im gesamten Quelltext | Nur Schreiber; kein Assertion-/Diagnose-Enumerationsrace nachgewiesen; kein Handlungsbedarf aus diesem Fehlerbild. |
| `UnlockedMediaE2ETests` | 80–85 | Keine Leser von `_consoleMessages` im gesamten Quelltext | Nur Schreiber; kein Assertion-/Diagnose-Enumerationsrace nachgewiesen; kein Handlungsbedarf aus diesem Fehlerbild. |

Die Einstufung „Snapshot/Synchronisation“ benennt die vorhandene Lücke und betroffene Stelle; sie legt noch keinen neuen Helfer oder Implementierungsplan fest. Für weitere Flaky-Kandidaten gibt es in diesem Audit keine empirischen Laufnachweise. Keine pauschale Flaky-Vergabe ableitbar.

## Fixtures, andere Events und Parallelität

- `Helpers/PlaylistsE2ETestBase.cs:24,83–121`: pro Testinstanz eigener Kestrel-Host, SQLite-Datei, Browser/Context/Page; `InitializeAsync` setzt 30-s-Timeout, `DisposeAsync` schließt Ressourcen. Keine Event-Abonnements in dieser Basis. Browser-Setupfehler setzen `SkipBrowser`; viele Methoden kehren dann früh zurück (erfolgreicher Testreport wäre allein kein Browsernachweis). Warmup hat diesen Guard im Ausgangsstand nicht.
- `Helpers/TVSenderAdminE2ETestBase.cs:16` erbt diese Basis, enthält Admin-/Tab-/Seed-Helfer, keine Event-Erfassung. `Helpers/MediaBoxContextMenuE2ETestBase.cs` enthält Browser-Lebenszyklus, keine Event-Abonnements. `Helpers/DeviceClientTestBase.cs` und HTTP-Fixtures haben keine Playwright-Event-Abonnements; die repositoryweite Eventsuche schließt sie mit ein.
- `IdentityRedirectManagerE2ETests.cs:66–91`: `AppDomain.FirstChanceException` -> `ConcurrentQueue<string>`, benannter Handler mit `finally`-Abmeldung vor Assertion. Kein List-Race.
- Standard ist xUnit-Collection je Klasse; das serialisiert keine Playwright-Callbacks mit der eigenen Testfortsetzung. Keine globale Deaktivierung paralleler Tests gefunden.
- `MediaSourceClassifierCollection.cs:5` hat `DisableParallelization = true`; zugeordnete Tests sind in der Gesamttabelle markiert. `ChromiumJumpListWindowsTests.cs:11–12` verwendet eigene nicht parallele Collection `Chromium shell evidence`. Beide Regeln ersetzen keine Synchronisation innerhalb eines Tests.
- Gesamt-Eventsuche: `rg -n '(\+=|\-=)' VideoWebPlayer.Tests -g '*.cs'`; zusätzlich `RouteAsync`, `RunAndWait`, `WaitForResponse` und Basisketten prüfen. Außer den oben genannten Page-Handlern sind keine weiteren Playwright-Event-Abonnements im Testquellbestand vorhanden. EF-`SavedChanges` in einem regulären Service-Test ist kein Playwright-/OS-Auditpfad.

Keine relevanten neuen Produktdatenmodelle, Enums oder produktiven Interfaces sind betroffen. Die Anforderungen bleiben im Test-/Dokumentationsbereich.

