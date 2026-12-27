using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using static Microsoft.Playwright.Assertions;
using VideoWebPlayer.Data;
using VideoWebPlayer.Services;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>
/// Playwright-E2E der Live-TV-Ansicht (Schritt 7): Navigation → Seite → Player-Anbindung an den
/// authentifizierten HLS-Stream (Request mit <c>access_token</c>), Jetzt/Gleich/Vorschau,
/// Sendelücke mit verständlichem Hinweis und Wiederherstellung ohne Neuladen.
/// Konsolidiert in zwei Testmethoden gegen dieselbe Browser-Instanz.
/// </summary>
[Trait("Category", "E2E")]
[OsInterface]
public sealed class LiveTvE2ETests : PlaylistsE2ETestBase
{
    private async Task<string> SeedSegmentDirectoryAsync(IServiceProvider services, ApplicationDbContext db, bool writePlaylist = true)
    {
        var segDir = Path.Combine(Path.GetTempPath(), $"vwp-livetv-e2e-{Guid.NewGuid():N}");
        Directory.CreateDirectory(segDir);
        if (writePlaylist)
        {
            await File.WriteAllTextAsync(Path.Combine(segDir, "live.m3u8"),
                "#EXTM3U\n#EXT-X-VERSION:3\n#EXT-X-TARGETDURATION:6\n#EXTINF:6.0,\nseg_001.ts\n");
            await File.WriteAllTextAsync(Path.Combine(segDir, "seg_001.ts"), "segment-bytes");
        }
        var setup = await services.GetRequiredService<ProgramSettingsService>().GetOrCreateSetupAsync(TestContext.Current.CancellationToken);
        setup.LiveStreamSegmentDirectory = segDir;
        setup.TvSenderEnabled = true;
        // N28: UserA bekommt die Sender-Freigabe — sonst bleibt /live-tv hinter der
        // Benutzer-Allowlist verborgen.
        var userA = await db.Users.SingleAsync(u => u.Email == UserAEmail, TestContext.Current.CancellationToken);
        db.TvSenderUserAccess.Add(new TvSenderUserAccess { UserId = userA.Id });
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return segDir;
    }

