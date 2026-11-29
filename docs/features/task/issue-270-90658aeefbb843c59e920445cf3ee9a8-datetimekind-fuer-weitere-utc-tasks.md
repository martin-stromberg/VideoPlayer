# Tasks: `DateTimeKind` für weitere UTC-Spalten klären (Issue #270)

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---------|---------|--------|--------------|
| 1 | Datenmodell | `UtcDateTimeConverter` (`ValueConverter<DateTime, DateTime>`) und `UtcNullableDateTimeConverter` (`ValueConverter<DateTime?, DateTime?>`) in `VideoWebPlayer/Data/UtcDateTimeConverters.cs` anlegen | Erledigt | `DateTimeKindUtcTests.*` (Konverter wirksam über Konvention) |
| 2 | Datenmodell | `ConfigureConventions` in `ApplicationDbContext` überschreiben (`Properties<DateTime>()` + `Properties<DateTime?>()` mit `HaveConversion<T>`), inkl. Kommentar mit Pflegehinweis zur Nicht-UTC-Liste | Erledigt | `DateTimeKindUtcTests.ReadWatchedEntry_AfterSaveAndReload_ExposesUtcKind`, `ReadNullableUtcColumn_AfterSaveAndReload_ExposesUtcKind` (rot ohne Konvention — Sabotageprobe) |
| 3 | Datenmodell | Opt-outs `HasConversion((ValueConverter?)null)` für `ReleaseDate`/`PremieredAt`/`EndedAt` in `MovieConfiguration` ergänzen | Erledigt | `DateTimeKindUtcTests.NonUtcColumns_ReadAfterReload_RemainUnspecified`, `Model_NonUtcColumns_HaveNoConverter` |
| 4 | Datenmodell | Opt-outs für `ReleaseDate`/`PremieredAt`/`EndedAt` in `TVShowSeasonConfiguration` ergänzen | Erledigt | `Model_NonUtcColumns_HaveNoConverter` |
| 5 | Datenmodell | Opt-outs für `ReleaseDate`/`PremieredAt`/`EndedAt` in `TVShowEpisodeConfiguration` ergänzen | Erledigt | `Model_NonUtcColumns_HaveNoConverter` |
| 6 | Datenmodell | `GenreConfiguration` neu anlegen (Opt-outs `StartDate`/`EndDate`) | Erledigt | `NonUtcColumns_ReadAfterReload_RemainUnspecified` |
| 7 | Datenmodell | `TVShowConfiguration` neu anlegen (Opt-outs `ReleaseDate`/`PremieredAt`/`EndedAt`) | Erledigt | `Model_NonUtcColumns_HaveNoConverter` |
| 8 | Datenmodell | `MovieCollectionConfiguration` neu anlegen (Opt-outs `ReleaseDate`/`PremieredAt`/`EndedAt`) | Erledigt | `Model_NonUtcColumns_HaveNoConverter` |
| 9 | Datenmodell | `RecentEntryConfiguration` neu anlegen (Opt-out `PublishedAt`) | Erledigt | `RecentEntryPublishedAt_ReadAfterReload_RemainsUnspecified` |
| 10 | Datenmodell | `ProgramSlotConfiguration` vereinfachen: privates `UtcOnRead`-Feld und die drei `HasConversion`-Aufrufe entfernen (Konvention versorgt die Spalten) | Erledigt | `ProgramSlotTests_DateTimeKind` (3 Tests, unverändert grün) |
| 11 | Logik | `PlaylistBackfillCoordinator.GetSafetySweepDueAtAsync`: `SpecifyKind`-Lese-Workaround entfernen (`new DateTimeOffset(last)`) | Erledigt | `PlaylistBackfillCoordinatorTests` (grün) |
| 12 | Logik | `ProgramGuideService.ToEntry`: `SpecifyKind`-Kapselung bei `StartUtc`/`EndUtc` entfernen | Erledigt | `ProgramGuideServiceTests*` (grün) |
| 13 | Logik | `EnsureMediaItemExistsAsync`: `DateTimeKind.Utc` in beiden Minuten-Rundungen ergänzt (Commit `cc858bd`); im Code-Review als toter Code befunden und anschließend entfernt — der Kind-Fix entfällt damit wieder | Erledigt | Kein Aufrufer repositoryweit (grep über alle `*.cs`/`*.razor`/`*.cshtml`); Debug-Build fehlerfrei nach Entfernung |
| 14 | Tests | Testklasse `DateTimeKindUtcTests` anlegen; `ReadWatchedEntry_AfterSaveAndReload_ExposesUtcKind` (nicht-nullable Spalte, echtes SQLite) | Erledigt | Test selbst |
| 15 | Tests | `ReadNullableUtcColumn_AfterSaveAndReload_ExposesUtcKind` (`Setup.PlaylistBackfillLastSweepAt` bzw. `MediaItem.DurationProbedAt`) | Erledigt | Test selbst (beide Spalten geprüft) |
| 16 | Tests | `ReadUtcColumns_KindAwareApis_TreatValuesAsUtc` (sabotage-diskriminierend: `DateTimeOffset.Offset == Zero`, `ToUniversalTime()`-Identität) | Erledigt | Test selbst — rot unter Konventions-Sabotage |
| 17 | Tests | `PairingEntities_ReadAfterReload_ExposeUtcKind` via `PairingTestDb` (`PairingCode`/`PairedDevice`/`RefreshToken`-Stichprobe) | Erledigt | Test selbst (alle drei Entitäten geprüft) |
| 18 | Tests | `NonUtcColumns_ReadAfterReload_RemainUnspecified` (`Genre.StartDate`/`EndDate`, `Movie.ReleaseDate`/`PremieredAt`/`EndedAt`) | Erledigt | Test selbst |
| 19 | Tests | `RecentEntryPublishedAt_ReadAfterReload_RemainsUnspecified` (hybride Spalte bleibt unmarkiert) | Erledigt | Test selbst |
| 20 | Tests | `Model_NonUtcColumns_HaveNoConverter` — Metadaten-Audit: konverterfreie `DateTime`-Properties == 18er-Nicht-UTC-Liste | Erledigt | Test selbst |
| 21 | Verifikation | `dotnet ef migrations has-pending-model-changes` ohne Befund; Debug- + Release-Build fehlerfrei; volle Testsuite grün; Sabotageprobe (Konvention/Opt-out entfernen → Tests rot) | Erledigt | „No changes since last migration"; Debug+Release 0 Fehler; Lane `Category!=E2E&Category!=OsInterface` 2578/2578; Sabotageprobe 8/10 rot |
| 22 | Doku | PR-Beschreibung: vollständige Liste der 18 unberührten Nicht-UTC-Spalten + Entscheidungsbegründungen (Ansatz, `PublishedAt`, `SpecifyKind`-Stellen); Release-Notes-Eintrag bei Bedarf | Offen | Liste liegt im Code (Opt-outs + `Model_NonUtcColumns_HaveNoConverter`) und in der Commit-Nachricht von `d7178a2` — für den PR-Text übernehmen; Release Notes nicht erforderlich (keine Nutzerfunktion, keine Anzeigeänderung) |
