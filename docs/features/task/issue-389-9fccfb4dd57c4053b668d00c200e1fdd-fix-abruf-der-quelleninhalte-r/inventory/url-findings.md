# Systematische Fundstellensuche: pfad-absolute URLs (PathBase-Verlust)

Verzeichnisweite Suche über `VideoWebPlayer/` und `VideoWebPlayer.Client/` nach URL-Bildungen mit
führendem Slash bzw. gegen Origin auflösenden URLs. Geprüfte Muster: `"/api/`, `url('/`,
`url("/`, `src="/`, `src='/`, `href="/`, `action="/`, `fetch('/`, `fetch("/`, `window.location`,
`location.assign`, `NavigateTo("/`, `"/api|admin|hubs|images|js|update-progress`, `${baseUrl}/`
(JS-Template-URLs), `new WebSocket`/`EventSource`/`xhr.open`, SignalR-Hub-Verbindungen
(`MapHub`, `HubConnectionBuilder`, `WithUrl`).

## Betroffene Fundstellen (pfad-absolut, verlieren die PathBase)

| # | Stelle | Zeile | URL-Bildung | Wirkung unter PathBase |
|---|--------|-------|-------------|------------------------|
| 1 | `VideoWebPlayer.Client/VideoWebPlayerClient.cs` | 698 | `$"/api/items?page={page}&size={size}"` (plus dynamisch angehängte Parameter, Zeilen 699-706) | `HttpClient.SendAsync` löst pfad-absolut gegen `BaseAddress` auf und ersetzt den kompletten Basispfad → `{origin}/api/items` statt `{origin}/{pathbase}/api/items` → 404 hinter dem Proxy. **Einziger pfad-absoluter Endpunkt des gesamten Client-Projekts.** |
| 2 | `VideoWebPlayer/Components/Pages/Home/Home.razor` | 46 | `--home-hero-image: url('/api/pictures/hero-background?access_token={...}')` | Browser löst die pfad-absolute CSS-URL gegen Origin auf, `<base href>` (mit PathBase) greift nicht → Hero-Hintergrundbild 404. |
| 3 | `VideoWebPlayer/wwwroot/js/continueWatching.js` | 11 | ``fetch(`${baseUrl}/api/continue-watching/progress`, ...)`` | Wird aus `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor:210` mit `baseUrl = ""` aufgerufen → `fetch("/api/continue-watching/progress")` → 404 unter PathBase. Fehler wird per `.catch(() => {})` (Zeile 21) still verschluckt — Wiedergabe-Fortschritt geht unbemerkt verloren. **Neubefund, in `requirement.md` nicht genannt.** |
| 4 | `VideoWebPlayer/wwwroot/js/backupUpload.js` | 87, 94 | ``window.location.assign(`/admin/backups?backupStatus=...`)`` bzw. `?backupError=...` | Pfad-absoluter Redirect nach erfolgreichem bzw. fehlgeschlagenem Backup-Upload → landet außerhalb der PathBase → 404/Proxy-Fehlerseite. **Neubefund, in `requirement.md` nicht genannt.** |

### Aufrufpfade der betroffenen Stellen

- Fundstelle 1: `RequestSourceItems` (`VideoWebPlayerClient.cs:719-720`, aufgerufen aus
  `MediaSourceDetailsViewModel.LoadNextPageAsync` Zeile 100) und `RequestItemsAsync`
  (`VideoWebPlayerClient.cs:784-785`, aufgerufen aus `MediaSearchSelector.razor:113`)
  → beide laufen über `HttpGetAsync<List<MediaEntryDto>>(url, ct)` → `SendAndDeserializeAsync`
  → `SendWithReauthorizationAsync` → `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`)
  → `new HttpRequestMessage(method, endPoint)` → `httpClient.SendAsync`.
- Fundstelle 3: `VideoPlayer.razor:210` `JS.InvokeVoidAsync("continueWatching.attach", _videoRef,
  MediaType, MediaId, "", AuthToken ?? "", currentPlaylistId)` — viertes Argument ist `baseUrl`.
- Fundstelle 4: `backupUpload.js` wird in `App.razor:20` eingebunden; die `location.assign`-Aufrufe
  folgen dem Upload-Erfolg/-Fehler (`UPLOAD_URL`-Workflow, siehe Zeilen 80-95).

## Geprüft und nicht betroffen

