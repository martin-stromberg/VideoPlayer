using Microsoft.EntityFrameworkCore;
using VideoWebPlayer.Services;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>
/// Real-SQLite coverage for the provider-translated LIKE search path of
/// <see cref="ProgramClipGroupService.GetClipCandidatesAsync"/> — result filtering and wildcard escaping,
/// not the concrete SQL text shape.
/// </summary>
public sealed class ProgramClipGroupServiceTests_CandidateSearch
{
    private static CancellationToken CT => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetClipCandidatesAsync_SearchWithSubstring_ReturnsOnlyMatchingUnclassifiedVideos()
    {
        var ct = CT;
        var (fixture, service, adminId) = await SetupAsync("cgs-search-substring", ct);
        using var _ = fixture;
        var match = await fixture.SeedProbeItemAsync("Nachtsicht Intro.mkv", TimeSpan.FromMinutes(1), DateTime.UtcNow, 0, ct);
        var other = await fixture.SeedProbeItemAsync("Blooper Sammlung.mkv", TimeSpan.FromMinutes(1), DateTime.UtcNow, 0, ct);
        var classifiedMovie = await fixture.CreateMovieAsync("Film mit klassifizierter Datei", 1, TimeSpan.FromMinutes(90));
        var classifiedItem = await fixture.Db.MovieMediaItems
            .Where(link => link.MovieId == classifiedMovie.Id)
            .Select(link => link.MediaItem!)
            .SingleAsync(ct);
        classifiedItem.Name = "klassifizierte intro-Datei.mkv";
        await fixture.Db.SaveChangesAsync(ct);

        var candidates = await service.GetClipCandidatesAsync(adminId, "intro", null, 0, 200, ct);

        Assert.Contains(candidates, candidate => candidate.MediaItemId == match.Id);
        Assert.DoesNotContain(candidates, candidate => candidate.MediaItemId == other.Id);
        Assert.DoesNotContain(candidates, candidate => candidate.MediaItemId == classifiedItem.Id);
        Assert.All(candidates, candidate => Assert.Contains("intro", candidate.Name, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetClipCandidatesAsync_SearchWithLikeWildcards_TreatsThemAsLiterals()
    {
        var ct = CT;
        var (fixture, service, adminId) = await SetupAsync("cgs-search-wildcards", ct);
        using var _ = fixture;
        var percentLiteral = await fixture.SeedProbeItemAsync("clip 100% intro.mkv", TimeSpan.FromMinutes(1), DateTime.UtcNow, 0, ct);
        var percentLookalike = await fixture.SeedProbeItemAsync("clip 100abc intro.mkv", TimeSpan.FromMinutes(1), DateTime.UtcNow, 0, ct);
        var underscoreLiteral = await fixture.SeedProbeItemAsync("clip a_b intro.mkv", TimeSpan.FromMinutes(1), DateTime.UtcNow, 0, ct);
        var underscoreLookalike = await fixture.SeedProbeItemAsync("clip acb intro.mkv", TimeSpan.FromMinutes(1), DateTime.UtcNow, 0, ct);

        var percentCandidates = await service.GetClipCandidatesAsync(adminId, "100%", null, 0, 200, ct);
        var underscoreCandidates = await service.GetClipCandidatesAsync(adminId, "a_b", null, 0, 200, ct);

        Assert.Contains(percentCandidates, candidate => candidate.MediaItemId == percentLiteral.Id);
        Assert.DoesNotContain(percentCandidates, candidate => candidate.MediaItemId == percentLookalike.Id);
        Assert.Contains(underscoreCandidates, candidate => candidate.MediaItemId == underscoreLiteral.Id);
        Assert.DoesNotContain(underscoreCandidates, candidate => candidate.MediaItemId == underscoreLookalike.Id);
    }

    private static async Task<(ProgramScheduleTestDb Fixture, ProgramClipGroupService Service, string AdminId)> SetupAsync(
        string name, CancellationToken ct)
    {
        var fixture = await ProgramScheduleTestDb.CreateAsync(name, ct);
        var admin = await fixture.AddUserAsync("admin@example.org", isAdmin: true);
        return (fixture, new ProgramClipGroupService(fixture.Db), admin.Id);
    }
}
