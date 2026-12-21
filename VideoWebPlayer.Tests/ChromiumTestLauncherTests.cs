using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>Checks mandatory launch configuration before any real browser is started.</summary>
public sealed class ChromiumTestLauncherTests
{
    /// <summary>Both headed and headless launches retain the mandatory switch.</summary>
    /// <param name="headless">Requested browser mode.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CreateLaunchOptions_ContainsRequiredArgumentAndHeadless(bool headless)
    {
        var options = ChromiumTestLauncher.CreateLaunchOptions(headless);
        Assert.Equal(headless, options.Headless);
        Assert.Contains("--disable-custom-jumplist", options.Args!);
        Assert.True(ChromiumTestLauncher.CreateLaunchOptions().Headless);
    }

    /// <summary>One caller cannot change later launches.</summary>
    [Fact]
    public void CreateLaunchOptions_ReturnsIndependentOptions()
    {
        var first = ChromiumTestLauncher.CreateLaunchOptions();
        ((string[])first.Args!)[0] = "changed";
        first.Headless = false;
        var next = ChromiumTestLauncher.CreateLaunchOptions();
        Assert.NotSame(first, next);
        Assert.True(next.Headless);
        Assert.Contains("--disable-custom-jumplist", next.Args!);
    }
}