### Client-Bibliothek (`VideoWebPlayer.Client/`)

- Alle übrigen Endpunkt-Strings in `VideoWebPlayerClient.cs` (Regionen Authentication, HealthCheck,
  Sources, Actors, Recent Entries, Continue Watching, Favorites, Media Entries), in
  `VideoWebPlayerClient.Playlists.cs` (~28 Endpunkte `api/playlists/...`), in
  `VideoWebPlayerClient.Pairing.cs` (`api/pairing/exchange`, `api/pairing/bootstrap`,
  `api/auth/refresh`, `api/auth/logout`), `VideoWebPlayerClient.ProgramGuide.cs`
  (`api/program-guide/...`) und `VideoWebPlayerClient.SeasonalGenres.cs`
  (`api/home/seasonal-genres`) sind relativ (ohne führenden Slash).
- Sendepfad: `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`) ist die gemeinsame
  Stelle aller Requests (`new HttpRequestMessage(method, endPoint)` + `httpClient.SendAsync`);
  XML-Docs der `Http*Async`-Helfer beschreiben `endPoint` als „relative API endpoint".

### Razor-Komponenten (`VideoWebPlayer/Components/`)

- Sämtliche `api/`-URLs in `src=`-/`style`-/`href`-Kontexten relativ:
  `NavMenu.razor:204`, `MediaSourceAdmin.razor:173`, `MediaSourceAdminDetails.razor:261`
  (`api/sourceicons/...`), `MediaSourceDetails.razor:132` (`api/pictures/...`),
  `MovieCollectionDetails.razor:321-405` (`api/pictures/...`, `api/items/movie/{id}/stream`,
  `api/items/movie/{id}/download`), `TVShowDetails.razor:379` (`nav.ToAbsoluteUri($"api/pictures/")`,
  absolut inkl. PathBase), `:389` (`api/episodes/.../background-image`), `:702-734`
  (`api/pictures/...`, `api/items/tvshowepisode/{id}/stream|download`),
  `PlaylistDetail.razor:360`, `PlaylistTile.razor:83` (`api/playlists/{id}/cover`),
  `ContinueWatchingList.razor:59`, `FavoritesList.razor:56-99`, `RecentEntriesList.razor:58-106`,
  `SeasonalGenreList.razor:80` (`api/pictures/...`), `VideoPlayer.razor:412`
  (`api/items/{type}/{id}/stream`), `LiveTv.razor:252` (`api/live-stream/live.m3u8`),
  `MediaPictureUrlResolver.cs` (`api/pictures/{id}` bzw. `images/placeholder.png`).
- Form-Actions und Links relativ: `Backups.razor:88` (`action="admin/backups/api/create"`),
  `Backups.razor:181` (`href="admin/backups/api/download/..."`), `Updates.razor:116`
  (`action="admin/updates/api/check"`).
- `NavigateTo`-Aufrufe relativ (`MediaSourceDetails.razor:141`, `PlaylistDetail.razor:433+`,
  `MediaSourceAdmin*.razor`, `Updates.razor:360` `update-progress.html`,
  `ActorDetails.razor:57`, `MediaSourceExplorer.razor:214,229`).
- `onerror="this.src='images/placeholder.png'"`-Fallbacks relativ (u. a.
  `MediaSourceDetails.razor:253`, `MediaBox.razor:81`).
- `@page "/..."`-Direktiven sind Routen-Templates, keine URLs — nicht betroffen.
- `<base href>` in `App.razor:9`: `@((HttpContext?.Request.PathBase.Value ?? string.Empty) + "/")`
  — enthält die PathBase bereits; alle relativen Ressourcen lösen korrekt auf.

### JavaScript/HTML (`VideoWebPlayer/wwwroot/`)

- `backupUpload.js`: `CHUNK_URL`/`UPLOAD_URL` relativ (`admin/backups/api/upload[/chunk]`);
  `xhr.open('POST', CHUNK_URL)` und `fetch(`${UPLOAD_URL}/...`)` relativ — nicht betroffen;
  betroffen sind dort nur die beiden `location.assign`-Redirects (s. o., Fundstelle 4).
