using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using static Microsoft.Playwright.Assertions;
using VideoWebPlayer.Data;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>
/// Playwright E2E of the on-air switch (Issue #348): the admin toggle on
/// <c>/admin/tv-sender</c> stops the live stream end to end — <c>/api/live-stream/*</c>
/// answers 404 (playlist, segments and the standby path) while the program guide keeps
/// answering — and <c>/live-tv</c> swaps the player for the off-air image without reload.
/// Toggling back resumes delivery and the player re-attaches.
/// </summary>
[Trait("Category", "E2E")]
[OsInterface]
public sealed class TvSenderOnAirE2ETests : TVSenderAdminE2ETestBase
{
    /// <summary>Enables the TV sender with unrated material unrestricted: these tests seed their exact
    /// broadcast slots without a producing rule, so the schedule worker must not apply the orthogonal
    /// youth-protection night window for unknown ratings when it revalidates them in the background.</summary>
    private Task EnableTvSenderWithUnrestrictedUnratedMaterialAsync() => UpdateSetupAsync(s =>
    {
        s.TvSenderEnabled = true;
        s.ProgramScheduleUnknownRatingMode = ProgramScheduleUnknownRatingMode.Unrestricted;
    });

    /// <summary>Seeds a channel with a running broadcast slot (movie + media item) — the
    /// program guide reports a "now" entry, so <c>/live-tv</c> renders the player on air.</summary>
    /// <param name="movieTitle">Movie name to seed and air.</param>
    private async Task SeedRunningSlotAsync(string movieTitle)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await SeedProgramCoreAsync(db, $"OnAir-E2E-Sender {Guid.NewGuid():N}", movieTitle, TimeSpan.FromMinutes(90),
            [(TimeSpan.FromMinutes(-30), TimeSpan.FromMinutes(90), ProgramRuleType.MoviePrimeTime)]);
    }

    /// <summary>Opens <c>/live-tv</c> on air and captures the playlist URL the player
    /// requests — its <c>access_token</c> authorizes the endpoint checks below.</summary>
    /// <returns>The playlist URL including the <c>access_token</c> query parameter.</returns>
    private async Task<string> CapturePlaylistUrlAsync()
    {
        var m3u8Request = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnRequest(object? _, IRequest request)
        {
            if (request.Url.Contains("/api/live-stream/live.m3u8"))
                m3u8Request.TrySetResult(request.Url);
        }
        Page.Request += OnRequest;
        try
        {
            await Page.GotoAsync($"{ServerUrl}/live-tv");
            await Page.WaitForSelectorAsync("#live-tv-video", new PageWaitForSelectorOptions { Timeout = 30_000 });
            return await m3u8Request.Task.WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);
        }
        finally
        {
            Page.Request -= OnRequest;
        }
    }

    [Fact]
    [Flaky]
    public async Task Admin_TogglesOffAir_Stream404_LiveTvShowsOffAirImage()
    {
        if (SkipBrowser) return;
        await EnableTvSenderWithUnrestrictedUnratedMaterialAsync();
        await SeedRunningSlotAsync("Off-Air-Film");
        await OpenAdminPageAsAdminAsync();

        // On air: the player attaches and requests the playlist — the captured
        // access_token carries the admin's authorization for the direct checks.
        var playlistUrl = await CapturePlaylistUrlAsync();
        var onAirResponse = await Page.Context.APIRequest.GetAsync(playlistUrl);
        Assert.Equal(200, onAirResponse.Status);

        // Admin → Einstellungen → On-Air-Schalter aus (sofort wirkend, ohne „Speichern").
        await Page.GotoAsync($"{ServerUrl}/admin/tv-sender");
        await Page.WaitForSelectorAsync("#tvsender-tab-einstellungen", new PageWaitForSelectorOptions { Timeout = 30_000 });
        await SwitchTabAsync("#tvsender-tab-einstellungen", "#tab-einstellungen");
        await Expect(Page.Locator("#tvsender-on-air")).ToBeCheckedAsync();
        await Page.Locator("#tvsender-on-air").ClickAsync();
        await Expect(Page.Locator("#tvsender-channel-status")).ToContainTextAsync("gestoppt",
            new LocatorAssertionsToContainTextOptions { Timeout = 15_000 });

        // Wirkung end to end: Playlist, echtes Segment und Standby-Pfad antworten 404 —
        // die Programmauskunft bleibt erreichbar (Scope-Ausschluss 3).
        Assert.Equal(404, (await Page.Context.APIRequest.GetAsync(playlistUrl)).Status);
        Assert.Equal(404, (await Page.Context.APIRequest.GetAsync(playlistUrl.Replace("live.m3u8", "standby_0_00.ts"))).Status);
        var token = playlistUrl.Split("access_token=")[1];
        Assert.Equal(200, (await Page.Context.APIRequest.GetAsync($"{ServerUrl}/api/program-guide/now?access_token={token}")).Status);

        // Zuschauer-Sicht: Off-Air-Bild statt Player, Programm-Karten laufen weiter.
        await Page.GotoAsync($"{ServerUrl}/live-tv");
        await Expect(Page.Locator("#live-tv-off-air")).ToBeVisibleAsync(
            new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });
        await Page.WaitForFunctionAsync(
            OffAirImageReadyPredicate,
            options: new PageWaitForFunctionOptions { Timeout = 30_000 });
        await Expect(Page.Locator("#live-tv-now-title")).ToContainTextAsync("Off-Air-Film");
        Assert.Equal(0, await Page.Locator("#live-tv-video").CountAsync());
    }

    [Fact]
    public async Task Admin_TogglesBackOnAir_StreamAndPlayerResume()
    {
        if (SkipBrowser) return;
        await EnableTvSenderWithUnrestrictedUnratedMaterialAsync();
        await SeedRunningSlotAsync("On-Air-Film");
        await SetOnAirAsync(false);
        await OpenAdminPageAsAdminAsync();

        // Off-Air-Ausgangslage: Umschalter unmarkiert, Endpunkt 404.
        await Page.GotoAsync($"{ServerUrl}/admin/tv-sender");
        await Page.WaitForSelectorAsync("#tvsender-tab-einstellungen", new PageWaitForSelectorOptions { Timeout = 30_000 });
        await SwitchTabAsync("#tvsender-tab-einstellungen", "#tab-einstellungen");
        await Expect(Page.Locator("#tvsender-on-air")).Not.ToBeCheckedAsync();
        await Page.Locator("#tvsender-on-air").ClickAsync();
        await Expect(Page.Locator("#tvsender-channel-status")).ToContainTextAsync("auf Sendung",
            new LocatorAssertionsToContainTextOptions { Timeout = 15_000 });

        // Wiederaufnahme ohne Neustart: /live-tv rendert den Player wieder, der Player
        // ruft die Playlist an (echte oder Standby — jedenfalls kein 404 mehr).
        var playlistUrl = await CapturePlaylistUrlAsync();
        var response = await Page.Context.APIRequest.GetAsync(playlistUrl);
        Assert.Equal(200, response.Status);
        var playlist = await response.TextAsync();
        Assert.Contains("#EXTM3U", playlist);
    }

    [Fact]
    public async Task OffAirImage_IncompleteOrBroken_IsNotAccepted()
    {
        Assert.False(SkipBrowser, "Image regression requires an actual Chromium instance.");
        var requested = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=");
        await Page.RouteAsync("**/issue403-image/**", async route =>
        {
            if (route.Request.Url.EndsWith("broken.png", StringComparison.Ordinal))
            {
                await route.FulfillAsync(new() { Status = 404, Body = "missing image" });
                return;
            }
            requested.TrySetResult();
            await release.Task;
            await route.FulfillAsync(new() { Status = 200, ContentType = "image/png", BodyBytes = png });
        });
        try
        {
            await Page.SetContentAsync("<img id='live-tv-off-air' src='http://image-regression.test/issue403-image/delayed.png'>",
                new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await requested.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
            await Assert.ThrowsAsync<TimeoutException>(() => Page.WaitForFunctionAsync(OffAirImageReadyPredicate,
                options: new() { Timeout = 300 }));
            release.TrySetResult();
            await Page.WaitForFunctionAsync(OffAirImageReadyPredicate, options: new() { Timeout = 10_000 });
            Assert.True(await Page.EvaluateAsync<bool>("() => document.querySelector('#live-tv-off-air').naturalWidth > 0"));

            // Isolate the complete requirement while the decoded width remains positive.
            await Page.EvaluateAsync("() => Object.defineProperty(document.querySelector('#live-tv-off-air'), 'complete', { configurable: true, get: () => false })");
            await Assert.ThrowsAsync<TimeoutException>(() => Page.WaitForFunctionAsync(OffAirImageReadyPredicate,
                options: new() { Timeout = 300 }));
            await Page.EvaluateAsync("() => { const img = document.querySelector('#live-tv-off-air'); delete img.complete; img.src = 'http://image-regression.test/issue403-image/broken.png'; }");
            await Page.WaitForFunctionAsync("() => document.querySelector('#live-tv-off-air').complete", options: new() { Timeout = 10_000 });
            Assert.Equal(0, await Page.EvaluateAsync<int>("() => document.querySelector('#live-tv-off-air').naturalWidth"));
            await Assert.ThrowsAsync<TimeoutException>(() => Page.WaitForFunctionAsync(OffAirImageReadyPredicate,
                options: new() { Timeout = 300 }));
        }
        finally
        {
            release.TrySetResult();
            await Page.UnrouteAsync("**/issue403-image/**");
        }
    }

    internal const string OffAirImageReadyPredicate = "() => { const img = document.querySelector('#live-tv-off-air'); return !!img && img.complete && img.naturalWidth > 0; }";
}
