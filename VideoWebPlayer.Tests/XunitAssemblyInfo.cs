using Xunit;

// xunit.v3-Konsolenerfassung nur für stdout: Die Serilog-Konsolentests lesen die synchron
// geschriebene Ausgabe über ITestOutputHelper.Output. stderr wird nicht erfasst, damit
// best-effort-Cleanup-Diagnoseausgaben (TempDirectoryCleanup) unverändert auf der echten
// Fehlerausgabe bleiben. Es gibt bewusst kein eigenes Console.SetOut und keine
// Parallelitätskonfiguration.
[assembly: CaptureConsole(CaptureError = false)]
