using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VideoWebPlayer.Components.Account;
using VideoWebPlayer.Data;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

public sealed class IdentityRevalidatingAuthenticationStateProviderTests : IDisposable
{
    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;

    public IdentityRevalidatingAuthenticationStateProviderTests()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-auth-state");
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false"));
        using var client = _factory.CreateClient();
    }

    [Fact]
    public async Task ValidateAuthenticationStateAsync_CurrentSecurityStamp_ReturnsTrue()
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await CreateConfirmedUserAsync(userManager);
        var securityStamp = await userManager.GetSecurityStampAsync(user);
        var state = CreateAuthenticationState(scope.ServiceProvider, user.Id, securityStamp);

        var valid = await ValidateAuthenticationStateAsync(scope.ServiceProvider, state);

        Assert.True(valid);
    }

    [Fact]
    public async Task ValidateAuthenticationStateAsync_UpdatedSecurityStamp_ReturnsFalse()
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await CreateConfirmedUserAsync(userManager);
        var originalSecurityStamp = await userManager.GetSecurityStampAsync(user);
        var updateResult = await userManager.UpdateSecurityStampAsync(user);
        Assert.True(updateResult.Succeeded, string.Join("; ", updateResult.Errors.Select(error => error.Description)));
        var state = CreateAuthenticationState(scope.ServiceProvider, user.Id, originalSecurityStamp);

        var valid = await ValidateAuthenticationStateAsync(scope.ServiceProvider, state);

        Assert.False(valid);
    }

    [Fact]
    public async Task ValidateAuthenticationStateAsync_DeletedUser_ReturnsFalse()
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await CreateConfirmedUserAsync(userManager);
        var securityStamp = await userManager.GetSecurityStampAsync(user);
        var state = CreateAuthenticationState(scope.ServiceProvider, user.Id, securityStamp);
        var deleteResult = await userManager.DeleteAsync(user);
        Assert.True(deleteResult.Succeeded, string.Join("; ", deleteResult.Errors.Select(error => error.Description)));

        var valid = await ValidateAuthenticationStateAsync(scope.ServiceProvider, state);

        Assert.False(valid);
    }

    private static async Task<ApplicationUser> CreateConfirmedUserAsync(UserManager<ApplicationUser> userManager)
    {
        var email = $"revalidating-{Guid.NewGuid():N}@example.com";
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsAdmin = false
        };
        var result = await userManager.CreateAsync(user, "Revalidating-123!");
        Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
        return user;
    }

    private static AuthenticationState CreateAuthenticationState(
        IServiceProvider services,
        string userId,
        string? securityStamp)
    {
        var options = services.GetRequiredService<IOptions<IdentityOptions>>().Value;
        var claims = new List<Claim>
        {
            new(options.ClaimsIdentity.UserIdClaimType, userId)
        };
        if (securityStamp is not null)
        {
            claims.Add(new Claim(options.ClaimsIdentity.SecurityStampClaimType, securityStamp));
        }

        return new AuthenticationState(new ClaimsPrincipal(
            new ClaimsIdentity(claims, authenticationType: "Test")));
    }

    private static async Task<bool> ValidateAuthenticationStateAsync(
        IServiceProvider services,
        AuthenticationState state)
    {
        var provider = new IdentityRevalidatingAuthenticationStateProvider(
            services.GetRequiredService<ILoggerFactory>(),
            services.GetRequiredService<IServiceScopeFactory>(),
            services.GetRequiredService<IOptions<IdentityOptions>>());
        var method = typeof(IdentityRevalidatingAuthenticationStateProvider).GetMethod(
            "ValidateAuthenticationStateAsync",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(method);

        var task = method!.Invoke(provider, [state, CancellationToken.None]) as Task<bool>;
        Assert.NotNull(task);
        return await task!;
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
