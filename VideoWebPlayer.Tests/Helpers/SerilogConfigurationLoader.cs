using Microsoft.Extensions.Configuration;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>Gemeinsame Ladelogik der echten appsettings-Dateien aus dem Testausgabeverzeichnis:
/// <c>appsettings.json</c> (verpflichtend), dann optional <c>appsettings.{environment}.json</c>.
/// Maschinenspezifische Umgebungsvariablen, User Secrets und appsettings.Local.json werden
/// bewusst nicht eingemischt.</summary>
internal static class SerilogConfigurationLoader
{
    /// <summary>Erzeugt einen ConfigurationBuilder mit den appsettings-JSON-Dateien aus
    /// <see cref="AppContext.BaseDirectory"/>. Aufrufer können weitere Quellen anhängen,
    /// bevor sie <c>Build()</c> aufrufen.</summary>
    /// <param name="environmentName">Name der optionalen Umgebungsdatei oder null für die Basis-Konfiguration.</param>
    /// <returns>Der vorbereitete ConfigurationBuilder.</returns>
    internal static IConfigurationBuilder CreateJsonConfigurationBuilder(string? environmentName)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

        if (!string.IsNullOrEmpty(environmentName))
        {
            builder.AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: false);
        }

        return builder;
    }

    /// <summary>Lädt die appsettings-JSON-Konfiguration für die Basis (<paramref name="environmentName"/> null)
    /// oder mit Überlagerung durch <c>appsettings.{environmentName}.json</c>.</summary>
    /// <param name="environmentName">Name der optionalen Umgebungsdatei oder null für die Basis-Konfiguration.</param>
    /// <returns>Die gebaute Konfiguration.</returns>
    internal static IConfiguration LoadJsonConfiguration(string? environmentName)
    {
        return CreateJsonConfigurationBuilder(environmentName).Build();
    }
}
