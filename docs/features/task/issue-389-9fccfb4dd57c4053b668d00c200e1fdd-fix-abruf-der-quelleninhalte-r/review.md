# Plan-Review

## Ergebnis

**Status:** Vollständig umgesetzt

## Umgesetzte Planelemente

### Produktivcode-Änderungen (gegen `staging` verifiziert, Commits `31f5a87`–`32568f1`)

- [x] Methode `RequestItemsCoreAsync` in `VideoWebPlayerClient` — Endpunkt-String ohne führenden Slash: `$"api/items?page={page}&size={size}"`, angehängte Parameter unverändert (`VideoWebPlayer.Client/VideoWebPlayerClient.cs:694-708`)
- [x] Methode `SendRequestAsync` in `VideoWebPlayerClient` (partial, `VideoWebPlayerClient.Pairing.cs:112-116`) — Normalisierung `endPoint.TrimStart('/')` vor dem Bau der `HttpRequestMessage`; XML-Doc um den Satz ergänzt, dass ein führender Slash toleriert und entfernt wird
- [x] `Home.razor` Hero-CSS-URL relativ: `url('api/pictures/hero-background?...')` (Zeile 45, eigener Commit `5856dc5`)
- [x] `Home.razor` ungenutzte `@inject HttpClient Http` entfernt (eigener Commit `1400b1d`, Nebenbefund)
- [x] `continueWatching.js` Fetch-URL relativ: `` `${baseUrl}api/continue-watching/progress` `` inkl. Kommentar zur `baseUrl`-Trailing-Slash-Konvention (Zeilen 11-14, eigener Commit `c9dc973`); `VideoPlayer.razor:210` unverändert (`baseUrl = ""`)
- [x] `backupUpload.js` beide `location.assign`-Aufrufe relativ (`admin/backups?backupStatus|backupError=...`, Zeilen 87/94, eigener Commit `1fdfc31`)

### Neue Test-Hilfsklassen und -klassen

- [x] `RequestUriRecordingHandler` (`HttpMessageHandler`, zeichnet `request.RequestUri` auf, antwortet mit JSON `[]` bzw. per Delegate) — als private Nested Class in `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_RequestUriResolution.cs`
- [x] `EndpointProbeClient` (`VideoWebPlayerClient`-Ableitung, exponiert `HttpGetAsync<T>` public) — in derselben Datei
- [x] `VideoWebPlayerClientTests_RequestUriResolution` (deterministische Lane) mit den drei geplanten Tests: `RequestSourceItems_ResolvesWithinBaseAddressPath`, `RequestItemsAsync_ResolvesWithinBaseAddressPath`, `PathAbsoluteEndpoint_IsNormalizedToRelative` — alle gegen `BaseAddress http://localhost/videoplayer/` mit erwartetem `AbsolutePath == "/videoplayer/api/items"`; verifiziert grün (4 Tests inkl. Konventionstest, 0 Fehler)
- [x] `PathBaseUrlConventionTests` (`VideoWebPlayer.Tests/PathBaseUrlConventionTests.cs`) — `NoPathAbsoluteAppUrls_InClientUiAndJs` scannt `VideoWebPlayer.Client/**/*.cs`, `VideoWebPlayer/Components/**/*.razor` und `VideoWebPlayer/wwwroot/**/*.{js,html}` auf die geplanten Muster; `hls.min.js` per `ExcludedFiles` ausgenommen; `FindRepositoryRoot`-Muster wie `PlaylistUiUmlautTests`; verifiziert grün
- [x] `VideoWebPlayerClientTests_PathBase` (`[OsInterface]`, `VideoWebPlayer.Tests/ClientLibrary/`) — `RequestItems_UnderSimulatedProxyPathBase_ReachesApi`: `PairingWebApplicationFactory` + `PathBaseProxySimulationFilter` (`IStartupFilter`), der Requests ohne `/videoplayer`-Präfix mit 404 ablehnt (Proxy-Simulation) und `UsePathBase` aufruft; Client mit `BaseAddress` inkl. `/videoplayer/` + `RecordingHttpHandler`; Assert `RequestUri.AbsolutePath == "/videoplayer/api/items"` plus `Assert.All` über sämtliche Requests innerhalb der PathBase; verifiziert grün (1 Test, 4 s)

