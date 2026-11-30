namespace MoonSharp.Interpreter.Tree.Statements;

internal class ScopeBlockStatement : Statement
{
	private Statement m_Block; //Field offset: 0x20
	private RuntimeScopeBlock m_StackFrame; //Field offset: 0x28
	private SourceRef m_Do; //Field offset: 0x30
	private SourceRef m_End; //Field offset: 0x38

	public ScopeBlockStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

}
