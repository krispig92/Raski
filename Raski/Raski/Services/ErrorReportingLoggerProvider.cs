using Microsoft.Extensions.Logging;

namespace Raski.Services;

/// <summary>
/// Forwards exceptions that Blazor logs as errors, such as unhandled exceptions while rendering or in
/// event handlers, to <see cref="IErrorReportingService"/>.
/// </summary>
public sealed class ErrorReportingLoggerProvider(IServiceProvider services) : ILoggerProvider
{
    // Resolved on first use: the reporting service depends on services that may log while they are created.
    private IErrorReportingService? _reporter;

    private IErrorReportingService Reporter => _reporter ??= services.GetRequiredService<IErrorReportingService>();

    public ILogger CreateLogger(string categoryName) => new ErrorReportingLogger(this, categoryName);

    public void Dispose()
    {
    }

    private sealed class ErrorReportingLogger(ErrorReportingLoggerProvider provider, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (exception is null || !IsEnabled(logLevel))
            {
                return;
            }

            try
            {
                provider.Reporter.ReportUnhandled(exception, category);
            }
            catch (Exception)
            {
                // Logging must never throw, also if the reporting service cannot be created.
            }
        }
    }
}
