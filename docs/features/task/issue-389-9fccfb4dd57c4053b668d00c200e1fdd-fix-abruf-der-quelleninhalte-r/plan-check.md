# Plan-Gegenprüfung

Geprüft: `plan.md` gegen `requirement.md`, `inventory.md` (inkl. `inventory/url-findings.md`,
`inventory/logic.md`, `inventory/models.md`, `inventory/interfaces.md`, `inventory/tests.md`),
die AGENTS.md-Definition-of-Done und den tatsächlichen Code-Stand auf
`task/issue-389-9fccfb4dd57c4053b668d00c200e1fdd-fix-abruf-der-quelleninhalte-r`.

## Ergebnis

**Status:** Plan vollständig

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| `api/items`-Endpunkt des `VideoWebPlayerClient` relativ statt pfad-absolut (`VideoWebPlayerClient.cs:698` — Ursache der leeren Quellen-Übersicht) | Schritt 1: Slash entfernen (`$"api/items?..."`) | `RequestSourceItems_ResolvesWithinBaseAddressPath` (aufgezeichnete `RequestUri.AbsolutePath` = `/videoplayer/api/items`) | Abgedeckt |
| Alle pfad-absoluten URL-Bildungen beheben, Requests bleiben innerhalb der PathBase | Schritt 1: zusätzlich `endPoint.TrimStart('/')` in `SendRequestAsync` (zentrale Normalisierung, Verifikation: einziger `SendAsync`-Aufruf des Clients, `VideoWebPlayerClient.Pairing.cs:113`; alle ~50 Endpunkte relativ — `TrimStart` ist No-Op, verifiziert per Suche: nur `:698` enthält `"/api/`) | `PathAbsoluteEndpoint_IsNormalizedToRelative` (pfad-absoluter Endpunkt durch echten Sendepfad → `/videoplayer/api/items`) | Abgedeckt |
| Genre-Filter und Suche in der Quellen-Übersicht funktionieren (erneute `api/items`-Aufrufe mit `genreId`/`search`) | Derselbe Pfad (`RequestItemsCoreAsync` → `RequestSourceItems`), Schritt 1 | `RequestSourceItems_ResolvesWithinBaseAddressPath`; angepasster `HttpCall_ItemsEndpoint_ReceivesCorrectUrl` | Abgedeckt |
| Quellenübergreifende Namenssuche (`MediaSearchSelector.razor:113` → `RequestItemsAsync`) | Derselbe URL-Builder, Schritt 1 | `RequestItemsAsync_ResolvesWithinBaseAddressPath` + angepasster bUnit-Test | Abgedeckt |
| `Home.razor:46` Hero-CSS-URL relativ | Schritt 2 (eigener Commit): `url('api/pictures/hero-background?...')` | `PathBaseUrlConventionTests` (Rückfall-Schutz) + reale Abnahme unter Root-PathBase | Abgedeckt |
| `continueWatching.js:11` Fortschritts-Post relativ (Neubefund der Bestandsaufnahme) | Schritt 4 (eigener Commit): `` `${baseUrl}api/...` `` + Kommentar zur Trailing-Slash-Konvention; `VideoPlayer.razor` unverändert (verifiziert: einziger Aufruf `:210` mit `baseUrl=""`) | Konventionstest + Code-Review; begrenzte reale Abnahme begründet | Abgedeckt |
| `backupUpload.js:87,94` Redirects relativ (Neubefund) | Schritt 5 (eigener Commit): `location.assign("admin/backups?...")` | `BackupUploadE2ETests` bleiben grün (verifiziert: `ToHaveURLAsync("/admin/backups?backupStatus|backupError=...")` löst unter Root-PathBase identisch auf) + Konventionstest | Abgedeckt |
| Absichernde Fundstellensuche gegen finalen Stand | Schritt 7: Suchmuster aus `requirement.md` erneut + dauerhafter `PathBaseUrlConventionTests` | `NoPathAbsoluteAppUrls_InClientUiAndJs` (Scan-Bereich und Muster konkret benannt, Vendor-Ausnahme `hls.min.js`, Allowlist-Klausel) | Abgedeckt |
| Keine neuen Klassen/Interfaces/Enums, keine EF-/Datenmodell-Änderungen, keine Berechtigungsänderungen | „Neue Klassen: keine Produktivklassen" (nur Test-Hilfsklassen); „Datenbankmigrationen: Keine"; Berechtigungen unberührt | — | Abgedeckt |
| Keine neue Konfiguration; `UsePathBase`/`BaseAddress`/`<base href>` wiederverwendet | „Konfigurationsänderungen: Keine"; Scope-Klärung verankert Wiederverwendung | — | Abgedeckt |
| Fehlerasymmetrie `MediaSourceDetails.razor` nur dokumentieren, nicht umbauen | Scope-Ausschluss #1 (bestätigt) + Risikoabschnitt | — | Abgedeckt |
| Serverseitig gebaute DTO-URLs (`ItemsController`, `SourceGenresController`, `ActorsController`) unverändert | Scope-Ausschluss #3 (bestätigt) | — | Abgedeckt |
| `UsePathBase`-Mechanismus/`INSTALL_Server.md` unverändert | Scope-Ausschluss #2 (bestätigt) | — | Abgedeckt |
| Keine Absicherung weiterer Proxy-Szenarien | Scope-Ausschluss #5 (bestätigt) | — | Abgedeckt |
| `MediaSearchSelectorTests.HttpCall_ItemsEndpoint_ReceivesCorrectUrl` anpassen (verankert Fehlerbild) | Schritt 1, im selben Commit; Abschnitt „Betroffene bestehende Tests" | Assertion `u.StartsWith("api/items")` + `!u.StartsWith("/")` + `search=Breaking` — verifiziert gegen `MediaSearchSelectorTests.cs:59` (erwartet aktuell `Contains("/api/items")`; `FakeVideoWebPlayerClient` protokolliert den rohen `endPoint`-String aus `HttpGetAsync`, Anpassung korrekt) | Abgedeckt |
| AGENTS.md-DoD: Debug+Release-Build, volle Testsuite | Schritt 8 (explizit Debug **und** Release, volle Suite, Flaky-Einzelwiederholung ehrlich berichten) | DoD-Lauf | Abgedeckt |
| AGENTS.md-DoD: Änderungen außerhalb des Auftrags in eigenen Commits | Schritte 2–5 je eigener Commit + Nennung im Bericht; Nebenbefund `@inject HttpClient Http` (verifiziert ungenutzt, `Home.razor:6`) ebenfalls eigener Commit | — | Abgedeckt |
| Commit-Closing-Keyword (`Closes #389`) | Schritt 1, Commit-Message deutsch mit `Closes #389` | — | Abgedeckt |
| Release Notes (pre-push-Hook-Pflicht, verifiziert `.githooks/pre-push`) | Schritt 7 | — | Abgedeckt |
| Hilfe-Doku/`INSTALL_Server.md` bei Bedarf | Begründet nicht nötig (B2-Doku korrekt) | — | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Keine — Status ist `Plan vollständig`.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Quellen-Übersicht öffnen / Genre filtern / suchen unter PathBase (Haupt-Benutzerfluss des Issues) | `RequestItems_UnderSimulatedProxyPathBase_ReachesApi` (`VideoWebPlayerClientTests_PathBase`, `[OsInterface]`): `PairingWebApplicationFactory` + `UseSetting("PathBase","/videoplayer")` + Middleware, die präfix-lose Requests wie ein Proxy mit 404 ablehnt; Client mit `BaseAddress` inkl. `/videoplayer/` | Abgedeckt — echter End-to-End-Nachweis über den vollen HTTP-Stack (Client → `HttpClient` → Server-Routing); verifiziert: `PairingWebApplicationFactory.Create` akzeptiert `Action<IWebHostBuilder>` (`PairingWebApplicationFactory.cs:27,44`), `UsePathBase` läuft früh in der Pipeline (`WebApplicationExtensions.cs:47-51`) |
| Hero-Bild der Startseite unter PathBase | Kein Browser-E2E; Konventionstest + reale Abnahme unter Root-PathBase | Abgedeckt mit Begründung — Browser-E2E ohne ablehnenden Proxy kann den Bug nicht reproduzieren (Begründung im Plan, plausibel: Testserver routet auch präfix-lose Pfade) |
| Wiedergabe-Fortschritt (`continueWatching.js`) unter PathBase | Kein E2E; Konventionstest + Code-Review, Verweis auf identische Auflösungsmechanik | Abgedeckt mit Begründung — gleiche Einschränkung der Testumgebung; stiller Fehlerpfad ist im Browser nicht sichtbar prüfbar |
| Backup-Upload-Redirect unter PathBase | Bestehende `BackupUploadE2ETests` bleiben unverändert grün (verifiziert: `BackupUploadE2ETests.cs` assertet `ToHaveURLAsync("/admin/backups?backupStatus=…"/"?backupError=…")`; relative URL löst unter `<base href="/">` auf dasselbe Ziel auf) | Abgedeckt |
| Warum kein neuer Playwright-Browser-E2E | Explizite Begründung im Plan (Abschnitt „E2E-Tests"): Bug manifestiert sich nur hinter einem präfix-lose Pfade ablehnenden Proxy; Umgebung kann keinen echten Proxy fahren; OsInterface-Integrationstest simuliert exakt diese Ablehnung | Begründung nachvollziehbar und stichhaltig; der geplante Integrationstest ist der wirksamste in der Umgebung ausführbare End-to-End-Nachweis und geht über echtes HTTP (kein Mock des Request-Pfads) |

## Fehlende oder unvollständige Planbestandteile

Keine — Status ist `Plan vollständig`.

## Hinweise

- **Konventionstest-Fehlalarm im Client-Quelltext:** Der Kommentar in `VideoWebPlayerClient.cs:694`
  enthält wörtlich `"/api/items"` (`// Shared URL-builder/HTTP-call for the "/api/items" endpoint, …`).
  Ein Rohtext-Scan des Musters `"/api/` würde diese Kommentarzeile treffen. Der Plan deckt das über
  die Klausel „bei Bedarf eine dokumentierte Allowlist im Test" ab; alternativ kann der Kommentar im
  Fix-Commit umformuliert werden (z. B. `api/items` ohne Slash).
- **Normalisierung verifiziert risikofrei:** `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`)
  ist die einzige `httpClient.SendAsync`-Stelle des gesamten Client-Projekts; alle `Http*Async`-Helfer
  (`VideoWebPlayerClient.cs:158-289`) sowie `InternalVideoWebPlayerClient`-Overrides funneln dorthin.
  Die einzige pfad-absolute Endpunkt-URL ist `:698` (Suche über `VideoWebPlayer.Client` bestätigt);
  `endPoint.TrimStart('/')` ist für alle anderen ~50 Endpunkte ein No-Op. Absolute URIs
  (`https://…`) werden nicht verändert (beginnen nicht mit `/`); `"//…"` würde zu `"…"` korrigiert —
  gewünschtes Verhalten.
