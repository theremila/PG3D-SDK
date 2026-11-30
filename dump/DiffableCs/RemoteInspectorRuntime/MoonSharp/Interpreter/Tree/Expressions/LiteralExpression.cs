namespace MoonSharp.Interpreter.Tree.Expressions;

internal class LiteralExpression : Expression
{
	private DynValue m_Value; //Field offset: 0x20

	public DynValue Value
	{
		 get { } //Length: 5
	}

	public LiteralExpression(ScriptLoadingContext lcontext, DynValue value) { }

	public LiteralExpression(ScriptLoadingContext lcontext, Token t) { }

	public virtual void Compile(ByteCode bc) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

	public DynValue get_Value() { }

}
