using Microsoft.EntityFrameworkCore;
using VideoWebPlayer.Data;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>
/// Tests for the <c>DateTimeKind</c> of persisted UTC columns materialized from SQLite via the
/// central <see cref="ApplicationDbContext.ConfigureConventions"/> convention (Issue #270):
/// every <see cref="DateTime"/>/<see cref="DateTime"/>? column except the 18 audited non-UTC
/// columns is declared UTC on read; the opt-out columns keep materializing
/// <see cref="DateTimeKind.Unspecified"/>. Runs against real in-memory SQLite via
/// <see cref="ProgramScheduleTestDb"/>/<see cref="PairingTestDb"/>; the InMemory provider would
/// keep the seeded objects and never exercise the conversion.
/// </summary>
public sealed class DateTimeKindUtcTests
{
    /// <summary>
    /// The audited set of DateTime columns without UTC semantics — must stay converter-free
    /// (see the opt-outs in the entity type configurations).
    /// </summary>
    private static readonly string[] NonUtcColumns =
    {
        "Genre.StartDate", "Genre.EndDate",
        "Movie.ReleaseDate", "Movie.PremieredAt", "Movie.EndedAt",
        "TVShow.ReleaseDate", "TVShow.PremieredAt", "TVShow.EndedAt",
        "TVShowSeason.ReleaseDate", "TVShowSeason.PremieredAt", "TVShowSeason.EndedAt",
        "TVShowEpisode.ReleaseDate", "TVShowEpisode.PremieredAt", "TVShowEpisode.EndedAt",
        "MovieCollection.ReleaseDate", "MovieCollection.PremieredAt", "MovieCollection.EndedAt",
        "RecentEntry.PublishedAt"
    };

    [Fact]
    public async Task ReadWatchedEntry_AfterSaveAndReload_ExposesUtcKind()
    {
        var ct = TestContext.Current.CancellationToken;
        using var fixture = await ProgramScheduleTestDb.CreateAsync("kind-utc-watched", ct);
        var user = await fixture.AddUserAsync("watcher@example.org");
        var movie = await fixture.CreateMovieAsync("Kind-Movie");
        var watchedAt = new DateTime(2026, 11, 20, 21, 15, 30, DateTimeKind.Utc);
        fixture.Db.WatchedEntries.Add(new WatchedEntry { UserId = user.Id, MovieId = movie.Id, WatchedAt = watchedAt });
        await fixture.SaveDiagAsync();

        fixture.Db.ChangeTracker.Clear();
        var read = await fixture.Db.WatchedEntries.AsNoTracking().SingleAsync(ct);

        Assert.Equal(DateTimeKind.Utc, read.WatchedAt.Kind);
        Assert.Equal(watchedAt, read.WatchedAt);
    }

    [Fact]
    public async Task ReadNullableUtcColumn_AfterSaveAndReload_ExposesUtcKind()
    {
        var ct = TestContext.Current.CancellationToken;
        using var fixture = await ProgramScheduleTestDb.CreateAsync("kind-utc-nullable", ct);
        var sweepAt = new DateTime(2026, 11, 21, 3, 45, 12, DateTimeKind.Utc);
        var setup = await fixture.Db.Setups.SingleAsync(ct);
        setup.PlaylistBackfillLastSweepAt = sweepAt;
        var probedAt = new DateTime(2026, 11, 21, 4, 0, 0, DateTimeKind.Utc);
        var item = await fixture.SeedProbeItemAsync("probed.mkv", TimeSpan.FromMinutes(42), probedAt, 1, ct);
        var itemId = item.Id;

        fixture.Db.ChangeTracker.Clear();
        var readSetup = await fixture.Db.Setups.AsNoTracking().SingleAsync(ct);
        var readItem = await fixture.Db.MediaItems.AsNoTracking().SingleAsync(i => i.Id == itemId, ct);

        Assert.Equal(DateTimeKind.Utc, readSetup.PlaylistBackfillLastSweepAt!.Value.Kind);
        Assert.Equal(sweepAt, readSetup.PlaylistBackfillLastSweepAt!.Value);
        Assert.Equal(DateTimeKind.Utc, readItem.DurationProbedAt!.Value.Kind);
        Assert.Equal(probedAt, readItem.DurationProbedAt!.Value);
    }

