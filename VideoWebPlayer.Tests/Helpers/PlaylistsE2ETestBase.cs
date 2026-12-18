using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using VideoWebPlayer.Client.Models;
using VideoWebPlayer.Data;
using VideoWebPlayer.Services;
using Xunit;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>
/// Stellt einen echten, per Playwright gesteuerten Browser gegen eine gehostete
/// <see cref="global::Program"/>-Instanz mit vorbelegten Playlist-Testbenutzern bereit, damit
/// Playlist-Listenansicht und -Detailseite als gerenderte Blazor-/Browser-Ereignisse geprüft
/// werden können.
/// </summary>
public abstract class PlaylistsE2ETestBase : IAsyncLifetime
{
    protected const string UserAEmail = "playlist-user-a@test.com";
    protected const string UserBEmail = "playlist-user-b@test.com";
    protected const string Password = "P@ssw0rd123!";

    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;

    protected IPage Page { get; private set; } = null!;
    protected string ServerUrl { get; private set; } = null!;
    protected bool SkipBrowser { get; private set; }

    /// <summary>
    /// The service provider of the hosted application, for E2E tests that need to seed data the
    /// dedicated <c>Seed*</c> helpers do not cover (e.g. pictures of a specific size).
    /// </summary>
    protected IServiceProvider Services => _factory.Services;

