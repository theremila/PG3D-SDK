namespace MoonSharp.Interpreter.Execution.Scopes;

internal class BuildTimeScopeBlock
{
	[CompilerGenerated]
	private BuildTimeScopeBlock <Parent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<BuildTimeScopeBlock> <ChildNodes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RuntimeScopeBlock <ScopeBlock>k__BackingField; //Field offset: 0x20
	private Dictionary<String, SymbolRef> m_DefinedNames; //Field offset: 0x28
	private List<GotoStatement> m_PendingGotos; //Field offset: 0x30
	private Dictionary<String, LabelStatement> m_LocalLabels; //Field offset: 0x38
	private string m_LastDefinedName; //Field offset: 0x40

	internal List<BuildTimeScopeBlock> ChildNodes
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal BuildTimeScopeBlock Parent
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal RuntimeScopeBlock ScopeBlock
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal BuildTimeScopeBlock(BuildTimeScopeBlock parent) { }

	internal BuildTimeScopeBlock AddChild() { }

	internal SymbolRef Define(string name) { }

	internal void DefineLabel(LabelStatement label) { }

	internal SymbolRef Find(string name) { }

	[CompilerGenerated]
	internal List<BuildTimeScopeBlock> get_ChildNodes() { }

	[CompilerGenerated]
	internal BuildTimeScopeBlock get_Parent() { }

	[CompilerGenerated]
	internal RuntimeScopeBlock get_ScopeBlock() { }

	internal void RegisterGoto(GotoStatement gotostat) { }

	internal void Rename(string name) { }

	internal void ResolveGotos() { }

	internal int ResolveLRefs(BuildTimeScopeFrame buildTimeScopeFrame) { }

	[CompilerGenerated]
	private void set_ChildNodes(List<BuildTimeScopeBlock> value) { }

	[CompilerGenerated]
	private void set_Parent(BuildTimeScopeBlock value) { }

	[CompilerGenerated]
	private void set_ScopeBlock(RuntimeScopeBlock value) { }

}
