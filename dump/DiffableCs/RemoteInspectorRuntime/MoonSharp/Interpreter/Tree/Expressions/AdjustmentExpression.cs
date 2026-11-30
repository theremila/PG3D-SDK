namespace MoonSharp.Interpreter.Tree.Expressions;

internal class AdjustmentExpression : Expression
{
	private Expression expression; //Field offset: 0x20

	public AdjustmentExpression(ScriptLoadingContext lcontext, Expression exp) { }

	public virtual void Compile(ByteCode bc) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

}
