# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

## Befunde

### VideoWebPlayerClientTests_PathBase.cs

- **Doppelter Code** — `PairDeviceAsync` (Zeilen 91–122) bildet die Schrittfolge aus drei vorhandenen
  `DeviceClientTestBase`-Methoden nahezu wörtlich nach: Benutzer anlegen (`CreateUserAsync`),
  Bootstrap-Ticket erzeugen (`CreateBootstrapTicketAsync`) und den ECDH-Bootstrap gegen den Client
  fahren (`PairDeviceAsync`, statisch). Der XML-Kommentar nennt die Nachbildung selbst („mirrors
  `DeviceClientTestBase.PairDeviceAsync`"). Die neue Klasse kann die Basisklasse nicht erben, weil
  deren Konstruktor die Factory ohne `IStartupFilter`-Anpassung baut — wiederverwendbar wären die
  Helfer dennoch gewesen.

  Empfehlung: Die Pairing-Helfer aus `DeviceClientTestBase` in eine gemeinsam nutzbare Form heben —
  z. B. `PairDeviceAsync(client, ticket, deviceName)` als `internal static` sowie Benutzer-/Ticket-
  Erzeugung als statische Helfer mit `IServiceProvider`-Parameter (analog `SetupSeedHelpers`) — und in
  der neuen Klasse aufrufen, statt die ~35 Zeilen zu spiegeln. Alternativ `DeviceClientTestBase` einen
  Factory-Anpassungshook (geschützter Konstruktor mit `Action<IWebHostBuilder>`) geben und erben.

### PathBaseUrlConventionTests.cs

- **Testqualität / unzureichende Abdeckung** — Die erweiterten Muster (Zeilen 26–46) decken die aus
  Runde 1 benannten Schreibweisen ab (durch Mutationsprobe verifiziert), lassen aber weitere literale
  Varianten derselben Fehlerklasse unbewacht: `srcset`-/`poster`-/`data`-Attribute (RazorPattern kennt
  nur `src|href|action`), bare `location = '/x'` und `location.pathname = '/x'` (WebAssetPattern kennt
  nur `location.href =`, `assign()`, `replace()`), JS-Property-Zuweisungen wie `videoEl.src = '/x'` bzw.
  `el.href = '/x'` (in einer Video-App realistisch — `liveTv.js:128,132` setzt `videoEl.src` heute mit
  einer Variablen), `src`/`href`/`url()` in den gescannten wwwroot-`*.html`-Dateien (`WebAssetPattern`
  enthält keine Attribut- bzw. CSS-URL-Alternative — `update-progress.html` wird gescannt, Attribut-URLs
  darin entgehen dem Muster), `fetch(`/`location.*` in `<script>`-Blöcken innerhalb von `.razor`-Dateien
  (fünf Komponenten enthalten Inline-Skripte; RazorPattern kennt kein `fetch(`/`location.`) sowie
  `@import '/x'` in Stylesheets (CssPattern kennt nur `url()`). Aktuell gibt es keine solchen Vorkommen
  (gegen den Bestand verifiziert), doch ein Rückfall in diesen Formen liefe unbemerkt durch.

  Empfehlung: Die realistischsten Varianten in die Muster aufnehmen (`location\s*=`, `\.(?:src|href)\s*=\s*['"\\`]/`,
  `(?:src|srcset|href|action|poster|data)\s*=\s*['"]/`, `@import\s*['"]/`, Attribut-Alternative für
  `*.html`, `fetch(`/`location.`-Alternativen für `*.razor`) oder die verbleibenden literalen
  Blindstellen analog zum Template-Join-Hinweis im `<remarks>`-Block (Zeilen 14–21) namentlich als
  dokumentierte Grenze nennen.

### VideoWebPlayerClientTests_RequestUriResolution.cs

- **Speculative Generality** — `RequestUriRecordingHandler` (Zeilen 69–72): Der optionale
  Konstruktorparameter `Func<HttpRequestMessage, HttpResponseMessage>? responder` samt Feld
  `_responder` wird von keinem der drei Tests mit einem Nicht-Default-Wert versorgt — konfigurierbare
  Antwort für einen hypothetischen Bedarf.

  Empfehlung: Parameter und Feld entfernen und die `[]`-Antwort direkt in `SendAsync` zurückgeben; bei
  späterem Bedarf lässt sich die Konfigurierbarkeit wieder hinzufügen.

## Verifikationshinweise (keine Befunde)

- **`continueWatching.attach`-Signaturänderung (`d7865ca`):** Einziger Aufrufer `VideoPlayer.razor:210`
  angepasst; positionale Zuordnung stimmt (`AuthToken ?? ""` → `bearerToken`, `currentPlaylistId`
  (`long?`) → `playlistId`). Kein Stale-Cache-Problem: `App.razor:15` referenziert das Skript über
  `AssetVersions.Url("js/continueWatching.js")`, das einen Content-Fingerprint (`?v=`) anhängt — nach
  der Änderung lädt der Browser garantiert die neue Signatur. `detach`-Aufruf unverändert kompatibel.
  Grep über das Repo: kein weiterer `continueWatching.attach`-Aufrufer.
- **Konventionstest-Mutationsprobe (durchgeführt):** Probe-Dateien mit allen neuen Varianten angelegt
  (`NavigateTo("/x")`, `href = '/x'` mit Whitespace, `url( '/x')`, `location.href = "/x"`,
  `fetch ('/api/x')`, `window.open(\`/admin/x\`)`, `xhr.open('GET', "/api/x")`, `url( /x)` in
  wwwroot-`*.css`) → Test schlägt fehl und listet jede Zeile korrekt auf. `bin/__probe.razor` mit
  `href="/x"` wurde korrekt ignoriert (Segment-Filter `bin`/`obj` greift). Probedateien anschließend
  vollständig entfernt, Test wieder grün.
- **`TrimStart('/')`-Auftragslage:** `PathAbsoluteEndpoint_IsNormalizedToRelative` treibt einen
  pfad-absoluten Endpunkt durch die echte Sendepipeline und schlägt ohne `TrimStart` fehl — die
  Normalisierung ist abgesichert (zusätzlich durch die beiden Auflösungstests und den
  OsInterface-Integrationstest, siehe Runde 1).
- **Release-Build:** `dotnet build VideoPlayer.sln -c Debug` fehlerfrei (0 Fehler; 139 Warnungen sind
  allesamt vorbestehende `BL0008`/Analyzer-Hinweise außerhalb des Diffs).
- **Testlauf:** `PathBaseUrlConventionTests` (1) + `RequestUriResolution` (3) +
  `MediaSearchSelectorTests` (7) + `VideoWebPlayerClientTests_PathBase` (1, OsInterface) = 12/12 grün
  (Debug, --no-build).
- **`update-progress.html` / `liveTv.js` / Stream-URLs:** Alle URL-Bildungen relativ
  (`api/updates/install`, `admin/updates`, `api/live-stream/live.m3u8`, `api/items/.../stream`),
  Auflösung gegen `<base href>` (`App.razor:9` = `PathBase + "/"`) bzw. Seiten-URL korrekt.
- **`backupUpload.js`:** `location.assign("admin/backups?...")` relativ, konsistent mit `CHUNK_URL`/
  `UPLOAD_URL`; `xhr.open('POST', CHUNK_URL)` relativ → löst gegen `document.baseURI` auf.

## Geprüfte Dateien

- `VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs`
- `VideoWebPlayer.Client/VideoWebPlayerClient.cs`
- `VideoWebPlayer/Components/Pages/Home/Home.razor`
- `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor`
- `VideoWebPlayer/wwwroot/js/backupUpload.js`
- `VideoWebPlayer/wwwroot/js/continueWatching.js`
- `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_PathBase.cs`
- `VideoWebPlayer.Tests/ClientLibrary/VideoWebPlayerClientTests_RequestUriResolution.cs`
- `VideoWebPlayer.Tests/Components/MediaSearchSelectorTests.cs`
- `VideoWebPlayer.Tests/PathBaseUrlConventionTests.cs`
- `docs/RELEASE_NOTES.md`

Kontext-Dateien (nicht im Diff, aber für die Bewertung gelesen): `VideoWebPlayer/Components/App.razor`
(`<base href>`, Skript-Referenzen), `VideoWebPlayer/Services/StaticAssetVersioner.cs` (Cache-Busting),
`VideoWebPlayer.Tests/Helpers/{DeviceClientTestBase,PairingWebApplicationFactory}.cs`,
`VideoWebPlayer.Tests/Infrastructure/Testing/OsInterfaceAttribute.cs`,
`VideoWebPlayer/wwwroot/update-progress.html`, `VideoWebPlayer/wwwroot/js/liveTv.js`,
`VideoWebPlayer/Components/Pages/LiveTv.razor`, weitere `VideoWebPlayerClient.*.cs`-Partial-Dateien
(Endpunkt-Bestand), alle `*.razor`/JS-Dateien mit `<script>`-Blöcken bzw. `location.*`-Aufrufen.
