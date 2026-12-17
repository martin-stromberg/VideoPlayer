# Datenmodell und EF-Konfiguration

Analysiert für die Anforderung „Datenbankverhalten und Backup-Wiederherstellung unter EF Core 11
verifizieren (Schritt 4)". Stand: Commit `50087739c29730fb225495721f21c75b034335d0`.

## `ApplicationDbContext`

Datei: `VideoWebPlayer/Data/ApplicationDbContext.cs` (764 Zeilen, **ISO-8859/cp1252-kodiert**,
nicht UTF-8 — Datei enthält Legacy-Umlaute; für Lesetools nur über Kodierungsumwandlung lesbar)

Erbt von `IdentityDbContext<ApplicationUser>` (ASP.NET Core Identity-Tabellen kommen aus der
Basisklasse: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`,
`AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`).

| Element | Typ | Beschreibung / Zweck |
|---------|-----|----------------------|
| Konstruktor | `ApplicationDbContext(DbContextOptions<ApplicationDbContext>, EventManager, IPlaylistBackfillSignal?, IProgramScheduleSignal?)` | Registriert bei relationaler SQLite-Verbindung zusätzlich `sqliteConnection.CreateFunction<string?, string?>("lower_invariant", AppDbFunctions.LowerInvariant)` — doppelte Registrierung neben `HasDbFunction` im Modell |
| `ConfigureConventions` | `protected override` | Zentrale UTC-Konvention: `Properties<DateTime>().HaveConversion<UtcDateTimeConverter>()` und `Properties<DateTime?>().HaveConversion<UtcNullableDateTimeConverter>()`; Opt-out je Spalte über `HasConversion((ValueConverter?)null)` in den Konfigurationsklassen |
| `OnModelCreating` | `protected override` | `base.OnModelCreating`, `ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly)`, `modelBuilder.HasDbFunction(typeof(AppDbFunctions).GetMethod(nameof(AppDbFunctions.LowerInvariant))!)` (Zeile ~761) |
| `SaveChanges(bool)` / `SaveChangesAsync(bool, CancellationToken)` | `public override` | In `ApplicationDbContext.PlaylistBackfillMarking.cs`: schreibt `PlaylistBackfillMarker` per gebündeltem `INSERT ... ON CONFLICT DO UPDATE` (SQLite-Upsert, `ExecuteSqlRaw`, Chunkgröße 200) in derselben Transaktion; nicht-relationaler Fallback über getrackte Entitäten (EF InMemory, nur Tests); danach `_backfillSignal?.NotifyMarkersWritten()` und `_programScheduleSignal?.NotifyScheduleChanged()` |

### DbSet-Tabellen (Anwendungsmodell)

| DbSet | Entität | DbSet | Entität |
|-------|---------|-------|---------|
| `MediaSources` | `MediaSource` | `MediaSourceUsers` | `MediaSourceUser` |
| `MediaCollections` | `MediaCollection` | `MediaItems` | `MediaItem` |
| `MovieCollections` | `MovieCollection` | `Movies` | `Movie` |
| `TVShows` | `TVShow` | `TVShowSeasons` | `TVShowSeason` |
| `TVShowEpisodes` | `TVShowEpisode` | `MovieMediaItems` | `MovieMediaItem` |
| `TVShowEpisodeMediaItems` | `TVShowEpisodeMediaItem` | `Pictures` | `Picture` |
| `MediaSourceIcons` | `MediaSourceIcon` | `Setups` | `Setup` |
| `RecentEntries` | `RecentEntry` | `FavoriteEntries` | `FavoriteEntry` |
| `Playlists` | `Playlist` | `PlaylistEntries` | `PlaylistEntry` |
| `PlaylistEntryExclusions` | `PlaylistEntryExclusion` | `PlaylistGenres` | `PlaylistGenre` |
| `UnlockedMediaEntries` | `UnlockedMediaEntry` | `Genres` | `Genre` |
| `GenreNames` | `GenreName` | `MovieGenres` | `MovieGenre` |
| `TVShowGenres` | `TVShowGenre` | `Actors` | `Actor` |
| `MovieActors` | `MovieActor` | `TVShowEpisodeActors` | `TVShowEpisodeActor` |
| `ContinueWatchingEntries` | `ContinueWatchingEntry` | `WatchedEntries` | `WatchedEntry` |
| `BlockedLoginIps` | `BlockedLoginIp` | `BackupSettings` | `BackupSettings` |
| `BackupOperationHistories` | `BackupOperationHistory` | `UpdateSettings` | `UpdateSettings` |
| `PairedDevices` | `PairedDevice` | `PairingCodes` | `PairingCode` |
| `RefreshTokens` | `RefreshToken` | `TVChannels` | `TVChannel` |
| `ProgramRules` | `ProgramRule` | `ProgramSlots` | `ProgramSlot` |
| `ProgramRuleCursors` | `ProgramRuleCursor` | `ProgramRuleGenres` | `ProgramRuleGenre` |
| `ProgramRuleMediaSources` | `ProgramRuleMediaSource` | `TvSenderUserAccess` | `TvSenderUserAccess` |
| `ProgramClipGroups` | `ProgramClipGroup` | `ProgramClipGroupItems` | `ProgramClipGroupItem` |
| `ProgramRuleClipGroups` | `ProgramRuleClipGroup` | `PlaylistBackfillMarkers`¹ | `PlaylistBackfillMarker` |

¹ deklariert in `ApplicationDbContext.PlaylistBackfillMarking.cs`.

Entitäten ohne eigene `IEntityTypeConfiguration`-Datei (per Konvention bzw. Identity-Basisklasse
gemappt): `MediaSource`, `MediaSourceIcon`, `Setup`, `FavoriteEntry`, `GenreName`,
`ApplicationUser` sowie die Identity-Tabellen aus `IdentityDbContext`. `MediaItem` erbt von
`MediaBaseEntry`; die Vererbungsabbildung folgt der EF-Konvention (siehe Snapshot).

## `ApplicationDbContext.PlaylistBackfillMarking` (Partial)

Datei: `VideoWebPlayer/Data/ApplicationDbContext.PlaylistBackfillMarking.cs` (358 Zeilen)

| Element | Typ | Beschreibung / Zweck |
|---------|-----|----------------------|
| `_backfillSignal` | `IPlaylistBackfillSignal?` | Weckleitung für den Playlist-Backfill-Worker (in Tests `null`) |
| `PlaylistBackfillMarkers` | `DbSet<PlaylistBackfillMarker>` | Vorgemerkte Sammel-Medien für automatische Nachlieferung |
| `MarkerUpsertChunkSize` / `LookupChunkSize` | `const int` = 200 / 500 | Chunking für Upsert-SQL und Season-Show-Lookups |
| `SaveChanges` / `SaveChangesAsync` | Overrides | Mark-Hook: `CollectMarkCandidates` → `ResolveMarks` → relationales `UpsertMarkersSql` (rohes `INSERT ... ON CONFLICT`) oder nicht-relationaler `UpsertMarkersTracked`-Fallback; Basis-`SaveChanges` in eigener Transaktion, wenn keine äußere läuft |
| `CollectMarkCandidates` | `private` | Scannt ChangeTracker: neue/umgehängte `Movie`→Collection-Mark, `TVShowSeason`→Show-Mark, `TVShowEpisode`→Season- plus Show-Mark |
| `BuildUpsert` | `private` | Erzeugt parametrisiertes `INSERT ... ON CONFLICT("MediaType","MediaId") DO UPDATE` mit `SqliteParameter`; Tabellenname aus `Model.FindEntityType(...).GetTableName()` |

## `AppDbFunctions`

Datei: `VideoWebPlayer/Data/AppDbFunctions.cs` (19 Zeilen)

| Element | Typ | Beschreibung / Zweck |
|---------|-----|----------------------|
| `LowerInvariant(string? input)` | `public static string?` | `[DbFunction("lower_invariant")]`; Unicode-korrekte Case-Faltung via `string.ToLowerInvariant`; einzige benutzerdefinierte DB-Funktion. Aufrufstelle: `ItemsController.ApplySearchFilter` in `EF.Functions.Like` (siehe `logic.md`) |

## `UtcDateTimeConverter` / `UtcNullableDateTimeConverter`

Datei: `VideoWebPlayer/Data/UtcDateTimeConverters.cs`

| Konverter | Signatur | Wirkung |
|-----------|----------|---------|
| `UtcDateTimeConverter` | `ValueConverter<DateTime, DateTime>` | Schreibseite Identität (`v => v`), Leseseite `DateTime.SpecifyKind(v, Utc)` |
| `UtcNullableDateTimeConverter` | `ValueConverter<DateTime?, DateTime?>` | Nullable-Variante (EF wendet den nicht-nullable Konverter nicht auf `DateTime?` an) |

## `Data/Configurations/` — 43 `IEntityTypeConfiguration`-Klassen

Verzeichnis: `VideoWebPlayer/Data/Configurations/` (43 Dateien; die requirement.md-Angabe
„43" ist exakt). Registrierung über `ApplyConfigurationsFromAssembly`.

| Konfiguration | Schlüssel | Indizes (unique/filtered) | DeleteBehavior / Sonstiges |
|---------------|-----------|---------------------------|----------------------------|
| `ActorConfiguration` | konventionell `Id` | `HasIndex(NormalizedName)` | `Picture` FK → `PictureId` (Standard) |
| `BackupOperationHistoryConfiguration` | `Id` | – | `HasMaxLength` Operation 64, FileName 512, Generation 32, UserId 450, Message 2048 |
| `BackupSettingsConfiguration` | `Id` | – | `StoragePath` max 1024 |
| `BlockedLoginIpConfiguration` | `Ip` (string) | `HasIndex(BlockedAtUtc)` | `Ip` max 64 |
| `ContinueWatchingEntryConfiguration` | `Id` (konv.) | unique `(UserId,MovieId,PlaylistId)` filtered `[MovieId] IS NOT NULL`; unique `(UserId,TVShowEpisodeId,PlaylistId)` filtered `[TVShowEpisodeId] IS NOT NULL`; unique `(UserId,MovieId)` filtered `[MovieId] IS NOT NULL AND [PlaylistId] IS NULL` (`IX_..._NoPlaylist`); unique `(UserId,TVShowEpisodeId)` analog; `HasIndex(UserId,ListOrder,UpdatedAt)` | `Movie`→Cascade, `TVShowEpisode`→Cascade, `Playlist`→SetNull |
| `GenreConfiguration` | konv. | – | Opt-out UTC: `StartDate`, `EndDate` → `HasConversion(null)` |
| `MediaCollectionConfiguration` | konv. | – | `MediaSource` FK; `ParentMediaCollection` Self-FK → **Restrict** |
| `MediaItemConfiguration` | konv. | `HasIndex(DurationProbedAt)` | `MediaCollection` FK (Standard Cascade) |
| `MediaSourceUserConfiguration` | komposit `(MediaSourceId,UserId)` | – | – |
| `MovieActorConfiguration` | komposit `(MovieId,ActorId)` | – | `Role` max 512, `Order` `HasDefaultValue(0)`; FKs `Movie`,`Actor` (Standard) |
| `MovieCollectionConfiguration` | konv. | – | Opt-out UTC: `ReleaseDate`, `PremieredAt`, `EndedAt` |
| `MovieConfiguration` | konv. | – | `Ignore(MediaItems)`; `MovieCollection` FK; Opt-out UTC: `ReleaseDate`, `PremieredAt`, `EndedAt` |
| `MovieGenreConfiguration` | komposit `(MovieId,GenreId)` | – | FKs `Movie`,`Genre` |
| `MovieMediaItemConfiguration` | komposit `(MovieId,MediaItemId)` | – | FKs `Movie`,`MediaItem` |
| `PairedDeviceConfiguration` | `Id` | unique `TokenHash`; `HasIndex(RevokedAtUtc)` | `HasMaxLength` Name 200, TokenHash 128, CreatedByUserId 64 |
| `PairingCodeConfiguration` | `Id` | `HasIndex` CodeHash, TicketHash, Kind, ExpiresAtUtc | `HasMaxLength` 128/128/64 |
| `PictureConfiguration` | konv. | `HasIndex(EpisodeId,IsGeneratedBackground)`, `HasIndex(PlaylistId,IsGeneratedBackground)` | – |
| `PlaylistBackfillMarkerConfiguration` | `Id` | unique `(MediaType,MediaId)` | `MediaType`,`MarkedAt`,`Version` required |
| `PlaylistConfiguration` | `Id` | unique `(UserId,Name)` | `Name` required max `NameMaxLength` + `UseCollation("NOCASE")`, `Description` max; `SortMode` `HasDefaultValue(PlaylistSortMode.ByReleaseDate)`; `UserId` FK→`ApplicationUser` Cascade; `CoverPicture` FK (Standard, optional → ClientSetNull) |
| `PlaylistEntryConfiguration` | `Id` | unique `(PlaylistId,MediaType,MediaId)`; `HasIndex(MediaType,MediaId)`; `HasIndex(PlaylistId,SortOrder)` | `Playlist`→Cascade |
| `PlaylistEntryExclusionConfiguration` | `Id` | unique `(PlaylistId,MediaType,MediaId)` | `Playlist`→Cascade |
| `PlaylistGenreConfiguration` | `Id` | unique `(PlaylistId,GenreId)` | `Playlist`→Cascade, `Genre`→Cascade |
| `ProgramClipGroupConfiguration` | `Id` | unique `Name` (NOCASE-Spaltencollation; gesichert durch `ProgramClipGroupTests.GroupName_IsUnique_NoCase`) | `IsSystem` required `HasDefaultValue(false)`, `Name` required max `NameMaxLength` + `UseCollation("NOCASE")` |
| `ProgramClipGroupItemConfiguration` | komposit `(ProgramClipGroupId,MediaItemId)` | – | `ProgramClipGroup`→Cascade, `MediaItem`→Cascade |
| `ProgramRuleClipGroupConfiguration` | komposit `(ProgramRuleId,ProgramClipGroupId)` | – | `ProgramRule`→Cascade (`r.ClipGroups`), `ClipGroup`→Cascade |
| `ProgramRuleConfiguration` | `Id` | unique `(TVChannelId,Name)`; `HasIndex(TVChannelId)` | `TVChannel`→Cascade; Defaults: `Priority`=0, `PlaceholderGrace`=`DefaultPlaceholderGrace`, `IsActive`=true, `ValidityMode`=`Unrestricted`; 6 required-Properties; `Name` `UseCollation("NOCASE")` |
| `ProgramRuleCursorConfiguration` | `Id` | unique `(ProgramRuleId,StrandKey)`; unique `ProgramRuleId` filtered `[StrandKey] IS NULL` (`IX_ProgramRuleCursors_ProgramRuleId_NullStrandKey`) | `ProgramRule`→Cascade; `StrandKey` optional, 3 weitere required |
| `ProgramRuleGenreConfiguration` | komposit `(ProgramRuleId,GenreId)` | – | `ProgramRule`→Cascade, `Genre`→Cascade |
| `ProgramRuleMediaSourceConfiguration` | komposit `(ProgramRuleId,MediaSourceId)` | – | `ProgramRule`→Cascade, `MediaSource`→Cascade |
| `ProgramSlotConfiguration` | `Id` | `HasIndex(TVChannelId,Start)` | `TVChannel`→Cascade; 6 required-Properties |
| `RecentEntryConfiguration` | konv. | – | Opt-out UTC: `PublishedAt` |
| `RefreshTokenConfiguration` | `Id` | unique `TokenHash`; `HasIndex` DeviceId, RevokedAtUtc | `HasMaxLength` 128/64/128 |
| `TVChannelConfiguration` | `Id` | – | `Name` required max `NameMaxLength` + `UseCollation("NOCASE")` |
| `TVShowConfiguration` | konv. | – | Opt-out UTC: `ReleaseDate`, `PremieredAt`, `EndedAt` |
| `TVShowEpisodeActorConfiguration` | komposit `(TVShowEpisodeId,ActorId)` | – | `Role` max 512, `Order` `HasDefaultValue(0)`; FKs |
| `TVShowEpisodeConfiguration` | konv. | – | `Ignore(MediaItems)`; `TVShowSeason` FK; `GeneratedBackgroundPicture` FK; Opt-out UTC: `ReleaseDate`, `PremieredAt`, `EndedAt` |
| `TVShowEpisodeMediaItemConfiguration` | komposit `(TVShowEpisodeId,MediaItemId)` | – | FKs |
| `TVShowGenreConfiguration` | komposit `(TVShowId,GenreId)` | – | FKs `TVShow`,`Genre` |
| `TVShowSeasonConfiguration` | konv. | – | `TVShow` FK (`t.Seasons`); Opt-out UTC: `ReleaseDate`, `PremieredAt`, `EndedAt` |
| `TvSenderUserAccessConfiguration` | `UserId` (string PK) | – | `User`→Cascade |
| `UnlockedMediaEntryConfiguration` | konv. | unique `(UserId,MovieCollectionId,TVShowId)` | `User`→Cascade |
| `UpdateSettingsConfiguration` | `Id` | – | `ServiceName` max 200; `UpdateBackupPath` max 1024 required |
| `WatchedEntryConfiguration` | konv. | unique `(UserId,MovieId)` filtered `[MovieId] IS NOT NULL`; unique `(UserId,TVShowEpisodeId)` filtered `[TVShowEpisodeId] IS NOT NULL`; `HasIndex(UserId)` | Check-Constraint `CK_WatchedEntries_ExactlyOneTitle` (genau eine der beiden FKs); `User`,`Movie`,`TVShowEpisode`→Cascade |

**Summen:** 7 gefilterte Unique-Indizes (NULL-Semantik-Umgehungen; ContinueWatchingEntry 4,
ProgramRuleCursor 1, WatchedEntry 2), 1 Check-Constraint,
8 `HasDefaultValue`, 4 `UseCollation("NOCASE")`-Namenspalten (Playlist, ProgramClipGroup,
ProgramRule, TVChannel — case-insensitive Eindeutigkeit/Vergleiche auf SQLite),
18 UTC-Opt-out-Spalten in 7 Konfigurationen (Genre 2, MovieCollection 3,
Movie 3, TVShow 3, TVShowSeason 3, TVShowEpisode 3, RecentEntry 1). Explizite `OnDelete`:
Cascade (Standard, weit verbreitet), `Restrict` (`MediaCollection.ParentMediaCollection`),
`SetNull` (`ContinueWatchingEntry.Playlist`).

## Migrationsstand

- Verzeichnis `VideoWebPlayer/Migrations/`: **87 Migrationen** (je `*.cs` + `*.Designer.cs`),
  erste `20250810080401_InitialCreate`, letzte `20261108204836_AddSetupTvSenderOnAir`.
- `ApplicationDbContextModelSnapshot.cs`: `modelBuilder.HasAnnotation("ProductVersion", "10.0.12")`
  — Snapshot stammt aus der EF-Core-10-Zeit; unter EF Core 11 wurde seit der Umstellung
  (Schritt 2) keine neue Migration erzeugt. Schritt 2 hat `dotnet ef migrations
  has-pending-model-changes` laufen lassen: „No pending model changes" (Nachweis in
  `docs/projects/task/issue-398-.../paketmatrix-schritt-2.md`).
- Daten-Migrationen per `migrationBuilder.Sql(...)`: u. a. `20260822103156_AddContinueWatchingListOrder`,
  `20260830193357_ResetActorsClassifiedAt`, `20260905220309_NormalizePlaylistEntryMediaTypes`,
  `20261021131012_AddProgramRuleGenreAndSourceLinks`,
  `20261024072426_EnforceProgramRuleCursorNullStrandKeyUnique` (Dedup-Merge, jüngste Zeile gewinnt),
  `20261025073905_AddSetupsSingleRowIndex` (Dedup + Unique-Index über konstanten Ausdruck `UX_Setups_SingleRow`).
- Seed-Daten per `migrationBuilder.InsertData`: `20261025112747_AddProgramClipGroups`
  (System-Clipgruppe „Trailer", `ProgramClipGroup.TrailerGroupId`).

## `DataUpgradeManager` (anwendungsseitige Daten-Upgrades, kein EF-Schema)

Datei: `VideoWebPlayer/Services/DataUpgradeManager.cs`

| Element | Wert / Beschreibung |
|---------|---------------------|
| `CurrentVersion` | `public const int = 9` — Zielversion der Anwendungs-Datenupgrades |
| `EnsureUpToDateAsync` | Schleife `Upgrade_1` … `Upgrade_9` solange `Setup.DataVersion < CurrentVersion`; Versionssprung je Schritt in `Setups.DataVersion` persistiert |
| Aufrufstelle | `MediaSourceScanService` (Zeile ~72, beim Scan-Start) — nicht in `Program.cs`/`MigrateDatabase()` |
