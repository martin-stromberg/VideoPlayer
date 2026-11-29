# Code-Review

## Ergebnis

**Status:** Befunde vorhanden

## Befunde

### PathBaseUrlConventionTests.cs

- **Testqualität / falsch-positive Fläche** — Die Attribut-Alternative
  `(?:src|srcset|href|action|poster|data)\s*=\s*['"]/` in `RazorPattern` (Zeile 47) und
  `WebAssetPattern` (Zeile 57) hat keine linke Wortgrenze: Sie matcht jeden Bezeichner, der auf eines
  dieser Wörter *endet*, wenn ihm eine Zeichenkettenzuweisung mit führendem `/` folgt. Per
  Probe-Datei verifiziert: `string metadata = "/this-is-a-file-path-not-a-url";` in einem
  `.razor`-`@code`-Block, `string transaction = "/another-non-url";` (endet auf `action`) und
  `const formdata = '/not-a-url-either';` in einer `.js`-Datei werden alle als Verstoß gemeldet,
  obwohl es sich um Datei-/Arbeitspfade und nicht um URLs handelt. In einer Medienverwaltung, in der
  `...data`-/`...action`- benannte Variablen mit Pfaden wie `/Data/movies.json` oder `/usr/lib/...`
  plausibel sind, kann legitimer Code den Konventionstest fehlschlagen lassen — dieselbe
  Fehlalarm-Klasse, für die in Runde 1 der `bin`/`obj`-Ausschluss gefordert wurde. Entsprechend
  matcht `location(?:\.href|\.pathname)?\s*=\s*['"`]/` auch eine lokale Variable namens `location`
  (z. B. `string location = "/usr/lib/videos"` in `@code`), die keine Navigation ist.

  Empfehlung: Die Attribut-Alternative in beiden Mustern links begrenzen, z. B.
  `(?<![\w-])(?:src|srcset|href|action|poster|data)\s*=\s*['"]/` — das lässt `data = "/x"` (bares
  Attribut oder Variable exakt dieses Namens) weiter matchen, schließt aber `metadata`/`formdata`/
  `transaction` aus. Die verbleibende Restfläche (lokale Bezeichner exakt gleich `data`, `action`,
  `location` o. ä. mit `/`-String, die keine URL-Senke ist) analog zum bisherigen Vorgehen im
  `<remarks>`-Block als dokumentierte Grenze nennen.

## Verifikationshinweise (keine Befunde)

- **`DevicePairingTestHelpers` (`fa7f6ea`):** Die drei extrahierten Helfer sind Zeile für Zeile
  identisch mit dem entfernten `DeviceClientTestBase`-Code (ECDH nistP256, identische Request-Felder,
  `JsonSerializerDefaults.Web`, gleiche Token-Applikation, `CreateBootstrapTicketAsync` weiterhin
  `isAdmin: false` — unveränderte Vorbedingung). `DeviceClientTestBase`-Erben behalten ihre
  `protected`-Signaturen (instanz-`CreateUserAsync`/`CreateBootstrapTicketAsync` delegieren,
  statisches `PairDeviceAsync(client, ticket, deviceName)` delegiert) — keine Verhaltensänderung.
  `VideoWebPlayerClientTests_PathBase` nutzt die Helfer korrekt gegen `_factory.Services`.
- **`RequestUriRecordingHandler` ohne `responder` (`0763fe0`):** Parameter und Feld entfernt,
  `SendAsync` antwortet direkt mit `[]` — deckt sich mit der Empfehlung aus Runde 2.
- **`PathBaseUrlConventionTests`-Muster (`e161a62`, `5515d0b`) — Fangwirkung per Probe verifiziert:**
  Alle neuen Varianten schlagen an: `poster=`/`data=`/`srcset=`/`action=`-Attribute,
  `location = '/x'` bare, `location.pathname = '/x'`, `el.src =`/`el.href =` in Razor-`<script>`,
  `xhr.open('GET', '/x')`, `video.src = '/x'` in `*.js`, `@import '/x'` in `*.css`, `src=`/`data=` in
  `*.html`. `<remarks>`-Block (Zeilen 14–29) beschreibt die verbleibenden Blindstellen
  (variablenvermittelte URLs, Template-Joins, Konkatenation, URL-Parameter an ungesehenen
  Aufrufstellen) zutreffend — sie deckt auch die nicht gemusterten Senken `import()`/`sendBeacon()`/
  `EventSource`/`Worker`/`WebSocket` ab, von denen keine im Bestand existiert.
