namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule]
internal class TableIteratorsModule
{

	public static DynValue __next_i(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public TableIteratorsModule() { }

	[MoonSharpModuleMethod]
	public static DynValue ipairs(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue next(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue pairs(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
