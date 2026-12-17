using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using VideoWebPlayer.Tests.Helpers;
using VideoWebPlayer.Tests.Infrastructure.Testing;
using Xunit;

namespace VideoWebPlayer.Tests;

/// <summary>End-to-End-Nachweis der produktiven Logging-Pipeline: Die echte Anwendung wird als
/// Kindprozess mit leer neu aufgebauter Whitelist-Umgebung gestartet; stdout/stderr und die
/// erzeugte tagesbasierte Logdatei werden prozesslokal geprüft.</summary>
public sealed class SerilogProcessTests
{
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(45);
    private static readonly Regex DatedFileNamePattern = new(@"^web-\d{8}\.log$", RegexOptions.Compiled);
    private static readonly Regex ListeningPortPattern = new(@"Now listening on: http://127\.0\.0\.1:(?<port>\d{1,5})(?!\d)", RegexOptions.Compiled);

    [OsInterfaceFact]
    public async Task Application_WritesStartupLogs_ToConsoleAndFile()
    {
        // Der Basispfad wird vorab physikalisch kanonisiert (Symlink-Komponenten aufgelöst),
        // damit auf Unix/macOS (z. B. /var -> /private/var oder symlinked TMPDIR) der vom
        // Kindprozess gemeldete physische Content-Root exakt dem verwendeten Arbeitsverzeichnis
        // entspricht. Das prozessweite Environment.CurrentDirectory bleibt unverändert.
        var tempRoot = Path.Combine(CanonicalizeDirectoryPath(Path.GetTempPath()), $"vwp-serilog-process-{Guid.NewGuid():N}");
        await using var application = new IsolatedApplicationProcess(tempRoot);

        application.Start();

        var startup = await application.WaitForStartupAsync();
        AssertConsoleStartupOutput(startup, application.ExpectedContentRoot);

        var logFile = await application.WaitForNonEmptyLogFileAsync();
        AssertLogFileContainsStartupEntry(logFile, startup.Diagnostics);
    }

    private static void AssertConsoleStartupOutput(StartupCapture startup, string expectedContentRoot)
    {
        var stdout = startup.Stdout;
        var stderr = startup.Stderr;
        var diagnostics = startup.Diagnostics;

        Assert.True(startup.StartupMarkersPresent,
            "Die Startmarker wurden nicht innerhalb der Frist auf stdout gefunden." + diagnostics);

        var listeningPortMatch = ListeningPortPattern.Match(stdout);
        Assert.True(listeningPortMatch.Success,
            "Es wurde kein 'Now listening on: http://127.0.0.1:'-Eintrag mit numerischer Portzahl auf stdout gefunden." + diagnostics);
        var listeningPort = int.Parse(listeningPortMatch.Groups["port"].Value);
        Assert.True(listeningPort is >= 1 and <= 65535,
            $"Der extrahierte Port {listeningPort} liegt außerhalb des gültigen Bereichs 1-65535." + diagnostics);

        Assert.True(stdout.Contains("Application started.", StringComparison.Ordinal),
            "Der Eintrag 'Application started.' wurde auf stdout nicht gefunden." + diagnostics);
        Assert.True(stdout.Contains("Hosting environment: Testing", StringComparison.Ordinal),
            "Der Eintrag 'Hosting environment: Testing' wurde auf stdout nicht gefunden." + diagnostics);
        Assert.True(ContentRootPresent(stdout, expectedContentRoot),
            $"Der Content-Root '{expectedContentRoot}' wurde auf stdout nicht gefunden." + diagnostics);
        Assert.False(stdout.Contains("Unhandled exception", StringComparison.Ordinal),
            "stdout enthält unerwartet den Marker 'Unhandled exception'." + diagnostics);
        Assert.False(stderr.Contains("Unhandled exception", StringComparison.Ordinal),
            "stderr enthält unerwartet den Marker 'Unhandled exception'." + diagnostics);
    }

