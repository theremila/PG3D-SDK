namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "table")]
internal class TableModule
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ScriptExecutionContext executionContext; //Field offset: 0x10
		public DynValue lt; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal int <sort>b__0(DynValue a, DynValue b) { }

	}


	public TableModule() { }

	[MoonSharpModuleMethod]
	public static DynValue concat(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static int GetTableLength(ScriptExecutionContext executionContext, DynValue vlist) { }

	[MoonSharpModuleMethod]
	public static DynValue insert(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static int LuaComparerToClrComparer(DynValue dynValue1, DynValue dynValue2) { }

	[MoonSharpModuleMethod]
	public static DynValue pack(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue remove(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue sort(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static int SortComparer(ScriptExecutionContext executionContext, DynValue a, DynValue b, DynValue lt) { }

	[MoonSharpModuleMethod]
	public static DynValue unpack(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
