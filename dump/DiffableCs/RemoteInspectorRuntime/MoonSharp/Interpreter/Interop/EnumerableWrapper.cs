namespace MoonSharp.Interpreter.Interop;

internal class EnumerableWrapper : IUserDataType
{
	private IEnumerator m_Enumerator; //Field offset: 0x10
	private Script m_Script; //Field offset: 0x18
	private DynValue m_Prev; //Field offset: 0x20
	private bool m_HasTurnOnce; //Field offset: 0x28

	private EnumerableWrapper(Script script, IEnumerator enumerator) { }

	[CompilerGenerated]
	private DynValue <Index>b__10_0(ScriptExecutionContext ctx, CallbackArguments args) { }

	[CompilerGenerated]
	private DynValue <Index>b__10_1(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal static DynValue ConvertIterator(Script script, IEnumerator enumerator) { }

	internal static DynValue ConvertTable(Table table) { }

	private DynValue GetNext(DynValue prev) { }

	public override DynValue Index(Script script, DynValue index, bool isDirectIndexing) { }

	private DynValue LuaIteratorCallback(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public override DynValue MetaIndex(Script script, string metaname) { }

	public void Reset() { }

	public override bool SetIndex(Script script, DynValue index, DynValue value, bool isDirectIndexing) { }

}
