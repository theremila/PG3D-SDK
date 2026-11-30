namespace MoonSharp.Interpreter.Tree.Statements;

internal class BreakStatement : Statement
{
	private SourceRef m_Ref; //Field offset: 0x20

	public BreakStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

}
