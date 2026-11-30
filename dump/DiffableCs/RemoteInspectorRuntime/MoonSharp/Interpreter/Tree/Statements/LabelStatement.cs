namespace MoonSharp.Interpreter.Tree.Statements;

internal class LabelStatement : Statement
{
	[CompilerGenerated]
	private string <Label>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Address>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private SourceRef <SourceRef>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Token <NameToken>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <DefinedVarsCount>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <LastDefinedVarName>k__BackingField; //Field offset: 0x48
	private List<GotoStatement> m_Gotos; //Field offset: 0x50
	private RuntimeScopeBlock m_StackFrame; //Field offset: 0x58

	public private int Address
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int DefinedVarsCount
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string Label
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal string LastDefinedVarName
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Token NameToken
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SourceRef SourceRef
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LabelStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	[CompilerGenerated]
	public int get_Address() { }

	[CompilerGenerated]
	internal int get_DefinedVarsCount() { }

	[CompilerGenerated]
	public string get_Label() { }

	[CompilerGenerated]
	internal string get_LastDefinedVarName() { }

	[CompilerGenerated]
	public Token get_NameToken() { }

	[CompilerGenerated]
	public SourceRef get_SourceRef() { }

	internal void RegisterGoto(GotoStatement gotostat) { }

	[CompilerGenerated]
	private void set_Address(int value) { }

	[CompilerGenerated]
	private void set_DefinedVarsCount(int value) { }

	[CompilerGenerated]
	private void set_Label(string value) { }

	[CompilerGenerated]
	private void set_LastDefinedVarName(string value) { }

	[CompilerGenerated]
	private void set_NameToken(Token value) { }

	[CompilerGenerated]
	private void set_SourceRef(SourceRef value) { }

	internal void SetDefinedVars(int definedVarsCount, string lastDefinedVarsName) { }

	internal void SetScope(RuntimeScopeBlock runtimeScopeBlock) { }

}
