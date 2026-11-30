namespace MoonSharp.Interpreter.Tree;

internal abstract class Expression : NodeBase
{

	public Expression(ScriptLoadingContext lcontext) { }

	public abstract DynValue Eval(ScriptExecutionContext context) { }

	internal static Expression Expr(ScriptLoadingContext lcontext) { }

	internal static List<Expression> ExprList(ScriptLoadingContext lcontext) { }

	internal static List<Expression> ExprListAfterFirstExpr(ScriptLoadingContext lcontext, Expression expr1) { }

	public override SymbolRef FindDynamic(ScriptExecutionContext context) { }

	public override string GetFriendlyDebugName() { }

	private static Expression PrefixExp(ScriptLoadingContext lcontext) { }

	internal static Expression PrimaryExp(ScriptLoadingContext lcontext) { }

	internal static Expression SimpleExp(ScriptLoadingContext lcontext) { }

	internal static Expression SubExpr(ScriptLoadingContext lcontext, bool isPrimary) { }

}
