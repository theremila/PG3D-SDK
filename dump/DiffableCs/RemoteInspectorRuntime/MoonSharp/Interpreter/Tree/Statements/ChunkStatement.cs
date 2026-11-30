namespace MoonSharp.Interpreter.Tree.Statements;

internal class ChunkStatement : Statement, IClosureBuilder
{
	private Statement m_Block; //Field offset: 0x20
	private RuntimeScopeFrame m_StackFrame; //Field offset: 0x28
	private SymbolRef m_Env; //Field offset: 0x30
	private SymbolRef m_VarArgs; //Field offset: 0x38

	public ChunkStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	public override SymbolRef CreateUpvalue(BuildTimeScope scope, SymbolRef symbol) { }

}
