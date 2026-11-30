namespace WebSocketSharp;

public class Logger
{
	private string _file; //Field offset: 0x10
	private LogLevel _level; //Field offset: 0x18
	private Action<LogData, String> _output; //Field offset: 0x20
	private object _sync; //Field offset: 0x28

	public Logger() { }

	public Logger(LogLevel level, string file, Action<LogData, String> output) { }

	public void Debug(string message) { }

	private static void defaultOutput(LogData data, string path) { }

	public void Error(string message) { }

	public void Fatal(string message) { }

	public void Info(string message) { }

	private void output(string message, LogLevel level) { }

	public void Trace(string message) { }

	public void Warn(string message) { }

	private static void writeToFile(string value, string path) { }

}
