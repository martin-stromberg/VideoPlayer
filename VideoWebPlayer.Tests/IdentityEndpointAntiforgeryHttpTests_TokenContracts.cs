using System.Net;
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

    private readonly KestrelHttpTestHost _host;
    private readonly HttpClient _client;

    public IdentityEndpointAntiforgeryHttpTests_TokenContracts()
    {
        _host = KestrelHttpTestHost.Start("vwp-identity-token-contracts", useStaticWebAssets: true);
        _client = _host.CreateRedirectFreeClient();
    }

    [Fact]
    public async Task Logout_WithValidToken_RedirectsAndSignsOut()
    {
        var ct = TestContext.Current.CancellationToken;
        await LoginAsync($"logout-valid-{Guid.NewGuid():N}@example.com", ct);

        using var homeResponse = await _client.GetAsync("/", ct);
        Assert.Equal(HttpStatusCode.OK, homeResponse.StatusCode);
        var homeHtml = await homeResponse.Content.ReadAsStringAsync(ct);
        var fields = HtmlFormFields.ExtractHiddenFieldsFromForm(homeHtml, "Account/Logout");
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
        var fields = HtmlFormFields.ExtractHiddenFieldsFromForm(html, "Account/Manage/DownloadPersonalData");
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
        await _host.CreateConfirmedUserAsync(email, Password);
        using var loginPage = await _client.GetAsync("/Account/Login", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, loginPage.StatusCode);
        var fields = HtmlFormFields.ExtractHiddenFields(await loginPage.Content.ReadAsStringAsync(cancellationToken));
        fields["email"] = email;
        fields["password"] = Password;
        fields["rememberMe"] = "false";
        fields["returnUrl"] = "";

        using var response = await _client.PostAsync("/Account/LoginProcess", new FormUrlEncodedContent(fields), cancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _host.Dispose();
    }
}
