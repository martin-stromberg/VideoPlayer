using System.Net.Sockets;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>
/// Raw HTTP/1.1 checks for the observable host-header rejection contract of the production pipeline.
/// HttpClient normalizes or forbids several malformed host values, so these requests are sent over TCP.
/// </summary>
[OsInterface]
public sealed class HostHeaderHttpTests : IDisposable
{
    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private readonly Uri _serverUri;

    public HostHeaderHttpTests()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-host-header-http");
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
        {
            builder.UseUrls("http://127.0.0.1:0");
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
        });
        _factory.UseKestrel();
        _factory.StartServer();
        var server = _factory.Services.GetRequiredService<IServer>();
        _serverUri = new Uri(server.Features.Get<IServerAddressesFeature>()!.Addresses.First());
    }

    [Fact]
    public async Task EmptyHostHeader_Returns400()
    {
        var response = await SendRawGetAsync("Host:\r\n", TestContext.Current.CancellationToken);

        Assert.StartsWith("HTTP/1.1 400", response, StringComparison.Ordinal);
    }

    [Fact]
    public async Task MalformedHostHeader_Returns400()
    {
        var response = await SendRawGetAsync("Host: [::1\r\n", TestContext.Current.CancellationToken);

        Assert.StartsWith("HTTP/1.1 400", response, StringComparison.Ordinal);
    }

    private async Task<string> SendRawGetAsync(string hostHeader, CancellationToken cancellationToken)
    {
        using var tcp = new TcpClient();
        await tcp.ConnectAsync(System.Net.IPAddress.Loopback, _serverUri.Port, cancellationToken);
        await using var stream = tcp.GetStream();
        var request = Encoding.ASCII.GetBytes(
            "GET / HTTP/1.1\r\n" + hostHeader + "Connection: close\r\n\r\n");
        await stream.WriteAsync(request, cancellationToken);

        using var reader = new StreamReader(stream, Encoding.ASCII);
        return await reader.ReadToEndAsync(cancellationToken);
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