### Angepasster bestehender Test

- [x] `MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl` — Assertion auf `u.StartsWith("api/items") && !u.StartsWith("/") && u.Contains("search=Breaking")` umgestellt (im Kern-Fix-Commit `31f5a87`)

### Dokumentation

- [x] `docs/RELEASE_NOTES.md` — Bugfix-Eintrag zu Issue #389 (Unterpfad-/Reverse-Proxy-Betrieb), englisch und deutsch (Commit `32568f1`)

### Commit-Hygiene

- [x] Kern-Fix-Commit `31f5a87` enthält `Closes #389`; Nebenbefund-Fixes in eigenen Commits (`5856dc5`, `1400b1d`, `c9dc973`, `1fdfc31`)

## Offene Aufgaben

Keine — alle 15 Tasks als `Erledigt` in der Tasks-Datei markiert.

## Hinweise

- **Abweichung mit Plan-Abdeckung:** Die Proxy-Simulations-Middleware wurde nicht über `builder.Configure` + `UseSetting("PathBase")` registriert, sondern als `IStartupFilter` (`PathBaseProxySimulationFilter`). Das ist exakt die in `plan.md` Offener Punkt 1 dokumentierte Alternative (a) — der XML-Doc im Test begründet, warum `builder.Configure`/`UseSetting` die Pipeline-Reihenfolge nicht zuverlässig steuern können. Kein Plan-Verstoß.
- **`RequestUriRecordingHandler`/`EndpointProbeClient`** liegen als private Nested Classes in der Testdatei statt als eigenständige Dateien — plan.md ließ für `EndpointProbeClient` explizit „in derselben Datei" zu; für `RequestUriRecordingHandler` ist die Platzierung in `ClientLibrary/` eingehalten (als Nested Class). Funktional gleichwertig.
- **Testlauf-Nachweis:** Die 5 neuen Tests wurden in diesem Review eigenständig ausgeführt: `VideoWebPlayerClientTests_RequestUriResolution` (3) + `PathBaseUrlConventionTests` (1) = 4/4 grün, `VideoWebPlayerClientTests_PathBase` = 1/1 grün (4 s). Der volle Suite-Lauf (Debug+Release-Build + 2985 Tests) ist Lifecycle-Schritt 10 in `todo.md` — Build-Artefakte datieren nach dem letzten Commit; ein post-Implementierungs-TRX liegt im Feature-Verzeichnis nicht vor (nur Inventory-Baselines).
- **Fundstellensuche gegen finalen Stand erneut ausgeführt (in diesem Review):** Die Suchmuster aus `requirement.md`/Plan (`"/api/`, `'/api/`, `url('/`, `src="/`, `href="/`, `action="/`, `fetch('/`, `location.assign('/`, `["'`\`]/admin/`, `xhr.open('POST', '/`) liefern 0 Treffer in den drei Scan-Bereichen — Endzustand sauber, dauerhaft durch `PathBaseUrlConventionTests` abgesichert.
- **Bekannte Scan-Grenze (vom Plan einkalkuliert):** `${baseUrl}/api/`-Joins (`continueWatching.js`-Muster) sind textuell nicht von legitimen `${const}/`-Joins unterscheidbar und werden vom Konventionstest nicht erfasst — Absicherung dort über die URI-Auflösungstests und Code-Konvention, wie geplant.
- **Nicht angefasst (plan-konforme Ausschlüsse):** `ServiceCollectionExtensions.cs` BaseAddress-Aufbau, `UsePathBase`-Mechanismus, serverseitige DTO-URLs, Fehlerasymmetrie in `MediaSourceDetails.razor`, `docs/INSTALL_Server.md` — alle im Diff unverändert.