    private static void AssertLogFileContainsStartupEntry(string? logFile, string diagnostics)
    {
        Assert.True(logFile is not null, "Es wurde keine web-yyyyMMdd.log-Datei im temporären Logs-Verzeichnis gefunden." + diagnostics);
        Assert.True(new FileInfo(logFile!).Length > 0, $"Die Logdatei '{logFile}' ist leer." + diagnostics);
        string logContent;
        using (var stream = new FileStream(logFile!, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (var reader = new StreamReader(stream))
        {
            logContent = reader.ReadToEnd();
        }
        Assert.True(logContent.Contains("Application started", StringComparison.Ordinal)
            || logContent.Contains("Now listening on", StringComparison.Ordinal)
            || logContent.Contains("Hosting environment", StringComparison.Ordinal),
            "Die Logdatei enthält keinen Start-/Hosting-Eintrag." + diagnostics);
    }

    private sealed record StartupCapture(bool StartupMarkersPresent, string Stdout, string Stderr, string Diagnostics);

    /// <summary>Kleiner prozessbezogener Testwrapper für Aufbau, stdout/stderr-Erfassung,
    /// deadlinegebundene Wartelogik und best-effort-Cleanup des Kindprozesses.</summary>
    private sealed class IsolatedApplicationProcess : IAsyncDisposable
    {
        private readonly string tempRoot;
        private readonly StringBuilder stdoutBuffer = new();
        private readonly StringBuilder stderrBuffer = new();
        private readonly object bufferLock = new();
        private Process? process;
        private Task? stdoutReader;
        private Task? stderrReader;
        private DateTime startupDeadline;

        public IsolatedApplicationProcess(string tempRoot)
        {
            this.tempRoot = tempRoot;
        }

        public string ExpectedContentRoot { get; private set; } = string.Empty;

        public void Start()
        {
            Directory.CreateDirectory(tempRoot);
            Directory.CreateDirectory(Path.Combine(tempRoot, "Data"));
            Directory.CreateDirectory(Path.Combine(tempRoot, "home"));
            Directory.CreateDirectory(Path.Combine(tempRoot, "tmp"));

            foreach (var fileName in new[] { "appsettings.json", "appsettings.Testing.json" })
            {
                File.Copy(Path.Combine(AppContext.BaseDirectory, fileName), Path.Combine(tempRoot, fileName));
            }

            var applicationDll = Path.Combine(AppContext.BaseDirectory, "VideoWebPlayer.dll");
            Assert.True(File.Exists(applicationDll), $"Die Anwendungsdatei '{applicationDll}' fehlt im Testausgabeverzeichnis.");

            var databasePath = Path.Combine(tempRoot, "Data", "WebVideoPlayer.db");
            var startInfo = CreateWhitelistedStartInfo(applicationDll, tempRoot, databasePath);

            process = new Process { StartInfo = startInfo };
            Assert.True(process.Start(), "Der Kindprozess konnte nicht gestartet werden.");

            stdoutReader = ReadLinesAsync(process.StandardOutput, stdoutBuffer, bufferLock);
            stderrReader = ReadLinesAsync(process.StandardError, stderrBuffer, bufferLock);

            startupDeadline = DateTime.UtcNow + StartupTimeout;
            ExpectedContentRoot = Path.GetFullPath(tempRoot).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        public async Task<StartupCapture> WaitForStartupAsync()
        {
            EnsureStarted();

            while (DateTime.UtcNow < startupDeadline && !StartupMarkersPresent(stdoutBuffer, bufferLock))
            {
                await Task.Delay(200);
            }

            var stdout = Snapshot(stdoutBuffer, bufferLock);
            var stderr = Snapshot(stderrBuffer, bufferLock);
            var diagnostics = $"\n--- stdout (Ende) ---\n{Tail(stdout)}\n--- stderr (Ende) ---\n{Tail(stderr)}";

            return new StartupCapture(StartupMarkersPresent(stdoutBuffer, bufferLock), stdout, stderr, diagnostics);
        }

        public async Task<string?> WaitForNonEmptyLogFileAsync()
        {
            EnsureStarted();

            string? logFile = null;
            while (DateTime.UtcNow < startupDeadline)
            {
                logFile = FindLogFile(tempRoot);
                if (logFile is not null && new FileInfo(logFile).Length > 0)
                {
                    break;
                }

                await Task.Delay(200);
            }

            return logFile;
        }

        public async ValueTask DisposeAsync()
        {
            if (process is not null)
            {
                try
                {
                    if (!process.HasExited)
                    {
                        process.Kill(entireProcessTree: true);
                    }

                    await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));
                }
                catch (Exception error)
                {
                    Console.Error.WriteLine($"SerilogProcessTests: best-effort-Prozessaufräumen: {error.Message}");
                }
                finally
                {
                    process.Dispose();
                }
            }

            if (stdoutReader is not null || stderrReader is not null)
            {
                try
                {
                    var readers = new[] { stdoutReader ?? Task.CompletedTask, stderrReader ?? Task.CompletedTask };
                    await Task.WhenAll(readers).WaitAsync(TimeSpan.FromSeconds(5));
                }
                catch (Exception error)
                {
                    Console.Error.WriteLine($"SerilogProcessTests: best-effort-Leseraufräumen: {error.Message}");
                }
            }

            TempDirectoryCleanup.DeleteBestEffort(tempRoot);
        }

        private void EnsureStarted()
        {
            if (process is null)
            {
                throw new InvalidOperationException("Der isolierte Anwendungsprozess wurde noch nicht gestartet.");
            }
        }
    }

    private static ProcessStartInfo CreateWhitelistedStartInfo(string applicationDll, string tempRoot, string databasePath)
    {
        var startInfo = CreateBaseStartInfo(applicationDll, tempRoot);
        var runtimeEnvironment = CaptureRuntimeEnvironmentValues();
        ApplyRuntimeBaseEnvironment(startInfo, tempRoot, runtimeEnvironment);
        ApplyTestConfigurationValues(startInfo, databasePath);
        return startInfo;
    }

    /// <summary>Erstellt die Basis-<see cref="ProcessStartInfo"/> für den dotnet-Aufruf der
    /// Anwendungsdatei mit Arbeitsverzeichnis und umgeleiteten Standardausgaben.</summary>
    /// <param name="applicationDll">Pfad zur VideoWebPlayer.dll.</param>
    /// <param name="tempRoot">Arbeitsverzeichnis des Kindprozesses.</param>
    /// <returns>Die vorbereitete ProcessStartInfo.</returns>
    private static ProcessStartInfo CreateBaseStartInfo(string applicationDll, string tempRoot)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = tempRoot,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add(applicationDll);
        return startInfo;
    }

