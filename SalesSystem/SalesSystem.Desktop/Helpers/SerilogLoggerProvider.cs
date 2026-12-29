using Serilog.Events;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// جسر Microsoft.Extensions.Logging ← Serilog (RULE-N169):
/// يجعل رسائل ILogger في Business/DataAccess تصل إلى ملفات Serilog دون أي حزمة جديدة.
/// </summary>
public sealed class SerilogLoggerProvider : Microsoft.Extensions.Logging.ILoggerProvider
{
    public Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName)
        => new SerilogLoggerAdapter(categoryName);

    public void Dispose()
    {
        // لا يُغلق Serilog.Log هنا — Program.cs يغلقه عبر Log.CloseAndFlush في finally.
    }

    private sealed class SerilogLoggerAdapter : Microsoft.Extensions.Logging.ILogger
    {
        private readonly string _category;

        public SerilogLoggerAdapter(string category) => _category = category;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel)
        {
            if (logLevel == Microsoft.Extensions.Logging.LogLevel.None)
                return false;

            // رسائل ILogger تُكتب في ملف الأخطاء فقط (Error وما فوقه) — أسطر الجلسة لا تمر عبر ILogger
            return MapLevel(logLevel) >= LogEventLevel.Error;
        }

        public void Log<TState>(
            Microsoft.Extensions.Logging.LogLevel logLevel,
            Microsoft.Extensions.Logging.EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var message = formatter is null ? string.Empty : formatter(state, exception);
            var level = MapLevel(logLevel);

            Serilog.Log.ForContext("SourceContext", _category)
                .Write(level, exception, "{Category}: {Message}", _category, message);
        }

        private static LogEventLevel MapLevel(Microsoft.Extensions.Logging.LogLevel logLevel) => logLevel switch
        {
            Microsoft.Extensions.Logging.LogLevel.Trace => LogEventLevel.Debug,
            Microsoft.Extensions.Logging.LogLevel.Debug => LogEventLevel.Debug,
            Microsoft.Extensions.Logging.LogLevel.Information => LogEventLevel.Information,
            Microsoft.Extensions.Logging.LogLevel.Warning => LogEventLevel.Warning,
            Microsoft.Extensions.Logging.LogLevel.Error => LogEventLevel.Error,
            Microsoft.Extensions.Logging.LogLevel.Critical => LogEventLevel.Fatal,
            _ => LogEventLevel.Information
        };
    }
}
