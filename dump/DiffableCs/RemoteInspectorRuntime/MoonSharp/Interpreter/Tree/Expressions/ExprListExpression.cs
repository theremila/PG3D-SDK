namespace MoonSharp.Interpreter.Tree.Expressions;

internal class ExprListExpression : Expression
{
	private List<Expression> expressions; //Field offset: 0x20

	public ExprListExpression(List<Expression> exps, ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

	public Expression[] GetExpressions() { }

}