    /// <summary>Vor dem Leeren der Umgebung gemerkte Laufzeitwerte: ausgewählter PATH-Schlüssel
    /// und -Wert sowie der SystemRoot-Wert (nur unter Windows verwendet).</summary>
    /// <param name="PathKey">Zu verwendender PATH-Umgebungsname.</param>
    /// <param name="PathValue">Gemerkter PATH-Wert des Testprozesses.</param>
    /// <param name="SystemRootValue">Gemerkter SystemRoot-Wert des Testprozesses.</param>
    private sealed record RuntimeEnvironmentValues(string PathKey, string? PathValue, string? SystemRootValue);

    /// <summary>Erfasst die PATH- und SystemRoot-Werte des Testprozesses, bevor die
    /// Kindprozess-Umgebung geleert wird. Unter Windows wird die vorhandene PATH-Schreibweise
    /// beibehalten, weil Umgebungsnamen dort case-insensitiv sind; unter Linux/macOS wird der
    /// Wert immer als kanonisches "PATH" gesetzt. Dort ist der exakte Name "PATH" maßgeblich:
    /// Koexistieren mehrere Schreibweisen ("PATH", "Path", "path"), wird deterministisch der
    /// exakte "PATH" bevorzugt; nur ohne exakten "PATH" dient eine andere Schreibweise
    /// (ordinal sortiert, unabhängig von der Enumerationsreihenfolge) als Wertquelle.</summary>
    /// <returns>Die gemerkten Laufzeitwerte.</returns>
    private static RuntimeEnvironmentValues CaptureRuntimeEnvironmentValues()
    {
        var pathNames = new List<string>();
        string? systemRootValue = null;
        foreach (var key in Environment.GetEnvironmentVariables().Keys)
        {
            var name = key.ToString()!;
            if (string.Equals(name, "PATH", StringComparison.OrdinalIgnoreCase))
            {
                pathNames.Add(name);
            }
            else if (string.Equals(name, "SystemRoot", StringComparison.OrdinalIgnoreCase))
            {
                systemRootValue = Environment.GetEnvironmentVariable(name);
            }
        }

        pathNames.Sort(StringComparer.Ordinal);
        var selectedPathName = pathNames.Contains("PATH", StringComparer.Ordinal)
            ? "PATH"
            : pathNames.Count > 0 ? pathNames[0] : null;
        var pathValue = selectedPathName is null ? null : Environment.GetEnvironmentVariable(selectedPathName);
        var pathKey = OperatingSystem.IsWindows() && selectedPathName is not null ? selectedPathName : "PATH";

        return new RuntimeEnvironmentValues(pathKey, pathValue, systemRootValue);
    }

