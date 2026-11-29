# Usability-Review

## Ergebnis

**Status:** Keine Befunde

## Geprüfte Interaktionen

Liste der aus der Anforderung geprüften Benutzerinteraktionen:

- Medienquelle im Programmmenü öffnen → initiale Filmliste lädt (Aufruf `RequestSourceItems` → `RequestItemsCoreAsync` baut jetzt `api/items` relativ; löst gegen `BaseAddress` inklusive PathBase auf) → unauffällig
- Genre-Schaltfläche in der Quellen-Übersicht auswählen → `OnGenreSelected` in `MediaSourceDetails.razor` ist verdrahtet, Genres erscheinen als beschriftete Buttons mit Klartext-Namen und Icons (keine Id-Eingabe nötig); gefilterter Nachladeruf läuft über denselben korrigierten `api/items`-Pfad → unauffällig
- Suchtext in der Quellen-Übersicht eingeben und per „Suchen"-Button oder Enter absenden → `SearchEntries`/`OnSearchKeyDown` verdrahtet, gleicher korrigierter Request-Pfad mit `search`-Parameter → unauffällig
- Quellenübergreifende Namenssuche in `MediaSearchSelector.razor` (z. B. beim Zuordnen zu Playlists) → nutzt `RequestItemsAsync` → denselben korrigierten URL-Builder → unauffällig
- Startseite aufrufen → Hero-Hintergrund lädt jetzt über relative CSS-URL `api/pictures/hero-background`, die gegen `<base href>` inklusive PathBase auflöst (`App.razor:9`); Seitenstruktur, Texte und Bedienelemente unverändert → unauffällig
- Video abspielen → `continueWatching.attach` wird in `VideoPlayer.razor:210` mit korrekter neuer Signatur aufgerufen (einziger Aufrufer, Parameterreihenfolge `videoEl, MediaType, MediaId, AuthToken, playlistId` passt zur neuen JS-Signatur); Fortschritts-Posts gehen relativ an `api/continue-watching/progress` und landen unter PathBase nicht mehr im Leeren; Fortschrittsbalken (`player-progress-rail`) unverändert → unauffällig
- Backup-Upload abschließen → Redirect auf `admin/backups?backupStatus=...`/`backupError=...` relativ gegen `<base href>`, landet unter PathBase wieder auf der Backups-Seite mit Statusmeldung statt auf einer 404-Seite → unauffällig

Anmerkung außerhalb der Befundspflicht: Die in der Anforderung dokumentierte Fehlerasymmetrie (initiales Laden fängt Fehler still ab, Genre-Auswahl propagiert) wurde bewusst nicht verändert — die Anforderung schließt sie explizit aus dem Scope aus. Nach dem Fix tritt der Fehlerfall im Normalbetrieb nicht mehr auf.

## Geprüfte Dateien

Liste aller geprüften UI-Dateien:

- `VideoWebPlayer/Components/Pages/Home/Home.razor` (Hero-CSS-URL relativ; ungenutzte `HttpClient`-Injection entfernt)
- `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor` (JS-Interop-Aufruf `continueWatching.attach` an neue Signatur angepasst)
- `VideoWebPlayer/wwwroot/js/continueWatching.js` (`baseUrl`-Parameter entfernt, Fetch-URL fest relativ)
- `VideoWebPlayer/wwwroot/js/backupUpload.js` (Abschluss-Redirects relativ)
- `VideoWebPlayer.Client/VideoWebPlayerClient.cs` (`RequestItemsCoreAsync`: `api/items` statt `/api/items`)
- `VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs` (`SendRequestAsync`: `TrimStart('/')`-Normalisierung im gemeinsamen Sendepfad)

Kontextdateien (nicht geändert, für die Interaktionsprüfung herangezogen):

- `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor` (Genre-Buttons, Suchfeld, Ergebnisliste — Bedienelemente, die die geprüften Interaktionen auslösen)
- `VideoWebPlayer/Components/Playlists/MediaSearchSelector.razor` (quellenübergreifende Suche)
- `VideoWebPlayer/Components/Pages/Admin/Backups.razor` (Aufrufer von `backupUpload.start`)
- `VideoWebPlayer/Components/App.razor` (`<base href>` trägt die PathBase)
