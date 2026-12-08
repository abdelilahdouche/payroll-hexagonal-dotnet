using Microsoft.Extensions.Logging;

namespace SmartNova.Tests.Infrastructure.Fakes;

/// <summary>Keeps what is logged (level and formatted text) so that a test can check a failure leaves a trace, and what the trace does not contain.</summary>
internal sealed class CapturingLogger<T> : ILogger<T>
{
    public List<(LogLevel Level, string Text)> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter
    ) =>
        Entries.Add(
            (logLevel, formatter(state, exception) + (exception is null ? string.Empty : " | " + exception.Message))
        );
}
