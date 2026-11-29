# Logik: betroffene Klassen und Komponenten

## `VideoWebPlayerClient` (partial, 5 Dateien)

Dateien: `VideoWebPlayer.Client/VideoWebPlayerClient.cs` (985 Zeilen),
`VideoWebPlayer.Client/VideoWebPlayerClient.Playlists.cs` (194),
`VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs` (256),
`VideoWebPlayer.Client/VideoWebPlayerClient.ProgramGuide.cs`,
`VideoWebPlayer.Client/VideoWebPlayerClient.SeasonalGenres.cs`

Fassade über die Server-API; implementiert `IPlaylistApiClient` und `IProgramGuideApiClient`.
Basisklassen-Hierarchie: `InternalVideoWebPlayerClient : VideoWebPlayerClient`
(serverseitig, `VideoWebPlayer/Services/Authentication/InternalVideoWebPlayerClient.cs`).

### HTTP-Infrastruktur (Sendepfad)

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `SendRequestAsync(HttpMethod, string endPoint, HttpContent?, CancellationToken)` | private | Baut `HttpRequestMessage(method, endPoint)`, setzt Device-Token-Header, ruft `httpClient.SendAsync`. **Gemeinsame Stelle aller Requests.** (`VideoWebPlayerClient.Pairing.cs:108-114`) |
| `SendWithReauthorizationAsync(string, Func<Task<HttpResponseMessage>>, bool)` | private | Führt Request aus; bei 401 einmalige Erneuerung via `HandleUnauthorized(long)` und Wiederholung. (`VideoWebPlayerClient.cs:93-124`) |
| `SendAndDeserializeAsync<T>(string, string, Func<Task<HttpResponseMessage>>, bool, bool)` | private | `SendWithReauthorizationAsync` + Fehlerbehandlung + JSON-Deserialisierung. (`VideoWebPlayerClient.cs:131-150`) |
| `HttpGetAsync<T>(string endPoint)` / `(string, CancellationToken)` | protected virtual | GET + Deserialisierung; XML-Doc: „The relative API endpoint". (`VideoWebPlayerClient.cs:158-173`) |
| `HttpPostAsync<T>` / `HttpPostAsync` | protected virtual | POST + Deserialisierung/ohne Body. (`:184-187`, `:244-258`) |
| `HttpPutAsync<T>` / `HttpPutAsync` | protected virtual | PUT. (`:197-222`) |
| `HttpPatchAsync<T>` | protected virtual | PATCH. (`:232-235`) |
| `HttpDeleteAsync<T>` / `HttpDeleteAsync` | protected virtual | DELETE. (`:266-289`) |
| `PostForOptionalPlaylistNavigationResultAsync(string)` | protected virtual | POST mit 204→`null` (Playlists.cs:157-162) |

### Betroffene Methoden (Endpunkt `/api/items`)

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `RequestItemsCoreAsync(long?, int, int, string?, long, CancellationToken, bool)` | private | **Baut als einzige Stelle des Clients die Endpunkt-URL mit führendem Slash** `$"/api/items?page={page}&size={size}"` und hängt `mediaSourceId`, `search`, `genreId`, `includeIndividualMediaTypes` an. (`VideoWebPlayerClient.cs:696-708`) |
| `RequestSourceItems(long, int, int, string, long)` | public | Ruft `RequestItemsCoreAsync` mit `includeIndividualMediaTypes: false`; Quellen-Browsing mit Genre-Filter. Aufgerufen von `MediaSourceDetailsViewModel.LoadNextPageAsync`. (`:719-720`) |
| `RequestItemsAsync(string?, int, int, CancellationToken)` | public | Ruft `RequestItemsCoreAsync` mit `includeIndividualMediaTypes: true`; quellenübergreifende Suche. Aufgerufen von `MediaSearchSelector.razor:113`. (`:784-785`) |

### Übrige URL-bildende Methoden (alle relativ, nicht betroffen)

