namespace Microsoft.Extensions.Logging;

public interface ILogger
{

	public void Log(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, String> formatter) { }

}
