using Microsoft.Extensions.Logging;

namespace Blazor.DesignSystem.Components.Tests.Branding;

/// <summary>
/// Keeps every entry the library logs about brands, so a test can read them. Entries in
/// other categories (the renderer's own debug messages) are left out.
/// </summary>
internal sealed class CapturingLoggerFactory : ILoggerFactory
{
    public List<(string Category, LogLevel Level, EventId Event, string Message)> Entries { get; } = [];

    public IEnumerable<string> Warnings =>
        Entries.Where(e => e.Level == LogLevel.Warning).Select(e => e.Message);

    public void AddProvider(ILoggerProvider provider)
    {
    }

    public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);

    public void Dispose()
    {
    }

    private sealed class Logger(CapturingLoggerFactory owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (category != "Blazor.DesignSystem.Components.Branding")
            {
                return;
            }
            lock (owner.Entries)
            {
                owner.Entries.Add((category, logLevel, eventId, formatter(state, exception)));
            }
        }
    }
}
