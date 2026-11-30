namespace MoonSharp.Interpreter;

internal class DynamicExpression : IScriptPrivateResource
{
	private DynamicExprExpression m_Exp; //Field offset: 0x10
	private DynValue m_Constant; //Field offset: 0x18
	public readonly string ExpressionCode; //Field offset: 0x20
	[CompilerGenerated]
	private Script <OwnerScript>k__BackingField; //Field offset: 0x28

	public private override Script OwnerScript
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal DynamicExpression(Script S, string strExpr, DynamicExprExpression expr) { }

	internal DynamicExpression(Script S, string strExpr, DynValue constant) { }

	public virtual bool Equals(object obj) { }

	public DynValue Evaluate(ScriptExecutionContext context = null) { }

	public SymbolRef FindSymbol(ScriptExecutionContext context) { }

	[CompilerGenerated]
	public override Script get_OwnerScript() { }

	public virtual int GetHashCode() { }

	public bool IsConstant() { }

	[CompilerGenerated]
	private void set_OwnerScript(Script value) { }

}
