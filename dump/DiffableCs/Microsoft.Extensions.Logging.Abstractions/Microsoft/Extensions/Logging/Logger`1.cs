namespace Microsoft.Extensions.Logging;

public class Logger : ILogger<T>, ILogger
{
	private readonly ILogger _logger; //Field offset: 0x0

	public Logger`1(ILoggerFactory factory) { }

	private override void Microsoft.Extensions.Logging.ILogger.Log(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, String> formatter) { }

}
