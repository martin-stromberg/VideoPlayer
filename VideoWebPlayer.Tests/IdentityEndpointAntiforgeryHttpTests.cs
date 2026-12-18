using System.Net;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

[OsInterface]
public sealed class IdentityEndpointAntiforgeryHttpTests : IDisposable
{
    private const string AntiforgeryFieldName = "__RequestVerificationToken";

    private readonly KestrelHttpTestHost _host;
    private readonly HttpClient _client;

    public IdentityEndpointAntiforgeryHttpTests()
    {
        _host = KestrelHttpTestHost.Start("vwp-identity-antiforgery-http", useStaticWebAssets: true);
        _client = _host.CreateRedirectFreeClient();
    }

    [Fact]
    public async Task LoginProcess_WithoutToken_Returns400AndIssuesNoAuthCookie()
    {
        var ct = TestContext.Current.CancellationToken;
        var email = $"login-missing-token-{Guid.NewGuid():N}@example.com";
        const string password = "LoginMissingToken-123!";
        await _host.CreateConfirmedUserAsync(email, password);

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
        await _host.CreateConfirmedUserAsync(email, password);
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
        await _host.CreateConfirmedUserAsync(email, password);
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
        return HtmlFormFields.ExtractHiddenFields(html);
    }

    public void Dispose()
    {
        _client.Dispose();
        _host.Dispose();
    }
}
