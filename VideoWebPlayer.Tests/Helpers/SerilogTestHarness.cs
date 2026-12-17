using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Extensions.Logging;
using VideoWebPlayer.Extensions;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>Lädt die echten appsettings-Dateien aus dem Testausgabeverzeichnis in derselben
/// Reihenfolge wie die Anwendung (Basis, dann optionale Umgebungsdatei), überlagert ausschließlich
/// den Dateipfad des File-Sinks auf ein eindeutiges temporäres Verzeichnis und baut daraus die
/// produktive Serilog-<see cref="LoggerConfiguration"/>. Maschinenspezifische Umgebungsvariablen,
/// User Secrets und appsettings.Local.json werden bewusst nicht eingemischt.</summary>
internal sealed class SerilogTestHarness : IDisposable
{
    private readonly IServiceProvider emptyServices = new ServiceCollection().BuildServiceProvider();

    private SerilogTestHarness(string tempDirectory, IConfiguration configuration)
    {
        TempDirectory = tempDirectory;
        Configuration = configuration;
    }

    /// <summary>Eindeutiges temporäres Verzeichnis dieses Laufs; Ziel der File-Sink-Überlagerung.</summary>
    internal string TempDirectory { get; }

    /// <summary>Effektive Testkonfiguration inklusive der In-Memory-Pfadüberlagerung.</summary>
    internal IConfiguration Configuration { get; }

    /// <summary>Erzeugt einen Harness für die Basis-Konfiguration (<paramref name="environmentName"/> null)
    /// oder mit Überlagerung durch <c>appsettings.{environmentName}.json</c>.</summary>
    /// <param name="environmentName">Name der optionalen Umgebungsdatei oder null für die Basis-Konfiguration.</param>
    /// <returns>Der erzeugte Harness mit eigenem temporären Verzeichnis.</returns>
    internal static SerilogTestHarness Create(string? environmentName = null)
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), $"vwp-serilog-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDirectory);

        try
        {
            var builder = SerilogConfigurationLoader.CreateJsonConfigurationBuilder(environmentName);
            var jsonOnlyConfiguration = builder.Build();
            var fileSinkIndex = FindFileSinkIndex(jsonOnlyConfiguration);

            builder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"Serilog:WriteTo:{fileSinkIndex}:Args:path"] = Path.Combine(tempDirectory, "web-.log"),
            });

            return new SerilogTestHarness(tempDirectory, builder.Build());
        }
        catch
        {
            TempDirectoryCleanup.DeleteBestEffort(tempDirectory);
            throw;
        }
    }

    /// <summary>Baut die produktive Serilog-Konfigurationskette über die Testkonfiguration.
    /// Aufrufer können weitere Test-Sinks anhängen, bevor sie den Logger erzeugen.</summary>
    /// <returns>Die konfigurierte, noch nicht erzeugte LoggerConfiguration.</returns>
    internal LoggerConfiguration CreateLoggerConfiguration()
    {
        return new LoggerConfiguration().ApplyVideoWebPlayerConfiguration(Configuration, emptyServices);
    }

    /// <summary>Erzeugt aus einer LoggerConfiguration den Serilog-Logger und hüllt ihn in einen
    /// <see cref="SerilogLoggerProvider"/>, dessen <c>CreateLogger(category)</c> wie in der Produktion
    /// als <c>SourceContext</c> wirkt. Der Provider besitzt den Logger und disposed ihn mit.</summary>
    /// <param name="configuration">Optional vorbereitete LoggerConfiguration; null erzeugt die produktive Konfiguration.</param>
    /// <returns>Den besitzenden SerilogLoggerProvider.</returns>
    internal SerilogLoggerProvider CreateProvider(LoggerConfiguration? configuration = null)
    {
        var serilogLogger = (configuration ?? CreateLoggerConfiguration()).CreateLogger();
        return new SerilogLoggerProvider(serilogLogger, dispose: true);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        (emptyServices as IDisposable)?.Dispose();
        TempDirectoryCleanup.DeleteBestEffort(TempDirectory);
    }

    /// <summary>Sucht den Array-Index des File-Sinks in <c>Serilog:WriteTo</c> anhand <c>Name == "File"</c>,
    /// statt einen hart codierten Index anzunehmen.</summary>
    /// <param name="configuration">Die zu durchsuchende Konfiguration.</param>
    /// <returns>Array-Index des File-Sinks in <c>Serilog:WriteTo</c>.</returns>
    private static int FindFileSinkIndex(IConfiguration configuration)
    {
        foreach (var sink in configuration.GetSection("Serilog:WriteTo").GetChildren())
        {
            if (sink["Name"] == "File")
            {
                return int.Parse(sink.Key, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        throw new InvalidOperationException("In der Konfiguration wurde kein File-Sink in 'Serilog:WriteTo' gefunden.");
    }
}
