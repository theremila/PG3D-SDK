namespace MoonSharp.Interpreter.Tree.Statements;

internal class GotoStatement : Statement
{
	[CompilerGenerated]
	private SourceRef <SourceRef>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Token <GotoToken>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Label>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <DefinedVarsCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <LastDefinedVarName>k__BackingField; //Field offset: 0x40
	private Instruction m_Jump; //Field offset: 0x48
	private int m_LabelAddress; //Field offset: 0x50

	internal int DefinedVarsCount
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Token GotoToken
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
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

	internal SourceRef SourceRef
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GotoStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	[CompilerGenerated]
	internal int get_DefinedVarsCount() { }

	[CompilerGenerated]
	internal Token get_GotoToken() { }

	[CompilerGenerated]
	public string get_Label() { }

	[CompilerGenerated]
	internal string get_LastDefinedVarName() { }

	[CompilerGenerated]
	internal SourceRef get_SourceRef() { }

	[CompilerGenerated]
	private void set_DefinedVarsCount(int value) { }

	[CompilerGenerated]
	private void set_GotoToken(Token value) { }

	[CompilerGenerated]
	private void set_Label(string value) { }

	[CompilerGenerated]
	private void set_LastDefinedVarName(string value) { }

	[CompilerGenerated]
	private void set_SourceRef(SourceRef value) { }

	internal void SetAddress(int labelAddress) { }

	internal void SetDefinedVars(int definedVarsCount, string lastDefinedVarsName) { }

}
