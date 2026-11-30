namespace MoonSharp.Interpreter.Tree.Expressions;

internal class TableConstructor : Expression
{
	private bool m_Shared; //Field offset: 0x20
	private List<Expression> m_PositionalValues; //Field offset: 0x28
	private List<KeyValuePair`2<Expression, Expression>> m_CtorArgs; //Field offset: 0x30

	public TableConstructor(ScriptLoadingContext lcontext, bool shared) { }

	private void ArrayField(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

	private void MapField(ScriptLoadingContext lcontext) { }

	private void StructField(ScriptLoadingContext lcontext) { }

}
