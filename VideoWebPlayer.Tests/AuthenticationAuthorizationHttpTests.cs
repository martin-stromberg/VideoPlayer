using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using VideoWebPlayer.Data;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

[OsInterface]
public sealed class AuthenticationAuthorizationHttpTests : IDisposable
{
    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private readonly CookieContainer _cookies = new();
    private HttpClient? _client;
    private string _serverUrl = null!;

    public AuthenticationAuthorizationHttpTests()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-auth-http");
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
        _serverUrl = addressFeature!.Addresses.First().TrimEnd('/');
        _client = CreateRedirectFreeClient();
    }

    [Fact]
    public async Task ItemsWithoutAuthorization_ReturnsProblemDetails401()
    {
        var ct = TestContext.Current.CancellationToken;
        using var response = await _client!.GetAsync("/api/items", ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json; charset=utf-8", response.Content.Headers.ContentType?.ToString());

        var json = await response.Content.ReadAsStringAsync(ct);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Assert.Equal("https://tools.ietf.org/html/rfc9110#section-15.5.2", root.GetProperty("type").GetString());
        Assert.Equal("Unauthorized", root.GetProperty("title").GetString());
        Assert.Equal(401, root.GetProperty("status").GetInt32());
        Assert.True(root.TryGetProperty("traceId", out var traceId));
        Assert.False(string.IsNullOrWhiteSpace(traceId.GetString()));
    }

    [Fact]
    public async Task AdminUploadWithoutCookie_ReturnsLoginChallenge()
    {
        var ct = TestContext.Current.CancellationToken;
        var guid = Guid.NewGuid();
        var expectedReturnUrl = $"/admin/backups/api/upload/{guid}";

        using var response = await _client!.GetAsync($"/admin/backups/api/upload/{guid}", ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(0, response.Content.Headers.ContentLength);
        Assert.NotEqual(true, response.Headers.TransferEncodingChunked);
        Assert.Equal(string.Empty, await response.Content.ReadAsStringAsync(ct));
        AssertLoginOrAccessDeniedLocation(response, "/Account/Login", expectedReturnUrl);
    }

    [Fact]
    public async Task ConfirmedNonAdminLogin_FollowupAdminUpload_Returns403Challenge()
    {
        var ct = TestContext.Current.CancellationToken;
        var email = $"non-admin-{Guid.NewGuid():N}@example.com";
        const string password = "NonAdmin-123!";

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                IsAdmin = false
            };
            var result = await userManager.CreateAsync(user, password);
            Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
        }

        var loginFields = await GetLoginFormFieldsAsync(ct);
        loginFields["email"] = email;
        loginFields["password"] = password;
        loginFields["rememberMe"] = "false";
        loginFields["returnUrl"] = "";
        var loginResponse = await _client!.PostAsync(
            "/Account/LoginProcess",
            new FormUrlEncodedContent(loginFields),
            ct);

        Assert.Equal(HttpStatusCode.Redirect, loginResponse.StatusCode);
        Assert.Equal("/", loginResponse.Headers.Location?.OriginalString);
        Assert.Contains(
            loginResponse.Headers.GetValues("Set-Cookie"),
            value => value.StartsWith("VideoWebPlayer.Auth=", StringComparison.Ordinal));

        var guid = Guid.NewGuid();
        var expectedReturnUrl = $"/admin/backups/api/upload/{guid}";
        using var uploadResponse = await _client.GetAsync($"/admin/backups/api/upload/{guid}", ct);

        Assert.Equal(HttpStatusCode.Forbidden, uploadResponse.StatusCode);
        Assert.Equal(0, uploadResponse.Content.Headers.ContentLength);
        Assert.NotEqual(true, uploadResponse.Headers.TransferEncodingChunked);
        Assert.Equal(string.Empty, await uploadResponse.Content.ReadAsStringAsync(ct));
        AssertLoginOrAccessDeniedLocation(uploadResponse, "/Account/AccessDenied", expectedReturnUrl);
    }

    [Fact]
    public async Task FavoritesWithoutAuthorization_Returns401FromControllerRoute()
    {
        var ct = TestContext.Current.CancellationToken;
        using var response = await _client!.GetAsync("/api/favorites", ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<Dictionary<string, string?>> GetLoginFormFieldsAsync(CancellationToken cancellationToken)
    {
        using var response = await _client!.GetAsync("/Account/Login", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        return ExtractHiddenFields(html);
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

    private HttpClient CreateRedirectFreeClient()
    {
        var handler = new HttpClientHandler
        {
            AllowAutoRedirect = false,
            CookieContainer = _cookies,
            UseCookies = true
        };
        return new HttpClient(handler)
        {
            BaseAddress = new Uri(_serverUrl)
        };
    }

    private void AssertLoginOrAccessDeniedLocation(HttpResponseMessage response, string expectedPath, string expectedReturnUrl)
    {
        Assert.True(response.Headers.Location is not null);
        Assert.True(response.Headers.Location!.IsAbsoluteUri);
        var location = response.Headers.Location;

        Assert.Equal(expectedPath, location.AbsolutePath);
        Assert.StartsWith("http://127.0.0.1:", location.GetLeftPart(UriPartial.Authority));

        var expectedEncodedReturnUrl = expectedReturnUrl.Replace("/", "%2F", StringComparison.Ordinal);
        Assert.Equal($"?ReturnUrl={expectedEncodedReturnUrl}", location.Query);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
