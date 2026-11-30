namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "coroutine")]
internal class CoroutineModule
{

	public static DynValue __wrap_wrapper(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public CoroutineModule() { }

	[MoonSharpModuleMethod]
	public static DynValue create(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue resume(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue running(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue status(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue wrap(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue yield(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
