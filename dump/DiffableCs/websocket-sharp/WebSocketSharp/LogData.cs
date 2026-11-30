namespace WebSocketSharp;

public class LogData
{
	private StackFrame _caller; //Field offset: 0x10
	private DateTime _date; //Field offset: 0x18
	private LogLevel _level; //Field offset: 0x20
	private string _message; //Field offset: 0x28

	internal LogData(LogLevel level, StackFrame caller, string message) { }

	public virtual string ToString() { }

}
