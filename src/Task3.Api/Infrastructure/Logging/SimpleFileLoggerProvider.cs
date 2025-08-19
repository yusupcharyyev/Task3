using System.Text;

namespace Task3.Infrastructure.Logging
{
    /// <summary>
    /// ILogger çýktýsýný AppData klasörüne log dosyasý olarak yazar.
    /// </summary>
    public sealed class SimpleFileLoggerProvider : ILoggerProvider
    {
        private readonly string _appDataDir;
        private readonly LogLevel _minLevel;
        private readonly object _lock = new();

        public SimpleFileLoggerProvider(string contentRootPath, LogLevel minLevel = LogLevel.Information)
        {
            _appDataDir = Path.Combine(contentRootPath, "AppData");
            _minLevel = minLevel;
            Directory.CreateDirectory(_appDataDir);
        }

        public ILogger CreateLogger(string categoryName) => new SimpleFileLogger(_appDataDir, _minLevel, categoryName, _lock);

        public void Dispose() { }

        private sealed class SimpleFileLogger(string appDataDir, LogLevel minLevel, string category, object sharedLock) : ILogger
        {
            private readonly string _appDataDir = appDataDir;
            private readonly LogLevel _minLevel = minLevel;
            private readonly string _category = category;
            private readonly object _lock = sharedLock;

            private string GetLogFilePath()
            {
                var fileName = $"log-{DateTime.UtcNow:yyyyMMdd}.txt";
                return Path.Combine(_appDataDir, fileName);
            }

            public IDisposable BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => logLevel >= _minLevel;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                if (!IsEnabled(logLevel)) return;
                var level = logLevel.ToString().ToUpperInvariant();

                var sb = new StringBuilder();
                sb.Append(DateTime.UtcNow.ToString("O"));
                sb.Append(" [");
                sb.Append(level);
                sb.Append("] ");
                sb.Append(_category);
                sb.Append(" - ");
                sb.Append(formatter(state, exception));
                if (exception != null)
                {
                    sb.Append(" | ");
                    sb.Append(exception.GetType().FullName);
                    sb.Append(": ");
                    sb.Append(exception.Message);
                    if (exception.StackTrace != null)
                    {
                        sb.AppendLine();
                        sb.Append(exception.StackTrace);
                    }
                }
                var line = sb.ToString() + Environment.NewLine;

                lock (_lock)
                {
                    File.AppendAllText(GetLogFilePath(), line, Encoding.UTF8);
                }
            }
        }
    }
}
