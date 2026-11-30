namespace Microsoft.Extensions.Logging;

internal class Logger : ILogger
{
	[CompilerGenerated]
	private LoggerInformation[] <Loggers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private MessageLogger[] <MessageLoggers>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ScopeLogger[] <ScopeLoggers>k__BackingField; //Field offset: 0x20

	public LoggerInformation[] Loggers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MessageLogger[] MessageLoggers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ScopeLogger[] ScopeLoggers
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Logger() { }

	[CompilerGenerated]
	internal static void <Log>g__LoggerLog|12_0(LogLevel logLevel, EventId eventId, ILogger logger, Exception exception, Func<TState, Exception, String> formatter, ref List<Exception>& exceptions, in TState state) { }

	[CompilerGenerated]
	public LoggerInformation[] get_Loggers() { }

	[CompilerGenerated]
	public MessageLogger[] get_MessageLoggers() { }

	public override void Log(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, String> formatter) { }

	[CompilerGenerated]
	public void set_Loggers(LoggerInformation[] value) { }

	[CompilerGenerated]
	public void set_MessageLoggers(MessageLogger[] value) { }

	[CompilerGenerated]
	public void set_ScopeLoggers(ScopeLogger[] value) { }

	private static void ThrowLoggingError(List<Exception> exceptions) { }

}
