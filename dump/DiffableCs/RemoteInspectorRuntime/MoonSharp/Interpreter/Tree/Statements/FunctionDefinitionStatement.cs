namespace MoonSharp.Interpreter.Tree.Statements;

internal class FunctionDefinitionStatement : Statement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public ByteCode bc; //Field offset: 0x10
		public FunctionDefinitionStatement <>4__this; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal int <Compile>b__0() { }

		internal int <Compile>b__1() { }

		internal int <Compile>b__2() { }

	}

	private SymbolRef m_FuncSymbol; //Field offset: 0x20
	private SourceRef m_SourceRef; //Field offset: 0x28
	private bool m_Local; //Field offset: 0x30
	private bool m_IsMethodCallingConvention; //Field offset: 0x31
	private string m_MethodName; //Field offset: 0x38
	private string m_FriendlyName; //Field offset: 0x40
	private List<String> m_TableAccessors; //Field offset: 0x48
	private FunctionDefinitionExpression m_FuncDef; //Field offset: 0x50

	public FunctionDefinitionStatement(ScriptLoadingContext lcontext, bool local, Token localToken) { }

	public virtual void Compile(ByteCode bc) { }

	private int SetFunction(ByteCode bc, int numPop) { }

	private int SetMethod(ByteCode bc) { }

}