- `continueWatching.js`: nur der `baseUrl`-vorangestellte `fetch` (Fundstelle 3).
- `liveTv.js`, `layoutNavigation.js`, `statusTicker.js`, `mediaContextMenu.js`,
  `playlistDragDrop.js`, `scroll.js`, `downloads.js`: keine eigenen URL-Bildungen
  (`liveTv.js` erhält `streamUrl`/`hlsScriptUrl` als Parameter aus `LiveTv.razor` — beide relativ).
- `update-progress.html`: `INSTALL_URL = 'api/updates/install'`, `HOME_URL = './'` relativ;
  `location.replace(HOME_URL)` relativ.
- `hls.min.js` (Vendor): keine anwendungsseitigen URLs.

### Server (`VideoWebPlayer/`)

- Redirects PathBase-sicher: `BackupsController.cs:69`, `UpdatesController.cs:135,141`
  (`{Request.PathBase}/admin/...`), `FirstUserRedirectMiddleware.cs:90-91`
  (`{request.PathBase}/Account/Register`), `IdentityComponentsEndpointRouteBuilderExtensions.cs:36,117`
  (`UriHelper.BuildRelative(context.Request.PathBase, ...)`), `LocalRedirect("~/...")`
  (`~` löst gegen PathBase auf).
- Serverseitig in DTOs gebaute URLs relativ: `ItemsController.cs:265-394`
  (`Url = $"moviecollection/{id}"`, `$"tvshow/{id}"`, `$"movie/{id}"`, `$"tvshow/season/{id}"`,
  `$"tvshow/episode/{id}"`), `ActorsController.cs` (`PictureUrl = $"api/pictures/{id}"`,
  `LinkUrl = $"moviecollection/..."`, `$"tvshow/{id}"`), `SourceGenresController.cs:191`
  (`IconUrl = $"images/genres/{key}{ext}"`) — lösen clientseitig gegen `<base href>` auf.
- `InternalMediaStreamTokenService.cs:27` (`StreamRoutePrefix = "/api/internal/media-stream/"`):
  baut Loopback-URIs für den ffprobe-Eigenaufruf direkt gegen Kestrel (`http://127.0.0.1:{port}/...`),
  läuft nicht über den Proxy; Requests ohne PathBase-Präfix matchen das Routing unverändert —
  nicht betroffen.
- Middleware-`StartsWithSegments`-Checks (`FirstUserRedirectMiddleware.cs:75-80`,
  `RestoreInProgressMiddleware.cs:50-62`, JWT `OnMessageReceived` in
  `ServiceCollectionExtensions.cs:116`) prüfen `Request.Path` — nach `UsePathBase` bereits
  um die PathBase bereinigt — nicht betroffen.
- `MapHub<MediaUpdateHub>("/hubs/mediaupdate")` (`WebApplicationExtensions.cs:130`) steht hinter
  `app.UsePathBase(pathBase)` (`WebApplicationExtensions.cs:50`); kein anwendungsinterner Client
  baut eine Hub-Verbindung mit pfad-absoluter URL (kein `HubConnectionBuilder`/`signalR`-Client
  in `wwwroot` oder `VideoWebPlayer.Client` gefunden) — nicht betroffen.
- `Discovery:PublicBaseUrl`/`PairingUrlBuilder`/`DiscoveryBaseUrlResolver` erzeugen absolute
  URLs aus Betreiber-Konfiguration (inkl. Pfad bei Unterpfad-Betrieb, dokumentiert in
  `docs/INSTALL_Server.md`) — nicht betroffen.

### PathBase-Infrastruktur (Kontext, unverändert)

- `WebApplicationExtensions.UseVideoWebPlayer` (`WebApplicationExtensions.cs:47-51`): liest
  Konfigurationsschlüssel `PathBase` und ruft `app.UsePathBase(pathBase)` als eine der ersten
  Middlewares auf.
- Scoped `HttpClient` (`ServiceCollectionExtensions.cs:186-219`): `BaseAddress` =
  `NavigationManager.BaseUri` (Blazor-Circuit, enthält PathBase) bzw.
  `{req.Scheme}://{req.Host}{req.PathBase}/` (HTTP-Request) bzw. `App:BaseUrl` (Fallback).
- `<base href>` (`App.razor:9`): enthält die PathBase.
- Dokumentation: `docs/INSTALL_Server.md`, Abschnitt „Routing-Variante B2 — Unterpfad via
  `PathBase`" (Zeilen 433-473); nginx-`location /videoplayer/` mit URI-losem `proxy_pass`.