`AuthenticateAsync` (`api/auth/login`), `HealthCheckAsync` (`api/health`),
`RequestSourcesAsync` (`api/Sources`), `RequestSourceAsync` (`api/Sources/{id}`),
`RequestSourceGenresAsync` (`api/SourceGenres/{id}`), `RequestActorsAsync`/`RequestActorAsync`/
`RequestActorsByMovieAsync`/`RequestActorsByEpisodeAsync`/`RequestActorFiltersAsync`
(`api/Actors...`), `RequestRecentEntriesAsync` (`api/items/recent`),
`RequestContinueWatchingAsync`/`GetContinueWatchingAsync` (`api/continue-watching`),
`HideContinueWatchingAsync`/`SkipContinueWatchingAsync` (`api/continue-watching/hide|skip`),
`SendPlaybackProgressCoreAsync` (`api/continue-watching/progress`, relativ — serverseitiger Pfad,
kein Gegenstück zum betroffenen JS-Pfad Fundstelle 3),
`RequestFavoritesAsync`/`ToggleFavorite`/`RemoveFavoriteAsync` (`api/favorites...`),
`RequestUnlockedUserIdsAsync`/`SetUnlockedUsersAsync`/`RequestAllUsersAsync`
(`api/UnlockedMedia/...`), `RequestMovieCollectionAsync`/`RequestMovieAsync`/`RequestTVShowAsync`/
`RequestTVShowEpisodeAsync` (`api/items/{type}/{id}`), `RequestGenreOptionsAsync`
(`api/items/genres`), `SaveMetadataAsync` (`api/items/metadata`), `GetPictureAsync`
(`api/pictures/{id}`), `GetSourcePictureAsync` (`api/sourceicons/{id}`), `DeleteSourceAsync`
(`api/admin/sources/{id}`), alle ~28 Playlist-Endpunkte (`api/playlists/...`),
`PairingExchangeAsync`/`PairingBootstrapAsync` (`api/pairing/...`), `RefreshAsync`
(`api/auth/refresh`), `LogoutAsync` (`api/auth/logout`),
`RequestProgramGuideNowAsync`/`RequestProgramGuideUpcomingAsync` (`api/program-guide/...`),
`RequestSeasonalGenresAsync` (`api/home/seasonal-genres`).

## `InternalVideoWebPlayerClient`

Datei: `VideoWebPlayer/Services/Authentication/InternalVideoWebPlayerClient.cs`

Serverseitige Ableitung; überschreibt alle `Http*Async`-Helfer, um vor jedem Request
`EnsureImpersonatedAsync()` aufzurufen (Impersonation des aktuellen HTTP-Benutzers als Bearer-Token).
Ändert nichts an der URL-Auflösung — der Endpunkt-String wird unverändert an die Basisklassen-Helfer
durchgereicht.

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `EnsureAuthorizationTokenAsync(ClaimsPrincipal?, CancellationToken)` | public override | Stößt `ImpersonateAsync` an, wenn noch kein Token gesetzt |
| `HttpGetAsync<T>` (beide Überladungen), `HttpPostAsync`, `HttpPutAsync`, `HttpPatchAsync`, `HttpDeleteAsync`, `PostForOptionalPlaylistNavigationResultAsync` | protected override | `EnsureImpersonatedAsync()` + Basisklassen-Aufruf |
| `ImpersonateAsync(ClaimsPrincipal, CancellationToken)` | private | Benutzer auflösen, JWT erzeugen, `SetAuthorizationToken` |

## `MediaSourceDetailsViewModel`

Datei: `VideoWebPlayer/ViewModels/MediaSourceDetailsViewModel.cs` (`internal sealed`,
scoped registriert in `ServiceCollectionExtensions.cs:348`)

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---------|-------------|------------------|
| `InitializeAsync(long sourceId)` | public | Lädt Quelle (`RequestSourceAsync`) + Genres (`RequestSourceGenresAsync`), Versions-Guard `_stateVersion` |
| `LoadNextPageAsync(long sourceId)` | public | Ruft `_client.RequestSourceItems(sourceId, page, PageSize=30, SearchText, SelectedGenreId ?? 0)`; propagiert `HttpRequestException` ungefangen (`:87-124`) |
| `ResetEntries()` / `SetGenre(long?)` | public | Setzt Paging/Genre zurück |
| `ResetSourceState` / `ResetEntryState` | private | Zustands-Reset |

## `MediaSourceDetails.razor`

Datei: `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor`
(`@page "/mediasource/{Id:long}"`, `@rendermode InteractiveServer`)

