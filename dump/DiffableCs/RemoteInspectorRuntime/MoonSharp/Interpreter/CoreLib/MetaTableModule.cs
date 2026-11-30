namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule]
internal class MetaTableModule
{

	public MetaTableModule() { }

	[MoonSharpModuleMethod]
	public static DynValue getmetatable(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rawequal(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rawget(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rawlen(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rawset(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue setmetatable(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