- **bUnit-Testdoubles umgehen den Sendepfad bewusst:** `FakeVideoWebPlayerClient`,
  `NoOpVideoWebPlayerClient`, `ThrowingVideoWebPlayerClient` überschreiben `HttpGetAsync` und sehen den
  rohen `endPoint`-String — die Normalisierung wirkt dort nicht (im Plan als Absicht dokumentiert).
  Der angepasste Assertion (`StartsWith("api/items")` + `!u.StartsWith("/")`) prüft daher exakt den
  Vertrag, den `RequestItemsCoreAsync` nach dem Fix produziert.
- **Offener Punkt Middleware-Reihenfolge legitim:** Ob die per `builder.Configure` registrierte
  Proxy-Simulations-Middleware zuverlässig nach `UsePathBase`/vor dem Dispatch läuft, ist im Plan
  mit drei dokumentierten Fallbacks versehen (Probe-Test zuerst, `IStartupFilter`, Assertion auf
  `ctx.Request.PathBase`, Notfall-Streichung bei tragendem URI-Test). Keine Planlücke.
- **Betroffene bestehende Tests vollständig:** Suche über `VideoWebPlayer.Tests` bestätigt, dass nur
  `MediaSearchSelectorTests.cs:59` den `"/api/items"`-Endpunkt-String assertet. Übrige
  `"/api/items…"`-Verwendungen sind serverseitige Testfactory-Requests (wurzel-BaseAddress, korrekt)
  oder Asserts auf servergenerierte relative Stream-URLs (`api/items/movie/…/stream` in
  `LocalMediaPlaylistE2ETests_Playback.cs:48`, `DevicePlaylistE2ETests_Playback.cs:38`,
  `VideoWebPlayerClientTests_DeviceRunEndToEnd.cs:34` u. a.) — alle unverändert korrekt.
- **Unveränderte übrige URL-Bildungen stichprobenartig verifiziert:** `update-progress.html`
  (relative URLs `api/updates/install`, `./`, `admin/updates`), `backupUpload.js`-Upload-URLs,
  `GetPosterUrl`/`NavigateTo` in `MediaSourceDetails.razor`, `<base href>` mit PathBase
  (`App.razor:9`) — konsistent mit der Bestandsaufnahme.
