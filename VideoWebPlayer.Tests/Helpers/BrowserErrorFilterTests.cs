using Xunit;

namespace VideoWebPlayer.Tests.Helpers;

public sealed class BrowserErrorFilterTests
{
    [Fact]
    public void SevereErrors_IgnoresDebugHotReloadSettingsProbe()
    {
        var errors = BrowserErrorFilter.SevereErrors([
            "[response] 404 http://127.0.0.1:5000/_framework/dotnet-browser-tools/hot-reload-settings.json"
        ]);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("[response] 404 http://127.0.0.1:5000/_framework/blazor.web.js")]
    [InlineData("[response] 404 http://127.0.0.1:5000/_framework/dotnet-browser-tools/connect")]
    [InlineData("[response] 404 http://127.0.0.1:5000/api/items")]
    [InlineData("[response] 500 http://127.0.0.1:5000/_framework/dotnet-browser-tools/hot-reload-settings.json")]
    [InlineData("[response] 404 http://127.0.0.1:5000/_framework/dotnet-browser-tools/hot-reload-settings.json?probe=1")]
    public void SevereErrors_KeepsOtherErrorResponsesSevere(string message)
    {
        var errors = BrowserErrorFilter.SevereErrors([message]);

        Assert.Equal(message, Assert.Single(errors));
    }

    [Fact]
    public void SevereErrors_KeepsPageErrorsSevere()
    {
        const string message = "[page-error] ReferenceError: test is not defined";

        var errors = BrowserErrorFilter.SevereErrors([message]);

        Assert.Equal(message, Assert.Single(errors));
    }
}
