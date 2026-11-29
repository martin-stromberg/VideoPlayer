using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using VideoWebPlayer.Client;
using VideoWebPlayer.Client.Models;
using VideoWebPlayer.Data;
using VideoWebPlayer.Services;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests.ClientLibrary;

/// <summary>
/// End-to-end proof for Issue #389: the client's requests stay inside the PathBase. The test host runs
/// behind <see cref="PathBaseProxySimulationFilter"/>, which plays the reverse proxy: a request that did
/// not arrive under <c>/videoplayer</c> is refused with 404 — exactly like the proxy's
/// <c>location /videoplayer/</c> block refuses everything outside it — and <c>UsePathBase</c> strips the
/// prefix before the application's own pipeline sees the request. Without the fix the path-absolute
/// <c>api/items</c> request escaped the prefix and died at the simulated proxy.
/// </summary>
[OsInterface]
public sealed class VideoWebPlayerClientTests_PathBase : IAsyncLifetime
{
    private const string PathBase = "/videoplayer";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly string _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-pathbase");
    private readonly WebApplicationFactory<global::Program> _factory;

    private RecordingHttpHandler _requests = null!;
    private VideoWebPlayerClient _client = null!;

    public VideoWebPlayerClientTests_PathBase()
    {
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
        {
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter>(
                new PathBaseProxySimulationFilter(PathBase)));
        });
    }

    /// <inheritdoc />
    public ValueTask InitializeAsync()
    {
        _requests = new RecordingHttpHandler();
        var httpClient = _factory.CreateDefaultClient(_requests);
        // Same BaseAddress shape the production registration builds under PathBase
        // (ServiceCollectionExtensions): scheme://host/{PathBase}/.
        httpClient.BaseAddress = new Uri(httpClient.BaseAddress!, PathBase + "/");
        _client = new VideoWebPlayerClient(httpClient, NullLogger<VideoWebPlayerClient>.Instance);
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        _factory.Dispose();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task RequestItems_UnderSimulatedProxyPathBase_ReachesApi()
    {
        await PairDeviceAsync();

        var entries = await _client.RequestItemsAsync(cancellationToken: global::Xunit.TestContext.Current.CancellationToken);

        // Reaching here means the endpoint answered 200 — the simulated proxy did not refuse the request.
        Assert.NotNull(entries);
        var itemsRequest = Assert.Single(_requests.Entries, e => e.Path == PathBase + "/api/items");
        Assert.Equal("GET", itemsRequest.Method);
        // Every request the client sent — bootstrap included — stayed inside the PathBase.
        Assert.All(_requests.Entries, e => Assert.StartsWith(PathBase + "/", e.Path));
    }

    /// <summary>
    /// Pairs the client as a device through the library itself (QR bootstrap), so the following calls
    /// carry a real session — mirrors <see cref="DeviceClientTestBase.PairDeviceAsync(string, string)"/>.
    /// </summary>
    /// <returns>A task that completes once the client holds a device session and bearer token.</returns>
    private async Task PairDeviceAsync()
    {
        string ticket;
        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var email = $"pathbase-{Guid.NewGuid():N}@test.com";
            var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user);
            Assert.True(result.Succeeded, string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));

            var bootstrap = scope.ServiceProvider.GetRequiredService<IPairingBootstrapService>();
            var created = await bootstrap.CreateBootstrapTicketAsync(user.Id, isAdmin: false);
            Assert.True(created.Success);
            ticket = created.Ticket;
        }

        using var clientKey = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        var response = await _client.PairingBootstrapAsync(new PairingBootstrapRequest
        {
            Ticket = ticket,
            ClientPublicKey = Convert.ToBase64String(clientKey.ExportSubjectPublicKeyInfo()),
            DeviceName = "PathBase-Testgerät"
        });

        var json = PairingCryptoHelper.DecryptToken(clientKey, response.ServerPublicKey, response.EncryptedPayload);
        var payload = JsonSerializer.Deserialize<PairingBootstrapPayload>(json, JsonOptions);
        Assert.NotNull(payload);
        _client.DeviceToken = payload!.DeviceToken;
        _client.DeviceRefreshToken = payload.RefreshToken;
        _client.SetAuthorizationToken(new AuthorizationToken { token = payload.Token, expires = payload.Expires });
    }
}

/// <summary>
/// Simulates the reverse proxy's <c>location /videoplayer/</c> block and the application's PathBase
/// handling in front of the real pipeline. Registered as an <see cref="IStartupFilter"/> — it is the
/// only hook that lands <em>before</em> the application's own middleware (<c>builder.Configure</c>
/// appends at the end, and <c>UseSetting("PathBase")</c> only reaches <c>app.Configuration</c> after
/// <c>UseVideoWebPlayer</c> has already run, so neither can drive the real <c>UsePathBase</c>).
/// </summary>
/// <remarks>
/// <paramref name="pathBase"/> is the configured sub-path.
/// </remarks>
/// <param name="pathBase">The PathBase the proxy exposes, e.g. <c>/videoplayer</c>.</param>
/// <returns>The configured startup filter.</returns>
internal sealed class PathBaseProxySimulationFilter(string pathBase) : IStartupFilter
{
    /// <inheritdoc />
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        => app =>
        {
            var prefix = new PathString(pathBase);
            app.Use(async (context, nxt) =>
            {
                if (!context.Request.Path.StartsWithSegments(prefix))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync($"PROXY-SIM: request outside '{pathBase}' rejected");
                    return;
                }
                await nxt();
            });
            app.UsePathBase(prefix);
            next(app);
        };
}
