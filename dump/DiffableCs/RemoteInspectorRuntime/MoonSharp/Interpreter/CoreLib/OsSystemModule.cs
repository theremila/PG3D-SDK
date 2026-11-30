namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "os")]
internal class OsSystemModule
{

	public OsSystemModule() { }

	[MoonSharpModuleMethod]
	public static DynValue execute(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue exit(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue getenv(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue remove(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rename(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue setlocale(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue tmpname(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
