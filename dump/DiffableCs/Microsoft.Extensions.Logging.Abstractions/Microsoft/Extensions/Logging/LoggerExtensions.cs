namespace Microsoft.Extensions.Logging;

[Extension]
public static class LoggerExtensions
{
	private static readonly Func<FormattedLogValues, Exception, String> _messageFormatter; //Field offset: 0x0

	private static LoggerExtensions() { }

	[Extension]
	public static void Log(ILogger logger, LogLevel logLevel, string message, Object[] args) { }

	[Extension]
	public static void Log(ILogger logger, LogLevel logLevel, Exception exception, string message, Object[] args) { }

	[Extension]
	public static void Log(ILogger logger, LogLevel logLevel, EventId eventId, Exception exception, string message, Object[] args) { }

	[Extension]
	public static void LogError(ILogger logger, Exception exception, string message, Object[] args) { }

	[Extension]
	public static void LogError(ILogger logger, string message, Object[] args) { }

	[Extension]
	public static void LogInformation(ILogger logger, string message, Object[] args) { }

	[Extension]
	public static void LogTrace(ILogger logger, string message, Object[] args) { }

	[Extension]
	public static void LogWarning(ILogger logger, string message, Object[] args) { }

	private static string MessageFormatter(FormattedLogValues state, Exception error) { }

}
