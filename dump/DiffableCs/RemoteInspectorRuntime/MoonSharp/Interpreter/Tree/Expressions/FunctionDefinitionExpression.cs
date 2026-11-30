namespace MoonSharp.Interpreter.Tree.Expressions;

internal class FunctionDefinitionExpression : Expression, IClosureBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Compile>b__21_0() { }

	}

	private SymbolRef[] m_ParamNames; //Field offset: 0x20
	private Statement m_Statement; //Field offset: 0x28
	private RuntimeScopeFrame m_StackFrame; //Field offset: 0x30
	private List<SymbolRef> m_Closure; //Field offset: 0x38
	private bool m_HasVarArgs; //Field offset: 0x40
	private Instruction m_ClosureInstruction; //Field offset: 0x48
	private bool m_UsesGlobalEnv; //Field offset: 0x50
	private SymbolRef m_Env; //Field offset: 0x58
	private SourceRef m_Begin; //Field offset: 0x60
	private SourceRef m_End; //Field offset: 0x68

	public FunctionDefinitionExpression(ScriptLoadingContext lcontext, bool usesGlobalEnv) { }

	public FunctionDefinitionExpression(ScriptLoadingContext lcontext, bool pushSelfParam, bool isLambda) { }

	private FunctionDefinitionExpression(ScriptLoadingContext lcontext, bool pushSelfParam, bool usesGlobalEnv, bool isLambda) { }

	private List<String> BuildParamList(ScriptLoadingContext lcontext, bool pushSelfParam, Token openBracketToken, bool isLambda) { }

	public int Compile(ByteCode bc, Func<Int32> afterDecl, string friendlyName) { }

	public virtual void Compile(ByteCode bc) { }

	public int CompileBody(ByteCode bc, string friendlyName) { }

	private Statement CreateBody(ScriptLoadingContext lcontext) { }

	private Statement CreateLambdaBody(ScriptLoadingContext lcontext) { }

	public override SymbolRef CreateUpvalue(BuildTimeScope scope, SymbolRef symbol) { }

	private SymbolRef[] DefineArguments(List<String> paramnames, ScriptLoadingContext lcontext) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

}
