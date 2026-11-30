namespace com.amazon.mas.cpt.ads.log;

public class AmazonLogging
{
	internal enum AmazonLoggingLevel : int
	{
		Silent = 0,
		Critical = 1,
		ErrorsAsExceptions = 2,
		Errors = 3,
		Warnings = 4,
		Verbose = 5,
	}

	internal enum SDKLoggingLevel : int
	{
		LogOff = 0,
		LogCritical = 1,
		LogError = 2,
		LogWarning = 3,
	}

	private const string errorMessage; //Field offset: 0x0
	private const string warningMessage; //Field offset: 0x0
	private const string logMessage; //Field offset: 0x0

	public AmazonLogging() { }

	public static void Log(AmazonLoggingLevel reportLevel, string service, string message) { }

	public static void LogError(AmazonLoggingLevel reportLevel, string service, string message) { }

	public static void LogWarning(AmazonLoggingLevel reportLevel, string service, string message) { }

	public static SDKLoggingLevel pluginToSDKLoggingLevel(AmazonLoggingLevel pluginLoggingLevel) { }

}
