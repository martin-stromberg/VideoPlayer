using System.Text.RegularExpressions;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>
/// Convention guard for Issue #389: no path-absolute application URLs in the client library, the Razor
/// components or the shipped JavaScript/HTML/CSS. A URL starting with <c>/</c> resolves against the
/// origin and drops the PathBase prefix carried by <c>&lt;base href&gt;</c> and
/// <see cref="HttpClient.BaseAddress"/> when the application runs under a reverse-proxy sub-path
/// (e.g. <c>http://server/videoplayer/</c>) — endpoints and referenced resources must stay relative
/// (<c>api/...</c>, <c>admin/...</c>).
/// </summary>
/// <remarks>
/// The scan is deliberately literal: it catches quoted URL strings, CSS <c>url()</c> and
/// <c>@import</c>, URL-bearing attributes (<c>src</c>/<c>srcset</c>/<c>href</c>/<c>action</c>/
/// <c>poster</c>/<c>data</c>), JS property assignments (<c>el.src = '...'</c>, <c>el.href = '...'</c>)
/// and <c>NavigateTo</c>/<c>fetch</c>/<c>location.*</c>/<c>open</c> calls — in <c>.razor</c> files
/// the markup attributes and the inline <c>&lt;script&gt;</c> JavaScript alike — and it skips build
/// output (<c>bin</c>/<c>obj</c> directories) as well as the third-party vendor files in
/// <see cref="ExcludedFiles"/>.
/// <para>
/// Documented blind spots, covered by the URI-resolution tests and code review instead of this
/// scan: a path-absolute URL that reaches its sink through a variable (<c>videoEl.src =
/// streamUrl</c>, <c>fetch(url)</c>) or a dynamic template join (<c>${prefix}/...</c>, interpolated
/// strings) cannot be told apart from legitimate variable joins textually; the same applies to a
/// slash literal assembled across string concatenation and to URL-typed parameters that receive a
/// path-absolute value at a call site the scan does not see.
/// </para>
/// </remarks>
public sealed class PathBaseUrlConventionTests
{
    /// <summary>Quoted <c>/api/</c> strings handed to the HTTP helpers of the client library.</summary>
    /// <returns>Matches a path-absolute <c>/api/</c> URL literal.</returns>
    private static readonly Regex ClientPattern = new(
        @"[""']/api/",
        RegexOptions.Compiled);

    /// <summary>
    /// Quoted <c>/api/</c> URLs, CSS <c>url(/...</c>, URL-bearing attributes, <c>NavigateTo</c> calls
    /// and the JavaScript URL sinks (<c>fetch</c>, <c>location.*</c>, <c>window.open</c>,
    /// <c>.src</c>/<c>.href</c> assignments) resolving against the origin — the same set in markup and
    /// in inline <c>&lt;script&gt;</c> blocks.
    /// </summary>
    /// <returns>Matches a path-absolute application URL in Razor markup, inline C# or inline JavaScript.</returns>
    private static readonly Regex RazorPattern = new(
        @"[""']/api/|url\(\s*['""]?/|(?:src|srcset|href|action|poster|data)\s*=\s*['""]/|NavigateTo\(\s*\$?['""]/|fetch\(\s*['""`]/|location\.(?:assign|replace)\s*\(\s*['""`]/|location(?:\.href|\.pathname)?\s*=\s*['""`]/|window\.open\s*\(\s*['""`]/|\.(?:src|href)\s*=\s*['""`]/",
        RegexOptions.Compiled);

    /// <summary>
    /// Quoted <c>/api/</c>/<c>/admin/</c> URLs, URL-bearing attributes, CSS <c>url(/...</c> (inline styles
    /// in <c>*.html</c>) and <c>fetch</c>/<c>location.*</c>/<c>window.open</c>/XHR-<c>open</c> calls as well
    /// as <c>.src</c>/<c>.href</c> property assignments with a leading slash.
    /// </summary>
    /// <returns>Matches a path-absolute application URL in a JavaScript or HTML asset.</returns>
    private static readonly Regex WebAssetPattern = new(
        @"[""'`]/api/|[""'`]/admin/|(?:src|srcset|href|action|poster|data)\s*=\s*['""]/|url\(\s*['""]?/|fetch\(\s*['""`]/|location\.(?:assign|replace)\s*\(\s*['""`]/|location(?:\.href|\.pathname)?\s*=\s*['""`]/|window\.open\s*\(\s*['""`]/|\.open\s*\(\s*['""][A-Za-z]+['""]\s*,\s*['""`]/|\.(?:src|href)\s*=\s*['""`]/",
        RegexOptions.Compiled);

    /// <summary>CSS <c>url(/...</c> (quoted or unquoted) and <c>@import '/...</c> resolving against the origin.</summary>
    /// <returns>Matches a path-absolute URL in a stylesheet.</returns>
    private static readonly Regex CssPattern = new(
        @"url\(\s*['""]?/|@import\s*['""]/",
        RegexOptions.Compiled);

    /// <summary>Files excluded from the scan (third-party vendor files, not application URL building).</summary>
    /// <returns>The excluded file names.</returns>
    private static readonly HashSet<string> ExcludedFiles = new(StringComparer.OrdinalIgnoreCase)
    {
        "hls.min.js",
        "bootstrap.min.css"
    };

    /// <summary>Every scanned area stays free of path-absolute application URLs.</summary>
    [Fact]
    public void NoPathAbsoluteAppUrls_InClientUiAndJs()
    {
        var root = FindRepositoryRoot();
        var violations = new List<string>();

        ScanFiles(violations, Path.Combine(root, "VideoWebPlayer.Client"), "*.cs", ClientPattern);
        ScanFiles(violations, Path.Combine(root, "VideoWebPlayer", "Components"), "*.razor", RazorPattern);
        ScanFiles(violations, Path.Combine(root, "VideoWebPlayer", "Components"), "*.razor.css", CssPattern);
        ScanFiles(violations, Path.Combine(root, "VideoWebPlayer", "wwwroot"), "*.js", WebAssetPattern);
        ScanFiles(violations, Path.Combine(root, "VideoWebPlayer", "wwwroot"), "*.html", WebAssetPattern);
        ScanFiles(violations, Path.Combine(root, "VideoWebPlayer", "wwwroot"), "*.css", CssPattern);

        Assert.True(violations.Count == 0,
            "Pfad-absolute Anwendungs-URLs gefunden (sie verlieren die PathBase unter einem Reverse-Proxy-Unterpfad):\n" +
            string.Join("\n", violations));
    }

    private static void ScanFiles(List<string> violations, string directory, string pattern, Regex regex)
    {
        foreach (var file in Directory.EnumerateFiles(directory, pattern, SearchOption.AllDirectories))
        {
            if (ExcludedFiles.Contains(Path.GetFileName(file)))
                continue;

            var relativePath = Path.GetRelativePath(directory, file);
            if (relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Any(static segment => segment is "bin" or "obj"))
                continue;

            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                if (regex.IsMatch(lines[i]))
                    violations.Add($"{relativePath}:{i + 1}: {lines[i].Trim()}");
            }
        }
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "VideoPlayer.sln")))
            directory = directory.Parent;

        return directory?.FullName ?? throw new InvalidOperationException("Repository root (VideoPlayer.sln) not found.");
    }
}
