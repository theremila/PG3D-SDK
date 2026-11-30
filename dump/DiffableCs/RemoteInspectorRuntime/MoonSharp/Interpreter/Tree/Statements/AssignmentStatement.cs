namespace MoonSharp.Interpreter.Tree.Statements;

internal class AssignmentStatement : Statement
{
	private List<IVariable> m_LValues; //Field offset: 0x20
	private List<Expression> m_RValues; //Field offset: 0x28
	private SourceRef m_Ref; //Field offset: 0x30

	public AssignmentStatement(ScriptLoadingContext lcontext, Token startToken) { }

	public AssignmentStatement(ScriptLoadingContext lcontext, Expression firstExpression, Token first) { }

	private IVariable CheckVar(ScriptLoadingContext lcontext, Expression firstExpression) { }

	public virtual void Compile(ByteCode bc) { }

}
