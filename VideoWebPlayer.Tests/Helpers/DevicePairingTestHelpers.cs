using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using VideoWebPlayer.Client;
using VideoWebPlayer.Client.Models;
using VideoWebPlayer.Data;
using VideoWebPlayer.Services;
using Xunit;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>
/// Pairing-Schritte gegen den Test-Host, die beide Geräte-Client-Testlinien teilen:
/// <see cref="DeviceClientTestBase"/> und die PathBase-Prüfung
/// (<see cref="ClientLibrary.VideoWebPlayerClientTests_PathBase"/>) fahren denselben
/// QR-Bootstrap, ohne eine gemeinsame Basisklasse zu haben (die PathBase-Prüfung braucht
/// einen eigenen, <see cref="Microsoft.AspNetCore.Hosting.IStartupFilter"/>-angepassten Host).
/// </summary>
internal static class DevicePairingTestHelpers
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Creates a confirmed user.
    /// </summary>
    /// <param name="services">The service provider of the test host.</param>
    /// <param name="email">The user's email address, also used as user name.</param>
    /// <param name="isAdmin">Whether the user is an administrator (the bootstrap JWT carries the claim).</param>
    /// <returns>The created user.</returns>
    internal static async Task<ApplicationUser> CreateUserAsync(IServiceProvider services, string email, bool isAdmin = false)
    {
        using var scope = services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, IsAdmin = isAdmin };
        var result = await userManager.CreateAsync(user);
        Assert.True(result.Succeeded, string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));
        return user;
    }

    /// <summary>
    /// Creates a bootstrap ticket for the given user, as the profile page's QR code carries it.
    /// </summary>
    /// <param name="services">The service provider of the test host.</param>
    /// <param name="userId">The id of the user the ticket belongs to.</param>
    /// <returns>The ticket secret.</returns>
    internal static async Task<string> CreateBootstrapTicketAsync(IServiceProvider services, string userId)
    {
        using var scope = services.CreateScope();
        var bootstrap = scope.ServiceProvider.GetRequiredService<IPairingBootstrapService>();
        var created = await bootstrap.CreateBootstrapTicketAsync(userId, isAdmin: false);
        Assert.True(created.Success);
        return created.Ticket;
    }

    /// <summary>
    /// Runs the full QR bootstrap through <see cref="VideoWebPlayerClient.PairingBootstrapAsync"/>,
    /// decrypts the answer with the client's own ECDH key and applies device token, refresh token and
    /// bearer token to <paramref name="client"/> — the state a paired device is in.
    /// </summary>
    /// <param name="client">The client to pair.</param>
    /// <param name="ticket">The bootstrap ticket to redeem.</param>
    /// <param name="deviceName">The display name to register the device under.</param>
    /// <returns>The decrypted bootstrap payload.</returns>
    internal static async Task<PairingBootstrapPayload> PairDeviceAsync(VideoWebPlayerClient client, string ticket, string deviceName)
    {
        using var clientKey = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        var response = await client.PairingBootstrapAsync(new PairingBootstrapRequest
        {
            Ticket = ticket,
            ClientPublicKey = Convert.ToBase64String(clientKey.ExportSubjectPublicKeyInfo()),
            DeviceName = deviceName
        });

        var json = PairingCryptoHelper.DecryptToken(clientKey, response.ServerPublicKey, response.EncryptedPayload);
        var payload = JsonSerializer.Deserialize<PairingBootstrapPayload>(json, JsonOptions);
        Assert.NotNull(payload);

        client.DeviceToken = payload!.DeviceToken;
        client.DeviceRefreshToken = payload.RefreshToken;
        client.SetAuthorizationToken(new AuthorizationToken { token = payload.Token, expires = payload.Expires });
        return payload;
    }
}
