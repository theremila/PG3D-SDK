namespace MoonSharp.Interpreter.Tree.Statements;

internal class ReturnStatement : Statement
{
	private Expression m_Expression; //Field offset: 0x20
	private SourceRef m_Ref; //Field offset: 0x28

	public ReturnStatement(ScriptLoadingContext lcontext, Expression e, SourceRef sref) { }

	public ReturnStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

}
