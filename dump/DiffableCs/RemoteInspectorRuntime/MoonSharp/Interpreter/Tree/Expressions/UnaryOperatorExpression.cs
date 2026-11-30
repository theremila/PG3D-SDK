namespace MoonSharp.Interpreter.Tree.Expressions;

internal class UnaryOperatorExpression : Expression
{
	private Expression m_Exp; //Field offset: 0x20
	private string m_OpText; //Field offset: 0x28

	public UnaryOperatorExpression(ScriptLoadingContext lcontext, Expression subExpression, Token unaryOpToken) { }

	public virtual void Compile(ByteCode bc) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

}
