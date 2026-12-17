using Microsoft.Extensions.Logging;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>Verhaltenstests der Konsolensenke über die produktive Serilog-Konfiguration.
/// Die Ereignisse werden synchron auf dem Testthread geschrieben (kein Webhost, keine
/// Hintergrundthreads), damit die xunit-Konsolenerfassung sie dem Test zuordnen kann.</summary>
public sealed class SerilogConsoleTests
{
    private readonly ITestOutputHelper output;

    public SerilogConsoleTests(ITestOutputHelper output)
    {
        this.output = output;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Testing")]
    public void ConsoleSink_WritesWarningButNotInformation_ForDefaultLevel(string? environmentName)
    {
        var visibleMarker = $"console-visible-{Guid.NewGuid():N}";
        var hiddenMarker = $"console-hidden-{Guid.NewGuid():N}";

        using var harness = SerilogTestHarness.Create(environmentName);
        using (var provider = harness.CreateProvider())
        {
            var logger = provider.CreateLogger("VideoWebPlayer.Tests.ConsoleMarker");
            logger.LogInformation("{Marker}", hiddenMarker);
            logger.LogWarning("{Marker}", visibleMarker);
        }

        Assert.Contains(visibleMarker, output.Output);
        Assert.DoesNotContain(hiddenMarker, output.Output);
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public void ConsoleSink_AppliesEnvironmentAndCategoryOverrides(string environmentName)
    {
        var defaultInformationMarker = $"console-info-{Guid.NewGuid():N}";
        var aspnetInformationMarker = $"console-aspnet-{Guid.NewGuid():N}";
        var servicesDebugMarker = $"console-services-{Guid.NewGuid():N}";

        using var harness = SerilogTestHarness.Create(environmentName);
        using (var provider = harness.CreateProvider())
        {
            provider.CreateLogger("VideoWebPlayer.Tests.ConsoleMarker").LogInformation("{Marker}", defaultInformationMarker);
            provider.CreateLogger("Microsoft.AspNetCore.Hosting").LogInformation("{Marker}", aspnetInformationMarker);
            provider.CreateLogger("VideoWebPlayer.Services.SomeService").LogDebug("{Marker}", servicesDebugMarker);
        }

        Assert.Contains(defaultInformationMarker, output.Output);
        Assert.DoesNotContain(aspnetInformationMarker, output.Output);
        Assert.Contains(servicesDebugMarker, output.Output);
    }
}
