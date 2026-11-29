# Übersetzte Anforderung: PathBase-sichere API-URLs — Abruf der Quelleninhalte unter Reverse-Proxy-Unterpfad

GitHub-Issue: martin-stromberg/VideoPlayer#389. Fehlerbehebung (Bugfix), Version 1.17.0 betroffen.

### Fachliche Zusammenfassung

Wird die Anwendung hinter einem Reverse Proxy unter einem Unterpfad betrieben (`PathBase`, z. B. `http://meinserver/videoplayer/`, Konfiguration gemäß `docs/INSTALL_Server.md`, Variante B2), bleibt die Übersichtsseite einer Medienquelle (`mediasource/{id}`) leer, weil der API-Aufruf `/api/items` außerhalb der PathBase landet und vom Proxy nicht zur Anwendung geroutet wird (404). Ursache ist im Code verifiziert: `VideoWebPlayerClient.RequestItemsCoreAsync` baut den Endpunkt als einziger Client-Endpunkt mit führendem Slash (`VideoWebPlayer.Client/VideoWebPlayerClient.cs:698`); `HttpClient` ersetzt bei pfad-absoluten Request-URIs den kompletten Pfad der `BaseAddress` und verliert so das PathBase-Präfix. Zu beheben sind alle pfad-absoluten URL-Bildungen, damit API-Aufrufe relativ zur Basis-URL inklusive PathBase aufgelöst werden.

### Fachlicher Scope

- **Verarbeitungseinheit:** Ein API-Aufruf des `VideoWebPlayerClient` — konkret der Aufruf des `api/items`-Endpunkts beim Seitenladen der Quellen-Übersicht (ungültig pro Request). Erweitert auf jede URL-Bildung im Client/UI, die pfad-absolut gegen die Basis-URL aufgelöst wird (Scope: alle Endpunkt- und Ressourcen-URLs, die relativ zur PathBase auflösbar sein müssen).
- **Auslösende Ereignisse:**
  - Öffnen einer Medienquelle im Programmmenü → initiale Seitenladung der Filmliste (`MediaSourceDetailsViewModel.LoadNextPageAsync` → `RequestSourceItems` → `RequestItemsCoreAsync`).
  - Auswahl eines Genres oder Sucheingabe in der Quellen-Übersicht → erneuter `api/items`-Aufruf mit `genreId`- bzw. `search`-Parameter.
  - Quellenübergreifende Namenssuche in `MediaSearchSelector.razor` (Zeile 113) → `RequestItemsAsync` → derselbe URL-Builder.
  - Rendern der Startseite mit Hero-Hintergrund (`Home.razor:46`) — zweite verifizierte Stelle mit pfad-absoluter URL.
- **Erwartete Wirkung:** Die Filmliste einer geöffneten Quelle wird unter PathBase-Betrieb vollständig geladen und angezeigt; Genre-Filter und Suche funktionieren; Filme sind aufrufbar. Alle vom Client gesendeten Requests bleiben innerhalb der PathBase (`{PathBase}/api/...` statt `/api/...`). Sichtbar für den Nutzer: keine leere Liste, kein „An unhandled error has occurred"-Fehlerbildschirm.
- **Umgang mit fehlenden Objekten:**
  - PathBase-Konfiguration: existiert bereits (`app.UsePathBase` in `WebApplicationExtensions.cs:47-51`, Konfigurationsschlüssel `PathBase`; `BaseAddress` enthält die PathBase, `ServiceCollectionExtensions.cs:186-219`; `<base href>` in `App.razor:9`). Wiederverwenden — keine neue Konfiguration erzeugen.
  - Reverse-Proxy-Umgebung zur Verifikation: Voraussetzung des gemeldeten Fehlers; für Tests ggf. simulieren (BaseAddress mit Pfad-Anteil), nicht als Infrastruktur-Feature erzeugen.
