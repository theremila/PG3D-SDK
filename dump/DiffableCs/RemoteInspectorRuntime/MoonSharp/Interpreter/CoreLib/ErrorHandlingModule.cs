namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule]
internal class ErrorHandlingModule
{

	public ErrorHandlingModule() { }

	private static DynValue MakeReturnTuple(bool retstatus, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue pcall(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static DynValue pcall_continuation(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static DynValue pcall_onerror(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static DynValue SetErrorHandlerStrategy(string funcName, ScriptExecutionContext executionContext, CallbackArguments args, DynValue handlerBeforeUnwind) { }

	[MoonSharpModuleMethod]
	public static DynValue xpcall(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
