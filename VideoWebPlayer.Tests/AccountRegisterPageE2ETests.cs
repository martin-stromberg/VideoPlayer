using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using VideoWebPlayer.Data;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

[OsInterface]
public sealed class AccountRegisterPageE2ETests : IAsyncLifetime
{
    private readonly string _dbPath;
    private readonly WebApplicationFactory<global::Program> _factory;
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;
    private IPage _page = null!;
    private string _serverUrl = null!;

    public AccountRegisterPageE2ETests()
    {
        _dbPath = PairingWebApplicationFactory.CreateTempDbPath("vwp-register-e2e");
        _factory = PairingWebApplicationFactory.Create(_dbPath, builder =>
        {
            builder.UseUrls("http://127.0.0.1:0");
            builder.UseStaticWebAssets();
            builder.UseSetting("AutoUpdate:HostedServicesEnabled", "false");
        });
    }

    public async ValueTask InitializeAsync()
    {
        _factory.UseKestrel();
        _factory.StartServer();

        var server = _factory.Services.GetRequiredService<IServer>();
        var addressFeature = server.Features.Get<IServerAddressesFeature>();
        _serverUrl = addressFeature!.Addresses.First().TrimEnd('/');

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1280, Height = 720 }
        });
        _page = await _context.NewPageAsync();
        _page.SetDefaultTimeout(120_000);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task RegisterValidData_ShowsConfirmationAndLink()
    {
        await _page.GotoAsync($"{_serverUrl}/Account/Register");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var form = _page.Locator("form");
        var email = _page.Locator("#Input_Email");
        var password = _page.Locator("#Input_Password");
        var confirmPassword = _page.Locator("#Input_ConfirmPassword");
        var registerButton = _page.GetByRole(AriaRole.Button, new() { Name = "Register", Exact = true });

        await AssertVisibleInsideAsync(email, form);
        await AssertVisibleInsideAsync(password, form);
        await AssertVisibleInsideAsync(confirmPassword, form);
        await AssertVisibleInsideAsync(registerButton, form);

        await _page.ScreenshotAsync(new()
        {
            Path = GetScreenshotPath("AccountRegister-form.png"),
            FullPage = true
        });

        var uniqueEmail = $"register-{Guid.NewGuid():N}@example.com";
        await email.FillAsync(uniqueEmail);
        await password.FillAsync("Register-123!");
        await confirmPassword.FillAsync("Register-123!");
        await registerButton.ClickAsync();

        await _page.WaitForURLAsync(url => url.Contains("/Account/RegisterConfirmation", StringComparison.OrdinalIgnoreCase));
        var confirmationText = _page.GetByText("This app does not currently have a real email sender registered", new() { Exact = false });
        var confirmationLink = _page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your account", Exact = true });
        await AssertVisibleWithinViewportAsync(confirmationText);
        await AssertVisibleWithinViewportAsync(confirmationLink);

        await _page.ScreenshotAsync(new()
        {
            Path = GetScreenshotPath("AccountRegister-result.png"),
            FullPage = true
        });
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task RegisterMismatchedPasswords_ShowsValidationAndNoUser()
    {
        await _page.GotoAsync($"{_serverUrl}/Account/Register");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var email = $"mismatch-{Guid.NewGuid():N}@example.com";
        await _page.Locator("#Input_Email").FillAsync(email);
        await _page.Locator("#Input_Password").FillAsync("Mismatch-123!");
        await _page.Locator("#Input_ConfirmPassword").FillAsync("Different-123!");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Register", Exact = true }).ClickAsync();

        var confirmPasswordGroup = _page.Locator(".form-floating", new() { Has = _page.Locator("#Input_ConfirmPassword") });
        var validation = confirmPasswordGroup.GetByText(
            "The password and confirmation password do not match.",
            new() { Exact = true });
        await AssertVisibleWithinViewportAsync(validation);
        Assert.Contains("/Account/Register", _page.Url, StringComparison.OrdinalIgnoreCase);

        await _page.ScreenshotAsync(new()
        {
            Path = GetScreenshotPath("AccountRegister-error.png"),
            FullPage = true
        });

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.False(await db.Users.AnyAsync(user => user.Email == email, TestContext.Current.CancellationToken));
    }

    private static async Task AssertVisibleWithinViewportAsync(ILocator locator)
    {
        await Assertions.Expect(locator).ToBeVisibleAsync();
        var box = await locator.BoundingBoxAsync();
        Assert.NotNull(box);
        Assert.True(box!.Width > 0, "Das sichtbare Element muss eine positive Breite haben.");
        Assert.True(box.Height > 0, "Das sichtbare Element muss eine positive Höhe haben.");
        Assert.True(box.X >= -1, $"Das Element beginnt außerhalb des Viewports (X={box.X}).");
        Assert.True(box.Y >= -1, $"Das Element beginnt außerhalb des Viewports (Y={box.Y}).");
        Assert.True(box.X + box.Width <= 1281, $"Das Element überschreitet die rechte Viewport-Grenze (rechts={box.X + box.Width}).");
        Assert.True(box.Y + box.Height <= 721, $"Das Element überschreitet die untere Viewport-Grenze (unten={box.Y + box.Height}).");
    }

    private static async Task AssertVisibleInsideAsync(ILocator locator, ILocator form)
    {
        await Assertions.Expect(locator).ToBeVisibleAsync();
        var box = await locator.BoundingBoxAsync();
        var formBox = await form.BoundingBoxAsync();
        Assert.NotNull(box);
        Assert.NotNull(formBox);
        Assert.True(box!.X >= formBox!.X);
        Assert.True(box.Y >= formBox.Y);
        Assert.True(box.X + box.Width <= formBox.X + formBox.Width);
        Assert.True(box.Y + box.Height <= formBox.Y + formBox.Height);
    }

    private static string GetScreenshotPath(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "VideoPlayer.sln")))
            {
                var path = Path.Combine(directory.FullName, "artifacts", "e2e-schritt5", "AccountRegister", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                return path;
            }
            directory = directory.Parent;
        }
        throw new DirectoryNotFoundException("Could not find repository root.");
    }

    public async ValueTask DisposeAsync()
    {
        if (_page is not null)
            await _page.CloseAsync();
        if (_context is not null)
            await _context.CloseAsync();
        if (_browser is not null)
            await _browser.CloseAsync();
        _playwright?.Dispose();

        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        TempDirectoryCleanup.DeleteFileBestEffort(_dbPath);
    }
}
