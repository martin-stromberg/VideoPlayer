# Datenmodell — `DateTime`-/`DateTime?`-Spalten-Audit (Issue #270)

Vollständige Liste aller persistierten `DateTime`-/`DateTime?`-Eigenschaften der
`ApplicationDbContext`-Entitäten (Stand Commit `32ea227`). Erfasst wurden alle Klassen unter
`VideoWebPlayer/Data/` mit `DbSet` im Kontext. `DateTimeOffset`-, `DateOnly`- und
`TimeOnly`-Eigenschaften sind separat am Ende aufgeführt (nicht Teil des Problems).

**Gesamtbefund:** 79 persistierte `DateTime`/`DateTime?`-Spalten in 32 Entitätstypen:
- **61 Spalten mit UTC-Semantik**, davon **3 bereits konvertiert** (`ProgramSlot`, Issue #260)
  → **58 noch zu konvertierende UTC-Kandidaten**
- **18 Spalten ohne UTC-Semantik** (unberührt lassen): `Genre.StartDate`/`EndDate` (2),
  `ReleaseDate`/`PremieredAt`/`EndedAt` an den 5 `MediaBaseEntry`-Erben (15),
  `RecentEntry.PublishedAt` (1, hybrid — siehe offene Frage)

## Vererbung / Mapping-Grundlagen

- `MediaEntry` (Basis von `MediaSource`, `MediaCollection`, `MediaItem`) und `MediaBaseEntry`
  (Basis von `Movie`, `TVShow`, `TVShowSeason`, `TVShowEpisode`, `MovieCollection`) sind **reine
  CLR-Basisklassen, keine EF-Vererbungshierarchien** — im `ApplicationDbContextModelSnapshot`
  gibt es keinen `MediaEntry`-/`MediaBaseEntry`-Entitätstyp und keine Discriminators. Jeder
  konkrete Typ hat eine eigene Tabelle mit eigenen Spalten; geerbte Properties sind im
  EF-Modell eigenständige Properties je Entität.
- `Setup`-Tabelle ist eine Einzeilen-Tabelle (`DbSet<Setup> Setups`), enthält zusätzlich 4
  `TimeOnly`-Spalten (kein `DateTime`, nicht betroffen).

## UTC-Kandidaten (Schreibseite verifiziert: `DateTime.UtcNow`, `TimeProvider.GetUtcNow().UtcDateTime`, `*LastWriteTimeUtc` oder explizit normalisiert)

| Entität (Tabelle) | Property | CLR-Typ | Nullable | `*Configuration` vorhanden | Schreibquelle (Beleg) |
|---|---|---|---|---|---|
| `Actor` (`VideoWebPlayer/Data/Actor.cs:39`) | `CreatedAt` | `DateTime` | nein | ja (`ActorConfiguration`) | `MediaSourceClassifier.cs:1626` `DateTime.UtcNow` |
| `BackupOperationHistory` (`Data/BackupOperationHistory.cs:16`) | `StartedAtUtc` | `DateTime` | nein | ja | Parameter `startedAtUtc` ← `DateTime.UtcNow` (`VideoWebPlayerBackupFacade.cs:69,106,265,297`, `VideoWebPlayerAutomaticBackupRunner.cs:52`) |
| `BackupOperationHistory` (`Data/BackupOperationHistory.cs:21`) | `CompletedAtUtc` | `DateTime?` | ja | ja | `BackupOperationHistoryService.cs:35` `DateTime.UtcNow` |
| `BackupSettings` (`Data/BackupSettings.cs:46`) | `UpdatedAtUtc` | `DateTime` | nein | ja | `BackupSettingsService.cs:42,57,79` `DateTime.UtcNow` + Entity-Default |
| `BlockedLoginIp` (`Data/BlockedLoginIp.cs:15`) | `BlockedAtUtc` | `DateTime` | nein | ja | `LoginIpBlockService.cs:160` `DateTime.UtcNow` |
| `ContinueWatchingEntry` (`Data/Entities/ContinueWatchingEntry.cs:54`) | `UpdatedAt` | `DateTime` | nein | ja | `ContinueWatchingService.cs:440,448,502,516,1149` `DateTime.UtcNow` |
| `FavoriteEntry` (`Data/FavoriteEntry.cs:47`) | `CreatedAt` | `DateTime` | nein | **nein** | `FavoritesService.cs:62,98` `DateTime.UtcNow` + Entity-Default |
| `MediaCollection` (erbt `MediaEntry.CreatedAt`, `Data/MediaEntry.cs:28`) | `CreatedAt` | `DateTime` | nein | ja (`MediaCollectionConfiguration`) | `LocalMediaSourceReader.cs:107` `Directory.GetLastWriteTimeUtc`; `SftpMediaSourceReader.cs:64,76` `entry.LastWriteTimeUtc` |
| `MediaCollection` (erbt `MediaEntry.ClassifiedAt`, `Data/MediaEntry.cs:32`) | `ClassifiedAt` | `DateTime?` | ja | ja | `MediaSourceClassifier.cs:385,441` `DateTime.UtcNow` |
| `MediaCollection` (`Data/MediaCollection.cs:22`) | `LastScannedAt` | `DateTime?` | ja | ja | `MediaSourceScanner.cs:220,282` `nowUtc` (=`GetUtcNow().UtcDateTime`) |
| `MediaCollection` (`Data/MediaCollection.cs:26`) | `ScanDueAt` | `DateTime?` | ja | ja | `MediaSourceScanner.cs:84,93,221,244,252,283` `nowUtc`; Sentinel `DateTime.MinValue` (`MediaSourceScanner.cs:162`) |
| `MediaItem` (erbt `MediaEntry.CreatedAt`) | `CreatedAt` | `DateTime` | nein | ja (`MediaItemConfiguration`) | `LocalMediaSourceReader.cs:119` `File.GetLastWriteTimeUtc`; `SftpMediaSourceReader.cs:128,146` `entry.LastWriteTimeUtc`; Rundung auf Minuten in `ApplicationDbContext.EnsureMediaItemExistsAsync` (Z. 566,575) |
| `MediaItem` (erbt `MediaEntry.ClassifiedAt`) | `ClassifiedAt` | `DateTime?` | ja | ja | `MediaSourceClassifier.cs:326,378,434` `DateTime.UtcNow` |
| `MediaItem` (`Data/MediaItem.cs:31`) | `DurationProbedAt` | `DateTime?` | ja | ja | `MediaDurationProbeService.cs:112,371` `_timeProvider.GetUtcNow().UtcDateTime` |
| `MediaSource` (erbt `MediaEntry.CreatedAt`) | `CreatedAt` | `DateTime` | nein | **nein** | `ApplicationDbContext.AddMediaSourceAsync` `Data/ApplicationDbContext.cs:253` `DateTime.UtcNow` (einzige Anlegestelle: `MediaSourceAdminDetails.razor:335`, `FileSystemDemoDataSetService.cs:148`) |
| `MediaSource` (erbt `MediaEntry.ClassifiedAt`) | `ClassifiedAt` | `DateTime?` | ja | **nein** | derzeit **nie mit Wert beschrieben** (nur Schema-Spalte; Scanner setzt `ClassifiedAt` nur auf `MediaCollection`) |
| `MediaSource` (`Data/MediaSource.cs:44`) | `LastScannedAt` | `DateTime?` | ja | **nein** | `MediaSourceScanner.cs:66` `nowUtc`; `MediaSourceAdmin.razor:199` `DateTime.MinValue` (Reset-Sentinel); `MediaSourceExtensions.cs:26` kopiert Wert |
| `Movie` (erbt `MediaBaseEntry.CreatedAt`, `Data/MediaBaseEntry.cs:43`) | `CreatedAt` | `DateTime` | nein | ja (`MovieConfiguration`) | `MediaSourceClassifier.cs:933,1626` `DateTime.UtcNow`; Test-Seeds `UtcNow` |
| `Movie` (erbt `MediaBaseEntry.ClassifiedAt`, `Data/MediaBaseEntry.cs:47`) | `ClassifiedAt` | `DateTime?` | ja | ja | derzeit **nie beschrieben** (nur Schema-Spalte) |
| `Movie` (`Data/Movie.cs:74`) | `AgeRatingClassifiedAt` | `DateTime?` | ja | ja | `MediaSourceClassifier.cs:878,1958` `DateTime.UtcNow` |
| `Movie` (`Data/Movie.cs:79`) | `ActorsClassifiedAt` | `DateTime?` | ja | ja | `MediaSourceClassifier.cs:1727` `DateTime.UtcNow` |
| `TVShow` (erbt `MediaBaseEntry.CreatedAt`) | `CreatedAt` | `DateTime` | nein | **nein** | `MediaSourceClassifier.cs:631` `DateTime.UtcNow` |
| `TVShow` (erbt `MediaBaseEntry.ClassifiedAt`) | `ClassifiedAt` | `DateTime?` | ja | **nein** | derzeit **nie beschrieben** |
| `TVShow` (`Data/TVShow.cs:60`, `IAgeRated.cs:28`) | `AgeRatingClassifiedAt` | `DateTime?` | ja | **nein** | `MediaSourceClassifier.cs:540,2006` `DateTime.UtcNow` |
| `TVShowSeason` (erbt `MediaBaseEntry.CreatedAt`) | `CreatedAt` | `DateTime` | nein | ja (`TVShowSeasonConfiguration`) | `MediaSourceClassifier.cs:853` `DateTime.UtcNow` |
| `TVShowSeason` (erbt `MediaBaseEntry.ClassifiedAt`) | `ClassifiedAt` | `DateTime?` | ja | ja | derzeit **nie beschrieben** |
| `TVShowEpisode` (erbt `MediaBaseEntry.CreatedAt`) | `CreatedAt` | `DateTime` | nein | ja (`TVShowEpisodeConfiguration`) | `MediaSourceClassifier.cs:668` `DateTime.UtcNow` |
| `TVShowEpisode` (erbt `MediaBaseEntry.ClassifiedAt`) | `ClassifiedAt` | `DateTime?` | ja | ja | derzeit **nie beschrieben** |
| `TVShowEpisode` (`Data/TVShowEpisode.cs:45`) | `BackgroundImageGeneratedAt` | `DateTime?` | ja | ja | `EpisodeBackgroundImageService.cs:169` `DateTime.UtcNow` |
| `TVShowEpisode` (`Data/TVShowEpisode.cs:54`) | `ActorsClassifiedAt` | `DateTime?` | ja | ja | `MediaSourceClassifier.cs:1751` `DateTime.UtcNow` |
| `MovieCollection` (erbt `MediaBaseEntry.CreatedAt`) | `CreatedAt` | `DateTime` | nein | **nein** | `MediaSourceClassifier.cs:506` `DateTime.UtcNow` |
| `MovieCollection` (erbt `MediaBaseEntry.ClassifiedAt`) | `ClassifiedAt` | `DateTime?` | ja | **nein** | derzeit **nie beschrieben** |
| `PairedDevice` (`Data/PairedDevice.cs:23`) | `IssuedAtUtc` | `DateTime` | nein | ja (`PairedDeviceConfiguration`) | `DeviceTokenService.cs:83,92` `DateTime.UtcNow` |
| `PairedDevice` (`Data/PairedDevice.cs:27`) | `LastUsedAtUtc` | `DateTime?` | ja | ja | `DeviceTokenService.cs:113` `DateTime.UtcNow` |
| `PairedDevice` (`Data/PairedDevice.cs:31`) | `RevokedAtUtc` | `DateTime?` | ja | ja | `DeviceTokenService.cs:124` `DateTime.UtcNow` |
| `PairingCode` (`Data/PairingCode.cs:27`) | `CreatedAtUtc` | `DateTime` | nein | ja (`PairingCodeConfiguration`) | `PairingService.cs:165`, `PairingBootstrapService.cs:192` `DateTime.UtcNow` |
| `PairingCode` (`Data/PairingCode.cs:31`) | `ExpiresAtUtc` | `DateTime` | nein | ja | `now.AddMinutes(ttl)` mit `now = DateTime.UtcNow` |
| `PairingCode` (`Data/PairingCode.cs:35`) | `ConsumedAtUtc` | `DateTime?` | ja | ja | `ExecuteUpdateAsync …SetProperty(c => c.ConsumedAtUtc, now)` `PairingService.cs:219`, `PairingBootstrapService.cs:245` (`now = DateTime.UtcNow`) |
| `Playlist` (`Data/Playlist.cs:63`) | `CreatedAt` | `DateTime` | nein | ja (`PlaylistConfiguration`) | `PlaylistService.cs:184` `now = DateTime.UtcNow` + Entity-Default |
| `Playlist` (`Data/Playlist.cs:68`) | `UpdatedAt` | `DateTime` | nein | ja | `PlaylistService.cs:216,1069`, `PlaylistGenreService.cs:82,95` `DateTime.UtcNow` |
| `PlaylistEntry` (`Data/PlaylistEntry.cs:55`) | `AddedAt` | `DateTime` | nein | ja (`PlaylistEntryConfiguration`) | `PlaylistService.cs:688,726`, `PlaylistBackfillService.cs:327` `DateTime.UtcNow` |
| `PlaylistEntryExclusion` (`Data/PlaylistEntryExclusion.cs:60`) | `ExcludedAt` | `DateTime` | nein | ja (`PlaylistEntryExclusionConfiguration`) | `PlaylistService.cs:352` `DateTime.UtcNow` |
| `PlaylistBackfillMarker` (`Data/PlaylistBackfillMarker.cs:42`) | `MarkedAt` | `DateTime` | nein | ja (`PlaylistBackfillMarkerConfiguration`) | `ApplicationDbContext.PlaylistBackfillMarking.cs:344,349,353` `now = DateTime.UtcNow` |
| `ProgramClipGroup` (`Data/ProgramClipGroup.cs:53`) | `CreatedAt` | `DateTime` | nein | ja (`ProgramClipGroupConfiguration`) | `ProgramClipGroupService.cs:48` `DateTime.UtcNow` |
| `ProgramClipGroup` (`Data/ProgramClipGroup.cs:58`) | `UpdatedAt` | `DateTime` | nein | ja | `ProgramClipGroupService.cs:48,66` `DateTime.UtcNow` |
| `ProgramRule` (`Data/ProgramRule.cs:205`) | `CreatedAt` | `DateTime` | nein | ja (`ProgramRuleConfiguration`) | `ProgramRuleService.cs:141` `DateTime.UtcNow` |
| `ProgramRule` (`Data/ProgramRule.cs:210`) | `UpdatedAt` | `DateTime` | nein | ja | `ProgramRuleService.cs:142,177,252` `DateTime.UtcNow` |
| `ProgramRuleCursor` (`Data/ProgramRuleCursor.cs:57`) | `UpdatedAt` | `DateTime` | nein | ja (`ProgramRuleCursorConfiguration`) | `ProgramScheduleService.cs:980,2298,2308` `DateTime.UtcNow` |
| `RecentEntry` (`Data/RecentEntry.cs:21`) | `CreatedAt` | `DateTime?` | ja | **nein** | Entity-Default `DateTime.UtcNow` |
| `RefreshToken` (`Data/RefreshToken.cs:28`) | `CreatedAtUtc` | `DateTime` | nein | ja (`RefreshTokenConfiguration`) | `RefreshTokenService.cs:138,201` `DateTime.UtcNow` |
| `RefreshToken` (`Data/RefreshToken.cs:32`) | `ExpiresAtUtc` | `DateTime` | nein | ja | `now.AddDays(ttl)` mit `now = DateTime.UtcNow` |
| `RefreshToken` (`Data/RefreshToken.cs:36`) | `RevokedAtUtc` | `DateTime?` | ja | ja | `RefreshTokenService.cs:170` `ExecuteUpdateAsync …RevokedAtUtc, now` (`now = DateTime.UtcNow`) |
| `Setup` (`Data/Setup.cs:70`) | `PlaylistBackfillLastSweepAt` | `DateTime?` | ja | **nein** | `PlaylistBackfillCoordinator.SetLastSweepAsync` (`PlaylistBackfillCoordinator.cs:206`): `completedAt.UtcDateTime`; Doku-Kommentar „UTC" |
| `TVChannel` (`Data/TVChannel.cs:33`) | `CreatedAt` | `DateTime` | nein | ja (`TVChannelConfiguration`) | Entity-Default `DateTime.UtcNow` (`ProgramRuleService.cs:58` legt ohne Zeitstempel an) |
| `TVChannel` (`Data/TVChannel.cs:38`) | `UpdatedAt` | `DateTime` | nein | ja | `ProgramRuleService.cs:72` `DateTime.UtcNow` |
| `UnlockedMediaEntry` (`Data/UnlockedMediaEntry.cs:41`) | `CreatedAt` | `DateTime` | nein | ja (`UnlockedMediaEntryConfiguration`) | `UnlockedMediaService.cs:98` `DateTime.UtcNow` + Entity-Default |
| `UpdateSettings` (`Data/UpdateSettings.cs:66`) | `UpdatedAtUtc` | `DateTime` | nein | ja (`UpdateSettingsConfiguration`) | `UpdateSettingsService.cs:137,201,237` `DateTime.UtcNow` + Entity-Default |
| `WatchedEntry` (`Data/Entities/WatchedEntry.cs:37`) | `WatchedAt` | `DateTime` | nein | ja (`WatchedEntryConfiguration`) | `WatchedStatusService.cs:43` `DateTime.SpecifyKind(watchedAtUtc, Utc)` → `WatchedStatusService.cs:60,66,84` (Doku-Kommentar: „UTC timestamp") |

## Bereits konvertiert (Issue #260 — nur Regressionssicherung)

| Entität | Property | CLR-Typ | Nullable | Konverter |
|---|---|---|---|---|
| `ProgramSlot` (`Data/ProgramSlot.cs:36`) | `Start` | `DateTime` | nein | `UtcOnRead` in `ProgramSlotConfiguration.cs:25` |
| `ProgramSlot` (`Data/ProgramSlot.cs:42`) | `End` | `DateTime` | nein | `UtcOnRead` in `ProgramSlotConfiguration.cs:26` |
| `ProgramSlot` (`Data/ProgramSlot.cs:93`) | `CreatedAt` | `DateTime` | nein | `UtcOnRead` in `ProgramSlotConfiguration.cs:31` |

## Nicht-UTC-Spalten (bewusst ausgenommen — Akzeptanzkriterium „Liste im PR")

| Entität (Tabelle) | Property | CLR-Typ | Begründung (Schreib-/Verwendungsseite) |
|---|---|---|---|
| `Genre` (`Data/Genre.cs:36`) | `StartDate` | `DateTime?` | Reines Datumsfenster: UI-Eingabe `GenreAdmin.razor:191,230` (Datum ohne Zeitzone), Kopiervorlage `GenreGlobalConfig.cs:65`; Verwendung ausschließlich über `.Date` in `SeasonalGenreWindow.GetExpiry` (`Services/SeasonalGenreWindow.cs:13-15`, aufgerufen `SeasonalHomeService.cs:24`) |
| `Genre` (`Data/Genre.cs:41`) | `EndDate` | `DateTime?` | wie `StartDate` |
| `Movie`, `TVShow`, `TVShowSeason`, `TVShowEpisode`, `MovieCollection` (erben `MediaBaseEntry.ReleaseDate`, `Data/MediaBaseEntry.cs:21`) | `ReleaseDate` | `DateTime?` | NFO-XML `DateTime.TryParse` (`Movie.cs:112`, `TVShow.cs:79`, `TVShowEpisode.cs:80`, `MediaSourceClassifier.cs:669,686,934`); Metadaten-Editor `MediaMetadataEditorService.NormalizeDate` = `value?.Date` (Z. 107,126,144,163,181,318-319); UI-Eingabe `TVShowDetails.razor:565`, `MovieCollectionDetails.razor:475` |
| dieselben Erben (`MediaBaseEntry.cs:25`) | `PremieredAt` | `DateTime?` | wie `ReleaseDate` (`Movie.cs:113`, `TVShow.cs:79`, `TVShowEpisode.cs:81`, `MediaSourceClassifier.cs:670,687,935`) |
| dieselben Erben (`MediaBaseEntry.cs:29`) | `EndedAt` | `DateTime?` | aus `ReleaseDate`/`PremieredAt` abgeleitet (`Movie.cs:114`, `MediaSourceClassifier.cs:674,688,936,957`, `745,752`) |
| `RecentEntry` (`Data/RecentEntry.cs:17`) | `PublishedAt` | `DateTime` | **Hybrid**: kopiert `PremieredAt ?? ReleaseDate ?? CreatedAt` (`RecentEntryService.cs:83,111,144,257,289,304`) — trägt je nach Quelle einen NFO-Datumswert oder einen UTC-Zeitstempel; nicht pauschal als UTC deklarierbar (offene Frage 2 der Anforderung) |

## Nicht betroffene zeitbezogene Typen (persistiert, aber kein `DateTime`)

| Entität | Property | Typ | Anmerkung |
|---|---|---|---|
| `ProgramRule` (`Data/ProgramRule.cs:70,154,162`) | `SingleDate`, `ValidFrom`, `ValidTo` | `DateOnly?` | Datumslogik lokaler Senderzeit; kein Kind-Konzept |
| `ProgramRule` (`Data/ProgramRule.cs:75`) | `TimeOfDay` | `TimeOnly` | lokale Sendezeit |
| `Setup` (`Data/Setup.cs:128,135,144,153`) | `ProgramScheduleAgeWindow12/16/18/NightEnd Local` | `TimeOnly` | explizit lokal benannt (`*Local`) |

## Nicht persistierte `DateTime`-Properties (In-Memory-DTOs — außerhalb des Scope)

- `PairingService.cs:79,83,94,98` — `CreatedPairingCode`/`PairingCodeInfo.CreatedAtUtc`/`ExpiresAtUtc` (DTO-Abbilder der Entität)
- `RefreshTokenService.cs:21,52` — `IssuedRefreshToken.ExpiresAtUtc`, Rotationsergebnis `NewExpiresAtUtc`
- `PairingBootstrapService.cs:47,51` — Bootstrap-DTO `CreatedAtUtc`/`ExpiresAtUtc`
- `LiveStreamStandbyProvider.cs:540` — `SourceWriteTimeUtc` (DTO)
- `ContinueWatchingBuffer.cs:44` — Puffer-Eintrag `UpdatedAt = DateTime.UtcNow` (In-Memory)
- `MetadataEditModel.cs:26` (`Components/Shared/Media/`) — `Date` (Formular-Model)
- `MediaBox.razor:112` — `[Parameter] WatchedAt` (UI-Komponente)
- `TVSenderAdmin.razor:2754,2768,2769` — `SingleDate`/`ValidFrom`/`ValidTo` im Edit-Model (UI)
- Transitiv versorgt aus `MediaItem.DurationProbedAt`: `MediaDurationProbeProgress.LastActivityAt`, `MediaDurationProbeDetailItem.LastAttemptAt`, `MediaDurationProbeRecentItem.ProbedAt` (in `Services/MediaDurationProbe*`)

## Entitäten ohne `DateTime`-Eigenschaften

`ApplicationUser`, `GenreName`, `MediaSourceIcon`, `MediaSourceUser`, `Picture`,
`MovieGenre`, `TVShowGenre`, `MovieActor`, `TVShowEpisodeActor`, `MovieMediaItem`,
`TVShowEpisodeMediaItem`, `PlaylistGenre`, `ProgramRuleGenre`, `ProgramRuleMediaSource`,
`ProgramRuleClipGroup`, `ProgramClipGroupItem`, `TvSenderUserAccess` —
keine `DateTime`-/`DateOnly`-/`TimeOnly`-Properties (Verknüpfungs-/Stammdatentabellen).

## Entitäten mit `DateTime`-Properties, aber **ohne** `*Configuration`-Klasse

Für Ansatz 1 (pro-Spalten-`HasConversion`) müssten hier neue
`IEntityTypeConfiguration<T>`-Klassen angelegt werden (werden via
`ApplyConfigurationsFromAssembly` automatisch aufgenommen); für Ansatz 2 benötigen die
enthaltenen Nicht-UTC-Spalten (`Genre`, `MediaBaseEntry`-Datumsfelder an `TVShow`/`MovieCollection`,
`RecentEntry.PublishedAt`) ggf. eine explizite Opt-out-Konfiguration:

- `FavoriteEntry` (nur UTC-Spalte `CreatedAt`)
- `Genre` (nur Nicht-UTC-Spalten)
- `MediaSource` (UTC: `CreatedAt`, `ClassifiedAt`, `LastScannedAt`)
- `MovieCollection` (UTC: `CreatedAt`, `ClassifiedAt`; Nicht-UTC: `ReleaseDate`, `PremieredAt`, `EndedAt`)
- `TVShow` (UTC: `CreatedAt`, `ClassifiedAt`, `AgeRatingClassifiedAt`; Nicht-UTC: `ReleaseDate`, `PremieredAt`, `EndedAt`)
- `RecentEntry` (UTC: `CreatedAt`; Nicht-UTC/Hybrid: `PublishedAt`)
- `Setup` (UTC: `PlaylistBackfillLastSweepAt`)