| Methode | Kurzbeschreibung |
|---------|------------------|
| `OnParametersSetAsync` | `Vm.InitializeAsync(Id)` (`:75-84`) |
| `OnAfterRenderAsync(bool)` | Initiales `LoadNextPageAsync` + `observeBottom`-Observer; **`catch (Exception)` auf Zeilen 114-117 mit nur `Console.WriteLine`** → initialer Fehler bleibt still (leere Liste) (`:86-122`) |
| `OnBottomVisible` (`[JSInvokable]`) | Infinite-Scroll-Nachladen (`:47-51`) |
| `SearchEntries` / `OnSearchKeyDown` / `OnGenreSelected` | Neu-Laden mit Suche/Genre; **Exception propagiert unbehandelt** → „unhandled error"-Fehlerbildschirm (`:144-167`) |
| `GetPosterUrl(MediaEntryDto)` | `api/pictures/{id}?access_token=...` relativ (`:130-133`) |
| `OnMovieSelected` | `Navigation.NavigateTo(movie.Url)` relativ (`:135-142`) |

Fehlerasymmetrie verifiziert: initialer Lauf wird verschluckt (leere Liste), Genre-/Such-Aktion
propagiert → unterschiedliche Sichtbarkeit desselben Fehlers.

## `MediaSearchSelector.razor`

Datei: `VideoWebPlayer/Components/Playlists/MediaSearchSelector.razor`

- Zeile 113: `Client.RequestItemsAsync(searchTerm, 0, PageSize, cancellationToken)` — Debounce-Suche;
  Exception wird in `catch (Exception ex)` geloggt (`Logger.LogWarning`, `:119-123`) und als
  eigener Fehlerzustand `.media-search-error` angezeigt.

## `Home.razor`

Datei: `VideoWebPlayer/Components/Pages/Home/Home.razor` (`@page "/"`)

- Zeile 46: `heroBackgroundStyle = $"--home-hero-image: url('/api/pictures/hero-background?access_token={Client.AuthorizationToken}');"` — pfad-absolute CSS-URL, verliert browserseitig die PathBase (Fundstelle 2). Eingesetzt in `style="@heroBackgroundStyle"` der `home-hero`-Sektion (Zeile 59).
- Nebenbefund: `@inject HttpClient Http` (Zeile 6) wird nirgends verwendet (tote Injection).

## `VideoPlayer.razor` + `continueWatching.js`

- `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor:210`:
  `JS.InvokeVoidAsync("continueWatching.attach", _videoRef, MediaType, MediaId, "", AuthToken ?? "", currentPlaylistId)`
  — leeres `baseUrl`-Argument → JS baut pfad-absoluten Fetch (Fundstelle 3).
- `VideoWebPlayer/wwwroot/js/continueWatching.js:11`:
  `fetch(`${baseUrl}/api/continue-watching/progress`, ...)`; Fehler per `.catch(() => {})` (Zeile 21)
  still — Fortschritt geht unter PathBase unbemerkt verloren.

## `backupUpload.js`

Datei: `VideoWebPlayer/wwwroot/js/backupUpload.js` (eingebunden via `App.razor:20`)

- `UPLOAD_URL`/`CHUNK_URL` relativ (`admin/backups/api/upload[/chunk]`, Zeilen 3-4).
- `window.location.assign(`/admin/backups?backupStatus=...`/`?backupError=...`)`
  (Zeilen 87, 94) — pfad-absolute Redirects (Fundstelle 4).

## PathBase-Infrastruktur (unverändert zu nutzen)

| Stelle | Mechanik |
|--------|----------|
| `WebApplicationExtensions.cs:47-51` | `app.UsePathBase(app.Configuration["PathBase"])` früh in der Pipeline |
| `ServiceCollectionExtensions.cs:186-219` | Scoped `HttpClient.BaseAddress` = `NavigationManager.BaseUri` / `{Scheme}://{Host}{PathBase}/` / `App:BaseUrl`-Fallback |
| `App.razor:9` | `<base href="{PathBase}/">` — Browser-Auflösungsanker für relative URLs |
| `docs/INSTALL_Server.md:433-473` | Variante B2: nginx `location /videoplayer/` + `PathBase`-Konfiguration |
