namespace MoonSharp.Interpreter.Tree.Expressions;

internal class FunctionCallExpression : Expression
{
	private List<Expression> m_Arguments; //Field offset: 0x20
	private Expression m_Function; //Field offset: 0x28
	private string m_Name; //Field offset: 0x30
	private string m_DebugErr; //Field offset: 0x38
	[CompilerGenerated]
	private SourceRef <SourceRef>k__BackingField; //Field offset: 0x40

	internal SourceRef SourceRef
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public FunctionCallExpression(ScriptLoadingContext lcontext, Expression function, Token thisCallName) { }

	public virtual void Compile(ByteCode bc) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

	[CompilerGenerated]
	internal SourceRef get_SourceRef() { }

	[CompilerGenerated]
	private void set_SourceRef(SourceRef value) { }

}