- **Runde-1/2-Befunde erledigt:** `continueWatching.attach` ohne `baseUrl` — einziger Aufrufer
  `VideoPlayer.razor:210` positionell konsistent (`AuthToken ?? ""` → `bearerToken`,
  `currentPlaylistId` (`long?`) → `playlistId`); kein weiterer Aufrufer im Repo; Skript-Referenz über
  `AssetVersions.Url` (Content-Fingerprint) → kein Stale-Cache. `backupUpload.js:87,94`
  `location.assign("admin/backups?...")` relativ → löst gegen `<base href>` (PathBase + "/") auf.
  `Home.razor:45` CSS-`url('api/pictures/...')` relativ → löst gegen `document.baseURI`;
  `@inject HttpClient Http` entfernt, keine Restverwendung in der Datei.
- **`TrimStart('/')` in `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:113`):** Sämtliche ~50
  Endpunkt-Literale des Clients relativ (Konventionstest + Volltextsuche); `https://`-Absolute,
  `//host`- und leere Endpunkte unproblematisch bzw. in sichere Richtung normalisiert. Alle
  `Http*Async`-Helfer laufen durch `SendRequestAsync` — die Normalisierung sitzt am einzigen
  Request-Bau-Punkt.
- **Gesamt-Diff:** Nur auftragsbezogene Dateien plus `docs/RELEASE_NOTES.md` (EN+DE-Eintrag);
  Arbeitsbaum-Änderungen an `tasks.md`/`todo.md` und die Review-Dokumente sind Lifecycle-Buchhaltung.
  Keine Änderung außerhalb des Auftrags ohne eigenen Commit (Nebenbefund `@inject HttpClient` in
  `1400b1d` separat committed).
- **Testlauf (selbst ausgeführt, Debug):** `PathBaseUrlConventionTests` (1) +
  `RequestUriResolution` (3) + `MediaSearchSelectorTests` (7) +
  `VideoWebPlayerClientTests_PathBase` (1, OsInterface) = 12/12 grün. `dotnet build
  VideoWebPlayer.Tests` fehlerfrei. Probe-Dateien nach der Mutationsprobe vollständig entfernt.
- **Scan-Vollständigkeit:** Keine `.razor`-Dateien außerhalb `Components/`, keine `*.css` in
  `Components/` ohne `.razor.css`-Suffix; `wwwroot/js/vendor/` enthält nur `hls.min.js` (excluded)
  + Lizenz-`txt` (nicht gescannt); `update-progress.html` nutzt ausschließlich relative
  `api/updates/install`/`admin/updates`/`./`-Konstanten.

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
- `VideoWebPlayer.Tests/Helpers/DeviceClientTestBase.cs`
- `VideoWebPlayer.Tests/Helpers/DevicePairingTestHelpers.cs`
- `VideoWebPlayer.Tests/PathBaseUrlConventionTests.cs`
- `docs/RELEASE_NOTES.md`

Kontext-Dateien (nicht im Diff, für die Bewertung gelesen): `VideoWebPlayer/Components/App.razor`
(`<base href>`), `VideoWebPlayer.Tests/Helpers/PairingWebApplicationFactory.cs`,
`VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs` (BaseAddress-Aufbau),
`VideoWebPlayer/wwwroot/update-progress.html`, `VideoWebPlayer/wwwroot/js/liveTv.js`,
alle `*.razor`/JS/CSS-Dateien des Scans (Volltext-Quercheck auf URL-Senken),
`docs/features/task/.../review-code.{1,2}.md` (Vorrunden-Kontext).
