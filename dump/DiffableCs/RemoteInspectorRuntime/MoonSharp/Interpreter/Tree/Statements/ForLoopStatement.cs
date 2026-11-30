namespace MoonSharp.Interpreter.Tree.Statements;

internal class ForLoopStatement : Statement
{
	private RuntimeScopeBlock m_StackFrame; //Field offset: 0x20
	private Statement m_InnerBlock; //Field offset: 0x28
	private SymbolRef m_VarName; //Field offset: 0x30
	private Expression m_Start; //Field offset: 0x38
	private Expression m_End; //Field offset: 0x40
	private Expression m_Step; //Field offset: 0x48
	private SourceRef m_RefFor; //Field offset: 0x50
	private SourceRef m_RefEnd; //Field offset: 0x58

	public ForLoopStatement(ScriptLoadingContext lcontext, Token nameToken, Token forToken) { }

	public virtual void Compile(ByteCode bc) { }

}