    [Fact]
    public async Task ReadUtcColumns_KindAwareApis_TreatValuesAsUtc()
    {
        var ct = TestContext.Current.CancellationToken;
        using var fixture = await ProgramScheduleTestDb.CreateAsync("kind-utc-apis", ct);
        var user = await fixture.AddUserAsync("watcher@example.org");
        var movie = await fixture.CreateMovieAsync("Kind-Movie");
        var watchedAt = new DateTime(2026, 11, 20, 21, 15, 30, DateTimeKind.Utc);
        fixture.Db.WatchedEntries.Add(new WatchedEntry { UserId = user.Id, MovieId = movie.Id, WatchedAt = watchedAt });
        var sweepAt = new DateTime(2026, 11, 21, 3, 45, 12, DateTimeKind.Utc);
        var setup = await fixture.Db.Setups.SingleAsync(ct);
        setup.PlaylistBackfillLastSweepAt = sweepAt;
        await fixture.SaveDiagAsync();

        fixture.Db.ChangeTracker.Clear();
        var read = await fixture.Db.WatchedEntries.AsNoTracking().SingleAsync(ct);
        var readSetup = await fixture.Db.Setups.AsNoTracking().SingleAsync(ct);

        // The fragility of Unspecified: kind-aware consumers would read the values as local
        // time. With the declared kind these are exact round-trips on every machine —
        // on a non-nullable and a nullable column alike.
        Assert.Equal(TimeSpan.Zero, new DateTimeOffset(read.WatchedAt).Offset);
        Assert.Equal(read.WatchedAt, read.WatchedAt.ToUniversalTime());
        Assert.Equal(new DateTimeOffset(read.WatchedAt, TimeSpan.Zero), new DateTimeOffset(read.WatchedAt));
        Assert.Equal(TimeSpan.Zero, new DateTimeOffset(readSetup.PlaylistBackfillLastSweepAt!.Value).Offset);
        Assert.Equal(readSetup.PlaylistBackfillLastSweepAt!.Value, readSetup.PlaylistBackfillLastSweepAt!.Value.ToUniversalTime());
    }

    [Fact]
    public async Task PairingEntities_ReadAfterReload_ExposeUtcKind()
    {
        var ct = TestContext.Current.CancellationToken;
        using var fixture = await PairingTestDb.CreateAsync("kind-utc-pairing", ct);
        var now = new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc);
        fixture.Db.PairingCodes.Add(new PairingCode
        {
            CodeHash = "code-hash",
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(10),
            ConsumedAtUtc = now.AddMinutes(5)
        });
        fixture.Db.PairedDevices.Add(new PairedDevice { Name = "TV", TokenHash = "device-hash", IssuedAtUtc = now });
        fixture.Db.RefreshTokens.Add(new RefreshToken { TokenHash = "token-hash", UserId = "user", DeviceId = 1, CreatedAtUtc = now, ExpiresAtUtc = now.AddDays(30) });
        await fixture.Db.SaveChangesAsync(ct);

        fixture.Db.ChangeTracker.Clear();
        var code = await fixture.Db.PairingCodes.AsNoTracking().SingleAsync(ct);
        var device = await fixture.Db.PairedDevices.AsNoTracking().SingleAsync(ct);
        var token = await fixture.Db.RefreshTokens.AsNoTracking().SingleAsync(ct);

