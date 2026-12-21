using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Playwright;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>Isolated Windows shell evidence; run without concurrent browser tests.</summary>
[CollectionDefinition("Chromium shell evidence", DisableParallelization = true)]
[Collection("Chromium shell evidence")]
[OsInterface]
public sealed class ChromiumJumpListWindowsTests
{
    /// <summary>Runs a headed protected browser and records stable shell snapshots and effective arguments.</summary>
    [Fact]
    public async Task ProtectedLaunch_OnWindows_DoesNotCreateProfileJumpLists()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Windows shell evidence requires Windows.");
        var cancellationToken = TestContext.Current.CancellationToken;
        var root = ChromiumLaunchConventionTests.FindRoot();
        var evidence = Path.Combine(root, "TestResults", "chromium-jumplists", "windows-" + DateTime.UtcNow.ToString("yyyyMMddTHHmmssfff"));
        Directory.CreateDirectory(evidence);
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Microsoft", "Windows", "Recent", "CustomDestinations");
        var before = Snapshot(folder);
        await File.WriteAllTextAsync(Path.Combine(evidence, "before.json"), before, cancellationToken);
        string? profile = null;
        using var playwright = await Playwright.CreateAsync();
        IBrowser? browser = null;
        try
        {
            browser = await ChromiumTestLauncher.LaunchAsync(playwright, headless: false);
            var session = await browser.NewBrowserCDPSessionAsync();
            var processes = (await session.SendAsync("SystemInfo.getProcessInfo"))!.Value;
            var pid = Assert.Single(processes.GetProperty("processInfo").EnumerateArray(), p => p.GetProperty("type").GetString() == "browser").GetProperty("id").GetInt32();
            using var query = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("powershell.exe")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                ArgumentList = { "-NoProfile", "-Command", $"(Get-CimInstance Win32_Process -Filter 'ProcessId = {pid}').CommandLine" }
            }) ?? throw new InvalidOperationException("Cannot query browser process");
            var command = (await query.StandardOutput.ReadToEndAsync(cancellationToken)).Trim();
            await query.WaitForExitAsync(cancellationToken);
            Assert.Equal(0, query.ExitCode);
            Assert.False(string.IsNullOrWhiteSpace(command), "Browser command line unreadable");
            var args = System.Text.RegularExpressions.Regex.Matches(command, "\"([^\"]*)\"|[^\\s]+")
                .Select(m => m.Value.Trim('"')).ToArray();
            await File.WriteAllTextAsync(Path.Combine(evidence, "run.json"), JsonSerializer.Serialize(new { StartUtc = DateTime.UtcNow, OS = Environment.OSVersion.ToString(), Playwright = typeof(IPlaywright).Assembly.GetName().Version?.ToString(), Browser = browser.Version, Pid = pid, CommandLine = command, Arguments = args, Processes = processes }), cancellationToken);
            Assert.Contains("--disable-custom-jumplist", args);
            Assert.DoesNotContain(args, a => a.StartsWith("--headless"));
            profile = Assert.Single(args, a => a.StartsWith("--user-data-dir="))["--user-data-dir=".Length..];
            Assert.True(Directory.Exists(profile), "Live temporary profile missing");
            var page = await browser.NewPageAsync();
            await page.GotoAsync("data:text/html,<title>protected-launch</title><p>ok</p>");
            Assert.Equal("protected-launch", await page.TitleAsync());
            await File.WriteAllTextAsync(Path.Combine(evidence, "page.txt"), $"{DateTime.UtcNow:O} {page.Url} {await page.TitleAsync()}", cancellationToken);
        }
        finally
        {
            if (browser != null) await browser.CloseAsync();
            playwright.Dispose();
            // Cleanup must finish even when the test cancellation token has been cancelled.
            for (var i = 0; i < 20 && profile != null && Directory.Exists(profile); i++) await Task.Delay(250, CancellationToken.None);
            await File.WriteAllTextAsync(Path.Combine(evidence, "cleanup.json"), JsonSerializer.Serialize(new { EndUtc = DateTime.UtcNow, Profile = profile, ProfileRemoved = profile != null && !Directory.Exists(profile) }), CancellationToken.None);
        }
        Assert.NotNull(profile);
        Assert.False(Directory.Exists(profile), "Playwright did not remove its temporary profile");
        for (var i = 0; i < 3; i++)
        {
            await Task.Delay(2000, cancellationToken);
            var after = Snapshot(folder);
            await File.WriteAllTextAsync(Path.Combine(evidence, $"after-{i}.json"), after, cancellationToken);
            Assert.True(before == after, "Shell state changed; attribution is ambiguous. Repeat in isolation; inspect saved manifests.");
        }
    }

    /// <summary>Records existence, timestamps, lengths and hashes without changing shell files.</summary>
    /// <param name="folder">CustomDestinations directory.</param>
    /// <returns>Deterministic manifest including absent-directory state.</returns>
    private static string Snapshot(string folder)
        => JsonSerializer.Serialize(new { Exists = Directory.Exists(folder), Files = Directory.Exists(folder) ? Directory.GetFiles(folder).OrderBy(f => f, StringComparer.Ordinal).Select(f => new { Path = f, ModifiedUtc = File.GetLastWriteTimeUtc(f), Length = new FileInfo(f).Length, Hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f))) }).ToArray() : null });
}