    /// <summary>Setzt die Whitelist-Basisumgebung des Kindprozesses: Die Umgebung wird vollständig
    /// geleert, dann PATH (Auflösung von 'dotnet'), unter Windows SystemRoot/USERPROFILE/TEMP/TMP
    /// beziehungsweise unter Linux/macOS HOME/TMPDIR auf die isolierten Verzeichnisse gesetzt.</summary>
    /// <param name="startInfo">Startinformationen des Kindprozesses, deren Umgebung angepasst wird.</param>
    /// <param name="tempRoot">Isoliertes Wurzelverzeichnis dieses Laufs.</param>
    /// <param name="runtimeEnvironment">Zuvor gemerkte Laufzeitwerte.</param>
    private static void ApplyRuntimeBaseEnvironment(ProcessStartInfo startInfo, string tempRoot, RuntimeEnvironmentValues runtimeEnvironment)
    {
        startInfo.Environment.Clear();

        Assert.False(string.IsNullOrEmpty(runtimeEnvironment.PathValue), "PATH ist im Testprozess nicht gesetzt; 'dotnet' kann sonst nicht aufgelöst werden.");
        startInfo.Environment[runtimeEnvironment.PathKey] = runtimeEnvironment.PathValue;

        if (OperatingSystem.IsWindows())
        {
            startInfo.Environment["SystemRoot"] = !string.IsNullOrEmpty(runtimeEnvironment.SystemRootValue)
                ? runtimeEnvironment.SystemRootValue
                : Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            startInfo.Environment["USERPROFILE"] = Path.Combine(tempRoot, "home");
            startInfo.Environment["TEMP"] = Path.Combine(tempRoot, "tmp");
            startInfo.Environment["TMP"] = Path.Combine(tempRoot, "tmp");
        }
        else
        {
            startInfo.Environment["HOME"] = Path.Combine(tempRoot, "home");
            startInfo.Environment["TMPDIR"] = Path.Combine(tempRoot, "tmp");
        }
    }

    /// <summary>Setzt die test-spezifischen Konfigurationswerte des Kindprozesses: Testing-Umgebung,
    /// Mindestlevel, Datenbankverbindung in das temporäre Verzeichnis, zufälliger JWT-Schlüssel
    /// samt Tokens sowie deaktivierte mDNS-/AutoUpdate-Funktionen.</summary>
    /// <param name="startInfo">Startinformationen des Kindprozesses, deren Umgebung angepasst wird.</param>
    /// <param name="databasePath">Pfad der SQLite-Datenbankdatei im temporären Verzeichnis.</param>
    private static void ApplyTestConfigurationValues(ProcessStartInfo startInfo, string databasePath)
    {
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Testing";
        startInfo.Environment["DOTNET_ENVIRONMENT"] = "Testing";
        startInfo.Environment["Serilog__MinimumLevel__Default"] = "Information";
        startInfo.Environment["Logging__LogLevel__Default"] = "Information";
        startInfo.Environment["ConnectionStrings__DefaultConnection"] = $"Data Source={databasePath}";
        startInfo.Environment["Jwt__Key"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        startInfo.Environment["Jwt__Issuer"] = "VideoWebPlayer.Tests";
        startInfo.Environment["Jwt__ApiToken"] = "test-legacy-api-token";
        startInfo.Environment["Jwt__ApiToken__Web"] = "test-web-api-token";
        startInfo.Environment["Jwt__ApiToken__Maui"] = "test-maui-api-token";
        startInfo.Environment["Mdns__Enabled"] = "false";
        startInfo.Environment["AutoUpdate__Enabled"] = "false";
        startInfo.Environment["AutoUpdate__EnableAutomaticDownload"] = "false";
        startInfo.Environment["AutoUpdate__EnableAutomaticInstallation"] = "false";
        startInfo.Environment["AutoUpdate__HostedServicesEnabled"] = "false";
    }

    private static async Task ReadLinesAsync(StreamReader reader, StringBuilder buffer, object bufferLock)
    {
        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            lock (bufferLock)
            {
                buffer.AppendLine(line);
            }
        }
    }

