using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VideoWebPlayer.Data;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

[OsInterface]
public sealed class AntiforgerySsrHttpTests : IDisposable
{
    private const string AntiforgeryFieldName = "__RequestVerificationToken";

    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private readonly CookieContainer _cookies = new();
    private readonly HttpClient _client;

    public AntiforgerySsrHttpTests()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-antiforgery-http");
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
        {
            builder.UseUrls("http://127.0.0.1:0");
            builder.UseStaticWebAssets();
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
        });

        _factory.UseKestrel();
        _factory.StartServer();

        var server = _factory.Services.GetRequiredService<IServer>();
        var addressFeature = server.Features.Get<IServerAddressesFeature>();
        var serverUrl = addressFeature!.Addresses.First().TrimEnd('/');
        var handler = new HttpClientHandler
        {
            AllowAutoRedirect = false,
            CookieContainer = _cookies,
            UseCookies = true
        };
        _client = new HttpClient(handler)
        {
            BaseAddress = new Uri(serverUrl)
        };
    }

    [Fact]
    public async Task RegisterPostWithoutToken_Returns400AndCreatesNoUser()
    {
        var ct = TestContext.Current.CancellationToken;
        var fields = await GetRegisterFormFieldsAsync(ct);
        Assert.Contains(AntiforgeryFieldName, fields);
        fields.Remove(AntiforgeryFieldName);
        var email = $"missing-token-{Guid.NewGuid():N}@example.com";
        FillRegisterFields(fields, email);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/Account/Register")
        {
            Content = new FormUrlEncodedContent(fields)
        };
        request.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
        using var response = await _client.SendAsync(request, ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(await UserExistsAsync(email, ct));
    }

    [Fact]
    public async Task RegisterPostWithValidTokenAndCrossSiteHeaders_RedirectsBecauseTokenValidationIsAuthoritative()
    {
        var ct = TestContext.Current.CancellationToken;
        var fields = await GetRegisterFormFieldsAsync(ct);
        Assert.Contains(AntiforgeryFieldName, fields);
        var email = $"cross-site-valid-token-{Guid.NewGuid():N}@example.com";
        FillRegisterFields(fields, email);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/Account/Register")
        {
            Content = new FormUrlEncodedContent(fields)
        };
        request.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "cross-site");
        request.Headers.TryAddWithoutValidation("Origin", "https://attacker.example");
        using var response = await _client.SendAsync(request, ct);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.True(await UserExistsAsync(email, ct));
    }

    [Fact]
    public async Task RegisterPostWithValidToken_RedirectsToConfirmationAndCreatesUser()
    {
        var ct = TestContext.Current.CancellationToken;
        var fields = await GetRegisterFormFieldsAsync(ct);
        Assert.Contains(AntiforgeryFieldName, fields);
        var email = $"valid-token-{Guid.NewGuid():N}@example.com";
        FillRegisterFields(fields, email);

        using var response = await _client.PostAsync("/Account/Register", new FormUrlEncodedContent(fields), ct);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.StartsWith("/Account/RegisterConfirmation", location!.OriginalString, StringComparison.Ordinal);
        Assert.Contains($"email={Uri.EscapeDataString(email)}", location.OriginalString, StringComparison.Ordinal);
        Assert.True(await UserExistsAsync(email, ct));
    }

    private async Task<Dictionary<string, string?>> GetRegisterFormFieldsAsync(CancellationToken cancellationToken)
    {
        using var response = await _client.GetAsync("/Account/Register", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        return ExtractHiddenFields(html);
    }

    private static void FillRegisterFields(IDictionary<string, string?> fields, string email)
    {
        fields["Input.Email"] = email;
        fields["Input.Password"] = "Antiforgery-123!";
        fields["Input.ConfirmPassword"] = "Antiforgery-123!";
    }

    private static Dictionary<string, string?> ExtractHiddenFields(string html)
    {
        var fields = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (Match inputMatch in Regex.Matches(html, "<input\\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            var tag = inputMatch.Value;
            var type = GetAttribute(tag, "type");
            if (!string.Equals(type, "hidden", StringComparison.OrdinalIgnoreCase))
                continue;

            var name = GetAttribute(tag, "name");
            if (string.IsNullOrEmpty(name))
                continue;

            fields[WebUtility.HtmlDecode(name)] = WebUtility.HtmlDecode(GetAttribute(tag, "value") ?? string.Empty);
        }

        return fields;
    }

    private static string? GetAttribute(string tag, string attributeName)
    {
        var match = Regex.Match(
            tag,
            $"\\b{Regex.Escape(attributeName)}\\s*=\\s*(?:\"(?<value>[^\"]*)\"|'(?<value>[^']*)'|(?<value>[^\\s>]+))",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return match.Success ? match.Groups["value"].Value : null;
    }

    private async Task<bool> UserExistsAsync(string email, CancellationToken cancellationToken)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.Users.AnyAsync(user => user.Email == email, cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
