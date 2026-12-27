using VideoWebPlayer.Tests.Helpers;
using Xunit;

namespace VideoWebPlayer.Tests.Infrastructure.Testing;

public sealed class SynchronizedEventBufferTests
{
    [Fact]
    public async Task Capture_ResponseArrivesDuringAssertion_DoesNotEnumerateMutableCollection()
    {
        var responses = new SynchronizedEventBuffer<(string Url, int Status)>();
        responses.Add(("standby_first.ts", 200));
        responses.Add(("standby_second.ts", 200));
        var snapshot = responses.Snapshot();
        using var assertionStarted = new ManualResetEventSlim();
        using var mutationFinished = new ManualResetEventSlim();
        var writer = Task.Run(() =>
        {
            Assert.True(assertionStarted.Wait(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));
            responses.Add(("standby_late.ts", 404));
            mutationFinished.Set();
        }, TestContext.Current.CancellationToken);
        try
        {
            Assert.DoesNotContain(snapshot, response =>
            {
                assertionStarted.Set();
                Assert.True(mutationFinished.Wait(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));
                return response.Status == 404;
            });
        }
        finally
        {
            assertionStarted.Set();
            await writer;
        }
        Assert.Contains(responses.Snapshot(), r => r.Status == 404);
    }

    [Fact]
    public async Task Capture_InterleavedResponses_PreservesUrlStatusPairs()
    {
        var responses = new SynchronizedEventBuffer<(string Url, int Status)>();
        responses.Add(("standby_before.ts", 404));
        await Task.WhenAll(Enumerable.Range(0, 1000).Select(i => Task.Run(
            () => responses.Capture(() => ($"standby_{i}.ts", i % 2 == 0 ? 200 : 404)), TestContext.Current.CancellationToken)));
        responses.Add(("standby_after.ts", 404));
        var snapshot = responses.Snapshot();
        Assert.Equal(1002, snapshot.Count);
        Assert.All(snapshot.Where(r => r.Url != "standby_before.ts" && r.Url != "standby_after.ts"), r =>
            Assert.Equal(int.Parse(r.Url[8..^3]) % 2 == 0 ? 200 : 404, r.Status));
        Assert.Equal(404, snapshot[0].Status);
        Assert.Equal(404, snapshot[^1].Status);
    }

    [Fact]
    public async Task Snapshot_ConcurrentWriter_ReturnsStableIndependentCopy()
    {
        var responses = new SynchronizedEventBuffer<int>();
        var writer = Task.Run(() => { for (var i = 0; i < 10_000; i++) responses.Add(i); }, TestContext.Current.CancellationToken);
        for (var i = 0; i < 100; i++)
        {
            var snapshot = responses.Snapshot();
            Assert.Equal(Enumerable.Range(0, snapshot.Count), snapshot);
            await Task.Yield();
            Assert.Equal(Enumerable.Range(0, snapshot.Count), snapshot);
        }
        await writer;
        Assert.Equal(10_000, responses.Snapshot().Count);
    }

    [Fact]
    public async Task Complete_AdmittedCallbackStillRunning_IncludesResponse()
    {
        var responses = new SynchronizedEventBuffer<int>();
        var admitted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var release = new ManualResetEventSlim();
        var writer = Task.Run(() => responses.Capture(() =>
        {
            admitted.SetResult();
            Assert.True(release.Wait(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));
            return 404;
        }), TestContext.Current.CancellationToken);
        await admitted.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        var detached = false;
        var completion = responses.CompleteAsync(() => detached = true);
        try
        {
            Assert.True(detached);
            Assert.False(completion.IsCompleted);
            responses.Add(200);
        }
        finally { release.Set(); }
        await Task.WhenAll(writer, completion);
        Assert.Equal([404], responses.Snapshot());
    }

    [Theory]
    [InlineData("assertion")]
    [InlineData("timeout")]
    [InlineData("cancellation")]
    public async Task Observe_AssertionThrowsOrCancels_DetachesHandler(string failure)
    {
        var responses = new SynchronizedEventBuffer<int>();
        Action<int>? source = null;
        void OnResponse(int status) => responses.Add(status);
        source += OnResponse;
        var error = await Record.ExceptionAsync(async () =>
        {
            try
            {
                source?.Invoke(404);
                if (failure == "assertion") Assert.Fail("original assertion");
                if (failure == "timeout") throw new TimeoutException("original timeout");
                throw new OperationCanceledException("original cancellation");
            }
            finally { await responses.CompleteAsync(() => source -= OnResponse); }
        });
        Assert.NotNull(error);
        Assert.Contains("original", error.Message);
        Assert.Null(source);
        source?.Invoke(500);
        responses.Add(500);
        Assert.Equal([404], responses.Snapshot());
    }
}
