# Datenmodelle: DTOs des betroffenen Aufrufpfads

Keine EF-/Datenbank-Änderungen nötig (Bugfix an URL-Bildungen). Die aufgeführten DTOs fließen
durch den betroffenen `api/items`-Aufruf bzw. die Quellen-Seite.

## `MediaEntryDto`

Datei: `VideoWebPlayer.Client/Models/MediaEntryDto.cs`
(Namespace `VideoWebPlayer.Controllers.Models` — wird client- und serverseitig geteilt;
Rückgabetyp von `RequestItemsCoreAsync` bzw. `List<MediaEntryDto>`)

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `Type` | `string` | Medientyp (Movie, TVShow-Collection, ...) |
| `Id` | `long` | ID des Eintrags |
| `Title` | `string` | Titel |
| `Description` | `string?` | Beschreibung |
| `Url` | `string?` | Relativer Deeplink (`movie/{id}` etc., serverseitig in `ItemsController.cs:265-394` relativ gebaut; `MediaSourceDetails.razor:241` nutzt ihn direkt als `href`) |
| `CreatedAt` | `DateTime` | Erstellungszeitpunkt |
| `PictureId` | `long?` | Poster-Bild-ID (`GetPosterUrl` → `api/pictures/{id}`) |
| `ItemCount` | `int` | Anzahl enthaltener Einträge (Collection-Indikator) |
| `WatchedAt` | `DateTime?` | Letzter Gesehen-Zeitpunkt |

## `DtoMediaSource`

Datei: `VideoWebPlayer.Client/Models/DtoSource.cs` (Namespace `VideoWebPlayer.Client.Models`,
Basisklasse `DtoMediaEntry`; Ergebnis von `RequestSourceAsync`/`RequestSourcesAsync`)

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `CreatedAt` | `DateTime` | Erstellungszeitpunkt |
| `ClassifiedAt` | `DateTime?` | Letzte Klassifizierung |
| `Changed` | `bool` | Quelle seit letztem Scan geändert |
| `LastScannedAt` | `DateTime?` | Letzter Scan |
| `IconPictureId` | `long?` | Icon-Bild (`api/sourceicons/{id}`) |
| `HiddenInMenu` | `bool` | Quelle im Navigationsmenü ausblenden |
| *(geerbt)* `Id`, `Name` | via `DtoMediaEntry` | Identität/Name der Quelle |

## `SourceGenresDto`

Datei: `VideoWebPlayer.Client/Models/DtoSource.cs` (Ergebnis von `RequestSourceGenresAsync`)

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `SourceId` | `long` | ID der Quelle |
| `SourceName` | `string` | Name der Quelle |
| `Genres` | `List<GenreDto>` | Verfügbare Genres der Quelle |

## `GenreDto`

Datei: `VideoWebPlayer.Client/Models/DtoSource.cs`

| Eigenschaft | Typ | Beschreibung / Zweck |
|-------------|-----|----------------------|
| `Id` | `long` | Genre-ID (Filter-Parameter `genreId` des `api/items`-Aufrufs) |
| `Name` | `string` | Genre-Name |
| `IconUrl` | `string?` | `images/genres/{key}{ext}` relativ (`SourceGenresController.cs:191`) |
