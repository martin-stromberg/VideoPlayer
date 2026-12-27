namespace VideoWebPlayer.Tests.Helpers;

internal sealed class SynchronizedEventBuffer<T>
{
    private readonly object _gate = new();
    private readonly List<T> _items = [];
    private readonly TaskCompletionSource _drained = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private bool _closed;
    private int _inFlight;

    public void Add(T item) => Capture(() => item);

    public void Capture(Func<T> read)
    {
        lock (_gate)
        {
            if (_closed) return;
            _inFlight++;
        }
        try
        {
            var item = read();
            lock (_gate) _items.Add(item);
        }
        finally
        {
            lock (_gate)
            {
                _inFlight--;
                if (_closed && _inFlight == 0) _drained.TrySetResult();
            }
        }
    }

    public IReadOnlyList<T> Snapshot()
    {
        lock (_gate) return _items.ToArray();
    }

    public async Task CompleteAsync(Action detach)
    {
        lock (_gate)
        {
            _closed = true;
            if (_inFlight == 0) _drained.TrySetResult();
        }
        detach();
        await _drained.Task.ConfigureAwait(false);
    }
}
