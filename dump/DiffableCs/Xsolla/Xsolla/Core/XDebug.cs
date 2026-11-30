namespace Xsolla.Core;

public static class XDebug
{
	private const string LOG_PREFIX; //Field offset: 0x0

	public static void Log(object message, bool ignoreLogLevel = false) { }

	public static void LogError(object message) { }

	public static void LogWarning(object message, bool ignoreLogLevel = false) { }

}
