namespace MoonSharp.Interpreter.Tree.Statements;

internal class ForEachLoopStatement : Statement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ScriptLoadingContext lcontext; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal SymbolRef <.ctor>b__0(string n) { }

		internal SymbolRefExpression <.ctor>b__1(SymbolRef s) { }

	}

	private RuntimeScopeBlock m_StackFrame; //Field offset: 0x20
	private SymbolRef[] m_Names; //Field offset: 0x28
	private IVariable[] m_NameExps; //Field offset: 0x30
	private Expression m_RValues; //Field offset: 0x38
	private Statement m_Block; //Field offset: 0x40
	private SourceRef m_RefFor; //Field offset: 0x48
	private SourceRef m_RefEnd; //Field offset: 0x50

	public ForEachLoopStatement(ScriptLoadingContext lcontext, Token firstNameToken, Token forToken) { }

	public virtual void Compile(ByteCode bc) { }

}