    protected PlaylistsE2ETestBase()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"vwp-playlists-e2e-{Guid.NewGuid()}.db");
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);

        var jwtKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));

        _factory = new WebApplicationFactory<global::Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.UseUrls("http://127.0.0.1:0");
                builder.UseStaticWebAssets();
                builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
                builder.UseSetting("Jwt:Key", jwtKey);
                builder.UseSetting("Jwt:ApiToken", "test-api-token");
                builder.ConfigureServices(services =>
                {
                    services.Configure<HttpsRedirectionOptions>(options => options.HttpsPort = null);
                });
                ConfigureWebHostBuilder(builder);
            });
    }

    /// <summary>
    /// Erweiterungspunkt fuer abgeleitete E2E-Basisklassen: wird innerhalb des
    /// <c>WithWebHostBuilder</c>-Callbacks aufgerufen (z. B. um <c>UseSetting</c>-Umbiegen oder
    /// Dienst-Neuregistrierungen fuer einen bestimmten Szenario-Test vorzunehmen). Laeuft erst
    /// beim Host-Start in <see cref="InitializeAsync"/> — abgeleitete Klassen koennen in ihrer
    /// eigenen <c>InitializeAsync</c> zuerst Fixtures hochfahren und dann
    /// <c>base.InitializeAsync()</c> aufrufen.
    /// </summary>
    /// <param name="builder">Der <see cref="IWebHostBuilder"/> des Test-Hosts.</param>
    protected virtual void ConfigureWebHostBuilder(IWebHostBuilder builder)
    {
    }

    public virtual async ValueTask InitializeAsync()
    {
        _factory.UseKestrel();
        _factory.StartServer();

        var server = _factory.Services.GetRequiredService<IServer>();
        var addressFeature = server.Features.Get<IServerAddressesFeature>();
        ServerUrl = addressFeature!.Addresses.First().TrimEnd('/');

        await SeedUsersAsync();

        try
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
            _context = await _browser.NewContextAsync();
            Page = await _context.NewPageAsync();
            Page.SetDefaultTimeout(30_000);
        }
        catch (PlaywrightException)
        {
            SkipBrowser = true;
            _playwright?.Dispose();
        }
    }

    public virtual async ValueTask DisposeAsync()
    {
        if (Page is not null)
            await Page.CloseAsync();
        if (_context is not null)
            await _context.CloseAsync();
        if (_browser is not null)
            await _browser.CloseAsync();
        _playwright?.Dispose();

        _factory.Dispose();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }

    protected async Task LoginAsync(string email)
    {
        await Page.GotoAsync($"{ServerUrl}/Account/Login");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.FillAsync("#email", email);
        await Page.FillAsync("#password", Password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.Load);

        // Wait for Blazor Server to become interactive.
        await Page.WaitForTimeoutAsync(2000);
    }

    /// <summary>
    /// Adds a media entry via the <c>MediaSearchSelector</c> live-search UI: types the given search
    /// term into the search input, waits for the matching result tile to appear and clicks it, which
    /// invokes <c>PlaylistEntriesList.OnMediaSelectedAsync</c> and adds the entry. Shared by
    /// <see cref="global::VideoWebPlayer.Tests.PlaylistEntriesE2ETests"/> and
    /// <see cref="global::VideoWebPlayer.Tests.PlaylistMediaSearchE2ETests"/>, which both drive the
    /// same search-and-select flow with different fixture data.
    /// </summary>
    /// <param name="searchTerm">The search term to type into the live-search input.</param>
    /// <param name="mediaType">The media type of the expected result tile.</param>
    /// <param name="mediaId">The media id of the expected result tile.</param>
    protected async Task SelectSearchResultAsync(string searchTerm, string mediaType, long mediaId)
    {
        var resultLocator = Page.Locator($".media-search-result[data-media-type='{mediaType}'][data-media-id='{mediaId}']");
        await DriveUntilStateAsync(
            async () =>
            {
                // Re-established every round: the hand-over may have replaced the whole content area again.
                await EnterAddModeAsync();
                await Page.FillAsync(".media-search-input", searchTerm, new PageFillOptions { Timeout = InteractionAttemptTimeout });
            },
            () => resultLocator.WaitForAsync(new LocatorWaitForOptions { Timeout = InteractionAttemptTimeout }));

        // From here on the circuit is proven to be live (the result tiles only exist because the server
        // answered the search), so clicking and waiting for the result needs no further repetition.
        await resultLocator.ClickAsync();
        await WaitForMediaAddedAsync();
    }

    /// <summary>
    /// How long a single round of <see cref="DriveUntilStateAsync"/> waits, both for the interaction's own
    /// target element and for the state it must produce.
    /// </summary>
    private const float InteractionAttemptTimeout = 10_000;

    /// <summary>
    /// How long <see cref="DriveUntilStateAsync"/> keeps driving a step before letting the last round's
    /// Playwright error through.
    /// </summary>
    private const int InteractionDeadlineMilliseconds = 60_000;

    /// <summary>
    /// Drives a UI step until the DOM state it must produce is there, repeating the step while it has no
    /// visible effect.
    /// </summary>
    /// <remarks>
    /// The two known flaky playlist tests both failed during the hand-over from Blazor Server's pre-rendered
    /// page to its connected circuit. In that window the page looks finished but reaches no server: an input
    /// or click is silently lost, and the whole content area is replaced once the circuit takes over - so the
    /// element the step was working on can even vanish mid-step. No length of waiting brings a lost
    /// interaction back, which is why raising the timeouts alone does not fix it; driving the same step again
    /// does. Everything here still waits for an observable state - the round timeout only decides when to try
    /// again, never whether the expected state has to appear, and after the deadline the real Playwright error
    /// (including its call log) is what the test reports.
    /// </remarks>
    /// <param name="interaction">The step to (re-)issue, e.g. typing into the live-search field.</param>
    /// <param name="waitForState">Waits for the state the step must produce.</param>
    protected static async Task DriveUntilStateAsync(Func<Task> interaction, Func<Task> waitForState)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(InteractionDeadlineMilliseconds);
        while (true)
        {
            var lastRound = DateTime.UtcNow >= deadline;
            try
            {
                await interaction();
                await waitForState();
                return;
            }
            catch (TimeoutException) when (!lastRound)
            {
                // Page not interactive yet (or re-rendered underneath us) - drive the same step again.
            }
        }
    }

    /// <summary>
    /// Waits until the add triggered by clicking a search result is really finished - server answer applied
    /// AND the entry list reloaded - instead of waiting a fixed second for it.
    /// </summary>
    /// <remarks>
    /// The observable end state is the reset search selector: <c>PlaylistEntriesList.OnMediaSelectedAsync</c>
    /// calls <c>MediaSearchSelector.Reset()</c> - which drops the results and renders - only after
    /// <c>AddEntryAsync</c> (server call, status message, and <c>LoadInitialPageAsync</c> reloading the
    /// entries) has completed, so a vanished <c>.media-search-results</c> grid proves the whole add finished.
    /// This is deliberately not a wait for the new entry tile: while the "Titel hinzufügen" area is shown, the
    /// tile list is not rendered at all (see the <c>@if (ShowAddMode)</c> branch in
    /// <c>PlaylistEntriesList.razor</c>), and a TVShow/TVShowSeason/MovieCollection never gets a tile of its
    /// own anyway (<c>IsRenderableEntry</c>). Waiting for the status element afterwards covers both outcomes -
    /// the success message and the error message of a refused add (duplicate, no access) are the same element
    /// (<c>#playlist-entries-status</c>), and after the reset it carries this add's message, not a stale one
    /// from a previous call.
    /// </remarks>
    private async Task WaitForMediaAddedAsync()
    {
        await Page.Locator(".media-search-results").WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Detached });
        await Page.WaitForSelectorAsync("#playlist-entries-status");
    }

    /// <summary>
    /// Switches the detail page to the "Titel hinzufügen" area (search to add titles) if it is not shown yet.
    /// An empty playlist starts in that mode, a non-empty one in the list mode.
    /// </summary>
    /// <remarks>
    /// The header's mode toggle shows only the button for the respective OTHER area, so
    /// <c>#playlist-mode-add-button</c> exists exactly while the title list is shown. Waiting for "search field
    /// OR add button" first is therefore required: the detail page decides its area only after the first page
    /// of entries has loaded, and before that neither of the two exists.
    /// </remarks>
    protected Task ShowAddModeAsync()
        => DriveUntilStateAsync(
            EnterAddModeAsync,
            () => Page.Locator(".media-search-input").WaitForAsync(new LocatorWaitForOptions { Timeout = InteractionAttemptTimeout }));

    /// <summary>
    /// One round of <see cref="ShowAddModeAsync"/>: clicks the mode toggle when it is there, and does nothing
    /// while the search area is already shown or neither of the two exists (the content area is being
    /// re-rendered) - <see cref="DriveUntilStateAsync"/> then simply comes back.
    /// </summary>
    private async Task EnterAddModeAsync()
    {
        if (await Page.Locator(".media-search-input").CountAsync() > 0)
            return;

        var toggle = Page.Locator("#playlist-mode-add-button");
        if (await toggle.CountAsync() > 0)
            await toggle.ClickAsync(new LocatorClickOptions { Timeout = InteractionAttemptTimeout });
    }

    /// <summary>
    /// Switches the detail page to the "Titel der Playlist" area (the entry tiles) if it is not shown yet.
    /// </summary>
    /// <remarks>
    /// <c>#playlist-mode-entries-button</c> exists exactly while the add area is shown (see
    /// <see cref="ShowAddModeAsync"/>), so its mere presence means "not in the list area yet". In the read-only
    /// view no toggle exists at all and the list is the only area.
    /// </remarks>
    protected Task ShowEntriesAsync()
        => DriveUntilStateAsync(
            EnterEntriesModeAsync,
            // The tile list (or the empty state) is the observable result of the switch, and the tiles inside
            // it render in the very same batch - no fixed settling delay is needed on top of it.
            () => Page.Locator(".playlist-entries-list, .admin-empty-state").First.WaitForAsync(new LocatorWaitForOptions { Timeout = InteractionAttemptTimeout }));

    /// <summary>
    /// One round of <see cref="ShowEntriesAsync"/>, see <see cref="EnterAddModeAsync"/>.
    /// </summary>
    private async Task EnterEntriesModeAsync()
    {
        var toggle = Page.Locator("#playlist-mode-entries-button");
        if (await toggle.CountAsync() > 0)
            await toggle.ClickAsync(new LocatorClickOptions { Timeout = InteractionAttemptTimeout });
    }

    /// <summary>
    /// Selects the entry tile of the given media (click) - its information then shows in the header.
    /// </summary>
    /// <param name="mediaType">The media type of the entry.</param>
    /// <param name="mediaId">The media id of the entry.</param>
    protected async Task SelectEntryAsync(string mediaType, long mediaId)
    {
        await ShowEntriesAsync();
        var rowSelector = $".playlist-entry-row[data-media-type='{mediaType}'][data-media-id='{mediaId}']";
        await DriveUntilStateAsync(
            async () =>
            {
                var row = Page.Locator(rowSelector);
                if (await row.CountAsync() > 0 && await row.GetAttributeAsync("aria-selected") != "true")
                    await row.ClickAsync(new LocatorClickOptions { Timeout = InteractionAttemptTimeout });
            },
            () => Page.Locator($"{rowSelector}[aria-selected='true']").WaitForAsync(
                new LocatorWaitForOptions { Timeout = InteractionAttemptTimeout }));
        await Page.WaitForSelectorAsync("#playlist-detail-selected-entry");
    }

    /// <summary>
    /// Starts playlist playback at the given entry the way the detail page now offers it: select the tile, then
    /// click "Abspielen" in the header (the tiles no longer carry a play button).
    /// </summary>
    /// <param name="mediaType">The media type of the entry.</param>
    /// <param name="mediaId">The media id of the entry.</param>
    protected async Task PlayEntryFromHeaderAsync(string mediaType, long mediaId)
    {
        await SelectEntryAsync(mediaType, mediaId);
        await Page.ClickAsync("#playlist-detail-play-entry-button");
    }

    /// <summary>
    /// Like <see cref="PlayEntryFromHeaderAsync"/> for a playlist that has exactly one entry tile.
    /// </summary>
    protected async Task PlaySoleEntryFromHeaderAsync()
    {
        await ShowEntriesAsync();
        await Page.ClickAsync(".playlist-entry-row");
        await Page.WaitForSelectorAsync("#playlist-detail-selected-entry");
        await Page.ClickAsync("#playlist-detail-play-entry-button");
    }

    /// <summary>
    /// The locator of the rendered entry tiles of the detail page. Shared by the reorder E2E tests.
    /// </summary>
    protected const string EntryRowSelector = ".playlist-entries-list-wrap .playlist-entry-row";

    /// <summary>
    /// Sets up a playlist with three movies in manual sort mode on its detail page: creates it via the UI,
    /// seeds three movies, opens the detail page and switches the sort mode to "Manuell". Shared by the
    /// reorder E2E tests (<c>PlaylistReorderE2ETests</c> for the quick actions,
    /// <c>PlaylistDragDropReorderE2ETests</c> for the drag gesture), which all need exactly this starting
    /// point.
    /// </summary>
    /// <param name="playlistName">The name to create the playlist with.</param>
    /// <returns>The entry tile locator and the initial front-to-back media-id order.</returns>
    protected async Task<(ILocator RowLocator, string[] InitialOrder)> SetupManualPlaylistWithThreeEntriesAsync(string playlistName)
    {
        await LoginAsync(UserAEmail);
        // 1440x900 (Desktop): bei der Standardgröße liegen die Kacheln teils unterhalb des Sichtbereichs.
        await Page.SetViewportSizeAsync(1440, 900);
        var row = await CreatePlaylistViaUiAsync(playlistName);
        await SeedMoviesIntoPlaylistAsync(playlistName, 3);
        await row.ClickAsync();
        await Page.WaitForSelectorAsync("#playlist-detail-name");
        await Page.WaitForTimeoutAsync(1500);

        await Page.ClickAsync(".playlist-sortmode-toggle-button");
        await Page.WaitForTimeoutAsync(1000);

        var rowLocator = Page.Locator(".playlist-entries-list-wrap .playlist-entry-row");
        var initialOrder = await rowLocator.EvaluateAllAsync<string[]>("els => els.map(e => e.getAttribute('data-media-id'))");
        Assert.Equal(3, initialOrder.Length);

        return (rowLocator, initialOrder);
    }

    protected async Task<ILocator> CreatePlaylistViaUiAsync(string name, string? description = null)
    {
        await Page.GotoAsync($"{ServerUrl}/playlists");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Opening the dialog is the first interactive action on the page and is therefore the one that gets
        // lost while the Blazor circuit is not connected yet - it is driven until the dialog is really there
        // instead of being preceded by a fixed wait (see DriveUntilStateAsync). Everything after it can rely
        // on a live circuit: the dialog only exists because the server processed that click.
        var nameInput = Page.Locator("#playlist-name-input");
        await DriveUntilStateAsync(
            async () =>
            {
                if (await nameInput.CountAsync() > 0)
                    return;

                var createButton = Page.Locator("#create-playlist-button");
                if (await createButton.CountAsync() > 0)
                    await createButton.ClickAsync(new LocatorClickOptions { Timeout = InteractionAttemptTimeout });
            },
            () => nameInput.WaitForAsync(new LocatorWaitForOptions { Timeout = InteractionAttemptTimeout }));

        await Page.FillAsync("#playlist-name-input", name);
        if (description is not null)
            await Page.FillAsync("#playlist-description-input", description);
        await Page.ClickAsync("#playlist-save-button");

        // The created row is the observable result of saving; the save click is deliberately not repeated,
        // since a second one would create a second playlist of the same name.
        var row = Page.Locator($".playlist-row[data-playlist-name='{name}']");
        await row.WaitForAsync();
        await Expect(row).ToBeVisibleAsync();
        return row;
    }

    /// <summary>
    /// Opens a new DI scope, resolves its <see cref="ApplicationDbContext"/> and the id of the single
    /// shared media source used by the <c>Seed*</c> helpers on this base class (creating it if needed),
    /// then runs <paramref name="action"/> against them before the scope is disposed. Centralizes the
    /// scope/db/source-id boilerplate that every seed helper previously repeated.
    /// </summary>
    /// <typeparam name="T">The result type produced by <paramref name="action"/>.</typeparam>
    /// <param name="long">The id of the single shared media source, passed to <paramref name="action"/>.</param>
    /// <param name="action">The callback to run against the scoped db context and media-source id.</param>
    /// <returns>The result produced by <paramref name="action"/>.</returns>
    private async Task<T> RunScopedAsync<T>(Func<ApplicationDbContext, long, Task<T>> action)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var sourceId = await EnsureMediaSourceIdAsync(db);
        return await action(db, sourceId);
    }

    /// <summary>
    /// Same as <see cref="RunScopedAsync{T}"/> for actions without a return value.
    /// </summary>
    /// <param name="action">The callback to run against the scoped db context and media-source id.</param>
    private Task RunScopedAsync(Func<ApplicationDbContext, long, Task> action)
        => RunScopedAsync<object?>(async (db, sourceId) =>
        {
            await action(db, sourceId);
            return null;
        });

    /// <summary>
    /// Same as <see cref="RunScopedAsync{T}"/>, additionally loading the playlist with the given name
    /// before running <paramref name="action"/>, for the seed helpers that add entries to an existing
    /// playlist.
    /// </summary>
    /// <typeparam name="T">The result type produced by <paramref name="action"/>.</typeparam>
    /// <param name="playlistName">The name of the existing playlist to load before running <paramref name="action"/>.</param>
    /// <param name="long">The id of the single shared media source, passed to <paramref name="action"/>.</param>
    /// <param name="Playlist">The loaded playlist, passed to <paramref name="action"/>.</param>
    /// <param name="action">The callback to run against the scoped db context, media-source id and playlist.</param>
    /// <returns>The result produced by <paramref name="action"/>.</returns>
    private Task<T> RunScopedWithPlaylistAsync<T>(string playlistName, Func<ApplicationDbContext, long, Playlist, Task<T>> action)
        => RunScopedAsync(async (db, sourceId) =>
        {
            var playlist = await db.Playlists.FirstAsync(p => p.Name == playlistName);
            return await action(db, sourceId, playlist);
        });

    /// <summary>
    /// Same as <see cref="RunScopedWithPlaylistAsync{T}"/> for actions without a return value.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to load before running <paramref name="action"/>.</param>
    /// <param name="action">The callback to run against the scoped db context, media-source id and playlist.</param>
    private Task RunScopedWithPlaylistAsync(string playlistName, Func<ApplicationDbContext, long, Playlist, Task> action)
        => RunScopedAsync(async (db, sourceId) =>
        {
            var playlist = await db.Playlists.FirstAsync(p => p.Name == playlistName);
            await action(db, sourceId, playlist);
        });

    /// <summary>
    /// Resolves the <see cref="ApplicationUser"/> with the given email address via the
    /// <see cref="UserManager{TUser}"/> registered in the given scope, throwing if no such user exists.
    /// Centralizes the "resolve test user or fail loudly" step shared by the unlock/access helpers below.
    /// </summary>
    /// <param name="scopedServices">The DI scope's service provider to resolve the <see cref="UserManager{TUser}"/> from.</param>
    /// <param name="email">The email address of the user to resolve.</param>
    /// <returns>The resolved <see cref="ApplicationUser"/>.</returns>
    private static async Task<ApplicationUser> ResolveUserByEmailAsync(IServiceProvider scopedServices, string email)
    {
        var userManager = scopedServices.GetRequiredService<UserManager<ApplicationUser>>();
        return await userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException($"Benutzer {email} wurde nicht gefunden.");
    }

    /// <summary>
    /// Seeds a single movie directly in the database (bypassing the UI) and returns its id, for use
    /// as the target of the playlist "add media" form in E2E tests.
    /// </summary>
    /// <param name="name">The name to give the created movie.</param>
    /// <returns>The id of the created movie.</returns>
    protected Task<long> SeedMovieAsync(string name)
        => RunScopedAsync(async (db, sourceId) =>
        {
            var movie = new Movie { Name = name, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.Movies.Add(movie);
            await db.SaveChangesAsync();
            return movie.Id;
        });

    /// <summary>
    /// Seeds a TV show with the given seasons and episode counts directly in the database and returns
    /// the show's id, for use as the target of the playlist "add media" form in E2E tests.
    /// </summary>
    /// <param name="showName">The name to give the created TV show.</param>
    /// <param name="SeasonName">The name of a season to create.</param>
    /// <param name="seasons">The (SeasonName, EpisodeCount) tuples describing the seasons and their episode counts.</param>
    /// <returns>The id of the created TV show.</returns>
    protected Task<long> SeedTvShowWithSeasonsAsync(string showName, params (string SeasonName, int EpisodeCount)[] seasons)
        => RunScopedAsync(async (db, sourceId) =>
        {
            var show = new TVShow { Name = showName, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.TVShows.Add(show);
            await db.SaveChangesAsync();

            foreach (var (seasonName, episodeCount) in seasons)
            {
                var season = new TVShowSeason { Name = seasonName, TVShowId = show.Id, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
                db.TVShowSeasons.Add(season);
                await db.SaveChangesAsync();

                for (var number = 1; number <= episodeCount; number++)
                {
                    db.TVShowEpisodes.Add(new TVShowEpisode
                    {
                        Name = $"{seasonName} Episode {number}",
                        Number = number,
                        TVShowSeasonId = season.Id,
                        MediaSourceId = sourceId,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                await db.SaveChangesAsync();
            }

            return show.Id;
        });

    /// <summary>
    /// Seeds a movie collection directly in the database (bypassing the UI) and returns its id, for
    /// use as a media-search target in E2E tests that do not need the collection pre-added to a
    /// playlist.
    /// </summary>
    /// <param name="name">The name to give the created movie collection.</param>
    /// <returns>The id of the created movie collection.</returns>
    protected Task<long> SeedMovieCollectionAsync(string name)
        => RunScopedAsync(async (db, sourceId) =>
        {
            var collection = new MovieCollection { Name = name, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.MovieCollections.Add(collection);
            await db.SaveChangesAsync();
            return collection.Id;
        });

    /// <summary>
    /// Seeds a TV show with a single season and the given number of episodes directly in the database
    /// (bypassing the UI), for use as a media-search target in E2E tests covering season/episode
    /// selection in the search UI.
    /// </summary>
    /// <param name="showName">The name to give the created TV show.</param>
    /// <param name="seasonName">The name to give the created season.</param>
    /// <param name="episodeCount">The number of episodes to create in the season.</param>
    /// <returns>The ids of the created show, season and episodes.</returns>
    protected Task<(long ShowId, long SeasonId, long[] EpisodeIds)> SeedTvShowWithSingleSeasonAsync(string showName, string seasonName, int episodeCount)
        => RunScopedAsync(async (db, sourceId) =>
        {
            var show = new TVShow { Name = showName, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.TVShows.Add(show);
            await db.SaveChangesAsync();

            var season = new TVShowSeason { Name = seasonName, TVShowId = show.Id, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.TVShowSeasons.Add(season);
            await db.SaveChangesAsync();

            var episodeIds = new List<long>();
            for (var number = 1; number <= episodeCount; number++)
            {
                var episode = new TVShowEpisode
                {
                    Name = $"{seasonName} Episode {number}",
                    Number = number,
                    TVShowSeasonId = season.Id,
                    MediaSourceId = sourceId,
                    CreatedAt = DateTime.UtcNow
                };
                db.TVShowEpisodes.Add(episode);
                await db.SaveChangesAsync();
                episodeIds.Add(episode.Id);
            }

            return (show.Id, season.Id, episodeIds.ToArray());
        });

    /// <summary>
    /// Seeds the given number of movies directly in the database (bypassing the UI) and adds them
    /// as top-level entries to the playlist with the given name, for use in virtual-scrolling /
    /// lazy-loading E2E tests that need more entries than fit on a single page.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to add the movies to.</param>
    /// <param name="count">The number of movies to create and add.</param>
    protected Task SeedMoviesIntoPlaylistAsync(string playlistName, int count)
        => RunScopedWithPlaylistAsync(playlistName, async (db, sourceId, playlist) =>
        {
            for (var number = 1; number <= count; number++)
            {
                var movie = new Movie
                {
                    Name = $"{playlistName} Film {number:D3}",
                    MediaSourceId = sourceId,
                    CreatedAt = DateTime.UtcNow,
                    ReleaseDate = new DateTime(2000, 1, 1).AddDays(number)
                };
                db.Movies.Add(movie);
                await db.SaveChangesAsync();

                db.PlaylistEntries.Add(new PlaylistEntry
                {
                    PlaylistId = playlist.Id,
                    MediaType = MediaTypeValues.Movie,
                    MediaId = movie.Id,
                    AddedAt = DateTime.UtcNow
                });
            }
            await db.SaveChangesAsync();
        });

    /// <summary>
    /// Removes the entry of the given media from the playlist directly in the database (bypassing the UI
    /// and the API), for E2E tests that need the server to refuse an action on an entry which vanished
    /// while the browser was still showing it - e.g. dropping a tile that no longer exists.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist.</param>
    /// <param name="mediaId">The media id of the entry to remove.</param>
    protected Task RemoveEntryFromDatabaseAsync(string playlistName, long mediaId)
        => RunScopedWithPlaylistAsync(playlistName, async (db, _, playlist) =>
        {
            var entry = await db.PlaylistEntries.FirstAsync(e => e.PlaylistId == playlist.Id && e.MediaId == mediaId);
            db.PlaylistEntries.Remove(entry);
            await db.SaveChangesAsync();
        });

    /// <summary>
    /// Seeds a TV show directly in the database and adds it as a top-level entry to the playlist with
    /// the given name, for use in E2E tests covering real unlock/access behavior (only TV shows and
    /// movie collections are recognized by <see cref="VideoWebPlayer.Services.IUnlockedMediaService"/>).
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to add the TV show to.</param>
    /// <param name="showName">The name to give the created TV show.</param>
    /// <returns>The id of the created TV show.</returns>
    protected Task<long> SeedTvShowIntoPlaylistAsync(string playlistName, string showName)
        => RunScopedWithPlaylistAsync(playlistName, async (db, sourceId, playlist) =>
        {
            var show = new TVShow { Name = showName, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.TVShows.Add(show);
            await db.SaveChangesAsync();

            db.PlaylistEntries.Add(new PlaylistEntry
            {
                PlaylistId = playlist.Id,
                MediaType = MediaTypeValues.TVShow,
                MediaId = show.Id,
                AddedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();

            return show.Id;
        });

    /// <summary>
    /// Seeds a movie with a real poster picture directly in the database and adds it as a top-level
    /// entry to the playlist with the given name, for use in E2E tests covering the playlist image column.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to add the movie to.</param>
    /// <param name="movieName">The name to give the created movie.</param>
    /// <returns>The id of the created movie.</returns>
    protected Task<long> SeedMovieWithPosterIntoPlaylistAsync(string playlistName, string movieName)
        => RunScopedWithPlaylistAsync(playlistName, async (db, sourceId, playlist) =>
        {
            // A real (if minimal) 1x1 transparent GIF is used here instead of arbitrary bytes: the browser
            // fetches the picture successfully either way, but only valid image data actually decodes and
            // renders, so arbitrary bytes would trigger the <img> element's onerror fallback despite the
            // HTTP request succeeding.
            var pixelGif = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBTAA7");
            var picture = new Picture { Type = "poster", Data = pixelGif, ContentType = "image/gif" };
            db.Pictures.Add(picture);
            await db.SaveChangesAsync();

            var movie = new Movie { Name = movieName, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow, PosterPictureId = picture.Id };
            db.Movies.Add(movie);
            await db.SaveChangesAsync();

            db.PlaylistEntries.Add(new PlaylistEntry
            {
                PlaylistId = playlist.Id,
                MediaType = MediaTypeValues.Movie,
                MediaId = movie.Id,
                AddedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();

            return movie.Id;
        });

    /// <summary>
    /// Makes the user with the given email address an administrator (flag and <c>IsAdmin</c> claim), so the detail
    /// page offers the "öffentlich" toggle to them as the owner of a playlist.
    /// </summary>
    /// <param name="userEmail">The email address of the user to promote.</param>
    protected async Task MakeUserAdminAsync(string userEmail)
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await ResolveUserByEmailAsync(scope.ServiceProvider, userEmail);

        user.IsAdmin = true;
        await userManager.UpdateAsync(user);
        await userManager.AddClaimAsync(user, new System.Security.Claims.Claim("IsAdmin", "True"));
    }

    /// <summary>
    /// Sets (or, with <see langword="null"/>, clears) the cover of the playlist with the given name directly in the
    /// database, for E2E tests that need a specific image (e.g. extreme sizes) or cover state.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist.</param>
    /// <param name="imageData">The PNG bytes of the cover, or <see langword="null"/> for no cover.</param>
    /// <param name="isUserUploaded">Whether the cover counts as uploaded by the user.</param>
    /// <returns>The id of the playlist.</returns>
    protected Task<long> SetPlaylistCoverAsync(string playlistName, byte[]? imageData, bool isUserUploaded)
        => RunScopedWithPlaylistAsync(playlistName, async (db, _, playlist) =>
        {
            if (imageData is null)
            {
                playlist.CoverPictureId = null;
                playlist.CoverPictureIsUserUploaded = false;
            }
            else
            {
                var picture = new Picture { Type = "cover", Data = imageData, ContentType = "image/png", PlaylistId = playlist.Id };
                db.Pictures.Add(picture);
                await db.SaveChangesAsync();
                playlist.CoverPictureId = picture.Id;
                playlist.CoverPictureIsUserUploaded = isUserUploaded;
            }

            await db.SaveChangesAsync();
            return playlist.Id;
        });

    /// <summary>
    /// Reads the current cover state of the playlist with the given name straight from the database.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist.</param>
    /// <returns>The cover picture id (or <see langword="null"/>) and whether it counts as uploaded.</returns>
    protected async Task<(long? CoverPictureId, bool IsUserUploaded)> GetPlaylistCoverStateAsync(string playlistName)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var playlist = await db.Playlists.AsNoTracking().FirstAsync(p => p.Name == playlistName);
        return (playlist.CoverPictureId, playlist.CoverPictureIsUserUploaded);
    }

    /// <summary>
    /// Seeds a movie with a poster picture, a plot and a release date into the playlist, for E2E tests of the
    /// entry information shown in the header.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist.</param>
    /// <param name="movieName">The name of the movie.</param>
    /// <param name="posterPng">The PNG bytes of the poster.</param>
    /// <returns>The id of the created movie.</returns>
    protected Task<long> SeedDetailedMovieIntoPlaylistAsync(string playlistName, string movieName, byte[] posterPng)
        => RunScopedWithPlaylistAsync(playlistName, async (db, sourceId, playlist) =>
        {
            var picture = new Picture { Type = "poster", Data = posterPng, ContentType = "image/png" };
            db.Pictures.Add(picture);
            await db.SaveChangesAsync();

            var movie = new Movie
            {
                Name = movieName,
                MediaSourceId = sourceId,
                CreatedAt = DateTime.UtcNow,
                PosterPictureId = picture.Id,
                ReleaseDate = new DateTime(2018, 4, 12),
                Plot = $"Handlung von {movieName}."
            };
            db.Movies.Add(movie);
            await db.SaveChangesAsync();

            db.PlaylistEntries.Add(new PlaylistEntry
            {
                PlaylistId = playlist.Id,
                MediaType = MediaTypeValues.Movie,
                MediaId = movie.Id,
                AddedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
            return movie.Id;
        });

    /// <summary>
    /// Resolves the database ids of a playlist and one of its entries, so a test can address the entry
    /// directly via the page's <c>?entryId=</c> URL parameter instead of going through the entry list.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist.</param>
    /// <param name="mediaType">The media type of the wanted entry (see <see cref="MediaTypeValues"/>).</param>
    /// <param name="mediaId">The media id of the wanted entry.</param>
    /// <returns>The playlist id and the id of the matching playlist entry.</returns>
    protected Task<(long PlaylistId, long EntryId)> GetPlaylistAndEntryIdAsync(string playlistName, string mediaType, long mediaId)
        => RunScopedWithPlaylistAsync(playlistName, async (db, _, playlist) =>
        {
            var entry = await db.PlaylistEntries
                .FirstAsync(e => e.PlaylistId == playlist.Id && e.MediaType == mediaType && e.MediaId == mediaId);
            return (playlist.Id, entry.Id);
        });

    /// <summary>
    /// Marks the playlist with the given name as public directly in the database (the UI only offers this to
    /// administrators), so E2E tests can show it to other users as a foreign public playlist.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to mark as public.</param>
    protected Task MakePlaylistPublicAsync(string playlistName)
        => RunScopedWithPlaylistAsync(playlistName, async (db, _, playlist) =>
        {
            playlist.IsPublic = true;
            await db.SaveChangesAsync();
        });

    /// <summary>
    /// Grants the given user unlocked access to a movie collection or TV show by inserting an
    /// <see cref="UnlockedMediaEntry"/> directly in the database, for use in E2E tests that need to
    /// manipulate the real per-user unlock/access status of a playlist entry.
    /// </summary>
    /// <param name="userEmail">The email address of the user to grant unlocked access to.</param>
    /// <param name="mediaType">The media type of the target entity (e.g. movie collection or TV show).</param>
    /// <param name="mediaId">The id of the target entity.</param>
    protected async Task UnlockMediaForUserAsync(string userEmail, string mediaType, long mediaId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var user = await ResolveUserByEmailAsync(scope.ServiceProvider, userEmail);

        db.UnlockedMediaEntries.Add(UnlockedMediaTestHelper.CreateUnlockedMediaEntry(user.Id, mediaType, mediaId));
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Grants the given user regular access to the single media source used by the other <c>Seed*</c>
    /// helpers on this base class, by inserting a <see cref="MediaSourceUser"/> entry directly in the
    /// database, for use in E2E tests that need to manipulate the real per-user source access status
    /// of a playlist entry.
    /// </summary>
    /// <param name="userEmail">The email address of the user to grant media-source access to.</param>
    protected async Task GrantMediaSourceAccessForUserAsync(string userEmail)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var user = await ResolveUserByEmailAsync(scope.ServiceProvider, userEmail);
        var sourceId = await EnsureMediaSourceIdAsync(db);

        // Idempotent: MediaSourceUsers has a composite (MediaSourceId, UserId) primary key —
        // a seed helper may have granted the access already.
        if (!await db.MediaSourceUsers.AnyAsync(m => m.UserId == user.Id && m.MediaSourceId == sourceId))
        {
            db.MediaSourceUsers.Add(new MediaSourceUser { UserId = user.Id, MediaSourceId = sourceId });
            await db.SaveChangesAsync();
        }
    }

    /// <summary>Applies a mutation to the persisted setup row — the shared pattern behind
    /// <see cref="SetOnAirAsync"/> and feature-specific setup seeds. The implementation
    /// lives in <see cref="SetupSeedHelpers"/>, shared with
    /// <see cref="DeviceClientTestBase.SetOnAirAsync"/> (different test host, no shared base).</summary>
    /// <param name="mutate">The mutation to apply to the setup row before saving.</param>
    protected Task UpdateSetupAsync(Action<Setup> mutate)
        => SetupSeedHelpers.UpdateSetupAsync(Services, mutate);

    /// <summary>Sets the on-air switch of the TV channel (Issue #348) directly in the persisted setup row.</summary>
    /// <param name="onAir">The value to persist for <see cref="Setup.TvSenderOnAir"/>.</param>
    protected Task SetOnAirAsync(bool onAir) => UpdateSetupAsync(s => s.TvSenderOnAir = onAir);

    /// <summary>
    /// Seeds the program core the live-TV E2E tests share: a TV channel on its own media
    /// source with a collection, a movie wired to a probed media item and the broadcast
    /// slots that air it. Variations between the call sites (extra movie data like poster
    /// or plot, different slot layouts, unique names) are carried by the parameters.
    /// </summary>
    /// <param name="db">The scoped database context of the test host.</param>
    /// <param name="channelName">Name of the channel to create.</param>
    /// <param name="movieTitle">Name of the movie to seed and air.</param>
    /// <param name="itemDuration">Probed duration of the movie's media item.</param>
    /// <param name="slots">The broadcast slots to schedule as (StartOffset, Duration, RuleType) tuples.</param>
    /// <param name="StartOffset">Offset of the slot start relative to now (tuple element of <paramref name="slots"/>).</param>
    /// <param name="Duration">Length of the slot (tuple element of <paramref name="slots"/>).</param>
    /// <param name="RuleType">Rule type stamped on the slot (tuple element of <paramref name="slots"/>).</param>
    /// <param name="configureMovie">Optional hook for extra movie data (poster, plot, genres), invoked on the movie before it is saved.</param>
    protected static async Task SeedProgramCoreAsync(
        ApplicationDbContext db,
        string channelName,
        string movieTitle,
        TimeSpan itemDuration,
        (TimeSpan StartOffset, TimeSpan Duration, ProgramRuleType RuleType)[] slots,
        Func<ApplicationDbContext, Movie, Task>? configureMovie = null)
    {
        var ct = TestContext.Current.CancellationToken;
        var channel = new TVChannel { Name = channelName };
        db.TVChannels.Add(channel);
        var source = new MediaSource { Name = $"{channelName}-Quelle {Guid.NewGuid():N}", Path = $"/e2e-{Guid.NewGuid():N}", Host = "localhost", Port = 22 };
        db.MediaSources.Add(source);
        await db.SaveChangesAsync(ct);

        var collection = new MediaCollection { Name = $"{channelName}-Col {Guid.NewGuid():N}", MediaSourceId = source.Id, Path = $"/{Guid.NewGuid():N}", CreatedAt = DateTime.UtcNow };
        db.MediaCollections.Add(collection);
        await db.SaveChangesAsync(ct);

        var movie = new Movie { Name = movieTitle, MediaSourceId = source.Id, CreatedAt = DateTime.UtcNow };
        if (configureMovie is not null)
            await configureMovie(db, movie);
        db.Movies.Add(movie);
        var item = new MediaItem
        {
            Name = $"{movieTitle}.mkv",
            Path = $"{collection.Path}/{Guid.NewGuid():N}.mkv",
            MediaCollectionId = collection.Id,
            CreatedAt = DateTime.UtcNow,
            Duration = itemDuration,
            DurationProbedAt = DateTime.UtcNow
        };
        db.MediaItems.Add(item);
        await db.SaveChangesAsync(ct);
        db.MovieMediaItems.Add(new MovieMediaItem { MovieId = movie.Id, MediaItemId = item.Id });

        var now = DateTime.UtcNow;
        foreach (var (startOffset, duration, ruleType) in slots)
        {
            db.ProgramSlots.Add(new ProgramSlot
            {
                TVChannelId = channel.Id,
                Start = now + startOffset,
                End = now + startOffset + duration,
                MediaItemId = item.Id,
                MovieId = movie.Id,
                RuleType = ruleType,
                Status = ProgramSlotStatus.Scheduled
            });
        }
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Seeds a movie directly in the database on a dedicated, never-granted media source (distinct from
    /// the single shared source the other <c>Seed*</c> helpers use) and adds it as a top-level entry to
    /// the playlist with the given name, for use in E2E tests that need a playlist entry which stays
    /// locked regardless of <see cref="GrantMediaSourceAccessForUserAsync"/> being called for the shared
    /// source (e.g. playback-navigation "skip locked entries" tests).
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to add the movie to.</param>
    /// <param name="movieName">The name to give the created movie.</param>
    /// <returns>The id of the created movie.</returns>
    protected Task<long> SeedLockedMovieIntoPlaylistAsync(string playlistName, string movieName)
        => RunScopedWithPlaylistAsync(playlistName, async (db, _, playlist) =>
        {
            var lockedSource = new MediaSource { Name = $"Locked Source {Guid.NewGuid()}", Host = "127.0.0.1", Port = 22, Path = "/locked" };
            db.MediaSources.Add(lockedSource);
            await db.SaveChangesAsync();

            var movie = new Movie { Name = movieName, MediaSourceId = lockedSource.Id, CreatedAt = DateTime.UtcNow };
            db.Movies.Add(movie);
            await db.SaveChangesAsync();

            db.PlaylistEntries.Add(new PlaylistEntry
            {
                PlaylistId = playlist.Id,
                MediaType = MediaTypeValues.Movie,
                MediaId = movie.Id,
                AddedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();

            return movie.Id;
        });

    /// <summary>
    /// Seeds a movie belonging to the given movie collection directly in the database and adds the
    /// movie as a top-level entry to the playlist with the given name, for use in E2E tests covering
    /// the movie-to-collection unlock hierarchy resolution.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to add the movie to.</param>
    /// <param name="collectionName">The name to give the created movie collection.</param>
    /// <param name="movieName">The name to give the created movie.</param>
    /// <returns>The ids of the created movie and its movie collection.</returns>
    protected Task<(long MovieId, long CollectionId)> SeedMovieInCollectionIntoPlaylistAsync(string playlistName, string collectionName, string movieName)
        => RunScopedWithPlaylistAsync(playlistName, async (db, sourceId, playlist) =>
        {
            var collection = new MovieCollection { Name = collectionName, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.MovieCollections.Add(collection);
            await db.SaveChangesAsync();

            var movie = new Movie { Name = movieName, MediaSourceId = sourceId, MovieCollectionId = collection.Id, CreatedAt = DateTime.UtcNow };
            db.Movies.Add(movie);
            await db.SaveChangesAsync();

            db.PlaylistEntries.Add(new PlaylistEntry
            {
                PlaylistId = playlist.Id,
                MediaType = MediaTypeValues.Movie,
                MediaId = movie.Id,
                AddedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();

            return (movie.Id, collection.Id);
        });

    /// <summary>
    /// Seeds a TV show with a single season and episode directly in the database and adds the episode
    /// as a top-level entry to the playlist with the given name, for use in E2E tests covering the
    /// episode-to-show unlock hierarchy resolution.
    /// </summary>
    /// <param name="playlistName">The name of the existing playlist to add the episode to.</param>
    /// <param name="showName">The name to give the created TV show.</param>
    /// <returns>The ids of the created episode and its TV show.</returns>
    protected Task<(long EpisodeId, long ShowId)> SeedTvShowEpisodeIntoPlaylistAsync(string playlistName, string showName)
        => RunScopedWithPlaylistAsync(playlistName, async (db, sourceId, playlist) =>
        {
            var show = new TVShow { Name = showName, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.TVShows.Add(show);
            await db.SaveChangesAsync();

            var season = new TVShowSeason { Name = "Staffel 1", TVShowId = show.Id, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.TVShowSeasons.Add(season);
            await db.SaveChangesAsync();

            var episode = new TVShowEpisode { Name = "Episode 1", Number = 1, TVShowSeasonId = season.Id, MediaSourceId = sourceId, CreatedAt = DateTime.UtcNow };
            db.TVShowEpisodes.Add(episode);
            await db.SaveChangesAsync();

            db.PlaylistEntries.Add(new PlaylistEntry
            {
                PlaylistId = playlist.Id,
                MediaType = MediaTypeValues.TVShowEpisode,
                MediaId = episode.Id,
                AddedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();

            return (episode.Id, show.Id);
        });

    /// <summary>Returns the id of an existing media source, creating the shared "E2E Test Source"
    /// when the fixture database has none yet.</summary>
    /// <param name="db">The scoped database context of the test host.</param>
    /// <returns>The id of the found or newly created media source.</returns>
    protected static async Task<long> EnsureMediaSourceIdAsync(ApplicationDbContext db)
    {
        var existing = await db.MediaSources.FirstOrDefaultAsync();
        if (existing is not null)
            return existing.Id;

        var source = new MediaSource
        {
            Name = "E2E Test Source",
            Host = "127.0.0.1",
            Port = 22,
            Path = "/test",
            Username = "user",
            Password = "pass"
        };
        db.MediaSources.Add(source);
        await db.SaveChangesAsync();
        return source.Id;
    }

    private async Task SeedUsersAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.EnsureCreatedAsync();

        var userA = new ApplicationUser
        {
            UserName = UserAEmail,
            Email = UserAEmail,
            EmailConfirmed = true
        };
        var createA = await userManager.CreateAsync(userA, Password);
        if (!createA.Succeeded)
            throw new InvalidOperationException($"Benutzer A konnte nicht erstellt werden: {string.Join(", ", createA.Errors.Select(e => e.Description))}");

        var userB = new ApplicationUser
        {
            UserName = UserBEmail,
            Email = UserBEmail,
            EmailConfirmed = true
        };
        var createB = await userManager.CreateAsync(userB, Password);
        if (!createB.Succeeded)
            throw new InvalidOperationException($"Benutzer B konnte nicht erstellt werden: {string.Join(", ", createB.Errors.Select(e => e.Description))}");
    }

    /// <summary>
    /// Reads the current front-to-back media-id order of the rendered entry tiles.
    /// </summary>
    /// <param name="rowLocator">The locator matching the entry tiles.</param>
    /// <returns>The media ids in the rendered order.</returns>
    protected static Task<string[]> ReadEntryOrderAsync(ILocator rowLocator)
        => rowLocator.EvaluateAllAsync<string[]>("els => els.map(e => e.getAttribute('data-media-id'))");

    /// <summary>
    /// Drags the tile of the given media onto the tile of the other media with real mouse input, the way
    /// a person does it: press, many small moves with pauses in between, release.
    /// </summary>
    /// <param name="sourceMediaId">The media id of the tile to drag.</param>
    /// <param name="targetMediaId">The media id of the tile to drop it on.</param>
    /// <param name="sourceChildSelector">An element inside the source tile to start the gesture on (poster, title, ...); the tile itself when omitted.</param>
    /// <param name="settleMilliseconds">How long to wait for the reordered list after releasing the mouse.</param>
    protected async Task DragEntryOntoEntryAsync(string sourceMediaId, string targetMediaId, string? sourceChildSelector = null, int settleMilliseconds = 2000)
    {
        var sourceRow = Page.Locator($"{EntryRowSelector}[data-media-id='{sourceMediaId}']");
        var source = sourceChildSelector is null ? sourceRow : sourceRow.Locator(sourceChildSelector);
        var target = Page.Locator($"{EntryRowSelector}[data-media-id='{targetMediaId}']");

        await BeginEntryDragAsync(source, target);
        await Page.Mouse.UpAsync();
        await Page.WaitForTimeoutAsync(settleMilliseconds);
    }

    /// <summary>
    /// Presses the mouse on the source element and moves it onto the target element, leaving the button
    /// pressed, so the caller can inspect the running gesture before releasing it.
    /// </summary>
    /// <param name="source">The element to start the gesture on.</param>
    /// <param name="target">The tile to move the pointer onto.</param>
    protected async Task BeginEntryDragAsync(ILocator source, ILocator target)
    {
        await source.ScrollIntoViewIfNeededAsync();
        var sourceBox = await RequireBoundingBoxAsync(source);
        var targetBox = await RequireBoundingBoxAsync(target);

        // Oberer rechter Bereich der Kachel: dort liegen weder das Poster (links) noch die
        // Schnellaktions-Schaltflaechen (unten), wenn keine abweichende Startstelle verlangt wurde.
        var startX = sourceBox.X + sourceBox.Width * 0.75f;
        var startY = sourceBox.Y + sourceBox.Height * 0.3f;
        var endX = targetBox.X + targetBox.Width * 0.75f;
        var endY = targetBox.Y + targetBox.Height * 0.3f;

        await Page.Mouse.MoveAsync(startX, startY);
        await Page.Mouse.DownAsync();
        await Page.WaitForTimeoutAsync(120);
        for (var step = 1; step <= 12; step++)
        {
            await Page.Mouse.MoveAsync(startX + (endX - startX) * step / 12f, startY + (endY - startY) * step / 12f);
            await Page.WaitForTimeoutAsync(40);
        }

        await Page.WaitForTimeoutAsync(200);
    }

    /// <summary>
    /// Returns the bounding box of the given element, failing the test if it has none (not rendered).
    /// </summary>
    /// <param name="locator">The element to measure.</param>
    /// <returns>The element's bounding box.</returns>
    protected static async Task<LocatorBoundingBoxResult> RequireBoundingBoxAsync(ILocator locator)
        => await locator.BoundingBoxAsync()
            ?? throw new InvalidOperationException("Das Element ist nicht sichtbar und hat keine Ausmaße.");

    /// <summary>
    /// Dispatches a single-finger touch event through the Chrome DevTools Protocol (Playwright's own
    /// touch API only offers taps, not a drag).
    /// </summary>
    /// <param name="cdp">The DevTools session of the page.</param>
    /// <param name="type">The touch event type (<c>touchStart</c>, <c>touchMove</c>, <c>touchEnd</c>).</param>
    /// <param name="x">The horizontal position of the finger.</param>
    /// <param name="y">The vertical position of the finger.</param>
    protected static Task DispatchTouchAsync(ICDPSession cdp, string type, float x, float y)
        => cdp.SendAsync("Input.dispatchTouchEvent", new Dictionary<string, object>
        {
            ["type"] = type,
            ["touchPoints"] = type == "touchEnd"
                ? Array.Empty<object>()
                : new object[] { new Dictionary<string, object> { ["x"] = x, ["y"] = y, ["id"] = 1 } }
        });
}