- **Scope-Ausschlüsse:**
  - Keine Änderung an der Reverse-Proxy-Dokumentation oder am `UsePathBase`-Mechanismus selbst — die Infrastruktur ist korrekt, nur einzelne URL-Bildungen sind fehlerhaft.
  - Keine Umstellung der serverseitig in DTOs gebauten URLs (`ItemsController` erzeugt `Url = $"movie/{m.Id}"` u. ä., `SourceGenresController` `IconUrl = "images/genres/..."`) — diese sind bereits relativ und lösen gegen `<base href>` korrekt auf.
  - Keine Änderung am Fehlerbehandlungs-Design der Seite (initiales stillschweigendes Abfangen vs. propagierter Fehler bei Genre-Auswahl) — nur verifiziert dokumentieren, nicht umbauen (siehe Offene Fragen).
  - Keine Absicherung aller denkbaren Reverse-Proxy-Szenarien (z. B. Pfad-Rewriting im Proxy) — Scope ist die korrekte URL-Auflösung auf Anwendungsseite.

### Betroffene Klassen und Komponenten

Verifiziert betroffen bzw. zu ändern:

- `VideoWebPlayer.Client/VideoWebPlayerClient.cs` — `RequestItemsCoreAsync` (Zeile 696-708): `var url = $"/api/items?page={page}&size={size}";` ist die einzige pfad-absolute Endpunkt-URL im gesamten Client (per Suche über alle Partial-Dateien verifiziert: `VideoWebPlayerClient.cs`, `VideoWebPlayerClient.Playlists.cs`, `VideoWebPlayerClient.Pairing.cs`). Aufrufer:
  - `RequestSourceItems` (Zeile 719-720) — Quellen-Browsing mit Genre-Filter.
  - `RequestItemsAsync` (Zeile 784-785) — quellenübergreifende Namenssuche (`MediaSearchSelector.razor:113`).
- `VideoWebPlayer/Components/Pages/Home/Home.razor` — Zeile 46: `heroBackgroundStyle = $"--home-hero-image: url('/api/pictures/hero-background?...')"` — CSS-URL mit führendem Slash, verliert browserseitig die PathBase (zweite verifizierte Instanz desselben Fehlermusters).
- `VideoWebPlayer/ViewModels/MediaSourceDetailsViewModel.cs` — `LoadNextPageAsync` (Zeile 87-124): propagiert die `HttpRequestException`; selbst nicht zu ändern, aber Kontext der Fehlerwirkung.
- `VideoWebPlayer/Components/Pages/MediaSources/MediaSourceDetails.razor` — Fehlerasymmetrie hier verankert: `OnAfterRenderAsync` (Zeile 86-122) fängt die Exception des initialen Ladens in `catch (Exception ex)` ab (Zeile 114-117, nur `Console.WriteLine` → Liste bleibt still leer), während `OnGenreSelected` (Zeile 160-167) unbehandelt propagiert → „unhandled error". Verifizierte Antwort auf die offene Frage des Issues, warum das Verhalten unterschiedlich sichtbar ist.

Geprüft und nicht betroffen (relativ bzw. `ToAbsoluteUri`-basiert):

- `NavigateTo`-Aufrufe in allen Komponenten (relativ, z. B. `MediaSourceDetails.razor:141`, `PlaylistDetail.razor`).
- Bild-/Stream-URLs in `MediaSourceDetails.razor:132` (`api/pictures/...`), `MovieCollectionDetails.razor:321-405` (`api/pictures/...`, `api/items/movie/{id}/stream`), `LiveTv.razor:252` (`api/live-stream/live.m3u8`), `TVShowDetails.razor:343-389` (`nav.ToAbsoluteUri`), `MediaSourceAdmin*.razor` (`api/sourceicons/...`).
- `wwwroot/update-progress.html` — `api/updates/install` und `./` relativ.
- SignalR-Hub `MediaUpdateHub` — serverseitiges `app.MapHub("/hubs/mediaupdate")` (`WebApplicationExtensions.cs:130`) unterliegt `UsePathBase`; kein anwendungsinterner Client verbindet sich mit pfad-absoluter URL.
- Serverseitige Redirects nutzen bereits `Request.PathBase` (`BackupsController.cs:69`, `UpdatesController.cs:135,141`, `FirstUserRedirectMiddleware.cs:90-91`).

Tests:

