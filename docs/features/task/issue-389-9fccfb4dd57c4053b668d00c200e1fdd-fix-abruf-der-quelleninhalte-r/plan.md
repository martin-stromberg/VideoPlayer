# Umsetzungsplan: PathBase-sichere API-URLs — Abruf der Quelleninhalte unter Reverse-Proxy-Unterpfad

GitHub-Issue: martin-stromberg/VideoPlayer#389 (Bugfix, Version 1.17.0 betroffen).

## Übersicht

Vier verifizierte Fundstellen derselben Fehlerklasse — pfad-absolute URLs, die unter
`UsePathBase`-Betrieb (Reverse-Proxy-Unterpfad, z. B. `http://server/videoplayer/`) das
Unterpfad-Präfix verlieren — werden relativ bzw. normalisiert: `VideoWebPlayerClient.cs:698`
(gemeldeter Bug, leere Quellen-Übersicht), `Home.razor:46` (Hero-CSS-URL),
`continueWatching.js:11` (Fortschritts-Post), `backupUpload.js:87,94` (Upload-Redirects).
Zusätzlich erhält der gemeinsame Sendepfad `SendRequestAsync` eine defensive Normalisierung,
und die Fehlerklasse wird durch einen deterministischen URI-Auflösungstest und einen
Quelltext-Konventionstest abgesichert. Keine Datenmodell-, EF- oder Berechtigungsänderungen.

## Scope-Klärung

| Feld | Festlegung |
|------|------------|
| Verarbeitungseinheit | Eine URL-Bildung je ausgehendem Request bzw. referenzierter Ressource: `api/items`-Endpunkt des `VideoWebPlayerClient`, CSS-`url()` in `Home.razor`, `fetch` in `continueWatching.js`, `location.assign` in `backupUpload.js` |
| Auslösende Ereignisse | Öffnen einer Medienquelle (initiale Filmliste); Genre-Auswahl/Suche in der Quellen-Übersicht; quellenübergreifende Suche in `MediaSearchSelector`; Rendern der Startseite (Hero); Fortschritts-Post während der Videowiedergabe; Redirect nach Backup-Upload-Erfolg/-Fehler |
| Erwartete Wirkung | Alle Requests/Ressourcen bleiben innerhalb der PathBase (`{PathBase}/api/...` bzw. relativ gegen `<base href>`); die Quellen-Übersicht lädt vollständig, Hero-Bild lädt, Wiedergabe-Fortschritt wird gespeichert, Backup-Upload-Redirect landet auf der Backups-Seite |
| Umgang mit fehlenden Objekten | PathBase-Infrastruktur (`UsePathBase`, `HttpClient.BaseAddress` inkl. Pfad, `<base href>`) existiert und wird **wiederverwendet** — nichts wird erzeugt. Reverse-Proxy-Umgebung: für Tests **simuliert** (BaseAddress mit Pfad-Anteil bzw. Präfix-prüfende Middleware), nicht als Infrastruktur-Feature erzeugt |

### Scope-Ausschlüsse

| # | Einschränkung / Ausschluss | Begründung | Status |
|---|----------------------------|------------|--------|
| 1 | Die Fehlerasymmetrie von `MediaSourceDetails.razor` (initiales Laden fängt die Exception still per `catch` + `Console.WriteLine` ab → leere Liste; Genre-/Such-Aktionen propagieren → „unhandled error") wird nicht vereinheitlicht | Im `requirement.md` ausdrücklich ausgeschlossen („nur verifiziert dokumentieren, nicht umbauen"); nach dem Fix entfällt das Symptom | bestätigt (Vorgabe aus `requirement.md`) |
| 2 | Keine Änderung am `UsePathBase`-Mechanismus, an `ServiceCollectionExtensions.cs:186-219` (BaseAddress-Aufbau) oder an der Reverse-Proxy-Dokumentation `docs/INSTALL_Server.md` | Infrastruktur ist korrekt; nur einzelne URL-Bildungen sind fehlerhaft | bestätigt (Vorgabe aus `requirement.md`) |
| 3 | Serverseitig in DTOs gebaute URLs (`ItemsController`, `SourceGenresController`, `ActorsController`) bleiben unverändert | Bereits relativ; lösen clientseitig gegen `<base href>` korrekt auf | bestätigt (Vorgabe aus `requirement.md`) |
| 4 | Keine End-to-End-Reproduktion mit echtem Reverse Proxy (nginx o. ä.) | In der Umgebung nicht ausführbar; `requirement.md` erklärt sie zur Nicht-Voraussetzung. Ersatznachweis: deterministischer URI-Test + Integrationstest mit Proxy-Simulation (s. Tests) | bestätigt (Vorgabe aus `requirement.md`) |
| 5 | Keine Absicherung weiterer denkbarer Proxy-Szenarien (Pfad-Rewriting im Proxy, doppelte Unterpfade o. ä.) | Scope ist die korrekte URL-Auflösung auf Anwendungsseite | bestätigt (Vorgabe aus `requirement.md`) |

