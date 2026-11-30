namespace Microsoft.Extensions.Logging.Abstractions;

public class NullLogger : ILogger
{
	[CompilerGenerated]
	private static readonly NullLogger <Instance>k__BackingField; //Field offset: 0x0

	public static NullLogger Instance
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static NullLogger() { }

	private NullLogger() { }

	[CompilerGenerated]
	public static NullLogger get_Instance() { }

	public override void Log(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, String> formatter) { }

}
