using System.Collections.Concurrent;
using Serilog.Core;
using Serilog.Events;

namespace VideoWebPlayer.Tests.Helpers;

/// <summary>Threadsichere Ablage empfangener Serilog-<see cref="LogEvent"/>-Instanzen,
/// damit Tests die Anreicherung über <c>LogContext.PushProperty</c> am Ereignisobjekt prüfen können.</summary>
internal sealed class CapturingSerilogSink : ILogEventSink
{
    private readonly ConcurrentQueue<LogEvent> events = new();

    /// <summary>Alle bisher empfangenen Ereignisse als Momentaufnahme.</summary>
    /// <returns>Array der bisher empfangenen <see cref="LogEvent"/>-Instanzen.</returns>
    internal IReadOnlyCollection<LogEvent> Events => events.ToArray();

    /// <inheritdoc />
    public void Emit(LogEvent logEvent)
    {
        events.Enqueue(logEvent);
    }
}
