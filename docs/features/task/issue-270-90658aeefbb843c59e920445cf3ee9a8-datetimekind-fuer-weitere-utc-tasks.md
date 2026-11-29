# Tasks: `DateTimeKind` für weitere UTC-Spalten klären (Issue #270)

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Datenmodell | `UtcDateTimeConverter` (`ValueConverter<DateTime, DateTime>`) und `UtcNullableDateTimeConverter` (`ValueConverter<DateTime?, DateTime?>`) in `VideoWebPlayer/Data/UtcDateTimeConverters.cs` anlegen | Offen | — |
| 2 | Datenmodell | `ConfigureConventions` in `ApplicationDbContext` überschreiben (`Properties<DateTime>()` + `Properties<DateTime?>()` mit `HaveConversion<T>`), inkl. Kommentar mit Pflegehinweis zur Nicht-UTC-Liste | Offen | — |
| 3 | Datenmodell | Opt-outs `HasConversion((ValueConverter?)null)` für `ReleaseDate`/`PremieredAt`/`EndedAt` in `MovieConfiguration` ergänzen | Offen | — |
| 4 | Datenmodell | Opt-outs für `ReleaseDate`/`PremieredAt`/`EndedAt` in `TVShowSeasonConfiguration` ergänzen | Offen | — |
| 5 | Datenmodell | Opt-outs für `ReleaseDate`/`PremieredAt`/`EndedAt` in `TVShowEpisodeConfiguration` ergänzen | Offen | — |
| 6 | Datenmodell | `GenreConfiguration` neu anlegen (Opt-outs `StartDate`/`EndDate`) | Offen | — |
| 7 | Datenmodell | `TVShowConfiguration` neu anlegen (Opt-outs `ReleaseDate`/`PremieredAt`/`EndedAt`) | Offen | — |
| 8 | Datenmodell | `MovieCollectionConfiguration` neu anlegen (Opt-outs `ReleaseDate`/`PremieredAt`/`EndedAt`) | Offen | — |
| 9 | Datenmodell | `RecentEntryConfiguration` neu anlegen (Opt-out `PublishedAt`) | Offen | — |
| 10 | Datenmodell | `ProgramSlotConfiguration` vereinfachen: privates `UtcOnRead`-Feld und die drei `HasConversion`-Aufrufe entfernen (Konvention versorgt die Spalten) | Offen | — |
| 11 | Logik | `PlaylistBackfillCoordinator.GetSafetySweepDueAtAsync`: `SpecifyKind`-Lese-Workaround entfernen (`new DateTimeOffset(last)`) | Offen | — |
| 12 | Logik | `ProgramGuideService.ToEntry`: `SpecifyKind`-Kapselung bei `StartUtc`/`EndUtc` entfernen | Offen | — |
| 13 | Logik | `EnsureMediaItemExistsAsync`: `DateTimeKind.Utc` in beiden Minuten-Rundungen ergänzen (eigener Commit) | Offen | — |
| 14 | Tests | Testklasse `DateTimeKindUtcTests` anlegen; `ReadWatchedEntry_AfterSaveAndReload_ExposesUtcKind` (nicht-nullable Spalte, echtes SQLite) | Offen | — |
| 15 | Tests | `ReadNullableUtcColumn_AfterSaveAndReload_ExposesUtcKind` (`Setup.PlaylistBackfillLastSweepAt` bzw. `MediaItem.DurationProbedAt`) | Offen | — |
| 16 | Tests | `ReadUtcColumns_KindAwareApis_TreatValuesAsUtc` (sabotage-diskriminierend: `DateTimeOffset.Offset == Zero`, `ToUniversalTime()`-Identität) | Offen | — |
| 17 | Tests | `PairingEntities_ReadAfterReload_ExposeUtcKind` via `PairingTestDb` (`PairingCode`/`PairedDevice`/`RefreshToken`-Stichprobe) | Offen | — |
| 18 | Tests | `NonUtcColumns_ReadAfterReload_RemainUnspecified` (`Genre.StartDate`/`EndDate`, `Movie.ReleaseDate`/`PremieredAt`/`EndedAt`) | Offen | — |
| 19 | Tests | `RecentEntryPublishedAt_ReadAfterReload_RemainsUnspecified` (hybride Spalte bleibt unmarkiert) | Offen | — |
| 20 | Tests | `Model_NonUtcColumns_HaveNoConverter` — Metadaten-Audit: konverterfreie `DateTime`-Properties == 18er-Nicht-UTC-Liste | Offen | — |
| 21 | Verifikation | `dotnet ef migrations has-pending-model-changes` ohne Befund; Debug- + Release-Build fehlerfrei; volle Testsuite grün; Sabotageprobe (Konvention/Opt-out entfernen → Tests rot) | Offen | — |
| 22 | Doku | PR-Beschreibung: vollständige Liste der 18 unberührten Nicht-UTC-Spalten + Entscheidungsbegründungen (Ansatz, `PublishedAt`, `SpecifyKind`-Stellen); Release-Notes-Eintrag bei Bedarf | Offen | — |
