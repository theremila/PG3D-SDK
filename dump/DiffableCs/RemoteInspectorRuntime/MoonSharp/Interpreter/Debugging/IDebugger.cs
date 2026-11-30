namespace MoonSharp.Interpreter.Debugging;

internal interface IDebugger
{

	public DebuggerAction GetAction(int ip, SourceRef sourceref) { }

	public DebuggerCaps GetDebuggerCaps() { }

	public List<DynamicExpression> GetWatchItems() { }

	public bool IsPauseRequested() { }

	public void RefreshBreakpoints(IEnumerable<SourceRef> refs) { }

	public void SetByteCode(String[] byteCode) { }

	public void SetDebugService(DebugService debugService) { }

	public void SetSourceCode(SourceCode sourceCode) { }

	public void SignalExecutionEnded() { }

	public bool SignalRuntimeException(ScriptRuntimeException ex) { }

	public void Update(WatchType watchType, IEnumerable<WatchItem> items) { }

}
