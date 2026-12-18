using System.IO.Compression;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VideoWebPlayer.Data;
using Xunit;

namespace VideoWebPlayer.Tests.Services.Backups;

/// <summary>
/// Full current-format backup round trip against real SQLite: every model table is exported and restored,
/// and representative CLR/SQLite types plus relationship ids survive the raw-SQL restore path.
/// </summary>
public sealed class VideoWebPlayerBackupDataTests_CurrentRoundtrip
{
    private static readonly TimeOnly AgeWindow12 = new(19, 37);
    private static readonly TimeOnly AgeWindow16 = new(21, 38);
    private static readonly TimeOnly AgeWindow18 = new(23, 39);
    private static readonly TimeOnly AgeWindowNightEnd = new(5, 41);
    private static readonly TimeSpan ItemDuration = TimeSpan.FromMinutes(7).Add(TimeSpan.FromSeconds(13));
    private static readonly TimeSpan SlotDuration = TimeSpan.FromHours(2).Add(TimeSpan.FromMinutes(24));
    private static readonly TimeSpan PlaceholderGrace = TimeSpan.FromMinutes(11);
    private static readonly DateTime MovieCreatedAtUtc = new(2026, 11, 19, 20, 21, 22, DateTimeKind.Utc);
    private static readonly DateTime MovieReleaseDate = new(1998, 7, 6, 0, 0, 0, DateTimeKind.Unspecified);
    private static readonly TimeOnly RuleTimeOfDay = new(20, 15);
    private static readonly DateOnly RuleSingleDate = new(2026, 12, 24);
    private static readonly DateOnly RuleValidFrom = new(2026, 12, 1);
    private static readonly DateOnly RuleValidTo = new(2026, 12, 31);

    [Fact]
    public async Task WriteToAndReadFromAsync_CurrentArchive_RestoresAllExportedTableRowCounts()
    {
        var ct = TestContext.Current.CancellationToken;
        using var connection = new SqliteConnection("Data Source=file:backup-current-rowcounts?mode=memory&cache=shared");
        await connection.OpenAsync(ct);
        var (db, backup, userId) = await LegacyBackupArchiveBuilder.CreateSeededBackupAsync(connection, ct);
        await using var dbLifetime = db;
        await SeedRepresentativeDataAsync(db, userId, ct);

        using var stream = new MemoryStream();
        await backup.WriteToAsync(stream, ct);
        stream.Position = 0;
        var archivedTables = await ReadArchivedTableNamesAsync(stream, ct);
        var modelTables = GetModelTableNames(db);

        Assert.Equal(modelTables.OrderBy(name => name, StringComparer.OrdinalIgnoreCase),
            archivedTables.OrderBy(name => name, StringComparer.OrdinalIgnoreCase));

        var rowCountsBefore = await ReadRowCountsAsync(connection, archivedTables, ct);
        await ClearModelTablesAsync(connection, db, archivedTables, ct);
        var rowCountsCleared = await ReadRowCountsAsync(connection, archivedTables, ct);
        Assert.All(rowCountsCleared, entry => Assert.Equal(0, entry.Value));

        stream.Position = 0;
        await backup.ReadFromAsync(stream, ct);
        var rowCountsAfter = await ReadRowCountsAsync(connection, archivedTables, ct);

        Assert.Equal(rowCountsBefore.Count, rowCountsAfter.Count);
        foreach (var (table, countBefore) in rowCountsBefore)
            Assert.Equal(countBefore, rowCountsAfter[table]);
    }

