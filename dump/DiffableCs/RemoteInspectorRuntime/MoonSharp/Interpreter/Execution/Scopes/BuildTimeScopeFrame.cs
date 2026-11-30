namespace MoonSharp.Interpreter.Execution.Scopes;

internal class BuildTimeScopeFrame
{
	private BuildTimeScopeBlock m_ScopeTreeRoot; //Field offset: 0x10
	private BuildTimeScopeBlock m_ScopeTreeHead; //Field offset: 0x18
	private RuntimeScopeFrame m_ScopeFrame; //Field offset: 0x20
	[CompilerGenerated]
	private bool <HasVarArgs>k__BackingField; //Field offset: 0x28

	public private bool HasVarArgs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal BuildTimeScopeFrame(bool hasVarArgs) { }

	internal int AllocVar(SymbolRef var) { }

	internal void DefineLabel(LabelStatement label) { }

	internal SymbolRef DefineLocal(string name) { }

	internal SymbolRef Find(string name) { }

	[CompilerGenerated]
	public bool get_HasVarArgs() { }

	internal int GetPosForNextVar() { }

	internal RuntimeScopeFrame GetRuntimeFrameData() { }

	internal RuntimeScopeBlock PopBlock() { }

	internal void PushBlock() { }

	internal void RegisterGoto(GotoStatement gotostat) { }

	internal void ResolveLRefs() { }

	[CompilerGenerated]
	private void set_HasVarArgs(bool value) { }

	internal SymbolRef TryDefineLocal(string name) { }

}
