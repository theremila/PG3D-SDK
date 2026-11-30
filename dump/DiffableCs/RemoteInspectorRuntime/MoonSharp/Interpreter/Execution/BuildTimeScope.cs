namespace MoonSharp.Interpreter.Execution;

internal class BuildTimeScope
{
	private List<BuildTimeScopeFrame> m_Frames; //Field offset: 0x10
	private List<IClosureBuilder> m_ClosureBuilders; //Field offset: 0x18

	public BuildTimeScope() { }

	public SymbolRef CreateGlobalReference(string name) { }

	private SymbolRef CreateUpValue(BuildTimeScope buildTimeScope, SymbolRef symb, int closuredFrame, int currentFrame) { }

	public bool CurrentFunctionHasVarArgs() { }

	internal void DefineLabel(LabelStatement label) { }

	public SymbolRef DefineLocal(string name) { }

	public SymbolRef Find(string name) { }

	public void ForceEnvUpValue() { }

	public RuntimeScopeBlock PopBlock() { }

	public RuntimeScopeFrame PopFunction() { }

	public void PushBlock() { }

	public void PushFunction(IClosureBuilder closureBuilder, bool hasVarArgs) { }

	internal void RegisterGoto(GotoStatement gotostat) { }

	public SymbolRef TryDefineLocal(string name) { }

}
