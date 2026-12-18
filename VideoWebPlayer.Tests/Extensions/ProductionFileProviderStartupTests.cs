using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests.Extensions;

/// <summary>
/// Controlled startup checks for the real content-root and static-file provider paths used by the app.
/// </summary>
public sealed class ProductionFileProviderStartupTests : IDisposable
{
    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;

    public ProductionFileProviderStartupTests()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-production-file-provider");
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
        {
            builder.UseStaticWebAssets();
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
        });
    }

    [Fact]
    public async Task ApplicationStartup_StaticAssetFromProductionWebRoot_IsServed()
    {
        var ct = TestContext.Current.CancellationToken;
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync("/js/layoutNavigation.js", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(await response.Content.ReadAsStringAsync(ct)));
    }

    [Fact]
    public void ApplicationStartup_ContentRootAndWebRoot_AreExistingPhysicalDirectories()
    {
        var environment = _factory.Services.GetRequiredService<IWebHostEnvironment>();

        Assert.True(Directory.Exists(environment.ContentRootPath));
        Assert.True(Directory.Exists(environment.WebRootPath));
        Assert.True(File.Exists(Path.Combine(environment.WebRootPath, "js", "layoutNavigation.js")));
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