    [Fact]
    public async Task WriteToAndReadFromAsync_CurrentArchive_PreservesRepresentativeValuesAndRelationships()
    {
        var ct = TestContext.Current.CancellationToken;
        using var connection = new SqliteConnection("Data Source=file:backup-current-values?mode=memory&cache=shared");
        await connection.OpenAsync(ct);
        var (db, backup, userId) = await LegacyBackupArchiveBuilder.CreateSeededBackupAsync(connection, ct);
        await using var dbLifetime = db;
        var seed = await SeedRepresentativeDataAsync(db, userId, ct);

        using var stream = new MemoryStream();
        await backup.WriteToAsync(stream, ct);
        stream.Position = 0;
        var archivedTables = await ReadArchivedTableNamesAsync(stream, ct);
        await ClearModelTablesAsync(connection, db, archivedTables, ct);
        var rowCountsCleared = await ReadRowCountsAsync(connection, archivedTables, ct);
        Assert.All(rowCountsCleared, entry => Assert.Equal(0, entry.Value));

        stream.Position = 0;
        await backup.ReadFromAsync(stream, ct);

        var setup = await db.Setups.AsNoTracking().SingleAsync(ct);
        Assert.Equal(AgeWindow12, setup.ProgramScheduleAgeWindow12Local);
        Assert.Equal(AgeWindow16, setup.ProgramScheduleAgeWindow16Local);
        Assert.Equal(AgeWindow18, setup.ProgramScheduleAgeWindow18Local);
        Assert.Equal(AgeWindowNightEnd, setup.ProgramScheduleAgeWindowNightEndLocal);
        Assert.Equal(ProgramScheduleUnknownRatingMode.Unrestricted, setup.ProgramScheduleUnknownRatingMode);

        var item = await db.MediaItems.AsNoTracking().SingleAsync(x => x.Id == seed.ClipMediaItemId, ct);
        Assert.Equal(ItemDuration, item.Duration);
        Assert.Equal(seed.MediaCollectionId, item.MediaCollectionId);
        var collection = await db.MediaCollections.AsNoTracking().SingleAsync(x => x.Id == seed.MediaCollectionId, ct);
        Assert.Equal(seed.MediaSourceId, collection.MediaSourceId);

        var movie = await db.Movies.AsNoTracking().SingleAsync(x => x.Id == seed.MovieId, ct);
        Assert.Equal(MovieCreatedAtUtc, movie.CreatedAt);
        Assert.Equal(DateTimeKind.Utc, movie.CreatedAt.Kind);
        Assert.Equal(MovieReleaseDate, movie.ReleaseDate);
        Assert.Equal(DateTimeKind.Unspecified, movie.ReleaseDate!.Value.Kind);
        Assert.Equal(seed.MediaSourceId, movie.MediaSourceId);

        var rule = await db.ProgramRules.AsNoTracking().SingleAsync(x => x.Id == seed.ProgramRuleId, ct);
        Assert.Equal(seed.TVChannelId, rule.TVChannelId);
        Assert.Equal(RuleTimeOfDay, rule.TimeOfDay);
        Assert.Equal(RuleSingleDate, rule.SingleDate);
        Assert.Equal(RuleValidFrom, rule.ValidFrom);
        Assert.Equal(RuleValidTo, rule.ValidTo);
        Assert.Equal(SlotDuration, rule.SlotDuration);
        Assert.Equal(PlaceholderGrace, rule.PlaceholderGrace);
        Assert.Equal(ProgramRuleType.MoviePrimeTime, rule.RuleType);
        Assert.Equal(ProgramRuleRecurrence.Once, rule.Recurrence);
        Assert.Equal(ProgramRuleMaterialType.Movie, rule.MaterialType);
        Assert.Equal(ProgramRuleValidityMode.OneTime, rule.ValidityMode);

        var cursor = await db.ProgramRuleCursors.AsNoTracking().SingleAsync(x => x.ProgramRuleId == seed.ProgramRuleId, ct);
        Assert.Equal(seed.MovieId, cursor.LastContentId);
        Assert.Equal(ProgramCursorContentType.Movie, cursor.LastContentType);
        Assert.Null(cursor.StrandKey);

        var groupItem = await db.ProgramClipGroupItems.AsNoTracking().SingleAsync(ct);
        Assert.Equal(seed.ProgramClipGroupId, groupItem.ProgramClipGroupId);
        Assert.Equal(seed.ClipMediaItemId, groupItem.MediaItemId);
        var ruleGroup = await db.ProgramRuleClipGroups.AsNoTracking().SingleAsync(ct);
        Assert.Equal(seed.ProgramRuleId, ruleGroup.ProgramRuleId);
        Assert.Equal(seed.ProgramClipGroupId, ruleGroup.ProgramClipGroupId);

        var playlistEntry = await db.PlaylistEntries.AsNoTracking().SingleAsync(x => x.PlaylistId == seed.PlaylistId, ct);
        Assert.Equal(seed.MovieId, playlistEntry.MediaId);
        Assert.Equal("Movie", playlistEntry.MediaType);
        var playlist = await db.Playlists.AsNoTracking().SingleAsync(x => x.Id == seed.PlaylistId, ct);
        Assert.Equal(userId, playlist.UserId);
        Assert.Equal(PlaylistSortMode.Manual, playlist.SortMode);
    }

