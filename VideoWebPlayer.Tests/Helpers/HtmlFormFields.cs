using System.Net;
using System.Text.RegularExpressions;
using Xunit;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>
/// Extrahiert versteckte Formularfelder aus gerendertem HTML für HTTP-Tests.
/// </summary>
internal static class HtmlFormFields
{
    /// <summary>
    /// Extrahiert alle versteckten Eingabefelder des übergebenen HTML-Fragments.
    /// </summary>
    /// <param name="html">Das HTML-Dokument oder HTML-Fragment, aus dem die Felder gelesen werden.</param>
    /// <returns>Die versteckten Felder, Schlüssel ist der decodierte Feldname und Wert der decodierte Feldwert.</returns>
    public static Dictionary<string, string?> ExtractHiddenFields(string html)
    {
        var fields = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (Match inputMatch in Regex.Matches(html, "<input\\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            var tag = inputMatch.Value;
            var type = GetAttribute(tag, "type");
            if (!string.Equals(type, "hidden", StringComparison.OrdinalIgnoreCase))
                continue;

            var name = GetAttribute(tag, "name");
            if (string.IsNullOrEmpty(name))
                continue;

            fields[WebUtility.HtmlDecode(name)] = WebUtility.HtmlDecode(GetAttribute(tag, "value") ?? string.Empty);
        }

        return fields;
    }

    /// <summary>
    /// Extrahiert die versteckten Eingabefelder eines Formulars mit der angegebenen Action.
    /// </summary>
    /// <param name="html">Das HTML-Dokument, in dem das Formular gesucht wird.</param>
    /// <param name="formAction">Der Wert des <c>action</c>-Attributs des gesuchten Formulars.</param>
    /// <returns>Die versteckten Felder des gefundenen Formulars.</returns>
    public static Dictionary<string, string?> ExtractHiddenFieldsFromForm(string html, string formAction)
    {
        var formMatch = Regex.Match(
            html,
            $"<form\\b[^>]*action=[\"']{Regex.Escape(formAction)}[\"'][^>]*>(?<body>.*?)</form>",
            RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
        Assert.True(formMatch.Success, $"Formular '{formAction}' wurde nicht gefunden.");
        return ExtractHiddenFields(formMatch.Groups["body"].Value);
    }

    private static string? GetAttribute(string tag, string attributeName)
    {
        var match = Regex.Match(
            tag,
            $"\\b{Regex.Escape(attributeName)}\\s*=\\s*(?:\"(?<value>[^\"]*)\"|'(?<value>[^']*)'|(?<value>[^\\s>]+))",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return match.Success ? match.Groups["value"].Value : null;
    }
}
