namespace MoonSharp.Interpreter.Tree.Statements;

internal class IfStatement : Statement
{
	private class IfBlock
	{
		public Expression Exp; //Field offset: 0x10
		public Statement Block; //Field offset: 0x18
		public RuntimeScopeBlock StackFrame; //Field offset: 0x20
		public SourceRef Source; //Field offset: 0x28

		public IfBlock() { }

	}

	private List<IfBlock> m_Ifs; //Field offset: 0x20
	private IfBlock m_Else; //Field offset: 0x28
	private SourceRef m_End; //Field offset: 0x30

	public IfStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	private IfBlock CreateElseBlock(ScriptLoadingContext lcontext) { }

	private IfBlock CreateIfBlock(ScriptLoadingContext lcontext) { }

}
