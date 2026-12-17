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

/// <summary>
/// Token-exact browser contracts for identity endpoints that are protected by antiforgery metadata.
/// The missing-token requests deliberately carry no cross-site headers, so a 400 cannot be explained by
/// the automatic .NET 11 header verdict.
/// </summary>
[OsInterface]
public sealed class IdentityEndpointAntiforgeryHttpTests_TokenContracts : IDisposable
{
    private const string Password = "TokenContract-123!";
    private const string AntiforgeryFieldName = "__RequestVerificationToken";

    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private readonly CookieContainer _cookies = new();
    private readonly HttpClient _client;

    public IdentityEndpointAntiforgeryHttpTests_TokenContracts()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-identity-token-contracts");
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
        {
            builder.UseUrls("http://127.0.0.1:0");
            builder.UseStaticWebAssets();
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
        });
        _factory.UseKestrel();
        _factory.StartServer();

        var server = _factory.Services.GetRequiredService<IServer>();
        var serverUrl = server.Features.Get<IServerAddressesFeature>()!.Addresses.First().TrimEnd('/');
        _client = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            CookieContainer = _cookies,
            UseCookies = true
        })
        {
            BaseAddress = new Uri(serverUrl)
        };
    }

    [Fact]
    public async Task Logout_WithValidToken_RedirectsAndSignsOut()
    {
        var ct = TestContext.Current.CancellationToken;
        await LoginAsync($"logout-valid-{Guid.NewGuid():N}@example.com", ct);

        using var homeResponse = await _client.GetAsync("/", ct);
        Assert.Equal(HttpStatusCode.OK, homeResponse.StatusCode);
        var homeHtml = await homeResponse.Content.ReadAsStringAsync(ct);
        var fields = ExtractHiddenFieldsFromForm(homeHtml, "Account/Logout");
        Assert.Contains(AntiforgeryFieldName, fields);

        using var logoutResponse = await _client.PostAsync("/Account/Logout", new FormUrlEncodedContent(fields), ct);

        Assert.Equal(HttpStatusCode.Redirect, logoutResponse.StatusCode);
        Assert.Equal("/Account/Login", logoutResponse.Headers.Location?.OriginalString);
        using var protectedResponse = await _client.GetAsync($"/admin/backups/api/upload/{Guid.NewGuid()}", ct);
        Assert.Equal(HttpStatusCode.Unauthorized, protectedResponse.StatusCode);
    }

    [Fact]
    public async Task DownloadPersonalData_WithValidToken_ReturnsJsonAttachment()
    {
        var ct = TestContext.Current.CancellationToken;
        await LoginAsync($"download-valid-{Guid.NewGuid():N}@example.com", ct);

        using var pageResponse = await _client.GetAsync("/Account/Manage/PersonalData", ct);
        Assert.Equal(HttpStatusCode.OK, pageResponse.StatusCode);
        var html = await pageResponse.Content.ReadAsStringAsync(ct);
        var fields = ExtractHiddenFieldsFromForm(html, "Account/Manage/DownloadPersonalData");
        Assert.Contains(AntiforgeryFieldName, fields);

        using var response = await _client.PostAsync(
            "/Account/Manage/DownloadPersonalData",
            new FormUrlEncodedContent(fields),
            ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Contains(
            "PersonalData.json",
            response.Content.Headers.ContentDisposition?.FileNameStar
                ?? response.Content.Headers.ContentDisposition?.FileName
                ?? string.Empty,
            StringComparison.Ordinal);
        Assert.Contains("Authenticator Key", await response.Content.ReadAsStringAsync(ct), StringComparison.Ordinal);
    }

    [Fact]
    public async Task PerformExternalLogin_WithoutTokenOrCrossSiteHeaders_Returns400()
    {
        var ct = TestContext.Current.CancellationToken;
        using var response = await _client.PostAsync(
            "/Account/PerformExternalLogin",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["provider"] = "MissingProvider",
                ["returnUrl"] = "/"
            }),
            ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task LinkExternalLogin_WithoutTokenOrCrossSiteHeaders_Returns400()
    {
        var ct = TestContext.Current.CancellationToken;
        await LoginAsync($"link-missing-{Guid.NewGuid():N}@example.com", ct);

        using var response = await _client.PostAsync(
            "/Account/Manage/LinkExternalLogin",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["provider"] = "MissingProvider"
            }),
            ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task LoginAsync(string email, CancellationToken cancellationToken)
    {
        await CreateConfirmedUserAsync(email);
        using var loginPage = await _client.GetAsync("/Account/Login", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, loginPage.StatusCode);
        var fields = ExtractHiddenFields(await loginPage.Content.ReadAsStringAsync(cancellationToken));
        fields["email"] = email;
        fields["password"] = Password;
        fields["rememberMe"] = "false";
        fields["returnUrl"] = "";

        using var response = await _client.PostAsync("/Account/LoginProcess", new FormUrlEncodedContent(fields), cancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private async Task CreateConfirmedUserAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var result = await userManager.CreateAsync(new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsAdmin = false
        }, Password);
        Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
    }

    private static Dictionary<string, string?> ExtractHiddenFieldsFromForm(string html, string formAction)
    {
        var formMatch = Regex.Match(
            html,
            $"<form\\b[^>]*action=[\"']{Regex.Escape(formAction)}[\"'][^>]*>(?<body>.*?)</form>",
            RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
        Assert.True(formMatch.Success, $"Formular '{formAction}' wurde nicht gefunden.");
        return ExtractHiddenFields(formMatch.Groups["body"].Value);
    }

    private static Dictionary<string, string?> ExtractHiddenFields(string html)
    {
        var fields = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (Match inputMatch in Regex.Matches(html, "<input\\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            var tag = inputMatch.Value;
            if (!string.Equals(GetAttribute(tag, "type"), "hidden", StringComparison.OrdinalIgnoreCase))
                continue;
            var name = GetAttribute(tag, "name");
            if (!string.IsNullOrEmpty(name))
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

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