- `VideoWebPlayer.Tests` — neuer Regressionstest, der sicherstellt, dass die vom `VideoWebPlayerClient` gebauten Request-URIs relativ zur `BaseAddress` inklusive Pfad-Anteil aufgelöst werden (z. B. `BaseAddress` `https://host/videoplayer/` + Fake-`HttpMessageHandler`, der die effektive Request-URI prüft). Sinnvoll: Test gegen alle Client-Endpunkte oder zumindest `RequestSourceItems`/`RequestItemsAsync`, damit ein erneuter führender Slash künftig fehlschlägt.

### Implementierungsansatz

- Minimal-Fix: führenden Slash in `RequestItemsCoreAsync` entfernen (`"api/items?..."` statt `"/api/items?..."`), analog allen übrigen Endpunkten des Clients. Erwartung des Issues (und robuster gegen künftige Verstöße): zusätzlich oder alternativ eine zentrale Normalisierung im Sendepfad — `SendRequestAsync` (`VideoWebPlayerClient.Pairing.cs:108-114`) ist die gemeinsame Stelle, durch die jeder Request läuft; dort ein führender `TrimStart('/')` o. ä. würde alle Endpunkte absichern. Entscheidung Minimal-Fix vs. zentrale Normalisierung in der Planung treffen.
- `Home.razor:46`: führenden Slash der CSS-URL entfernen (`url('api/pictures/hero-background?...')`), damit die URL gegen `<base href>` inklusive PathBase aufgelöst wird.
- Absichernde Prüfung vor Abnahme: Verzeichnisweite Suche nach weiteren pfad-absoluten URLs (Patterns `"/api/`, `url('/`, `src="/`, `href="/`, `fetch('/`) — bereits als Bestandteil dieser Übersetzung durchgeführt, Befund oben; bei der Umsetzung erneut gegen den finalen Stand prüfen.
- Keine neuen Klassen, Interfaces oder Enums erforderlich; keine Datenmodell-/EF-Änderungen; keine Berechtigungsänderungen.
- Abhängigkeiten: `HttpClient.BaseAddress`-Auflösung (RFC-3986-Semantik: pfad-absolute Request-URIs ersetzen den Basispfad) — bestehender Mechanismus in `ServiceCollectionExtensions.cs:186-219` bleibt unverändert.

### Konfiguration

Keine neue Konfiguration. Die bestehende `PathBase`-Konfiguration (`appsettings.Local.json` bzw. Umgebungsvariable `PathBase`, dokumentiert in `docs/INSTALL_Server.md`, Variante B2) wird unverändert weitergenutzt.

### Offene Fragen

- **Zentrale Normalisierung:** Nur den Slash am einen Fundort entfernen, oder den Sendepfad (`SendRequestAsync`/`Http*Async`-Helfer) so normalisieren, dass pfad-absolute Endpunkte künftig nicht mehr durchrutschen? Letzteres ist defensiver, verändert aber den Vertrag der `endPoint`-Parameter (die XML-Docs sprechen von „relative API endpoint" — ein führender Slash wäre dann formal zulässig und würde korrigiert statt fehlzuschlagen).
- **`Home.razor`-Hero-Bild mitbeheben?** Gleiche Fehlerklasse, kleine eigenständige Stelle — im selben Fix mitziehen (empfohlen, ein Commit je Befund) oder als separaten Folgepunkt ausgliedern? Da die Änderung außerhalb des wörtlichen Auftrags liegt, gemäß AGENTS.md in eigenem Commit dokumentieren.
- **Fehlerasymmetrie der Quellen-Übersicht:** Das initiale Laden fängt die Exception still ab (`Console.WriteLine`), Genre-/Such-Aktionen propagieren sie als „unhandled error". Nach dem Fix entfällt das Symptom — soll die inkonsistente Fehlerbehandlung selbst vereinheitlicht werden (z. B. einheitliche Fehleranzeige statt stillem `catch`), oder bleibt sie bestehen? Verhalten ist im Issue nicht angefordert.
- **Reproduktionsumgebung:** Die Proxy-Topologie des Kunden (`location /videoplayer/` mit URI-losem `proxy_pass`, wie in `INSTALL_Server.md` B2 beschrieben) ist aus dem Issue abgeleitet, nicht bestätigt. Für die Abnahme genügt der Unit-/Ebene-Nachweis der Request-URI; eine End-to-End-Reproduktion mit echtem Reverse Proxy und PathBase wäre zusätzlich möglich, ist aber nicht Voraussetzung.
