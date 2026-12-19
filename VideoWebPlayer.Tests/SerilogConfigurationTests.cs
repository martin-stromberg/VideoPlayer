using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>Bestandsschutz der effektiven Serilog-Konfiguration aus den echten appsettings-Dateien:
/// Basis-Sinks und Argumente, Umgebungsüberlagerung der Mindestlevel und Parität der parallelen
/// <c>Logging:LogLevel</c>-Werte. Maschinenspezifische Umgebungsvariablen, User Secrets und
/// appsettings.Local.json werden bewusst nicht eingemischt.</summary>
public sealed class SerilogConfigurationTests
{
    [Fact]
    public void BaseConfiguration_ContainsConsoleAndFileSink_WithRetentionArguments()
    {
        var configuration = LoadConfiguration(null);

        var usingValues = configuration.GetSection("Serilog:Using").GetChildren().Select(child => child.Value).ToArray();
        Assert.Contains("Serilog.Sinks.Console", usingValues);
        Assert.Contains("Serilog.Sinks.File", usingValues);

        var sinks = configuration.GetSection("Serilog:WriteTo").GetChildren().ToArray();
        Assert.Equal(2, sinks.Length);
        Assert.Contains(sinks, sink => sink["Name"] == "Console");
        var fileSink = Assert.Single(sinks, sink => sink["Name"] == "File");

        Assert.Equal("Logs/web-.log", fileSink.GetSection("Args")["path"]);
        Assert.Equal("Day", fileSink.GetSection("Args")["rollingInterval"]);
        Assert.Equal("3", fileSink.GetSection("Args")["retainedFileCountLimit"]);
        Assert.True(bool.Parse(fileSink.GetSection("Args")["shared"]!), "Der File-Sink muss 'shared: true' konfiguriert haben.");

        var enrichValues = configuration.GetSection("Serilog:Enrich").GetChildren().Select(child => child.Value).ToArray();
        Assert.Contains("FromLogContext", enrichValues);
    }

    [Theory]
    [InlineData(null, "Warning")]
    [InlineData("Testing", "Warning")]
    [InlineData("Development", "Information")]
    [InlineData("Production", "Information")]
    public void EnvironmentOverlay_UsesExpectedMinimumLevels(string? environmentName, string expectedDefault)
    {
        var configuration = LoadConfiguration(environmentName);

        Assert.Equal(expectedDefault, configuration["Serilog:MinimumLevel:Default"]);
        Assert.Equal("Warning", configuration["Serilog:MinimumLevel:Override:Microsoft.AspNetCore"]);
        Assert.Equal("Warning", configuration["Serilog:MinimumLevel:Override:Microsoft.EntityFrameworkCore"]);
        Assert.Equal("Debug", configuration["Serilog:MinimumLevel:Override:VideoWebPlayer.Services"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Testing")]
    [InlineData("Development")]
    [InlineData("Production")]
    public void SerilogAndLoggingValues_RemainMirrored(string? environmentName)
    {
        var configuration = LoadConfiguration(environmentName);

        Assert.Equal(
            configuration["Serilog:MinimumLevel:Default"],
            configuration["Logging:LogLevel:Default"]);
        Assert.Equal(
            configuration["Serilog:MinimumLevel:Override:Microsoft.AspNetCore"],
            configuration["Logging:LogLevel:Microsoft.AspNetCore"]);
        Assert.Equal(
            configuration["Serilog:MinimumLevel:Override:Microsoft.EntityFrameworkCore"],
            configuration["Logging:LogLevel:Microsoft.EntityFrameworkCore"]);
        Assert.Equal(
            configuration["Serilog:MinimumLevel:Override:VideoWebPlayer.Services"],
            configuration["Logging:LogLevel:VideoWebPlayer.Services"]);
    }

    [Fact]
    public void TestingConfiguration_DoesNotAddStaticSerilogOverride()
    {
        var testingFile = Path.Combine(AppContext.BaseDirectory, "appsettings.Testing.json");
        Assert.True(File.Exists(testingFile), $"Die Datei '{testingFile}' fehlt im Testausgabeverzeichnis.");

        using var document = JsonDocument.Parse(File.ReadAllText(testingFile));

        Assert.False(document.RootElement.TryGetProperty("Serilog", out _),
            "appsettings.Testing.json darf keine statische Serilog-Überlagerung tragen.");
        Assert.False(document.RootElement.TryGetProperty("Logging", out _),
            "appsettings.Testing.json darf keine statische Logging-Überlagerung tragen.");
    }

    private static IConfiguration LoadConfiguration(string? environmentName)
    {
        return VideoWebPlayer.Tests.Helpers.SerilogConfigurationLoader.LoadJsonConfiguration(environmentName);
    }
}
