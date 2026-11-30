namespace MoonSharp.Interpreter.Tree.Statements;

internal class CompositeStatement : Statement
{
	private List<Statement> m_Statements; //Field offset: 0x20

	public CompositeStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

}