## Designentscheidungen

| Komponente / Bereich | Gewählter Ansatz | Begründung |
|----------------------|-----------------|------------|
| Client-Sendepfad (`VideoWebPlayerClient`) | **Beides:** führenden Slash an `VideoWebPlayerClient.cs:698` entfernen **und** zentrale Normalisierung `endPoint.TrimStart('/')` in `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`) | `SendRequestAsync` ist die einzige gemeinsame Stelle aller ~50 Endpunkte in 5 Partial-Dateien; die XML-Docs definieren `endPoint` ohnehin als „relative API endpoint" — die Normalisierung erzwingt den Vertrag tolerant, statt ihn nur zu erwarten, und schließt die ganze Fehlerklasse künftiger Verstöße. Alternative „Fail-fast" (Exception bei führendem Slash) verworfen: bricht Laufzeitverhalten ohne Mehrwert, da pfad-absolut im Anwendungskontext nie sinnvoll ist. Der Slash am Fundort wird zusätzlich entfernt, damit der Endpunkt-String selbst dem dokumentierten Vertrag entspricht |
| Neubefunde `continueWatching.js` / `backupUpload.js` | **Mitfixen, je eigenem Commit** | Gleiche verifizierte Fehlerklasse; der `requirement.md`-Scope umfasst ausdrücklich „jede URL-Bildung im Client/UI". AGENTS.md verlangt für Änderungen außerhalb des wörtlichen Auftrags eigene Commits und Nennung im Bericht — daher ein Commit je Befund |
| `continueWatching.js` Fortschritts-URL | Template ohne Trenn-Slash: `` `${baseUrl}api/continue-watching/progress` ``; `VideoPlayer.razor` bleibt unverändert (`baseUrl = ""` → relativer Pfad → `fetch` löst gegen `<base href>` inkl. PathBase auf) | Minimal-invasiv (eine Zeile, keine Signatur- oder Razor-Änderung); deckt sich mit der Konvention von `update-progress.html` (`INSTALL_URL = 'api/updates/install'` relativ). Alternative „`NavigationManager.BaseUri` als `baseUrl` übergeben" verworfen: unnötige Änderung, das Dokument-Basis-Element trägt die PathBase bereits |
| `backupUpload.js` Redirects | `location.assign(`admin/backups?...`)` relativ | Konsistent mit den dort bereits relativen `UPLOAD_URL`/`CHUNK_URL`; `location.assign` löst relativ gegen die Dokument-Basis (`<base href>` inkl. PathBase) auf |
| `Home.razor` Hero-CSS-URL | `url('api/pictures/hero-background?...')` ohne führenden Slash | Inline-`style`-`url()` löst gegen die Dokument-Basis-URL (`<base href>` inkl. PathBase) auf — dieselbe Auflösungsmechanik wie alle übrigen (korrekten) `api/pictures/`-Verwendungen |
| Regressionssicherung der Fehlerklasse | Quelltext-Konventionstest (`PathBaseUrlConventionTests`), der `VideoWebPlayer.Client/**/*.cs`, `VideoWebPlayer/Components/**/*.razor` und `VideoWebPlayer/wwwroot/**/*.js|.html` auf pfad-absolute App-URL-Muster scannt | Verbindet die in `requirement.md` geforderte „absichernde Prüfung vor Abnahme" mit dauerhaftem CI-Schutz; Präzedenz im Repo: `PlaylistUiUmlautTests` und `ProgramScheduleConventionTests` (dateibasierte Konventionstests in der blockierenden Lane) |
| E2E-/Integrationsnachweis | Integrationstest auf `PairingWebApplicationFactory` mit `PathBase`-Setting plus Proxy-simulierender Middleware (404 für Requests ohne Präfix) — statt Playwright-E2E | Ohne Proxy routet der Testserver auch `/api/items` (ohne Präfix) korrekt — ein Browser-E2E könnte den Bug gar nicht reproduzieren. Erst eine Middleware, die Präfix-lose Requests wie der Proxy ablehnt, zeigt den echten Fehler-/Fix-Unterschied |

