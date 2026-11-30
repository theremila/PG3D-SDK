namespace MoonSharp.Interpreter;

[DefaultMember("Item")]
internal class CallbackArguments
{
	private IList<DynValue> m_Args; //Field offset: 0x10
	private int m_Count; //Field offset: 0x18
	private bool m_LastIsTuple; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IsMethodCall>k__BackingField; //Field offset: 0x1D

	public int Count
	{
		 get { } //Length: 4
	}

	public private bool IsMethodCall
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public DynValue Item
	{
		 get { } //Length: 162
	}

	public CallbackArguments(IList<DynValue> args, bool isMethodCall) { }

	public int AsInt(int argNum, string funcName) { }

	public long AsLong(int argNum, string funcName) { }

	public string AsStringUsingMeta(ScriptExecutionContext executionContext, int argNum, string funcName) { }

	public DynValue AsType(int argNum, string funcName, DataType type, bool allowNil = false) { }

	public T AsUserData(int argNum, string funcName, bool allowNil = false) { }

	public int get_Count() { }

	[CompilerGenerated]
	public bool get_IsMethodCall() { }

	public DynValue get_Item(int index) { }

	public DynValue[] GetArray(int skip = 0) { }

	public DynValue RawGet(int index, bool translateVoids) { }

	[CompilerGenerated]
	private void set_IsMethodCall(bool value) { }

	public CallbackArguments SkipMethodCall() { }

}
