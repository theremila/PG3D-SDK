namespace MoonSharp.Interpreter.Tree.Expressions;

internal class SymbolRefExpression : Expression, IVariable
{
	private SymbolRef m_Ref; //Field offset: 0x20
	private string m_VarName; //Field offset: 0x28

	public SymbolRefExpression(Token T, ScriptLoadingContext lcontext) { }

	public SymbolRefExpression(ScriptLoadingContext lcontext, SymbolRef refr) { }

	public virtual void Compile(ByteCode bc) { }

	public override void CompileAssignment(ByteCode bc, int stackofs, int tupleidx) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

	public virtual SymbolRef FindDynamic(ScriptExecutionContext context) { }

}