    private static async Task<RepresentativeSeed> SeedRepresentativeDataAsync(
        ApplicationDbContext db, string userId, CancellationToken ct)
    {
        await SeedSetupAsync(db, ct);
        var source = await SeedMediaSourceAsync(db, ct);
        var collection = await SeedMediaCollectionAsync(db, source.Id, ct);
        var clipItem = await SeedClipMediaItemAsync(db, collection.Id, ct);
        var movie = await SeedMovieAsync(db, source.Id, ct);
        await SeedMovieMediaItemAsync(db, collection.Id, movie.Id, ct);
        var channel = await SeedTvChannelAsync(db, ct);
        var rule = await SeedProgramRuleAsync(db, channel.Id, movie.Id, ct);
        await SeedProgramRuleCursorAsync(db, rule.Id, movie.Id, ct);
        var clipGroup = await SeedClipGroupAsync(db, rule.Id, clipItem.Id, ct);
        var playlist = await SeedPlaylistAsync(db, userId, movie.Id, ct);

        return new RepresentativeSeed(
            source.Id,
            collection.Id,
            clipItem.Id,
            movie.Id,
            channel.Id,
            rule.Id,
            clipGroup.Id,
            playlist.Id);
    }

    private static async Task SeedSetupAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var setup = await db.Setups.SingleAsync(ct);
        setup.ApplicationTitle = "Rundtrip-Test";
        setup.ProgramScheduleAgeWindow12Local = AgeWindow12;
        setup.ProgramScheduleAgeWindow16Local = AgeWindow16;
        setup.ProgramScheduleAgeWindow18Local = AgeWindow18;
        setup.ProgramScheduleAgeWindowNightEndLocal = AgeWindowNightEnd;
        setup.ProgramScheduleUnknownRatingMode = ProgramScheduleUnknownRatingMode.Unrestricted;
        await db.SaveChangesAsync(ct);
    }

    private static async Task<MediaSource> SeedMediaSourceAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var source = new MediaSource
        {
            Name = "Rundtrip-Quelle",
            Path = "/rundtrip",
            Host = "localhost",
            Port = 22,
            SourceType = MediaSourceType.LocalDirectory,
            HiddenInMenu = true,
            CreatedAt = new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc)
        };
        db.MediaSources.Add(source);
        await db.SaveChangesAsync(ct);
        return source;
    }

    private static async Task<MediaCollection> SeedMediaCollectionAsync(
        ApplicationDbContext db, long sourceId, CancellationToken ct)
    {
        var collection = new MediaCollection
        {
            Name = "Rundtrip-Mappe",
            Path = "/rundtrip/mappe",
            MediaSourceId = sourceId,
            CreatedAt = new DateTime(2026, 11, 1, 10, 1, 0, DateTimeKind.Utc)
        };
        db.MediaCollections.Add(collection);
        await db.SaveChangesAsync(ct);
        return collection;
    }

    private static async Task<MediaItem> SeedClipMediaItemAsync(
        ApplicationDbContext db, long collectionId, CancellationToken ct)
    {
        var clipItem = new MediaItem
        {
            Name = "rundtrip-clip.mkv",
            Path = "/rundtrip/mappe/rundtrip-clip.mkv",
            MediaCollectionId = collectionId,
            Duration = ItemDuration,
            DurationProbedAt = new DateTime(2026, 11, 2, 11, 12, 13, DateTimeKind.Utc),
            DurationProbeAttempts = 1,
            CreatedAt = new DateTime(2026, 11, 1, 10, 2, 0, DateTimeKind.Utc)
        };
        db.MediaItems.Add(clipItem);
        await db.SaveChangesAsync(ct);
        return clipItem;
    }

    private static async Task<Movie> SeedMovieAsync(ApplicationDbContext db, long sourceId, CancellationToken ct)
    {
        var movie = new Movie
        {
            Name = "Rundtrip-Film",
            MediaSourceId = sourceId,
            CreatedAt = MovieCreatedAtUtc,
            ReleaseDate = MovieReleaseDate,
            AgeRatingMinAge = 12
        };
        db.Movies.Add(movie);
        await db.SaveChangesAsync(ct);
        return movie;
    }

    private static async Task SeedMovieMediaItemAsync(
        ApplicationDbContext db, long collectionId, long movieId, CancellationToken ct)
    {
        var movieItem = new MediaItem
        {
            Name = "rundtrip-film.mkv",
            Path = "/rundtrip/mappe/rundtrip-film.mkv",
            MediaCollectionId = collectionId,
            Duration = TimeSpan.FromMinutes(91),
            CreatedAt = new DateTime(2026, 11, 1, 10, 3, 0, DateTimeKind.Utc)
        };
        db.MediaItems.Add(movieItem);
        await db.SaveChangesAsync(ct);
        db.MovieMediaItems.Add(new MovieMediaItem { MovieId = movieId, MediaItemId = movieItem.Id });
        await db.SaveChangesAsync(ct);
    }

    private static async Task<TVChannel> SeedTvChannelAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var channel = new TVChannel
        {
            Name = "Rundtrip-Sender",
            CreatedAt = new DateTime(2026, 11, 3, 12, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 11, 3, 12, 1, 0, DateTimeKind.Utc)
        };
        db.TVChannels.Add(channel);
        await db.SaveChangesAsync(ct);
        return channel;
    }

    private static async Task<ProgramRule> SeedProgramRuleAsync(
        ApplicationDbContext db, long channelId, long movieId, CancellationToken ct)
    {
        var rule = new ProgramRule
        {
            TVChannelId = channelId,
            Name = "Rundtrip-Regel",
            RuleType = ProgramRuleType.MoviePrimeTime,
            Recurrence = ProgramRuleRecurrence.Once,
            SingleDate = RuleSingleDate,
            TimeOfDay = RuleTimeOfDay,
            SlotDuration = SlotDuration,
            MaterialType = ProgramRuleMaterialType.Movie,
            MaterialId = movieId,
            PlaceholderGrace = PlaceholderGrace,
            Priority = 7,
            IsActive = true,
            ValidityMode = ProgramRuleValidityMode.OneTime,
            ValidFrom = RuleValidFrom,
            ValidTo = RuleValidTo,
            CreatedAt = new DateTime(2026, 11, 3, 12, 2, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 11, 3, 12, 3, 0, DateTimeKind.Utc)
        };
        db.ProgramRules.Add(rule);
        await db.SaveChangesAsync(ct);
        return rule;
    }

    private static async Task SeedProgramRuleCursorAsync(
        ApplicationDbContext db, long ruleId, long movieId, CancellationToken ct)
    {
        db.ProgramRuleCursors.Add(new ProgramRuleCursor
        {
            ProgramRuleId = ruleId,
            StrandKey = null,
            LastContentType = ProgramCursorContentType.Movie,
            LastContentId = movieId,
            UpdatedAt = new DateTime(2026, 11, 3, 12, 4, 0, DateTimeKind.Utc)
        });
        await db.SaveChangesAsync(ct);
    }

    private static async Task<ProgramClipGroup> SeedClipGroupAsync(
        ApplicationDbContext db, long ruleId, long clipItemId, CancellationToken ct)
    {
        var clipGroup = new ProgramClipGroup
        {
            Name = "Rundtrip-Clips",
            CreatedAt = new DateTime(2026, 11, 3, 12, 5, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 11, 3, 12, 6, 0, DateTimeKind.Utc)
        };
        db.ProgramClipGroups.Add(clipGroup);
        await db.SaveChangesAsync(ct);
        db.ProgramClipGroupItems.Add(new ProgramClipGroupItem { ProgramClipGroupId = clipGroup.Id, MediaItemId = clipItemId });
        db.ProgramRuleClipGroups.Add(new ProgramRuleClipGroup { ProgramRuleId = ruleId, ProgramClipGroupId = clipGroup.Id });
        await db.SaveChangesAsync(ct);
        return clipGroup;
    }

    private static async Task<Playlist> SeedPlaylistAsync(
        ApplicationDbContext db, string userId, long movieId, CancellationToken ct)
    {
        var playlist = new Playlist
        {
            UserId = userId,
            Name = "Rundtrip-Playlist",
            SortMode = PlaylistSortMode.Manual,
            CreatedAt = new DateTime(2026, 11, 4, 12, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 11, 4, 12, 1, 0, DateTimeKind.Utc)
        };
        db.Playlists.Add(playlist);
        await db.SaveChangesAsync(ct);
        db.PlaylistEntries.Add(new PlaylistEntry
        {
            PlaylistId = playlist.Id,
            MediaType = "Movie",
            MediaId = movieId,
            AddedAt = new DateTime(2026, 11, 4, 12, 2, 0, DateTimeKind.Utc),
            SortOrder = 3
        });
        await db.SaveChangesAsync(ct);
        return playlist;
    }

    private static async Task ClearModelTablesAsync(
        SqliteConnection connection,
        ApplicationDbContext db,
        IReadOnlyCollection<string> tableNames,
        CancellationToken ct)
    {
        await SetForeignKeysAsync(connection, enabled: false, ct);
        try
        {
            foreach (var tableName in tableNames.Reverse())
            {
                await using var command = connection.CreateCommand();
                command.CommandText = $"DELETE FROM {QuoteIdentifier(tableName)}";
                await command.ExecuteNonQueryAsync(ct);
            }
        }
        finally
        {
            await SetForeignKeysAsync(connection, enabled: true, ct);
        }

        db.ChangeTracker.Clear();
    }

    private static async Task SetForeignKeysAsync(SqliteConnection connection, bool enabled, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA foreign_keys = {(enabled ? "ON" : "OFF")}";
        await command.ExecuteNonQueryAsync(ct);
    }

    private static string QuoteIdentifier(string identifier)
        => $"\"{identifier.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";

    private static List<string> GetModelTableNames(ApplicationDbContext db)
        => db.Model.GetEntityTypes()
            .Select(entityType => entityType.GetTableName())
            .Where(tableName => tableName is not null)
            .Select(tableName => tableName!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static async Task<List<string>> ReadArchivedTableNamesAsync(MemoryStream stream, CancellationToken ct)
    {
        stream.Position = 0;
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        var indexEntry = archive.GetEntry("index.json")!;
        await using var indexStream = indexEntry.Open();
        using var index = await JsonDocument.ParseAsync(indexStream, cancellationToken: ct);
        var tables = index.RootElement.GetProperty("tables");
        var names = new List<string>();
        foreach (var table in tables.EnumerateArray())
        {
            var name = table.GetProperty("name").GetString()!;
            names.Add(name);
            var entryName = table.GetProperty("entryName").GetString()!;
            Assert.NotNull(archive.GetEntry(entryName));
        }

        return names;
    }

    private static async Task<Dictionary<string, long>> ReadRowCountsAsync(
        SqliteConnection connection, IReadOnlyCollection<string> tableNames, CancellationToken ct)
    {
        var result = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        foreach (var tableName in tableNames)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = $"SELECT COUNT(*) FROM \"{tableName.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
            result[tableName] = (long)(await command.ExecuteScalarAsync(ct))!;
        }

        return result;
    }

    private sealed record RepresentativeSeed(
        long MediaSourceId,
        long MediaCollectionId,
        long ClipMediaItemId,
        long MovieId,
        long TVChannelId,
        long ProgramRuleId,
        long ProgramClipGroupId,
        long PlaylistId);
}
