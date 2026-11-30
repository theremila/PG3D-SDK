namespace MoonSharp.Interpreter.Tree.Expressions;

internal class DynamicExprExpression : Expression
{
	private Expression m_Exp; //Field offset: 0x20

	public DynamicExprExpression(Expression exp, ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

	public virtual SymbolRef FindDynamic(ScriptExecutionContext context) { }

}
