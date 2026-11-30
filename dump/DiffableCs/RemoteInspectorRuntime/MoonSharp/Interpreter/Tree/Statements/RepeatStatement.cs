namespace MoonSharp.Interpreter.Tree.Statements;

internal class RepeatStatement : Statement
{
	private Expression m_Condition; //Field offset: 0x20
	private Statement m_Block; //Field offset: 0x28
	private RuntimeScopeBlock m_StackFrame; //Field offset: 0x30
	private SourceRef m_Repeat; //Field offset: 0x38
	private SourceRef m_Until; //Field offset: 0x40

	public RepeatStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

}
