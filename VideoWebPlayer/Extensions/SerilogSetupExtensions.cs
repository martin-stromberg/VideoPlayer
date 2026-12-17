using Serilog;

namespace VideoWebPlayer.Extensions;

/// <summary>
/// Richtet die Serilog-Logging-Pipeline der Anwendung aus der Konfiguration ein.
/// </summary>
internal static class SerilogSetupExtensions
{
    /// <summary>
    /// Registriert Serilog als Logging-Provider des Hosts mit derselben Konfigurationskette,
    /// die auch die Tests über <see cref="ApplyVideoWebPlayerConfiguration"/> verwenden.
    /// </summary>
    /// <param name="hostBuilder">Der Host-Builder der Anwendung.</param>
    /// <returns>Derselbe Host-Builder.</returns>
    internal static IHostBuilder UseVideoWebPlayerSerilog(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((ctx, services, cfg) =>
            cfg.ApplyVideoWebPlayerConfiguration(ctx.Configuration, services));
    }

    /// <summary>
    /// Wendet die produktive Serilog-Konfigurationskette
    /// (<c>ReadFrom.Configuration</c>, <c>ReadFrom.Services</c>, <c>Enrich.FromLogContext</c>) an.
    /// </summary>
    /// <param name="configuration">Die aufzubauende Serilog-Konfiguration.</param>
    /// <param name="applicationConfiguration">Die Anwendungskonfiguration.</param>
    /// <param name="services">Die Dienste des Hosts.</param>
    /// <returns>Die weiter aufgebaute Serilog-Konfiguration.</returns>
    internal static LoggerConfiguration ApplyVideoWebPlayerConfiguration(
        this LoggerConfiguration configuration,
        IConfiguration applicationConfiguration,
        IServiceProvider services)
    {
        return configuration
            .ReadFrom.Configuration(applicationConfiguration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext();
    }
}
