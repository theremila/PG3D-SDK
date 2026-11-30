namespace MoonSharp.Interpreter.Tree.Fast_Interface;

internal static class Loader_Fast
{

	private static ScriptLoadingContext CreateLoadingContext(Script script, SourceCode source) { }

	internal static int LoadChunk(Script script, SourceCode source, ByteCode bytecode) { }

	internal static DynamicExprExpression LoadDynamicExpr(Script script, SourceCode source) { }

	internal static int LoadFunction(Script script, SourceCode source, ByteCode bytecode, bool usesGlobalEnv) { }

}
