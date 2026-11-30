namespace UnityEngine.ProBuilder;

internal static class Log
{
	private static Stack<LogLevel> s_logStack; //Field offset: 0x0
	private static LogLevel s_LogLevel; //Field offset: 0x8
	private static LogOutput s_Output; //Field offset: 0xC
	private static string s_LogFilePath; //Field offset: 0x10

	private static Log() { }

	private static void DoPrint(string message, LogType type) { }

	private static void PrintToConsole(string message, LogType type = 3) { }

	private static void PrintToFile(string message, string path) { }

	public static void Warning(string message) { }

}
