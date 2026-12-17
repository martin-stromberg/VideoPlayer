using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>Verhaltenstests der Dateisenke über die produktive Serilog-Konfiguration mit in ein
/// temporäres Verzeichnis überlagertem Dateipfad: reale tagesbasierte Datei, positive/negative
/// Mindestlevel, dateibasierte Aufbewahrung und Kontextanreicherung.</summary>
public sealed class SerilogFileTests
{
    private static readonly Regex DatedFileNamePattern = new(@"^web-\d{8}\.log$", RegexOptions.Compiled);

    [Fact]
    public void FileSink_WritesDatedLogFile_WithExpectedVisibleAndHiddenMarkers()
    {
        var visibleMarker = $"file-visible-{Guid.NewGuid():N}";
        var hiddenMarker = $"file-hidden-{Guid.NewGuid():N}";

        using var harness = SerilogTestHarness.Create();
        using (var provider = harness.CreateProvider())
        {
            var logger = provider.CreateLogger("VideoWebPlayer.Tests.FileMarker");
            logger.LogInformation("{Marker}", hiddenMarker);
            logger.LogWarning("{Marker}", visibleMarker);
        }

        var logFile = Assert.Single(FindLogFiles(harness.TempDirectory));
        Assert.Matches(DatedFileNamePattern, Path.GetFileName(logFile));

        var content = File.ReadAllText(logFile);
        Assert.Contains(visibleMarker, content);
        Assert.DoesNotContain(hiddenMarker, content);
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public void FileSink_AppliesCategoryOverrides(string environmentName)
    {
        var defaultInformationMarker = $"file-info-{Guid.NewGuid():N}";
        var aspnetInformationMarker = $"file-aspnet-{Guid.NewGuid():N}";
        var servicesDebugMarker = $"file-services-{Guid.NewGuid():N}";

        using var harness = SerilogTestHarness.Create(environmentName);
        using (var provider = harness.CreateProvider())
        {
            provider.CreateLogger("VideoWebPlayer.Tests.FileMarker").LogInformation("{Marker}", defaultInformationMarker);
            provider.CreateLogger("Microsoft.AspNetCore.Hosting").LogInformation("{Marker}", aspnetInformationMarker);
            provider.CreateLogger("VideoWebPlayer.Services.SomeService").LogDebug("{Marker}", servicesDebugMarker);
        }

        var logFile = Assert.Single(FindLogFiles(harness.TempDirectory));
        var content = File.ReadAllText(logFile);
        Assert.Contains(defaultInformationMarker, content);
        Assert.DoesNotContain(aspnetInformationMarker, content);
        Assert.Contains(servicesDebugMarker, content);
    }

    [Fact]
    public void FileSink_AppliesRetainedFileCountLimit_WhenOpeningFile()
    {
        using var harness = SerilogTestHarness.Create();
        var retainedNames = new[] { "web-20000101.log", "web-20000102.log", "web-20000103.log", "web-20000104.log" };
        foreach (var name in retainedNames)
        {
            File.WriteAllText(Path.Combine(harness.TempDirectory, name), "alt datierte Testdatei\n");
        }

        var marker = $"file-retention-{Guid.NewGuid():N}";
        using (var provider = harness.CreateProvider())
        {
            provider.CreateLogger("VideoWebPlayer.Tests.FileMarker").LogWarning("{Marker}", marker);
        }

        var remaining = FindLogFiles(harness.TempDirectory);
        var remainingNames = remaining.Select(Path.GetFileName).ToArray();

        Assert.Equal(3, remaining.Length);
        Assert.Contains(remainingNames, name => name is not null && DatedFileNamePattern.IsMatch(name) && !retainedNames.Contains(name));
        Assert.DoesNotContain("web-20000101.log", remainingNames);
        Assert.DoesNotContain("web-20000102.log", remainingNames);

        var currentFile = Assert.Single(remaining, file => !retainedNames.Contains(Path.GetFileName(file)));
        Assert.Contains(marker, File.ReadAllText(currentFile));
    }

    [Fact]
    public void LogContextProperty_IsPresentOnCapturedLogEvent()
    {
        using var harness = SerilogTestHarness.Create();
        var sink = new CapturingSerilogSink();
        var propertyValue = $"context-{Guid.NewGuid():N}";

        var configuration = harness.CreateLoggerConfiguration().WriteTo.Sink(sink);
        using (var provider = harness.CreateProvider(configuration))
        {
            var logger = provider.CreateLogger("VideoWebPlayer.Tests.FileMarker");
            using (LogContext.PushProperty("TestKontextEigenschaft", propertyValue))
            {
                logger.LogWarning("Kontext-Anreicherungsmarker");
            }
        }

        var captured = Assert.Single(sink.Events);
        Assert.True(captured.Properties.TryGetValue("TestKontextEigenschaft", out var value),
            "Das LogEvent trägt die per LogContext.PushProperty gesetzte Eigenschaft nicht.");
        Assert.Contains(propertyValue, value!.ToString());
    }

    private static string[] FindLogFiles(string directory)
    {
        return Directory.GetFiles(directory, "web-*.log");
    }
}
