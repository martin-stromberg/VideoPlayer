using System.Net;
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

    private readonly KestrelHttpTestHost _host;
    private readonly HttpClient _client;

    public AntiforgerySsrHttpTests()
    {
        _host = KestrelHttpTestHost.Start("vwp-antiforgery-http", useStaticWebAssets: true);
        _client = _host.CreateRedirectFreeClient();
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
        return HtmlFormFields.ExtractHiddenFields(html);
    }

    private static void FillRegisterFields(IDictionary<string, string?> fields, string email)
    {
        fields["Input.Email"] = email;
        fields["Input.Password"] = "Antiforgery-123!";
        fields["Input.ConfirmPassword"] = "Antiforgery-123!";
    }

    private async Task<bool> UserExistsAsync(string email, CancellationToken cancellationToken)
    {
        using var scope = _host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.Users.AnyAsync(user => user.Email == email, cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
        _host.Dispose();
    }
}