    private static bool StartupMarkersPresent(StringBuilder buffer, object bufferLock)
    {
        string snapshot;
        lock (bufferLock)
        {
            snapshot = buffer.ToString();
        }

        return snapshot.Contains("Now listening on: http://127.0.0.1:", StringComparison.Ordinal)
            && snapshot.Contains("Application started.", StringComparison.Ordinal)
            && snapshot.Contains("Hosting environment: Testing", StringComparison.Ordinal)
            && snapshot.Contains("Content root path:", StringComparison.Ordinal);
    }

    private static bool ContentRootPresent(string stdout, string expectedContentRoot)
    {
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        foreach (var line in stdout.Split('\n'))
        {
            var markerIndex = line.IndexOf("Content root path:", comparison);
            if (markerIndex < 0)
            {
                continue;
            }

            var actual = line[(markerIndex + "Content root path:".Length)..].Trim().TrimEnd('\r');
            var normalizedActual = Path.GetFullPath(actual).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (string.Equals(normalizedActual, expectedContentRoot, comparison))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Löst Symlink-Komponenten eines Verzeichnispfads komponentenweise mit den
    /// DirectoryInfo/ResolveLinkTarget-APIs auf und liefert den physischen Pfad. Komponenten,
    /// die keine Links sind oder nicht aufgelöst werden können, bleiben unverändert; auf
    /// Systemen ohne Symlinks im Basispfad (übliches Windows-Verhalten) ist das Ergebnis
    /// identisch zum normalisierten Eingabepfad.</summary>
    /// <param name="path">Zu kanonisierender Verzeichnispfad.</param>
    /// <returns>Der physische Pfad ohne abschließende Trennzeichen.</returns>
    private static string CanonicalizeDirectoryPath(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var root = Path.GetPathRoot(fullPath);
        if (string.IsNullOrEmpty(root))
        {
            return TrimTrailingSeparatorsPreservingRoot(fullPath);
        }

        var current = root;
        foreach (var component in fullPath[root.Length..].Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = Path.Combine(current, component);
            try
            {
                var resolved = new DirectoryInfo(candidate).ResolveLinkTarget(returnFinalTarget: true);
                if (resolved is not null)
                {
                    var targetPath = resolved.FullName;
                    if (!Path.IsPathRooted(targetPath))
                    {
                        targetPath = Path.GetFullPath(Path.Combine(current, targetPath));
                    }

                    candidate = targetPath;
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                // Nicht auflösbare Komponenten bleiben lexikalisch bestehen.
            }

            current = candidate;
        }

        return TrimTrailingSeparatorsPreservingRoot(current);
    }

    /// <summary>Entfernt abschließende Verzeichnistrennzeichen, lässt aber Dateisystemwurzeln
    /// unverändert: "/" bleibt "/", "C:\" bleibt "C:\" (statt leer beziehungsweise "C:").
    /// Nicht-Wurzelpfade werden weiterhin ohne trailing separator vergleichbar gemacht.</summary>
    /// <param name="path">Zu bereinigender Pfad.</param>
    /// <returns>Der Pfad ohne abschließende Trennzeichen beziehungsweise unveränderte Wurzel.</returns>
    private static string TrimTrailingSeparatorsPreservingRoot(string path)
    {
        var trimmed = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var root = Path.GetPathRoot(path);
        if (!string.IsNullOrEmpty(root) && trimmed.Length < root.Length)
        {
            return root;
        }

        if (trimmed.Length == 0)
        {
            return path.Length > 0 ? path[..1] : path;
        }

        return trimmed;
    }

    private static string? FindLogFile(string tempRoot)
    {
        var logsDirectory = Path.Combine(tempRoot, "Logs");
        if (!Directory.Exists(logsDirectory))
        {
            return null;
        }

        return Directory.GetFiles(logsDirectory, "web-*.log")
            .FirstOrDefault(file => DatedFileNamePattern.IsMatch(Path.GetFileName(file)));
    }

    private static string Snapshot(StringBuilder buffer, object bufferLock)
    {
        lock (bufferLock)
        {
            return buffer.ToString();
        }
    }

    private static string Tail(string content)
    {
        const int maxLength = 2000;
        return content.Length <= maxLength ? content : content[^maxLength..];
    }
}
