using Microsoft.Extensions.FileProviders.Physical;
using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests.Extensions;

public sealed class PhysicalFilesWatcherTests : IDisposable
{
    private readonly string testRoot = Path.Combine(Path.GetTempPath(), $"vwp-file-watcher-{Guid.NewGuid():N}");

    [Fact]
    public void Constructor_UnrelatedWatcherPath_ThrowsArgumentException()
    {
        var root = Path.Combine(testRoot, "root");
        var unrelated = Path.Combine(testRoot, "unrelated");
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(unrelated);
        using var fileSystemWatcher = new FileSystemWatcher(unrelated);

        Assert.Throws<ArgumentException>(() => new PhysicalFilesWatcher(
            root,
            fileSystemWatcher,
            pollForChanges: false));
    }

    [Fact]
    public void Constructor_MissingRootWithEmptyWatcherPath_IsAccepted()
    {
        var missingRoot = Path.Combine(testRoot, "not-created-yet");
        using var fileSystemWatcher = new FileSystemWatcher();

        using var watcher = new PhysicalFilesWatcher(
            missingRoot,
            fileSystemWatcher,
            pollForChanges: false);

        Assert.False(Directory.Exists(missingRoot));
    }

    public void Dispose()
    {
        if (Directory.Exists(testRoot))
        {
            TempDirectoryCleanup.DeleteBestEffort(testRoot);
        }
    }
}
