namespace Microsoft.Extensions.Logging;

[Extension]
public static class LoggerFactoryExtensions
{

	[Extension]
	public static ILogger<T> CreateLogger(ILoggerFactory factory) { }

	[Extension]
	public static ILogger CreateLogger(ILoggerFactory factory, Type type) { }

}
