# Interfaces

Die Interfaces des `VideoWebPlayerClient`; beide sind vom betroffenen Pfad nicht direkt betroffen
(kein `api/items`-Endpunkt im Contract), werden aber von derselben Klasse implementiert und laufen
über denselben Sendepfad (`SendRequestAsync`). Eine zentrale Normalisierung des `endPoint`-Parameters
würde indirekt auch ihre Aufrufe absichern.

## `IPlaylistApiClient`

Datei: `VideoWebPlayer.Client/IPlaylistApiClient.cs`
(implementiert von `VideoWebPlayerClient`; registriert `ServiceCollectionExtensions.cs:233`)

| Methode | Parameter | Rückgabewert | Zweck |
|---------|-----------|--------------|-------|
| `RequestPlaylistsAsync` | `long? genreId` | `Task<IEnumerable<DtoPlaylist>>` | Eigene Playlists |
| `RequestPublicPlaylistsAsync` | `long? genreId` | `Task<IEnumerable<DtoPlaylist>>` | Öffentliche Playlists |
| `SetPlaylistPublicAsync` | `long, DtoSetPlaylistPublicRequest` | `Task<DtoPlaylist>` | Öffentlich-Schalter |
| `RequestPlaylistAsync` | `long` | `Task<DtoPlaylist?>` | Einzelne Playlist |
| `CreatePlaylistAsync` | `DtoCreatePlaylistRequest` | `Task<DtoPlaylist>` | Playlist anlegen |
| `UpdatePlaylistAsync` | `long, DtoUpdatePlaylistRequest` | `Task<DtoPlaylist>` | Playlist ändern |
| `DeletePlaylistAsync` | `long` | `Task` | Playlist löschen |
| `RequestPlaylistEntriesPagedAsync` | `long, int, int, CancellationToken` | `Task<DtoPlaylistEntriesPagedResult>` | Einträge paged |
| `AddMediaToPlaylistAsync` | `long, DtoAddMediaToPlaylistRequest` | `Task<DtoPlaylistAddResult>` | Eintrag hinzufügen |
| `RemoveMediaFromPlaylistAsync` | `long, string, long, bool` | `Task` | Eintrag entfernen |
| `ReorderPlaylistEntryAsync` / `BatchReorderPlaylistEntriesAsync` / `MoveEntryToBeginningAsync` / `MoveEntryBetweenAsync` | div. | `Task`/`Task<...>` | Reihenfolge |
| `ChangeSortModeAsync` | `long, DtoChangeSortModeRequest` | `Task<DtoPlaylist>` | Sortiermodus |
| `SetPlaylistGenresAsync` / `ResetPlaylistGenresAsync` | `long, ...` | `Task<DtoPlaylist>` | Genre-Zuordnung |
| `RequestMaxSortOrderAsync` | `long` | `Task<long?>` | Max. SortOrder |
| `StartPlaylistAsync` | `long, long?` | `Task<DtoPlaylistPlaybackStart>` | Wiedergabe starten |
| `GetNextPlaylistEntryAsync` / `GetPreviousPlaylistEntryAsync` / `AdvancePlaylistAsync` | `long, long` | `Task<DtoPlaylistNavigationResult?>` | Wiedergabe-Navigation |
| `UploadPlaylistCoverAsync` / `RegeneratePlaylistCoverAsync` / `PreviewPlaylistCoverAsync` / `DeletePlaylistCoverAsync` | div. | `Task<DtoPlaylistCoverResult>`/`Task<DtoPlaylistCoverPreview>` | Cover-Verwaltung |

## `IProgramGuideApiClient`

Datei: `VideoWebPlayer.Client/IProgramGuideApiClient.cs`
(implementiert von `VideoWebPlayerClient`; registriert `ServiceCollectionExtensions.cs:234`)

| Methode | Parameter | Rückgabewert | Zweck |
|---------|-----------|--------------|-------|
| `RequestProgramGuideNowAsync` | `CancellationToken` | `Task<DtoProgramGuideNow>` | Programm jetzt |
| `RequestProgramGuideUpcomingAsync` | `int hours, CancellationToken` | `Task<DtoProgramGuideEntry[]>` | Kommendes Programm |
