namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule]
internal class TableModule_Globals
{

	public TableModule_Globals() { }

	[MoonSharpModuleMethod]
	public static DynValue pack(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue unpack(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