## Programmabläufe

### Quellen-Übersicht laden / Genre filtern / suchen (nach Fix)

1. `MediaSourceDetails.razor` (`OnAfterRenderAsync`, `OnGenreSelected`, `SearchEntries`) → `MediaSourceDetailsViewModel.LoadNextPageAsync` → `VideoWebPlayerClient.RequestSourceItems`.
2. `RequestSourceItems` → `RequestItemsCoreAsync`: baut `api/items?page=...&size=...` **ohne** führenden Slash (plus optionale `mediaSourceId`/`search`/`genreId`-Parameter).
3. `HttpGetAsync<List<MediaEntryDto>>` → `SendAndDeserializeAsync` → `SendWithReauthorizationAsync` → `SendRequestAsync`: normalisiert den Endpunkt (`TrimStart('/')`, No-op) und baut `HttpRequestMessage(method, endPoint)` relativ.
4. `httpClient.SendAsync` löst relativ gegen `BaseAddress` (enthält PathBase, `ServiceCollectionExtensions.cs:186-219`) auf → `{scheme}://{host}/{PathBase}/api/items?...` → der Proxy routet innerhalb seines `location`-Präfixes → 200 statt 404.
5. Analog für die quellenübergreifende Suche: `MediaSearchSelector.razor` → `RequestItemsAsync` → `RequestItemsCoreAsync`.

Beteiligte Klassen/Komponenten: `MediaSourceDetails.razor`, `MediaSourceDetailsViewModel`, `MediaSearchSelector.razor`, `VideoWebPlayerClient` (`RequestItemsCoreAsync`, `RequestSourceItems`, `RequestItemsAsync`, `SendRequestAsync`), `InternalVideoWebPlayerClient` (serverseitige Ableitung, erbt die Normalisierung).

### Hero-Hintergrund der Startseite

1. `Home.razor OnInitializedAsync` setzt `heroBackgroundStyle = "--home-hero-image: url('api/pictures/hero-background?access_token=...')"` relativ.
2. Der Browser löst die CSS-URL im `style`-Attribut der `home-hero`-Sektion gegen `<base href>` (`App.razor:9`, enthält PathBase) auf → `{PathBase}/api/pictures/hero-background`.

Beteiligte Klassen/Komponenten: `Home.razor`, `App.razor` (`<base href>`).

### Wiedergabe-Fortschritt posten (Videoplayer)

1. `VideoPlayer.razor OnAfterRenderAsync` → `JS.InvokeVoidAsync("continueWatching.attach", _videoRef, MediaType, MediaId, "", AuthToken, currentPlaylistId)` — `baseUrl = ""` unverändert.
2. `continueWatching.js post()` ruft `` fetch(`${baseUrl}api/continue-watching/progress`, ...) `` auf → mit leerem `baseUrl` relativer Pfad → `fetch` löst gegen `<base href>` auf → `{PathBase}/api/continue-watching/progress`.

Beteiligte Klassen/Komponenten: `VideoPlayer.razor`, `continueWatching.js`.

### Backup-Upload-Abschluss-Redirect

1. `backupUpload.js` beendet den Upload (`finishWithStatus` bei 200, `finishWithError` bei Fehlern) und ruft `window.location.assign(`admin/backups?backupStatus|backupError=...`)` relativ auf.
2. Browser löst gegen `<base href>` auf → `{PathBase}/admin/backups?...` → die Backups-Seite zeigt Status-/Fehlermeldung statt einer Proxy-404.