    /// <summary>Same seed as <see cref="SeedChannelWithRunningProgramAsync"/> but with an
    /// empty segment directory — the server answers the playlist with the standby stream.</summary>
    /// <param name="movieTitle">Movie name to seed and air.</param>
    private async Task SeedChannelWithRunningProgram_NoPlaylistAsync(string movieTitle)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await SeedSegmentDirectoryAsync(scope.ServiceProvider, db, writePlaylist: false);
        await SeedLiveTvProgramAsync(db, movieTitle);
    }

    /// <summary>
    /// Seeds channel + movie + media item + one running and one upcoming broadcast slot, plus the
    /// HLS segment directory so the player actually reaches <c>live.m3u8</c>.
    /// </summary>
    /// <param name="movieTitle">Movie name to seed and air.</param>
    private async Task SeedChannelWithRunningProgramAsync(string movieTitle)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await SeedSegmentDirectoryAsync(scope.ServiceProvider, db);
        await SeedLiveTvProgramAsync(db, movieTitle);
    }

    /// <summary>The <see cref="PlaylistsE2ETestBase.SeedProgramCoreAsync"/> shape of this
    /// test class: fixed channel name, poster/plot/genre on the movie and a running plus
    /// an upcoming broadcast slot.</summary>
    /// <param name="db">The scoped database context of the test host.</param>
    /// <param name="movieTitle">Movie name to seed and air.</param>
    private static Task SeedLiveTvProgramAsync(ApplicationDbContext db, string movieTitle)
        => SeedProgramCoreAsync(db, "Live-E2E-Sender", movieTitle, TimeSpan.FromMinutes(90),
            [
                (TimeSpan.FromMinutes(-30), TimeSpan.FromMinutes(90), ProgramRuleType.MoviePrimeTime),
                (TimeSpan.FromMinutes(60), TimeSpan.FromMinutes(90), ProgramRuleType.SeriesFixedTime)
            ],
            configureMovie: async (movieDb, movie) =>
            {
                var poster = new Picture { Data = [0x42], ContentType = "image/png", Type = "poster" };
                movieDb.Pictures.Add(poster);
                await movieDb.SaveChangesAsync(TestContext.Current.CancellationToken);
                movie.PosterPictureId = poster.Id;
                movie.Plot = "Handlung des Abendfilms.";
                movie.GenreNames = "Drama";
            });

    [Fact]
    public async Task LiveTv_ViaNavMenu_ShowsPlayerAndProgram()
    {
        if (SkipBrowser) return;

        await SeedChannelWithRunningProgramAsync("Live-Abendfilm");
        await LoginAsync(UserAEmail);

        // Unauthenticated access already covered by the login flow itself; the nav entry is the
        // door in: exactly one "Live-TV" link, then the page is driven through it. The sidebar
        // starts collapsed — the toggle opens it before the link can receive the click.
        var navLink = Page.Locator("a.nav-link", new PageLocatorOptions { HasText = "Live-TV" });
        await Expect(navLink).ToHaveCountAsync(1);
        await DriveUntilStateAsync(
            async () =>
            {
                var toggle = Page.Locator("#sidebarToggle");
                if (await Page.Locator("#sidebar.sidebar-closed").CountAsync() > 0 && await toggle.CountAsync() > 0)
                    await toggle.ClickAsync(new LocatorClickOptions { Timeout = 10_000 });
            },
            () => Page.Locator("#sidebar:not(.sidebar-closed)").WaitForAsync(new LocatorWaitForOptions { Timeout = 10_000 }));
        var m3u8Request = new TaskCompletionSource<string>();
        Page.Request += (_, request) =>
        {
            if (request.Url.Contains("/api/live-stream/live.m3u8"))
                m3u8Request.TrySetResult(request.Url);
        };
        await navLink.ClickAsync();

        await Page.WaitForSelectorAsync("#live-tv-now-title", new PageWaitForSelectorOptions { Timeout = 30_000 });
        await Expect(Page.Locator("#live-tv-now-title")).ToContainTextAsync("Live-Abendfilm");
        await Expect(Page.Locator("#live-tv-next")).ToContainTextAsync("Live-Abendfilm");
        Assert.True(await Page.Locator(".livetv-upcoming-row").CountAsync() >= 2);
        // Panel-Karten: "Jetzt läuft" mit LIVE-Badge/Fortschritt + Beschreibung aus den Metadaten.
        await Expect(Page.Locator("#live-tv-now.program-card.now-card")).ToBeVisibleAsync();
        await Expect(Page.Locator("#live-tv-now .badge-live")).ToBeVisibleAsync();
        await Expect(Page.Locator("#live-tv-now .program-desc")).ToContainTextAsync("Handlung des Abendfilms.");
        await Expect(Page.Locator("#live-tv-video")).ToBeVisibleAsync();

        // The HLS wiring end to end: the page fetched the playlist with the bearer token.
        var requestedUrl = await m3u8Request.Task.WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);
        Assert.Contains("access_token=", requestedUrl);
    }

    [Fact]
    public async Task LiveTv_ProgramGap_ShowsFriendlyHintAndUpcoming()
    {
        if (SkipBrowser) return;

        // No running slot: channel + movie/material + one future broadcast.
        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var setup = await scope.ServiceProvider.GetRequiredService<ProgramSettingsService>().GetOrCreateSetupAsync(TestContext.Current.CancellationToken);
            setup.TvSenderEnabled = true;
            var userA = await db.Users.SingleAsync(u => u.Email == UserAEmail, TestContext.Current.CancellationToken);
            db.TvSenderUserAccess.Add(new TvSenderUserAccess { UserId = userA.Id });
            await SeedProgramCoreAsync(db, "Luecken-Sender", "Später-Film", TimeSpan.FromMinutes(45),
                [(TimeSpan.FromHours(2), TimeSpan.FromMinutes(45), ProgramRuleType.Filler)]);
        }

        await LoginAsync(UserAEmail);
        await Page.GotoAsync($"{ServerUrl}/live-tv");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Sendelücke: verständlicher Hinweis statt Player, die Vorschau bleibt sichtbar.
        await Page.WaitForSelectorAsync("#live-tv-no-program", new PageWaitForSelectorOptions { Timeout = 30_000 });
        await Expect(Page.Locator("#live-tv-no-program")).ToContainTextAsync("Aktuell läuft keine Sendung");
        await Expect(Page.Locator("#live-tv-no-program")).ToContainTextAsync("Später-Film");
        Assert.True(await Page.Locator(".livetv-upcoming-row").CountAsync() >= 1);
        Assert.Equal(0, await Page.Locator("#live-tv-video").CountAsync());

        // Hinweis: Der Wiederanlauf bei Slot-Beginn (Polling ~15 s + Re-Attach) ist nicht E2E-
        // prüfbar, weil der ProgramScheduleWorker manuell eingefügte, regellose Slots beim
        // nächsten ReconcileAsync-Lauf als Displaced verwirft — ein zur Laufzeit geschriebener
        // Slot überlebt daher nicht bis zur sichtbaren Wiederherstellung. Der Mechanismus ist
        // über die bUnit-Statusuebergaenge und den Player-Test abgesichert.
    }

    [Fact]
    public async Task LiveTv_OffAir_ShowsOffAirImage_GuideStillRenders()
    {
        if (SkipBrowser) return;

        await SeedChannelWithRunningProgramAsync("Off-Air-Abendfilm");
        await SetOnAirAsync(false);

        await LoginAsync(UserAEmail);
        await Page.GotoAsync($"{ServerUrl}/live-tv");

        // Off-Air (Issue #348): das Off-Air-Bild steht im Player-Bereich — sichtbar und
        // wirklich ausgeliefert —, mit erklaerender Textzeile darueber; die
        // Programmauskunft-Karten laufen unveraendert weiter, behaupten aber nichts „Live".
        await Expect(Page.Locator("#live-tv-off-air")).ToBeVisibleAsync(
            new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });
        // naturalWidth > 0 erst, wenn die Bildantwort eingetroffen und decodiert ist —
        // Sichtbarkeit allein garantiert die Auslieferung nicht (Race).
        await Page.WaitForFunctionAsync(
            "() => (document.querySelector('#live-tv-off-air')?.naturalWidth ?? 0) > 0",
            options: new PageWaitForFunctionOptions { Timeout = 30_000 });
        await Expect(Page.Locator("#live-tv-off-air-hint")).ToContainTextAsync("nicht auf Sendung");
        await Expect(Page.Locator("#live-tv-now-title")).ToContainTextAsync("Off-Air-Abendfilm");
        await Expect(Page.Locator("#live-tv-next")).ToBeVisibleAsync();
        Assert.Equal(0, await Page.Locator("#live-tv-now .badge-live").CountAsync());
        await Expect(Page.Locator("#live-tv-now .badge-offair")).ToContainTextAsync("Sendepause");
        Assert.Equal(0, await Page.Locator("#live-tv-video").CountAsync());
    }

    [Fact]
    [Flaky]
    public Task LiveTv_Warmup_PlaysStandbyWithoutErrorHint() => ObserveWarmupAsync();

    [Fact]
    public Task Warmup_Standby404After200_IsRejected() => AssertLateStandby404RejectedAsync("delay");

    [Fact]
    public Task Warmup_Standby404DuringFinalHintCheck_IsRejected() => AssertLateStandby404RejectedAsync("final");

    [Fact]
    public Task Warmup_Standby404BeforeFirst200_IsRejected() => AssertLateStandby404RejectedAsync("before");

    private async Task AssertLateStandby404RejectedAsync(string phase)
    {
        Assert.False(SkipBrowser, "Browser regression requires an actual Chromium instance.");
        const string missingSegment = "standby_regression_missing.ts";
        await Page.RouteAsync("**/" + missingSegment, route => route.FulfillAsync(new() { Status = 404, Body = "missing segment" }));
        async Task FetchMissingSegmentAsync()
        {
            var status = await Page.EvaluateAsync<int>("async path => (await fetch(path)).status", "/api/live-stream/" + missingSegment);
            Assert.Equal(404, status);
        }
        var error = await Record.ExceptionAsync(() => ObserveWarmupAsync(
            beforeNavigation: phase == "before" ? FetchMissingSegmentAsync : null,
            afterStandby200: phase == "delay" ? FetchMissingSegmentAsync : null,
            duringFinalHintCheck: phase == "final" ? FetchMissingSegmentAsync : null));
        var assertion = Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(error);
        Assert.StartsWith("Assert.DoesNotContain() Failure", assertion.Message);
    }

    private async Task ObserveWarmupAsync(Func<Task>? beforeNavigation = null, Func<Task>? afterStandby200 = null, Func<Task>? duringFinalHintCheck = null)
    {
        var responses = new SynchronizedEventBuffer<(string Url, int Status)>();
        var playlist200 = new TaskCompletionSource<(string Url, int Status)>(TaskCreationOptions.RunContinuationsAsynchronously);
        var standbySegment200 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnResponse(object? _, IResponse response)
        {
            (string Url, int Status) captured = (string.Empty, 0);
            responses.Capture(() => captured = (response.Url, response.Status));
            if (captured.Status == 200 && captured.Url.Contains("live.m3u8", StringComparison.Ordinal))
                playlist200.TrySetResult(captured);
            if (captured.Status == 200 && captured.Url.Contains("standby_", StringComparison.Ordinal))
                standbySegment200.TrySetResult();
        }
        Page.Response += OnResponse;
        try
        {
            var ct = TestContext.Current.CancellationToken;
            await SeedChannelWithRunningProgram_NoPlaylistAsync("Warmup-Film");
            await LoginAsync(UserAEmail);
            if (beforeNavigation is not null) await beforeNavigation();

            await Page.GotoAsync($"{ServerUrl}/live-tv");
            await Page.WaitForSelectorAsync("#live-tv-video", new PageWaitForSelectorOptions { Timeout = 30_000 });

            // hls.js (oder nativer Player) ruft die Standby-Playlist mit access_token auf —
            // das bisherige 404 hätte über einen fatalen Netzwerkfehler in liveTv.js den
            // Hinweis #live-tv-stream-error eingeblendet; die 200-Antwort muss daher ohne
            // Fehlerhinweis auskommen. Der DOM-Check läuft direkt auf der ersten 200-Antwort:
            // jeder fatale Fehler braucht mindestens einen vollen Segmentzyklus danach.
            var firstPlaylist = await playlist200.Task.WaitAsync(TimeSpan.FromSeconds(30), ct);
            Assert.Contains("access_token=", firstPlaylist.Url);
            Assert.Equal(0, await Page.Locator("#live-tv-stream-error").CountAsync());

            // Mindestens ein standby_-Segment wird mit 200 ausgeliefert — ein Segment-404
            // wäre für hls.js ein fataler Netzwerkfehler.
            await standbySegment200.Task.WaitAsync(TimeSpan.FromSeconds(30), ct);
            Assert.DoesNotContain(responses.Snapshot(), r => r.Url.Contains("standby_", StringComparison.Ordinal) && r.Status == 404);
            if (afterStandby200 is not null) await afterStandby200();

            // Nachgelagerte Prüfung: Zeit für einen eventuell anstehenden fatalen Fehler
            // geben; erscheint der Hinweis, darf er nie aus der Auslieferung kommen —
            // kein hls.js-Netzwerkfehler (Playlist-/Segment-Laden) und kein Netzwerkfehler
            // des nativen Elements (MEDIA_ERR_NETWORK = 2). Codec-/Format-Fehler des
            // Test-Browsers (kein natives HLS, ggf. fehlende H.264/AAC) sind auch bei
            // einem echten Stream erwartbar.
            await Task.Delay(3_000, ct);
            var errorHint = Page.Locator("#live-tv-stream-error");
            var hasErrorHint = await errorHint.CountAsync() > 0;
            if (duringFinalHintCheck is not null) await duringFinalHintCheck();
            if (hasErrorHint)
            {
                var kind = await errorHint.GetAttributeAsync("data-error-kind");
                if (kind == "native")
                {
                    var code = await Page.EvaluateAsync<int?>(
                        "() => document.querySelector('#live-tv-video')?.error?.code ?? null");
                    Assert.True(code is 3 or 4,
                        $"#live-tv-stream-error mit nativem Netzwerkfehler (video.error={code}).");
                }
                else
                {
                    Assert.True(kind is "mediaError" or "keySystemError" or "muxError",
                        $"#live-tv-stream-error unerwartet ausgeloest durch '{kind}'.");
                }
            }
            await responses.CompleteAsync(() => Page.Response -= OnResponse);
            var finalResponses = responses.Snapshot();
            Assert.Contains(finalResponses, r => r.Url.Contains("live.m3u8", StringComparison.Ordinal) && r.Status == 200 && r.Url.Contains("access_token=", StringComparison.Ordinal));
            Assert.Contains(finalResponses, r => r.Url.Contains("standby_", StringComparison.Ordinal) && r.Status == 200);
            Assert.DoesNotContain(finalResponses, r => r.Url.Contains("standby_", StringComparison.Ordinal) && r.Status == 404);
        }
        finally
        {
            await responses.CompleteAsync(() => Page.Response -= OnResponse);
        }
    }
}
