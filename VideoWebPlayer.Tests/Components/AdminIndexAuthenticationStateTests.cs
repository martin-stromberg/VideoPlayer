using System.Security.Claims;
using Bunit;
using VideoWebPlayer.Components.Pages.Admin;
using Xunit;

namespace VideoWebPlayer.Tests.Components;

/// <summary>
/// Sichtbarer Regressionstest zur BL0013-Neuberechnung in <see cref="AdminIndex"/>:
/// Der revalidierende Produktivprovider meldet einen Benutzer nach erfolgloser
/// Security-Stamp-Prüfung als nicht mehr authentifiziert. Dieser Test steuert genau diesen
/// Authentication-State-Wechsel kontrolliert über die bUnit-Autorisierung und prüft, dass die
/// zuvor sichtbare Admin-Oberfläche tatsächlich durch den Nicht-autorisiert-Hinweis ersetzt wird.
/// Die stampbezogene Fachlogik des Providers selbst wird zusätzlich durch
/// <c>IdentityRevalidatingAuthenticationStateProviderTests</c> abgesichert.
/// </summary>
public sealed class AdminIndexAuthenticationStateTests
{
    [Fact]
    public void AuthenticationState_AfterFailedSecurityStampRevalidation_HidesAdminDashboard()
    {
        using var ctx = new BunitContext();
        var authorization = ctx.AddAuthorization()
            .SetAuthorized("security-stamp-admin")
            .SetClaims(
                new Claim(ClaimTypes.NameIdentifier, "admin-user-id"),
                new Claim("AspNet.Identity.SecurityStamp", "urspruenglicher-stamp"),
                new Claim("IsAdmin", "True"));

        var cut = ctx.Render<AdminIndex>();

        cut.WaitForAssertion(() =>
        {
            Assert.NotEmpty(cut.FindAll("section.admin-dashboard"));
            Assert.Contains("Zentrale Verwaltung für Quellen", cut.Markup);
            Assert.Empty(cut.FindAll(".alert-danger"));
        }, TimeSpan.FromSeconds(5));

        // Produktiv entscheidet der IdentityRevalidatingAuthenticationStateProvider nach einer
        // Security-Stamp-Änderung mit `false`; der Server-Revalidierungsmechanismus ersetzt den
        // bisherigen Benutzer dadurch durch einen nicht authentifizierten AuthenticationState.
        authorization.SetNotAuthorized();

        cut.WaitForAssertion(() =>
        {
            Assert.Empty(cut.FindAll("section.admin-dashboard"));
            Assert.DoesNotContain("Zentrale Verwaltung für Quellen", cut.Markup);
            var denial = cut.Find(".alert-danger");
            Assert.Equal("Nicht autorisiert.", denial.TextContent.Trim());
        }, TimeSpan.FromSeconds(5));
    }
}
