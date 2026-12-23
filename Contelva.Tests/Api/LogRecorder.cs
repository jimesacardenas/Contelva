using System.Collections.Concurrent;
using Contelva.Configuration;
using Serilog.Core;
using Serilog.Events;

namespace Contelva.Tests.Api;

/// <summary>Keeps the log as it is written. EmailMaskTests checks that the real destinations use the same format.</summary>
public sealed class LogRecorder : ILogEventSink
{
    private readonly ConcurrentQueue<string> _entries = new();
    private readonly EmailMaskingFormatter _formatter = new();

    public void Emit(LogEvent logEvent)
    {
        var text = new StringWriter();
        _formatter.Format(logEvent, text);
        _entries.Enqueue(text.ToString());
    }

    public IReadOnlyList<string> EntriesWith(string text) =>
        [.. _entries.Where(entry => Uri.UnescapeDataString(entry).Contains(text, StringComparison.OrdinalIgnoreCase))];
}
