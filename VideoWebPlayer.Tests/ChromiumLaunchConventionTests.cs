using System.Text.RegularExpressions;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>Prevents repository browser starts from bypassing the protected launcher.</summary>
public sealed class ChromiumLaunchConventionTests
{
    /// <summary>Finds the checkout containing the executing tests.</summary>
    /// <returns>The checkout root, or throws when unavailable.</returns>
    internal static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "VideoPlayer.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("VideoPlayer.sln not found");
    }

    /// <summary>Checks executable sources, including newly added directories and shebang scripts.</summary>
    /// <param name="root">Root of the source tree to inspect.</param>
    /// <returns>Locations of unprotected launches.</returns>
    internal static List<string> Scan(string root)
    {
        var results = new List<string>();
        foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(root, file).Replace('\\', '/');
            // Build output, dependency trees and shipped third-party web libraries are not repository launch code.
            if (relative.Split('/').Any(s => s is ".git" or "bin" or "obj" or "node_modules") || relative.Contains("/wwwroot/lib/")) continue;
            if (relative == "VideoWebPlayer.Tests/Helpers/ChromiumTestLauncher.cs") continue;
            var ext = Path.GetExtension(file).ToLowerInvariant();
            if (!(new[] { ".cs", ".csx", ".ps1", ".sh", ".bash", ".cmd", ".bat", ".py", ".js", ".jsx", ".mjs", ".cjs", ".ts", ".tsx", ".yml", ".yaml", ".csproj", ".props", ".targets" }.Contains(ext) || Path.GetFileName(file) == "package.json" || ext == "")) continue;
            var source = File.ReadAllText(file);
            if (ext == "" && !source.StartsWith("#!")) continue;
            foreach (var line in FindStarts(source, ext)) results.Add($"{relative}:{line}");
        }
        return results;
    }

    /// <summary>Detects launch sinks conservatively; interpolated strings retain executable expressions.</summary>
    /// <param name="source">Source text to inspect.</param>
    /// <param name="extension">Source language extension.</param>
    /// <returns>One-based line numbers of launch sinks.</returns>
    internal static IEnumerable<int> FindStarts(string source, string extension)
    {
        if (extension is ".cs" or ".csx")
            source = Regex.Replace(source, "\\$+\"\"\"[\\s\\S]*?\"\"\"|(?:\\$@|@\\$)\"(?:\"\"|[^\"])*\"|\\$\"(?:\\\\.|[^\"\\\\])*\"|\"\"\"[\\s\\S]*?\"\"\"|@\"(?:\"\"|[^\"])*\"|\"(?:\\\\.|[^\"\\\\])*\"|//[^\\r\\n]*|/\\*[\\s\\S]*?\\*/", m => m.Value.StartsWith('$') || m.Value.StartsWith("@$") ? m.Value : Regex.Replace(m.Value, "[^\\r\\n]", " "));
        if (extension is ".cs" or ".csx")
            source = Regex.Replace(source, @"\bChromiumTestLauncher\s*\.\s*LaunchAsync\s*\(", m => Regex.Replace(m.Value, @"[^\r\n]", " "));
        var pattern = extension is ".cs" or ".csx"
            ? @"\.\s*(?:LaunchAsync|LaunchPersistentContextAsync)\s*\("
            : @"\.\s*(?:launch|launch_async|launchPersistentContext|launch_persistent_context|LaunchAsync|LaunchPersistentContextAsync)\s*\(|\[\s*['""`](?:launch|launch_persistent_context)['""`]\s*\]|getattr\s*\([^\r\n]*['""']launch";
        if (extension is not (".cs" or ".csx") && Regex.IsMatch(source, @"\b(?:chromium|playwright)\b", RegexOptions.IgnoreCase))
            pattern += @"|\[[^\r\n\]]+\]\s*\(|getattr\s*\(|\bplaywright(?:\.(?:ps1|cmd|bat|sh|py|js|mjs|cjs|exe))?['""`]?\s+(?:screenshot|pdf|open|codegen)\b";
        foreach (Match match in Regex.Matches(source, pattern))
            yield return 1 + source[..match.Index].Count(c => c == '\n');
    }

    /// <summary>Fails without launching a browser when any start bypasses the gateway.</summary>
    [Fact]
    public void ChromiumStarts_WhenTemporaryProfilesAreUsed_MustUseProtectedLauncher()
        => Assert.True(Scan(FindRoot()).Count == 0, string.Join("\n", Scan(FindRoot())));

    /// <summary>Aliases and multiline launch calls must remain visible.</summary>
    /// <param name="source">Unsafe source example.</param>
    /// <param name="extension">Source language.</param>
    [Theory]
    [InlineData("var t = p.Chromium; await t.LaunchAsync(new());", ".cs")]
    [InlineData("await p.Chromium\n .LaunchAsync(new());", ".cs")]
    [InlineData("t.LaunchPersistentContextAsync(path);", ".cs")]
    [InlineData("FakeChromiumTestLauncher.LaunchAsync(p)", ".cs")]
    [InlineData("var alias = p.Chromium; var text = $\"{await alias.LaunchAsync(new())}\";", ".cs")]
    [InlineData("b = p.chromium; b.launch()", ".py")]
    [InlineData("b.launch_persistent_context(path)", ".py")]
    [InlineData("b['launch']()", ".js")]
    [InlineData("const b = playwright.chromium; b.launchPersistentContext(path)", ".ts")]
    [InlineData("$b.LaunchAsync($opts)", ".ps1")]
    [InlineData("const b = playwright.chromium; b[method]()", ".js")]
    [InlineData("b = p.chromium; getattr(b, method)()", ".py")]
    [InlineData("playwright screenshot https://example.test out.png", ".sh")]
    [InlineData("pwsh ./bin/playwright.ps1 screenshot https://example.test out.png", ".ps1")]
    [InlineData("./playwright.ps1 open https://example.test", ".sh")]
    [InlineData("pwsh \"./path with spaces/playwright.ps1\" screenshot https://example.test out.png", ".ps1")]
    public void Guard_RejectsDirectAndAliasedLaunches(string source, string extension)
        => Assert.NotEmpty(FindStarts(source, extension));

    /// <summary>Comments, diagnostic strings and installation commands do not start browsers.</summary>
    /// <param name="source">Safe source example.</param>
    /// <param name="extension">Source language.</param>
    [Theory]
    [InlineData("// p.Chromium.LaunchAsync(new());\nvar text = \"b.LaunchAsync()\";", ".cs")]
    [InlineData("playwright.ps1 install chromium", ".ps1")]
    [InlineData("await ChromiumTestLauncher.LaunchAsync(p);", ".cs")]
    public void Guard_AllowsNonLaunchCode(string source, string extension)
        => Assert.Empty(FindStarts(source, extension));

    /// <summary>New sources are scanned and only the exact gateway path is exempt.</summary>
    [Fact]
    public void Guard_RejectsNewFilesAndAllowsOnlyCentralLauncher()
    {
        var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "new", "nested"));
            File.WriteAllText(Path.Combine(root, "new", "nested", "test.cs"), "t.LaunchAsync(new());");
            File.WriteAllText(Path.Combine(root, "new", "nested", "script"), "#!/usr/bin/python\nb.launch()");
            Directory.CreateDirectory(Path.Combine(root, "VideoWebPlayer.Tests", "Helpers"));
            File.WriteAllText(Path.Combine(root, "VideoWebPlayer.Tests", "Helpers", "ChromiumTestLauncher.cs"), "t.LaunchAsync(new());");
            File.WriteAllText(Path.Combine(root, "new", "ChromiumTestLauncher.cs"), "t.LaunchAsync(new());");
            Assert.Equal(3, Scan(root).Count);
        }
        finally { Directory.Delete(root, true); }
    }
}
