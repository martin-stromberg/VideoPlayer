using System.Net;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using VideoWebPlayer.Client.Models;
using VideoWebPlayer.Data;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>
/// HTTP/WebSocket boundary tests for the production SignalR endpoint. They verify the real endpoint
/// mapping and its JwtBearer authorization boundary without replacing the hub by a mock.
/// </summary>
[OsInterface]
public sealed class MediaUpdateHubTests_Authorization : IDisposable
{
    private const string Password = "HubNegotiate-123!";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private readonly string _serverUrl;

    public MediaUpdateHubTests_Authorization()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-media-hub-negotiate");
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
        {
            builder.UseUrls("http://127.0.0.1:0");
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
        });
        _factory.UseKestrel();
        _factory.StartServer();
        var server = _factory.Services.GetRequiredService<IServer>();
        _serverUrl = server.Features.Get<IServerAddressesFeature>()!.Addresses.First().TrimEnd('/');
    }

    [Fact]
    public async Task Negotiate_WithoutToken_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;
        using var client = CreateClient();

        using var response = await client.PostAsync("/hubs/mediaupdate/negotiate?negotiateVersion=1", null, ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Negotiate_WithInvalidToken_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;
        using var client = CreateClient();

        using var response = await client.PostAsync(
            "/hubs/mediaupdate/negotiate?negotiateVersion=1&access_token=invalid-token",
            null,
            ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Negotiate_WithValidJwt_ReturnsNegotiationPayload()
    {
        var ct = TestContext.Current.CancellationToken;
        var email = $"hub-{Guid.NewGuid():N}@example.com";
        await CreateConfirmedUserAsync(email);
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-API-Key", PairingWebApplicationFactory.MauiApiToken);
        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new AuthenticationRequest { Email = email, Password = Password },
            ct);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var token = await loginResponse.Content.ReadFromJsonAsync<AuthorizationToken>(JsonOptions, ct);
        Assert.False(string.IsNullOrWhiteSpace(token?.token));

        using var response = await client.PostAsync(
            $"/hubs/mediaupdate/negotiate?negotiateVersion=1&access_token={Uri.EscapeDataString(token!.token)}",
            null,
            ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync(ct);
        using var document = JsonDocument.Parse(json);
        Assert.True(document.RootElement.TryGetProperty("connectionToken", out var connectionToken));
        Assert.False(string.IsNullOrWhiteSpace(connectionToken.GetString()));
    }

    [Fact]
    public async Task WebSocket_WithValidJwt_ConnectsAndCompletesSignalRHandshake()
    {
        var ct = TestContext.Current.CancellationToken;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        var email = $"hub-ws-{Guid.NewGuid():N}@example.com";
        await CreateConfirmedUserAsync(email);
        using var client = CreateClient();
        var jwt = await LoginAsync(client, email, timeout.Token);

        using var negotiateResponse = await client.PostAsync(
            $"/hubs/mediaupdate/negotiate?negotiateVersion=1&access_token={Uri.EscapeDataString(jwt)}",
            null,
            timeout.Token);
        Assert.Equal(HttpStatusCode.OK, negotiateResponse.StatusCode);
        using var document = JsonDocument.Parse(await negotiateResponse.Content.ReadAsStringAsync(timeout.Token));
        var connectionToken = document.RootElement.GetProperty("connectionToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(connectionToken));

        var hubUri = new Uri(new Uri(_serverUrl.Replace("http://", "ws://", StringComparison.Ordinal)),
            $"/hubs/mediaupdate?id={Uri.EscapeDataString(connectionToken!)}&access_token={Uri.EscapeDataString(jwt)}");
        using var socket = new ClientWebSocket();
        await socket.ConnectAsync(hubUri, timeout.Token);
        Assert.Equal(WebSocketState.Open, socket.State);

        var handshake = Encoding.UTF8.GetBytes("{\"protocol\":\"json\",\"version\":1}\u001e");
        await socket.SendAsync(handshake, WebSocketMessageType.Text, endOfMessage: true, timeout.Token);
        var buffer = new byte[1024];
        var received = await socket.ReceiveAsync(buffer, timeout.Token);
        var response = Encoding.UTF8.GetString(buffer, 0, received.Count);

        Assert.StartsWith("{}", response, StringComparison.Ordinal);
        Assert.Contains('\u001e', response);
    }

    private HttpClient CreateClient()
        => new() { BaseAddress = new Uri(_serverUrl) };

    private static async Task<string> LoginAsync(HttpClient client, string email, CancellationToken cancellationToken)
    {
        client.DefaultRequestHeaders.Remove("X-API-Key");
        client.DefaultRequestHeaders.Add("X-API-Key", PairingWebApplicationFactory.MauiApiToken);
        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new AuthenticationRequest { Email = email, Password = Password },
            cancellationToken);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var token = await loginResponse.Content.ReadFromJsonAsync<AuthorizationToken>(JsonOptions, cancellationToken);
        Assert.False(string.IsNullOrWhiteSpace(token?.token));
        return token!.token;
    }

    private async Task CreateConfirmedUserAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var result = await userManager.CreateAsync(new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        }, Password);
        Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