        Assert.Equal(DateTimeKind.Utc, code.CreatedAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, code.ExpiresAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, code.ConsumedAtUtc!.Value.Kind);
        Assert.Equal(DateTimeKind.Utc, device.IssuedAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, token.CreatedAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, token.ExpiresAtUtc.Kind);
    }

    [Fact]
    public async Task NonUtcColumns_ReadAfterReload_RemainUnspecified()
    {
        var ct = TestContext.Current.CancellationToken;
        using var fixture = await ProgramScheduleTestDb.CreateAsync("kind-nonutc", ct);
        var source = await fixture.EnsureSourceAsync(1);
        var start = new DateTime(2026, 1, 1);
        var end = new DateTime(2026, 3, 31);
        fixture.Db.Genres.Add(new Genre { Name = "Winter", MediaSourceId = source.Id, StartDate = start, EndDate = end });
        var release = new DateTime(1999, 5, 20);
        var premiered = new DateTime(1999, 10, 1);
        var ended = new DateTime(2004, 4, 5);
        var movie = await fixture.CreateMovieAsync("Nfo-Movie", releaseDate: release);
        movie.PremieredAt = premiered;
        movie.EndedAt = ended;
        await fixture.SaveDiagAsync();
        var movieId = movie.Id;

        fixture.Db.ChangeTracker.Clear();
        var genre = await fixture.Db.Genres.AsNoTracking().SingleAsync(ct);
        var readMovie = await fixture.Db.Movies.AsNoTracking().SingleAsync(m => m.Id == movieId, ct);

        Assert.Equal(DateTimeKind.Unspecified, genre.StartDate!.Value.Kind);
        Assert.Equal(DateTimeKind.Unspecified, genre.EndDate!.Value.Kind);
        Assert.Equal(start, genre.StartDate!.Value);
        Assert.Equal(end, genre.EndDate!.Value);
        Assert.Equal(DateTimeKind.Unspecified, readMovie.ReleaseDate!.Value.Kind);
        Assert.Equal(DateTimeKind.Unspecified, readMovie.PremieredAt!.Value.Kind);
        Assert.Equal(DateTimeKind.Unspecified, readMovie.EndedAt!.Value.Kind);
        Assert.Equal(release, readMovie.ReleaseDate!.Value);
        Assert.Equal(premiered, readMovie.PremieredAt!.Value);
        Assert.Equal(ended, readMovie.EndedAt!.Value);
    }

    [Fact]
    public async Task RecentEntryPublishedAt_ReadAfterReload_RemainsUnspecified()
    {
        var ct = TestContext.Current.CancellationToken;
        using var fixture = await ProgramScheduleTestDb.CreateAsync("kind-hybrid", ct);
        var source = await fixture.EnsureSourceAsync(1);
        var published = new DateTime(2001, 9, 3, 12, 0, 0);
        // Type defaults to the first enum member (Movie); RecentEntryType is defined twice in
        // the global namespace (client and server assembly), so it cannot be named here.
        fixture.Db.RecentEntries.Add(new RecentEntry { MediaSourceId = source.Id, PublishedAt = published });
        await fixture.SaveDiagAsync();

        fixture.Db.ChangeTracker.Clear();
        var read = await fixture.Db.RecentEntries.AsNoTracking().SingleAsync(ct);

        // Hybrid column: PublishedAt may carry an NFO date or a UTC timestamp depending on
        // the source value — it must not be UTC-marked; the pure UTC CreatedAt on the same
        // entity still goes through the convention.
        Assert.Equal(DateTimeKind.Unspecified, read.PublishedAt.Kind);
        Assert.Equal(published, read.PublishedAt);
        Assert.Equal(DateTimeKind.Utc, read.CreatedAt!.Value.Kind);
    }

    [Fact]
    public async Task Model_NonUtcColumns_HaveNoConverter()
    {
        var ct = TestContext.Current.CancellationToken;
        using var fixture = await ProgramScheduleTestDb.CreateAsync("kind-model-audit", ct);

        var dateTimeProperties = fixture.Db.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties()
                .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?))
                .Select(p => (Entity: t.ClrType.Name, Property: p)))
            .ToList();

        var withoutConverter = dateTimeProperties
            .Where(x => x.Property.GetValueConverter() is null)
            .Select(x => $"{x.Entity}.{x.Property.Name}")
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();

        Assert.Equal(
            NonUtcColumns.OrderBy(x => x, StringComparer.Ordinal).ToList(),
            withoutConverter);

        // Sample check: representative UTC columns do carry the convention converter.
        Assert.NotNull(dateTimeProperties.Single(x => x.Entity == "WatchedEntry" && x.Property.Name == "WatchedAt").Property.GetValueConverter());
        Assert.NotNull(dateTimeProperties.Single(x => x.Entity == "Setup" && x.Property.Name == "PlaylistBackfillLastSweepAt").Property.GetValueConverter());
        Assert.NotNull(dateTimeProperties.Single(x => x.Entity == "ProgramSlot" && x.Property.Name == "Start").Property.GetValueConverter());
    }
}