Beteiligte Klassen/Komponenten: `backupUpload.js`, `App.razor`.

## Neue Klassen

Keine Produktivklassen. Neue Test-Hilfsklassen und -klassen:

| Klasse | Typ | Zweck |
|--------|-----|-------|
| `RequestUriRecordingHandler` | `HttpMessageHandler` (Test-Hilfsklasse) | Protokolliert die effektiv aufgelöste `request.RequestUri` und antwortet mit einer konfigurierbaren Erfolgsantwort (JSON `[]` bzw. Delegate) — Muster wie `BytesHandler` in `FfmpegToolDownloadTestSupport` |
| `EndpointProbeClient` | Testdouble (`VideoWebPlayerClient`-Ableitung) | Exponiert `HttpGetAsync<T>` als public, um einen pfad-absoluten Endpunkt-String durch den echten Sendepfad zu schicken (Normalisierungs-Nachweis) |
| `VideoWebPlayerClientTests_RequestUriResolution` | Testklasse (deterministische Lane) | URI-Auflösung gegen `BaseAddress` mit Pfad-Anteil |
| `PathBaseUrlConventionTests` | Testklasse (deterministische Lane) | Quelltext-Scan auf pfad-absolute App-URL-Muster |
| `VideoWebPlayerClientTests_PathBase` | Testklasse (`[OsInterface]`) | Integrationstest mit `PathBase`-Setting + Proxy-Simulation |

## Änderungen an bestehenden Klassen

### `VideoWebPlayerClient` (partial, `VideoWebPlayerClient.cs` + `VideoWebPlayerClient.Pairing.cs`)

- **Geänderte Methoden:**
  - `RequestItemsCoreAsync` (`VideoWebPlayerClient.cs:696-708`) — Endpunkt-String ohne führenden Slash: `$"api/items?page={page}&size={size}"`; angehängte Parameter unverändert.
  - `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`) — normalisiert `endPoint` vor dem Bau der `HttpRequestMessage` (`endPoint.TrimStart('/')`); XML-Doc „The relative API endpoint" ggf. um den Satz ergänzen, dass ein führender Slash toleriert und entfernt wird.

### `Home` (Razor-Komponente, `Home.razor`)

- **Geändert:** Zeile 46 — `heroBackgroundStyle`-CSS-URL relativ (`url('api/pictures/hero-background?...')`).
- **Entfernt (eigener Commit):** ungenutzte `@inject HttpClient Http` (Zeile 6) — Nebenbefund der Bestandsaufnahme, eigenständige Aufräumung außerhalb des Auftrags.

### `continueWatching.js` (`wwwroot/js/`)

- **Geändert:** Zeile 11 — Fetch-URL `` `${baseUrl}api/continue-watching/progress` `` (Trenn-Slash entfällt; leeres `baseUrl` ergibt relativen Pfad gegen `<base href>`; ein mitgegebenes `baseUrl` muss mit Slash enden — Kommentar an der Stelle ergänzen).

### `backupUpload.js` (`wwwroot/js/`)

- **Geändert:** Zeilen 87, 94 — `window.location.assign(`admin/backups?...`)` relativ statt pfad-absolut.

## Datenbankmigrationen

Keine.

## Validierungsregeln

Keine.

## Konfigurationsänderungen

Keine. Die bestehende `PathBase`-Konfiguration (`appsettings.Local.json` / Umgebungsvariable, `docs/INSTALL_Server.md` Variante B2) wird unverändert weitergenutzt.

## Seiteneffekte und Risiken

