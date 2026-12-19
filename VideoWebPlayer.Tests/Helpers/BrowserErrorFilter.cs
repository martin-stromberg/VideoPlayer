namespace VideoWebPlayer.Tests.Helpers;

internal static class BrowserErrorFilter
{
    private const string PageErrorPrefix = "[page-error]";
    private const string ResponsePrefix = "[response] ";
    private const string HotReloadSettingsPath = "/_framework/dotnet-browser-tools/hot-reload-settings.json";

    public static IReadOnlyList<string> SevereErrors(IEnumerable<string> consoleMessages)
        => consoleMessages.Where(IsSevereError).ToList();

    private static bool IsSevereError(string message)
    {
        if (message.StartsWith(PageErrorPrefix, StringComparison.Ordinal))
            return true;

        return IsClientOrServerErrorResponse(message) && !IsHotReloadSettingsProbe(message);
    }

    private static bool IsClientOrServerErrorResponse(string message)
    {
        if (!message.StartsWith(ResponsePrefix, StringComparison.Ordinal))
            return false;

        var statusEnd = message.IndexOf(' ', ResponsePrefix.Length);
        if (statusEnd != ResponsePrefix.Length + 3)
            return false;

        return int.TryParse(message.AsSpan(ResponsePrefix.Length, 3), out var status) &&
               status is >= 400 and <= 599;
    }

    private static bool IsHotReloadSettingsProbe(string message)
    {
        const string probePrefix = ResponsePrefix + "404 ";
        if (!message.StartsWith(probePrefix, StringComparison.Ordinal))
            return false;

        return Uri.TryCreate(message[probePrefix.Length..], UriKind.Absolute, out var url) &&
               (url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps) &&
               string.Equals(url.AbsolutePath, HotReloadSettingsPath, StringComparison.Ordinal) &&
               url.Query.Length == 0 &&
               url.Fragment.Length == 0;
    }
}
