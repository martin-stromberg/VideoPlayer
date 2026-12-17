# Querschnitt: Authentifizierung, Autorisierung und HTTP-Nutzung

## Authentifizierung und Autorisierung

| Fundstelle | Aktuelle Umsetzung |
|---|---|
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:67-69` | Policy `AdminOnly` verlangt Claim `IsAdmin=True`. |
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:84-124` | Cookie als Default Auth-Scheme, External als Sign-In-Scheme; Identity-Cookies plus JwtBearer. JWT validiert Issuer/Audience/Expiry/SigningKey; Query-Token-Übernahme nur auf MediaUpdate-Hub-Pfad. |
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:126-158` | Application Cookie und Antiforgery-Cookie-Flags/Pfade konfiguriert. |
| `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:165-168` | Identity Core, EF Stores, SignInManager, Default Token Providers, bestätigtes Konto erforderlich. |
| `VideoWebPlayer/Extensions/WebApplicationExtensions.cs:116-121` | Authentifizierung, Autorisierung, Backup-/Restore-/First-User-Middleware und Antiforgery in der Pipeline. |
| `VideoWebPlayer/Extensions/WebApplicationExtensions.cs:131-132` | MediaUpdate SignalR Hub verlangt authentifizierten JWT-Bearer. |
| `VideoWebPlayer/Controllers/Attributes/BearerTokenCheckAttribute.cs:20-58` | MVC-Actionfilter liest Authorization Header, optional Query `access_token`, validiert JWT und setzt bei fehlender/ungültiger Authentifizierung 401. |
| `VideoWebPlayer/Controllers/UpdatesController.cs:13`; `VideoWebPlayer/Controllers/BackupsController.cs:15` | `Authorize(Policy="AdminOnly")` auf Updates- und Backup-Controller. |
| `VideoWebPlayer/Controllers/AdminSourcesController.cs:13`; `ActorsController.cs:16`; `ContinueWatchingController.cs:16`; `EpisodesController.cs:15`; `FavoritesController.cs:12`; `HomeController.cs:11`; `ItemsController.cs:15`; `LiveStreamController.cs:20`; `PicturesController.cs:15`; `PlaylistsController.cs:19`; `ProgramGuideController.cs:15`; `SourceGenresController.cs:18`; `SourcesController.cs:14`; `SourceIconsController.cs:13`; `UnlockedMediaController.cs:15` | `BearerTokenCheck`-Attributfilter schützt die genannten Controller. |
| `VideoWebPlayer/Components/Account/IdentityComponentsEndpointRouteBuilderExtensions.cs:28-102` | Login-/Logout-/External-Login Endpunkte verwenden SignInManager und Redirect-/Challenge-Antworten; Management-Endpunkte ab Zeile 106 liegen in einer autorisierten Gruppe. Einzelne Login-/Account-POSTs rufen `.DisableAntiforgery()` auf. |
| `VideoWebPlayer/Components/Routes.razor:4-7` | Router nutzt `AuthorizeRouteView`; `NotAuthorized` rendert RedirectToLogin. |
| `VideoWebPlayer/Services/Authentication/IAuthService.cs:59-90,163-195` | Tokenservice stellt Claims aus User-ID, E-Mail, Name, Admin-Flag aus; `AuthService` validiert Passwort oder verlangt Administrator für Impersonation. |
| `VideoWebPlayer/Services/Authentication/InternalVideoWebPlayerClient.cs:44-166` | Client erzeugt für Web-Benutzer impersoniertes Bearer-Token vor GET/POST/PUT/PATCH/DELETE und optionaler Playlist-Navigation. |

## HttpClient und Requests

Die Anwendungsregistrierung in `VideoWebPlayer/Extensions/ServiceCollectionExtensions.cs:171-194,243` enthält drei HttpClientFactory-Konfigurationen: `Internal` (User-Agent und optionaler Web-API-Key), `FfmpegTools` und `Tmdb`; der scoped Standard-HttpClient wird aus `Internal` erstellt und erhält seine BaseAddress aus Navigation, aktuellem Request inkl. PathBase oder `App:BaseUrl`. Fachliche Nutzungen sind `VideoWebPlayer/Services/FfmpegToolDownloadService.cs:271`, `TmdbAgeRatingService.cs:178` und `MediaSourceClassifier` (injizierter `HttpClient`, Konstruktor in `VideoWebPlayer/Services/MediaSourceClassifier.cs:69`). `VideoWebPlayer/Services/Updates/VideoWebPlayerUpdateSourceFactory.cs:39` baut separat einen `HttpClient` mit `SocketsHttpHandler` und `PooledConnectionLifetime=10 min`.

Alle HTTP-Aufrufe der Client-Bibliothek verwenden gemeinsam `VideoWebPlayer.Client/VideoWebPlayerClient.cs` (HttpClient-Feld/Konstruktor Zeilen 24-33, Antwort-/Fehler-/Retry-Hilfen ab Zeile 127, HTTP-Verb-Hilfen Zeilen 158-277). Fachliche Endpoint-Aufrufe sind in den partiellen Dateien:

| Datei | Endpunktgruppen bzw. Muster |
|---|---|
| `VideoWebPlayer.Client/VideoWebPlayerClient.cs` | Auth/Login, Health, Sources, SourceGenres, Actors, recent Items, Continue Watching, Favorites, UnlockedMedia, Medien- und Bild-/Icon-Endpunkte; aufrufende Methoden ab Zeilen 298 und 398 ff., 417 ff., 620 ff., 707 ff., 916 ff. |
| `VideoWebPlayer.Client/VideoWebPlayerClient.Pairing.cs:110-200` | Einziger direkter `httpClient.SendAsync`-Pfad: Pairing exchange/bootstrap, Refresh, Logout; jedes Request wird mit `X-API-Key` ergänzt, falls DeviceToken gesetzt ist. |
| `VideoWebPlayer.Client/VideoWebPlayerClient.Playlists.cs` | Playlist lesen/schreiben, Cover, Einträge, Genres, Sortierung und Wiedergabe; alle über gemeinsame HTTP-Hilfen außer spezieller Wiedergabe-Navigation, die ebenfalls `SendRequestAsync` nutzt. |
| `VideoWebPlayer.Client/VideoWebPlayerClient.ProgramGuide.cs` | GET `/api/program-guide/now` und `/upcoming`. |
| `VideoWebPlayer.Client/VideoWebPlayerClient.SeasonalGenres.cs` | GET `/api/home/seasonal-genres`. |

Komponenten rufen den Client über DI auf, z. B. `VideoWebPlayer/Components/Shared/Media/VideoPlayer.razor:8`; DI-Registrierung der Interfaces ist in `ServiceCollectionExtensions.cs:226-233`. Bei `HttpRequestException` werden HTTP-Statuscodes teils nach fachlichen Meldungen abgebildet, u. a. `VideoWebPlayer/ViewModels/MediaAccessErrorMessages.cs:39-46` und `LiveTvErrorMessages.cs:41`.

## API-/Middleware-Antworten und Statusverträge

`WebApplicationExtensions.cs:64-75` setzt 400 bei ungültigem/fehlendem Host. `RestoreInProgressMiddleware` beantwortet Restore-Konflikte mit 503 (`VideoWebPlayer/Services/Backups/RestoreInProgressMiddleware.cs:34`). Der Auth-Filter antwortet 401; Controller liefern daneben explizite 400/403/404/500 sowie 204/304 (z. B. `EpisodesController.cs:59-98`). API-Verträge sind durch `ApiDocumentationContractTests_Runtime` und Controller-Tests abgesichert; konkrete Testklassen stehen in `tests.md`.
