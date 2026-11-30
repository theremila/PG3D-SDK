namespace MoonSharp.Interpreter.Tree;

internal abstract class Statement : NodeBase
{

	public Statement(ScriptLoadingContext lcontext) { }

	protected static Statement CreateStatement(ScriptLoadingContext lcontext, out bool forceLast) { }

	private static Statement DispatchForLoopStatement(ScriptLoadingContext lcontext) { }

}
