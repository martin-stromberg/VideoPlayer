# Tasks: PathBase-sichere API-URLs — Abruf der Quelleninhalte unter Reverse-Proxy-Unterpfad

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Logik | `RequestItemsCoreAsync` (`VideoWebPlayerClient.cs:698`): führenden Slash des `api/items`-Endpunkts entfernen | Offen | — |
| 2 | Logik | `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`): `endPoint.TrimStart('/')`-Normalisierung + XML-Doc-Ergänzung | Offen | — |
| 3 | UI | `Home.razor:46`: Hero-CSS-URL relativ (`url('api/pictures/hero-background?...')`) — eigener Commit | Offen | — |
| 4 | UI | `Home.razor:6`: ungenutzte `@inject HttpClient Http` entfernen — eigener Commit (Nebenbefund) | Offen | — |
| 5 | Logik (JS) | `continueWatching.js:11`: Fetch-URL relativ (`` `${baseUrl}api/continue-watching/progress` ``) + Kommentar zur `baseUrl`-Trailing-Slash-Konvention — eigener Commit | Offen | — |
| 6 | Logik (JS) | `backupUpload.js:87,94`: `location.assign`-Redirects relativ (`admin/backups?...`) — eigener Commit | Offen | — |
| 7 | Tests | Testdouble `RequestUriRecordingHandler` (`HttpMessageHandler`, zeichnet `request.RequestUri` auf, antwortet JSON `[]`) anlegen | Offen | — |
| 8 | Tests | Testdouble `EndpointProbeClient` (`VideoWebPlayerClient`-Ableitung, exponiert `HttpGetAsync<T>`) anlegen | Offen | — |
| 9 | Tests | `VideoWebPlayerClientTests_RequestUriResolution`: `RequestSourceItems` + `RequestItemsAsync` gegen `BaseAddress` `http://localhost/videoplayer/` — erwartete URI `/videoplayer/api/items` | Offen | — |
| 10 | Tests | `VideoWebPlayerClientTests_RequestUriResolution`: pfad-absoluter Endpunkt via `EndpointProbeClient` wird normalisiert (`/videoplayer/api/items`) | Offen | — |
| 11 | Tests | `PathBaseUrlConventionTests`: Quelltext-Scan der Client-`.cs`-, Components-`.razor`- und `wwwroot`-`.js`/`.html`-Dateien auf pfad-absolute App-URL-Muster (Vendor `hls.min.js` ausgenommen) | Offen | — |
| 12 | Tests | `MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl` anpassen (`StartsWith("api/items")` statt `Contains("/api/items")`, plus Negativ-Assertion `!StartsWith("/")`) | Offen | — |
| 13 | E2E-Tests | `VideoWebPlayerClientTests_PathBase` (`[OsInterface]`): `PairingWebApplicationFactory` mit `PathBase=/videoplayer` + Proxy-Simulations-Middleware (404 ohne Präfix); Request erreicht API innerhalb der PathBase | Offen | — |
| 14 | Dokumentation | `docs/RELEASE_NOTES.md`: Bugfix-Eintrag (Issue #389, Unterpfad-/Reverse-Proxy-Betrieb) | Offen | — |
| 15 | Abschluss | Fundstellensuche gegen finalen Stand wiederholen; `dotnet build VideoPlayer.sln` Debug + Release; volle Suite `dotnet test VideoWebPlayer.Tests` grün | Offen | — |
