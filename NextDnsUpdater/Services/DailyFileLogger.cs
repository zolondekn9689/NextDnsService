using Microsoft.Extensions.Logging;

namespace NextDnsUpdater.Services;

public sealed class DailyFileLoggerProvider : ILoggerProvider
{
    private readonly object _lock = new();
    private readonly string _directory;

    public DailyFileLoggerProvider() : this(Path.Combine(AppContext.BaseDirectory, "logs")) { }

    public DailyFileLoggerProvider(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = directory;
    }

    public ILogger CreateLogger(string categoryName) => new DailyFileLogger(this, categoryName);
    public void Dispose() { }

    private void Write(LogLevel level, string category, string message, Exception? exception)
    {
        lock (_lock)
        {
            var now = DateTimeOffset.Now;
            Directory.CreateDirectory(_directory);
            var path = Path.Combine(_directory, $"log_{now:yyyy_MM_dd}.txt");
            var detail = exception is null ? "" : $"{Environment.NewLine}{exception}";
            File.AppendAllText(path, $"{now:yyyy-MM-dd HH:mm:ss zzz} [{level}] {category}: {message}{detail}{Environment.NewLine}");
        }
    }

    private sealed class DailyFileLogger(DailyFileLoggerProvider provider, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
                provider.Write(logLevel, category, formatter(state, exception), exception);
        }
    }
}
