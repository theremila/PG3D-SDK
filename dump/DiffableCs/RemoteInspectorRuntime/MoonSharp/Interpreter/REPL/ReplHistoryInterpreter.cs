namespace MoonSharp.Interpreter.REPL;

internal class ReplHistoryInterpreter : ReplInterpreter
{
	private String[] m_History; //Field offset: 0x28
	private int m_Last; //Field offset: 0x30
	private int m_Navi; //Field offset: 0x34

	public ReplHistoryInterpreter(Script script, int historySize) { }

	public virtual DynValue Evaluate(string input) { }

	public string HistoryNext() { }

	public string HistoryPrev() { }

}
