using Microsoft.Playwright;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>Starts test Chromium without writing Windows custom jump lists.</summary>
internal static class ChromiumTestLauncher
{
    /// <summary>Starts a browser; ownership and cleanup remain with the caller.</summary>
    /// <param name="playwright">Playwright instance owned by the caller.</param>
    /// <param name="headless">Whether to omit the browser window.</param>
    /// <returns>The browser owned by the caller.</returns>
    internal static Task<IBrowser> LaunchAsync(IPlaywright playwright, bool headless = true)
        => playwright.Chromium.LaunchAsync(CreateLaunchOptions(headless));

    /// <summary>Creates independent options for each protected start.</summary>
    /// <param name="headless">Whether to omit the browser window.</param>
    /// <returns>Fresh protected launch options.</returns>
    internal static BrowserTypeLaunchOptions CreateLaunchOptions(bool headless = true)
        => new() { Headless = headless, Args = new[] { "--disable-custom-jumplist" } };
}
