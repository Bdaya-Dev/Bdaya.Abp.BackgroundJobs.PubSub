using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Bdaya.Abp.BackgroundJobs.PubSub.Tests;

/// <summary>
/// Keeps every log entry written during the tests, so a test can assert on what was logged.
/// </summary>
public static class CapturedLogs
{
    public static ConcurrentQueue<(LogLevel Level, string Message, Exception? Exception)> Entries { get; } =
        new();

    public static ILoggerProvider Provider { get; } = new CapturingProvider();

    private sealed class CapturingProvider : ILoggerProvider, ILogger
    {
        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter
        ) => Entries.Enqueue((logLevel, formatter(state, exception), exception));

        public void Dispose() { }
    }
}
