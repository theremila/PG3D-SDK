namespace MoonSharp.Interpreter.Tree.Expressions;

internal class IndexExpression : Expression, IVariable
{
	private Expression m_BaseExp; //Field offset: 0x20
	private Expression m_IndexExp; //Field offset: 0x28
	private string m_Name; //Field offset: 0x30

	public IndexExpression(Expression baseExp, Expression indexExp, ScriptLoadingContext lcontext) { }

	public IndexExpression(Expression baseExp, string name, ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	public override void CompileAssignment(ByteCode bc, int stackofs, int tupleidx) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

}
