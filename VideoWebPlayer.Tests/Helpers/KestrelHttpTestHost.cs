using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using VideoWebPlayer.Data;
using Xunit;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>
/// Kompakter, pro Testfall eigener Kestrel-Host mit temporärer SQLite-Datenbank.
/// </summary>
internal sealed class KestrelHttpTestHost : IDisposable
{
    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;

    private KestrelHttpTestHost(
        string dbPath,
        WebApplicationFactory<global::Program> factory,
        string serverUrl)
    {
        _dbPath = dbPath;
        _factory = factory;
        ServerUrl = serverUrl;
    }

    /// <summary>Basis-URL des lauschenden Testservers ohne abschließenden Schrägstrich.</summary>
    public string ServerUrl { get; }

    /// <summary>Dienste des gestarteten Testservers.</summary>
    public IServiceProvider Services => _factory.Services;

    /// <summary>
    /// Erstellt und startet einen Testserver auf einem freien Loopback-Port.
    /// </summary>
    /// <param name="databaseFilePrefix">Präfix für den Dateinamen der temporären SQLite-Datenbank.</param>
    /// <param name="useStaticWebAssets">Gibt an, ob statische Webassets in der Testumgebung aktiviert werden.</param>
    /// <returns>Den gestarteten Testhost.</returns>
    public static KestrelHttpTestHost Start(string databaseFilePrefix, bool useStaticWebAssets)
    {
        var dbPath = PairingWebApplicationFactory.CreateTempDbPath(databaseFilePrefix);
        var factory = PairingWebApplicationFactory.Create(dbPath, builder =>
        {
            builder.UseUrls("http://127.0.0.1:0");
            if (useStaticWebAssets)
                builder.UseStaticWebAssets();
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
        });

        factory.UseKestrel();
        factory.StartServer();

        var server = factory.Services.GetRequiredService<IServer>();
        var serverUrl = server.Features.Get<IServerAddressesFeature>()!.Addresses.First().TrimEnd('/');
        return new KestrelHttpTestHost(dbPath, factory, serverUrl);
    }

    /// <summary>Erstellt einen einfachen HTTP-Client für den Testserver.</summary>
    /// <returns>Ein HTTP-Client mit der Basisadresse des Testservers.</returns>
    public HttpClient CreateClient()
        => new() { BaseAddress = new Uri(ServerUrl) };

    /// <summary>Erstellt einen Cookie-führenden HTTP-Client, der Redirects nicht automatisch folgt.</summary>
    /// <returns>Ein HTTP-Client mit Cookie-Container, deaktivierten automatischen Redirects und Basisadresse des Testservers.</returns>
    public HttpClient CreateRedirectFreeClient()
    {
        return new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            CookieContainer = new CookieContainer(),
            UseCookies = true
        })
        {
            BaseAddress = new Uri(ServerUrl)
        };
    }

    /// <summary>Legt einen bestätigten Nicht-Administrator-Benutzer direkt über Identity an.</summary>
    /// <param name="email">Die E-Mail-Adresse und zugleich der Benutzername des anzulegenden Benutzers.</param>
    /// <param name="password">Das Kennwort des anzulegenden Benutzers.</param>
    /// <returns>Eine Aufgabe, die den asynchronen Vorgang darstellt.</returns>
    public async Task CreateConfirmedUserAsync(string email, string password)
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var result = await userManager.CreateAsync(new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsAdmin = false
        }, password);
        Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
    }

    /// <summary>Gibt Factory und temporäre Datenbankdatei frei.</summary>
    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
