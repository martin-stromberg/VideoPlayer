using System.Net;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using VideoWebPlayer.Client.Models;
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

    private readonly KestrelHttpTestHost _host;

    public MediaUpdateHubTests_Authorization()
    {
        _host = KestrelHttpTestHost.Start("vwp-media-hub-negotiate", useStaticWebAssets: false);
    }

    [Fact]
    public async Task Negotiate_WithoutToken_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;
        using var client = _host.CreateClient();

        using var response = await client.PostAsync("/hubs/mediaupdate/negotiate?negotiateVersion=1", null, ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Negotiate_WithInvalidToken_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;
        using var client = _host.CreateClient();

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
        await _host.CreateConfirmedUserAsync(email, Password);
        using var client = _host.CreateClient();
        client.DefaultRequestHeaders.Add("X-API-Key", PairingWebApplicationFactory.MauiApiToken);
        using var loginResponse = await client.PostAsJsonAsync(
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
        await _host.CreateConfirmedUserAsync(email, Password);
        using var client = _host.CreateClient();
        var jwt = await LoginAsync(client, email, timeout.Token);

        using var negotiateResponse = await client.PostAsync(
            $"/hubs/mediaupdate/negotiate?negotiateVersion=1&access_token={Uri.EscapeDataString(jwt)}",
            null,
            timeout.Token);
        Assert.Equal(HttpStatusCode.OK, negotiateResponse.StatusCode);
        using var document = JsonDocument.Parse(await negotiateResponse.Content.ReadAsStringAsync(timeout.Token));
        var connectionToken = document.RootElement.GetProperty("connectionToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(connectionToken));

        var hubUri = new Uri(new Uri(_host.ServerUrl.Replace("http://", "ws://", StringComparison.Ordinal)),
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

    private static async Task<string> LoginAsync(HttpClient client, string email, CancellationToken cancellationToken)
    {
        client.DefaultRequestHeaders.Remove("X-API-Key");
        client.DefaultRequestHeaders.Add("X-API-Key", PairingWebApplicationFactory.MauiApiToken);
        using var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new AuthenticationRequest { Email = email, Password = Password },
            cancellationToken);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var token = await loginResponse.Content.ReadFromJsonAsync<AuthorizationToken>(JsonOptions, cancellationToken);
        Assert.False(string.IsNullOrWhiteSpace(token?.token));
        return token!.token;
    }

    public void Dispose()
    {
        _host.Dispose();
    }
}
