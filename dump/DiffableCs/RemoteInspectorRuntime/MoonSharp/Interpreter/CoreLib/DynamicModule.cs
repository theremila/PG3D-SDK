namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "dynamic")]
internal class DynamicModule
{
	private class DynamicExprWrapper
	{
		public DynamicExpression Expr; //Field offset: 0x10

		public DynamicExprWrapper() { }

	}


	public DynamicModule() { }

	[MoonSharpModuleMethod]
	public static DynValue eval(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static void MoonSharpInit(Table globalTable, Table stringTable) { }

	[MoonSharpModuleMethod]
	public static DynValue prepare(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