- **Alle Client-Endpunkte + `InternalVideoWebPlayerClient`:** Die Normalisierung in `SendRequestAsync` wirkt auf den gesamten Sendepfad — für die bereits relativen ~50 Endpunkte ein No-op; kein Verhaltensrisiko.
- **`MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl`:** Erwartet aktuell das Fehlerbild (`Contains("/api/items")` auf dem `endPoint`-String) und schlägt ab dem Slash-Entfernen fehl — wird im selben Commit angepasst.
- **bUnit-Testdoubles umgehen `SendRequestAsync`:** `FakeVideoWebPlayerClient`/`NoOpVideoWebPlayerClient` überschreiben `HttpGetAsync`; die Normalisierung ist für sie nicht wirksam — Absicht, denn sie protokollieren den rohen `endPoint`-String.
- **Konventionstest-Fehlalarme:** Der Quelltext-Scan könnte legitime Muster treffen (z. B. Vendor-Datei `hls.min.js`, serverseitige `Services/`-Dateien mit bewussten Präfix-Konstanten wie `StreamRoutePrefix`). Scan-Bereich daher auf `VideoWebPlayer.Client/**/*.cs`, `VideoWebPlayer/Components/**/*.razor` und `VideoWebPlayer/wwwroot/**/*.{js,html}` beschränkt, Vendor-Datei ausnehmen; bei Bedarf eine dokumentierte Allowlist im Test.
- **Semantische Grenze des Scans:** `${baseUrl}/api/...`-Konstrukte (Fundstelle 3) sind textuell nicht generisch von legitimen `${const}/...`-Templates unterscheidbar (`${UPLOAD_URL}/${id}` ist korrekt) — der Konventionstest erfasst nur literal pfad-absolute Muster (`["'`]/api/`, `["'`]/admin/`, `url('/` u. ä.); Fundstelle 3 bleibt über den URI-Auflösungstest und die Code-Konvention abgesichert.
- **Fehlerbild nach dem Fix:** Das stille `catch` beim initialen Laden bleibt bestehen (bewusster Ausschluss); fällt ein anderer Fehler an, bleibt die Liste weiterhin still leer — bekanntes Restrisiko, dokumentiert.
- **Commit-Hygiene:** Die Befund-Fixes außerhalb des wörtlichen Auftrags (Home.razor-Injection, `continueWatching.js`, `backupUpload.js`) gehen in eigene Commits und werden im Handover/Abnahmebericht genannt (AGENTS.md). Der Kern-Fix-Commit trägt `Closes #389` (Closing-Keyword-Pflicht; wirksam erst bei Promotion nach `main` — Staging-Workflow).
- **Repo-Hooks:** Der pre-push-Hook verlangt eine `docs/RELEASE_NOTES.md`-Änderung je Branch → Release-Notes-Eintrag ist Pflichtbestandteil des Plans.

## Umsetzungsreihenfolge

1. **Client-Fix + Normalisierung + deterministische Tests (ein Commit)**
   - Voraussetzungen: Keine — `VideoWebPlayerClient`, `SendRequestAsync` und die Test-Infrastruktur (xunit.v3, `NullLogger`, Fake-Handler-Muster aus `FfmpegToolDownloadTestSupport`) sind vorhanden.
   - Beschreibung: Slash an `VideoWebPlayerClient.cs:698` entfernen; `endPoint.TrimStart('/')` in `SendRequestAsync`; `RequestUriRecordingHandler` + `EndpointProbeClient` als Testdoubles; neue Testklasse `VideoWebPlayerClientTests_RequestUriResolution`; `MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl` anpassen; `PathBaseUrlConventionTests` anlegen. Commit-Message deutsch, enthält `Closes #389`.

2. **`Home.razor` Hero-URL relativ (eigener Commit)**
   - Voraussetzungen: Keine.
   - Beschreibung: `url('/api/pictures/...')` → `url('api/pictures/...')`.

3. **`Home.razor` tote Injection entfernen (eigener Commit)**
   - Voraussetzungen: Schritt 2 (gleiche Datei).
   - Beschreibung: `@inject HttpClient Http` (Zeile 6) entfernen — Nebenbefund, separat committet und im Bericht genannt.

4. **`continueWatching.js` Fortschritts-URL relativ (eigener Commit)**
   - Voraussetzungen: Keine.
   - Beschreibung: `` `${baseUrl}/api/...` `` → `` `${baseUrl}api/...` `` + Kommentar zur `baseUrl`-Trailing-Slash-Konvention; `VideoPlayer.razor` unverändert.

5. **`backupUpload.js` Redirects relativ (eigener Commit)**
   - Voraussetzungen: Keine.
   - Beschreibung: beide `location.assign`-Aufrufe relativ (`admin/backups?...`).

6. **OsInterface-Integrationstest mit PathBase + Proxy-Simulation (eigener Commit)**
   - Voraussetzungen: `PairingWebApplicationFactory` (vorhanden, akzeptiert `Action<IWebHostBuilder>`); Schritt 1 (Fix als prüfender Gegenstand).
   - Beschreibung: `VideoWebPlayerClientTests_PathBase` — Factory mit `UseSetting("PathBase", "/videoplayer")` plus Middleware, die Requests ohne das Präfix mit 404 ablehnt (Proxy-Simulation); Client mit `BaseAddress` inkl. `/videoplayer/` und aufzeichnendem `RecordingHttpHandler`; `RequestItemsAsync`/`RequestSourceItems` aufrufen, aufgezeichnete `RequestUri.AbsolutePath` muss `/videoplayer/api/items` sein und die Antwort darf nicht vom Simulations-404 stammen.

7. **Release Notes + erneute Fundstellensuche (ein Commit)**
   - Voraussetzungen: Schritte 1–5 (finaler Code-Stand).
   - Beschreibung: `docs/RELEASE_NOTES.md`-Eintrag (Bugfix, Issue #389, Unterpfad-Betrieb); die in `requirement.md` genannten Suchmuster gegen den finalen Stand erneut laufen lassen; keine Hilfe-Doku-Änderung nötig (`INSTALL_Server.md` B2 bleibt korrekt).

8. **Definition-of-Done-Lauf**
   - Voraussetzungen: Schritte 1–7.
   - Beschreibung: `dotnet build VideoPlayer.sln` Debug **und** Release fehlerfrei; volle Suite `dotnet test VideoWebPlayer.Tests/VideoWebPlayer.Tests.csproj` grün (Flaky-Einzelwiederholung ehrlich berichten).

## Tests

### Neue Tests

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|--------------------|------------|-------------------------------------|
| `RequestUriRecordingHandler` | Hilfsklasse in `ClientLibrary/` oder `Helpers/` | `HttpMessageHandler`, das die aufgelöste `request.RequestUri` aufzeichnet und mit JSON `[]` (o. ä. per Delegate) antwortet — kein Server nötig → deterministische Lane |
| `EndpointProbeClient` | Testdouble in derselben Datei | `VideoWebPlayerClient`-Ableitung, exponiert `HttpGetAsync<T>` public, um einen pfad-absoluten Endpunkt-String durch `SendRequestAsync` zu schicken |
| `RequestSourceItems_ResolvesWithinBaseAddressPath` | `VideoWebPlayerClientTests_RequestUriResolution` | `HttpClient { BaseAddress = "http://localhost/videoplayer/" }` + `RequestUriRecordingHandler`; `RequestSourceItems` aufrufen; aufgezeichnete `RequestUri.AbsolutePath` = `/videoplayer/api/items` (nicht `/api/items`) |
| `RequestItemsAsync_ResolvesWithinBaseAddressPath` | `VideoWebPlayerClientTests_RequestUriResolution` | Dasselbe für `RequestItemsAsync` (zweiter Verbraucher: `MediaSearchSelector`) |
| `PathAbsoluteEndpoint_IsNormalizedToRelative` | `VideoWebPlayerClientTests_RequestUriResolution` | `EndpointProbeClient` mit Endpunkt `"/api/items"` → aufgezeichnete URI ebenfalls `/videoplayer/api/items` — verankert die `SendRequestAsync`-Normalisierung |
| `NoPathAbsoluteAppUrls_InClientUiAndJs` | `PathBaseUrlConventionTests` | Scannt `VideoWebPlayer.Client/**/*.cs` (nur String-Literale `"/api/`/`'/api/`), `VideoWebPlayer/Components/**/*.razor` (`"/api/`, `'/api/`, `url('/`/`url("/`, `src="/`, `href="/`, `action="/`) und `VideoWebPlayer/wwwroot/**/*.{js,html}` (`["'`\`]/api/`, `["'`\`]/admin/`, `fetch(['"`]/`, `location.assign(['"`]/`, `xhr.open('POST', '/`) auf pfad-absolute App-URLs; Vendor `hls.min.js` ausgenommen; `FindRepositoryRoot`-Muster wie `PlaylistUiUmlautTests` |
| `RequestItems_UnderSimulatedProxyPathBase_ReachesApi` | `VideoWebPlayerClientTests_PathBase` (`[OsInterface]`, in `ClientLibrary/`) | `PairingWebApplicationFactory` + `UseSetting("PathBase","/videoplayer")` + `builder.Configure`-Middleware, die Requests ohne `/videoplayer`-Präfix mit 404 beantwortet (Proxy-Simulation); Client-Request zeichnet `RequestUri.AbsolutePath == "/videoplayer/api/items"` auf und die Antwort stammt nicht vom Simulations-404 |

### Betroffene bestehende Tests

| Test / Testklasse | Grund der Anpassung |
|-------------------|---------------------|
| `MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl` (`Components/`, Zeile 47-60) | Erwartet den fehlerhaften `"/api/items"`-String; Assertion auf `u.StartsWith("api/items")` (plus `search=Breaking`) umstellen und zusätzlich `!u.StartsWith("/")` absichern |

### E2E-Tests (primärer Funktionsnachweis)

| Priorität | Szenario | Testdatei / Testklasse | Abgedecktes Akzeptanzkriterium | Warum E2E nötig ist |
|-----------|----------|------------------------|-------------------------------|-------------------|
| Pflicht | Client-Request unter PathBase erreicht die API, obwohl ein „Proxy" präfix-lose Requests ablehnt | `VideoWebPlayerClientTests_PathBase` (`[OsInterface]`) | Quellen-Übersicht lädt unter Unterpfad-Betrieb (Request bleibt innerhalb `{PathBase}/api/...`) | Einziger ehrlicher End-to-End-Nachweis der Fehlerkette Client→Request-URI→Routing in dieser Umgebung; ein Browser-E2E ohne Proxy könnte den Bug nicht reproduzieren, da der Testserver auch präfix-lose Pfade routet |
| Optional | Backup-Upload-Redirect bleibt korrekt | bestehende `BackupUploadE2ETests` (kein neuer Test) | `ToHaveURLAsync("/admin/backups?backupStatus=...")` läuft unter Root-PathBase weiter | Die bestehenden Playwright-Asserts decken den relativen Redirect bereits ab; sie bleiben unverändert grün |

Keine bestehenden E2E-Tests müssen angepasst werden — unter Root-PathBase (`<base href="/">`) ändern die relativ gemachten URLs die aufgelösten Ziele nicht.

**Begründung, warum kein neuer Playwright-Browser-E2E geplant ist:** Der Bug manifestiert sich nur, wenn eine vorgelagerte Instanz präfix-lose Pfade ablehnt (Reverse Proxy). Die Test-Umgebung kann keinen echten Proxy fahren; ohne ihn routet der Server `/api/items` auch ohne PathBase-Präfix, sodass der Fehler im Browser unsichtbar bliebe. Der geplante `[OsInterface]`-Integrationstest simuliert genau diese Ablehnung und ist damit der wirksamste in der Umgebung ausführbare End-to-End-Nachweis.

## Akzeptanzszenarien

| # | Szenario | Auslöser | Ausgangszustand | Schritte | Sichtbare Wirkung | Nachweis |
|---|----------|----------|------------------|----------|-------------------|----------|
| 1 | **Happy Path — Quellen-Übersicht unter PathBase** | Nutzer öffnet eine Medienquelle im Menü, Anwendung läuft hinter Proxy unter `/videoplayer/` | PathBase konfiguriert (bestehender `PathBase`-Schlüssel); `HttpClient.BaseAddress` enthält `/videoplayer/` | `MediaSourceDetails` → `LoadNextPageAsync` → `RequestSourceItems` → `RequestItemsCoreAsync` → `SendRequestAsync` → aufgelöste URI `.../videoplayer/api/items?...` | Filmliste füllt sich (kein leeres Grid, kein Fehlerbildschirm); Genre-Filter und Suche liefern Ergebnisse | `RequestItems_UnderSimulatedProxyPathBase_ReachesApi` (Integration) + `RequestSourceItems_ResolvesWithinBaseAddressPath` (Unit) |
| 2 | Happy Path — quellenübergreifende Suche | Eingabe im `MediaSearchSelector` unter PathBase | wie #1 | `RequestItemsAsync` → dieselbe URL-Auflösung | Suchergebnisse erscheinen | `RequestItemsAsync_ResolvesWithinBaseAddressPath` + angepasster `HttpCall_ItemsEndpoint_ReceivesCorrectUrl` |
| 3 | Regression — künftiger pfad-absoluter Endpunkt | Entwickler übergibt `"/api/..."` an einen `Http*Async`-Helfer | Normalisierung aktiv | `SendRequestAsync` trimmt den führenden Slash | Request bleibt innerhalb der PathBase statt zu 404en | `PathAbsoluteEndpoint_IsNormalizedToRelative` + `PathBaseUrlConventionTests` (CI-erzwungen) |
| 4 | Hero-Bild unter PathBase | Authentifizierter Nutzer öffnet die Startseite | PathBase konfiguriert | `OnInitializedAsync` setzt relative CSS-URL → Browser löst gegen `<base href>` auf | Hero-Hintergrundbild wird geladen | Konventionstest (verhindert Rückfall) + reale Abnahme: Seite unter Root-PathBase unverändert, URL-String verifiziert |
| 5 | Fortschritts-Post unter PathBase | Videowiedergabe läuft (`timeupdate`/`pause`/`ended`) | PathBase konfiguriert; `baseUrl = ""` | `fetch("api/continue-watching/progress")` relativ → `<base href>` | Fortschritt wird gespeichert statt still verschluckt zu 404en | Konventionstest + Code-Review; reale Abnahme begrenzt (kein Proxy in Umgebung) — Verweis auf identische Auflösungsmechanik wie bereits funktionierende relative URLs |
| 6 | Backup-Upload-Redirect unter PathBase | Backup-Upload endet erfolgreich/mit Fehler | PathBase konfiguriert | `location.assign("admin/backups?...")` relativ → `<base href>` | Backups-Seite zeigt `backupStatus`/`backupError` | `BackupUploadE2ETests` bleiben grün (root) + Konventionstest |
| 7 | Ausgangszustand ohne PathBase (Rückwärtskompatibilität) | Standardbetrieb ohne Unterpfad | `PathBase` leer, `<base href="/">` | alle relativ gemachten URLs lösen gegen `/` auf | Verhalten identisch zu vorher — volle bestehende Suite bleibt grün | DoD-Lauf Schritt 8 (Debug+Release-Build, 2985 Tests) |

## Offene Punkte

| # | Offener Punkt | Empfohlener Vorschlag |
|---|---------------|----------------------|
| 1 | **Pipeline-Position der Proxy-Simulations-Middleware:** Ob eine per `builder.Configure` in `PairingWebApplicationFactory` registrierte Middleware unter Minimal-Hosting (`WebApplication`) zuverlässig *nach* `UsePathBase`, aber *vor* dem Endpoint-Dispatch läuft, ist erst beim Implementieren verifizierbar | Zuerst Probe-Test schreiben (Middleware + bekannter Request); falls die Reihenfolge nicht passt: Alternativen — (a) Middleware über `ConfigureTestServices`/`IStartupFilter` einschleusen, (b) Assertion rein auf `ctx.Request.PathBase` statt Pfad-Präfix stellen (nach `UsePathBase` zuverlässig gesetzt), (c) den Integrationsnachweis streichen — der deterministische URI-Test (#1) bleibt der tragende Nachweis |
| 2 | **Proxy-Topologie des Kunden unbestätigt:** Die nginx-`location`-Konfiguration ist aus `INSTALL_Server.md` B2 abgeleitet | Für die Abnahme genügt der Simulations-Nachweis; falls der Anwender eine echte B2-Installation hat, optionale manuelle Verifikation der Quellen-Übersicht — nicht als Plan-Voraussetzung |
