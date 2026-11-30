namespace MoonSharp.Interpreter.Interop.LuaStateInterop;

internal class LuaState
{
	private List<DynValue> m_Stack; //Field offset: 0x10
	[CompilerGenerated]
	private ScriptExecutionContext <ExecutionContext>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <FunctionName>k__BackingField; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 60
	}

	public private ScriptExecutionContext ExecutionContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string FunctionName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal LuaState(ScriptExecutionContext executionContext, CallbackArguments args, string functionName) { }

	public DynValue At(int pos) { }

	public void Discard(int nargs) { }

	public int get_Count() { }

	[CompilerGenerated]
	public ScriptExecutionContext get_ExecutionContext() { }

	[CompilerGenerated]
	public string get_FunctionName() { }

	public DynValue GetReturnValue(int retvals) { }

	public DynValue[] GetTopArray(int num) { }

	public DynValue Pop() { }

	public void Push(DynValue v) { }

	[CompilerGenerated]
	private void set_ExecutionContext(ScriptExecutionContext value) { }

	[CompilerGenerated]
	private void set_FunctionName(string value) { }

	public DynValue Top(int pos = 0) { }

}
