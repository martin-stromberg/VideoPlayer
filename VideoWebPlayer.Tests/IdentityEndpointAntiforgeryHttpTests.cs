using System.Net;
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
public sealed class IdentityEndpointAntiforgeryHttpTests : IDisposable
{
    private const string AntiforgeryFieldName = "__RequestVerificationToken";

    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private readonly CookieContainer _cookies = new();
    private readonly HttpClient _client;

    public IdentityEndpointAntiforgeryHttpTests()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-identity-antiforgery-http");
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
    public async Task LoginProcess_WithoutToken_Returns400AndIssuesNoAuthCookie()
    {
        var ct = TestContext.Current.CancellationToken;
        var email = $"login-missing-token-{Guid.NewGuid():N}@example.com";
        const string password = "LoginMissingToken-123!";
        await CreateConfirmedUserAsync(email, password);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/Account/LoginProcess")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["email"] = email,
                ["password"] = password,
                ["rememberMe"] = "false",
                ["returnUrl"] = ""
            })
        };
        // No cross-site/origin header: a 400 cannot be caused by the automatic
        // .NET 11 header verdict here and must come from token validation.
        using var response = await _client.SendAsync(request, ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var setCookies = response.Headers.TryGetValues("Set-Cookie", out var values)
            ? values
            : Enumerable.Empty<string>();
        Assert.DoesNotContain(
            setCookies,
            value => value.StartsWith("VideoWebPlayer.Auth=", StringComparison.Ordinal));
    }

    [Fact]
    public async Task LoginProcess_WithValidTokenAndValidCredentials_RedirectsAndIssuesLaxCookie()
    {
        var ct = TestContext.Current.CancellationToken;
        var email = $"login-valid-token-{Guid.NewGuid():N}@example.com";
        const string password = "LoginValidToken-123!";
        await CreateConfirmedUserAsync(email, password);
        var fields = await GetLoginFormFieldsAsync(ct);
        Assert.Contains(AntiforgeryFieldName, fields);
        fields["email"] = email;
        fields["password"] = password;
        fields["rememberMe"] = "false";
        fields["returnUrl"] = "";

        using var response = await _client.PostAsync("/Account/LoginProcess", new FormUrlEncodedContent(fields), ct);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.Headers.Location?.OriginalString);
        var authCookie = Assert.Single(
            response.Headers.GetValues("Set-Cookie"),
            value => value.StartsWith("VideoWebPlayer.Auth=", StringComparison.Ordinal));
        Assert.Contains("httponly", authCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", authCookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Logout_WithoutToken_Returns400AndKeepsSession()
    {
        var ct = TestContext.Current.CancellationToken;
        var email = $"logout-missing-token-{Guid.NewGuid():N}@example.com";
        await LoginAsync(email, "LogoutMissingToken-123!", ct);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/Account/Logout")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["returnUrl"] = "Account/Login"
            })
        };
        // No cross-site/origin header: a 400 cannot be caused by the automatic
        // .NET 11 header verdict here and must come from token validation.
        using var response = await _client.SendAsync(request, ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var protectedResponse = await _client.GetAsync($"/admin/backups/api/upload/{Guid.NewGuid()}", ct);
        Assert.Equal(HttpStatusCode.Forbidden, protectedResponse.StatusCode);
    }

    [Fact]
    public async Task DownloadPersonalData_WithoutToken_Returns400()
    {
        var ct = TestContext.Current.CancellationToken;
        var email = $"download-missing-token-{Guid.NewGuid():N}@example.com";
        await LoginAsync(email, "DownloadMissingToken-123!", ct);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/Account/Manage/DownloadPersonalData")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string?>())
        };
        // No cross-site/origin header: a 400 cannot be caused by the automatic
        // .NET 11 header verdict here and must come from token validation.
        using var response = await _client.SendAsync(request, ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        await CreateConfirmedUserAsync(email, password);
        var fields = await GetLoginFormFieldsAsync(cancellationToken);
        fields["email"] = email;
        fields["password"] = password;
        fields["rememberMe"] = "false";
        fields["returnUrl"] = "";

        using var response = await _client.PostAsync("/Account/LoginProcess", new FormUrlEncodedContent(fields), cancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private async Task<Dictionary<string, string?>> GetLoginFormFieldsAsync(CancellationToken cancellationToken)
    {
        using var response = await _client.GetAsync("/Account/Login", cancellationToken);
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

    private async Task CreateConfirmedUserAsync(string email, string password)
    {
        using var scope = _factory.Services.CreateScope();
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

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
