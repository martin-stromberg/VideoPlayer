# Bestandsaufnahme: PathBase-sichere API-URLs — Abruf der Quelleninhalte unter Reverse-Proxy-Unterpfad

Bestandsaufnahme der URL-Bildungen in `VideoWebPlayer/` und `VideoWebPlayer.Client/` bezogen auf
`requirement.md` (GitHub-Issue #389): pfad-absolute URLs verlieren unter `UsePathBase`-Betrieb das
Unterpfad-Präfix. Systematisch geprüft wurden Client-Endpunkte, Razor-Komponenten, JavaScript,
HTML, CSS, SignalR und serverseitige Redirects/URL-Builder.

## Zusammenfassung

- **Vier Fundstellen derselben Fehlerklasse** (pfad-absolut → PathBase geht verloren):
  1. `VideoWebPlayer.Client/VideoWebPlayerClient.cs:698` — `$"/api/items?..."`, einziger
     pfad-absoluter Endpunkt des gesamten Client-Projekts (alle ~50 übrigen Endpunkte in 5
     Partial-Dateien sind relativ). Verursacht die gemeldete leere Quellen-Übersicht
     (Aufrufpfad: `MediaSourceDetailsViewModel.LoadNextPageAsync` → `RequestSourceItems`
     → `RequestItemsCoreAsync`; zweiter Verbraucher `MediaSearchSelector.razor:113`
     → `RequestItemsAsync`).
  2. `VideoWebPlayer/Components/Pages/Home/Home.razor:46` — CSS `url('/api/pictures/hero-background?...')`
     für das Hero-Hintergrund (browserseitige Auflösung gegen Origin).
  3. **Neubefund:** `VideoWebPlayer/wwwroot/js/continueWatching.js:11` —
     ``fetch(`${baseUrl}/api/continue-watching/progress`)``; aufgerufen aus
     `VideoPlayer.razor:210` mit `baseUrl = ""` → `fetch("/api/...")` → 404, per `.catch(() => {})`
     still verschluckt → Wiedergabe-Fortschritt geht unter PathBase unbemerkt verloren.
  4. **Neubefund:** `VideoWebPlayer/wwwroot/js/backupUpload.js:87,94` —
     `window.location.assign('/admin/backups?...')` nach Upload-Erfolg/-Fehler → pfad-absoluter
     Redirect außerhalb der PathBase.
- **Nicht betroffen (verifiziert):** sämtliche übrigen `api/`-URLs in Razor-Komponenten
  (relativ gegen `<base href>` mit PathBase), Form-Actions, `NavigateTo`, `LocalRedirect("~/")`,
  serverseitige Redirects mit `Request.PathBase`, serverseitig gebaute DTO-URLs
  (`ItemsController` `Url`, `SourceGenresController` `IconUrl`, `ActorsController` `LinkUrl`),
  `update-progress.html`, `backupUpload.js`-Upload-URLs, `MapHub("/hubs/mediaupdate")` +
  JWT-`StartsWithSegments` (prüfen den von `UsePathBase` bereinigten `Request.Path`),
  `InternalMediaStreamTokenService.StreamRoutePrefix` (Loopback-Eigenaufruf, kein Proxy-Pfad).
- **Infrastruktur vorhanden und unverändert zu nutzen:** `UsePathBase`
  (`WebApplicationExtensions.cs:47-51`), scoped `HttpClient.BaseAddress` inkl. PathBase
  (`ServiceCollectionExtensions.cs:186-219`), `<base href>` mit PathBase (`App.razor:9`),
  Installations-Doku `docs/INSTALL_Server.md` Variante B2.
- **Sendepfad:** `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`) ist die gemeinsame
  Stelle aller Client-Requests — zentraler Angriffspunkt für eine Normalisierung
  (XML-Docs definieren `endPoint` als „relative API endpoint").
- **Fehlerasymmetrie verifiziert:** `MediaSourceDetails.razor` fängt die Exception des initialen
  Ladens still ab (`catch` + `Console.WriteLine`, `:114-117` → leere Liste), während
  `OnGenreSelected`/`SearchEntries` propagieren → „unhandled error".
- **Test, der den Fehler verankert:** `MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl`
  erwartet `Contains("/api/items")` im protokollierten Endpoint — schlägt nach dem Minimal-Fix
  fehl und muss mitangepasst werden.
- **Nebenbefunde:** `@inject HttpClient Http` in `Home.razor:6` ist ungenutzt (tote Injection).

Test-Ausgangszustand: volle Suite `VideoWebPlayer.Tests` in den zwei CI-Lanes (Release) —
**2553/2553 bestanden** (deterministische Lane, blockierend) und **430 bestanden, 0 fehlgeschlagen,
2 übersprungen** (OsInterface-Lane mit Playwright-E2E); die 2 Skips sind dokumentiert (bekannter,
bewusst geskipter `api/continue-watching`-Befund + Windows-Skip eines Unix-Tests).
`MarkdownLinkCheck.Tests` 6/6, `SecretScan` und `MarkdownLinkCheck` (450 Dateien/319 Links)
fehlerfrei; Debug- und Release-Build je 0 Fehler. Nachweis: [tests.md](inventory/tests.md).

## Details

- [Fundstellensuche pfad-absolute URLs](inventory/url-findings.md)
- [Logik (Klassen, Methoden, Sendepfad, PathBase-Infrastruktur)](inventory/logic.md)
- [Datenmodelle (DTOs des betroffenen Pfads)](inventory/models.md)
- [Interfaces](inventory/interfaces.md)
- [Tests](inventory/tests.md)
