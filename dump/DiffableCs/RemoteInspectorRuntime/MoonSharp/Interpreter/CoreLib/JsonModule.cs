namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "json")]
internal class JsonModule
{

	public JsonModule() { }

	[MoonSharpModuleMethod]
	public static DynValue isnull(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue null(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue parse(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue serialize(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
