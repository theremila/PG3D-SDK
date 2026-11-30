namespace MoonSharp.Interpreter.Debugging;

internal class SourceCode : IScriptPrivateResource
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Code>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private String[] <Lines>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Script <OwnerScript>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <SourceID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private List<SourceRef> <Refs>k__BackingField; //Field offset: 0x38

	public private string Code
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private String[] Lines
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override Script OwnerScript
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal List<SourceRef> Refs
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int SourceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal SourceCode(string name, string code, int sourceID, Script ownerScript) { }

	private int AdjustStrIndex(string str, int loc) { }

	[CompilerGenerated]
	public string get_Code() { }

	[CompilerGenerated]
	public String[] get_Lines() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public override Script get_OwnerScript() { }

	[CompilerGenerated]
	internal List<SourceRef> get_Refs() { }

	[CompilerGenerated]
	public int get_SourceID() { }

	public string GetCodeSnippet(SourceRef sourceCodeRef) { }

	[CompilerGenerated]
	private void set_Code(string value) { }

	[CompilerGenerated]
	private void set_Lines(String[] value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_OwnerScript(Script value) { }

	[CompilerGenerated]
	private void set_Refs(List<SourceRef> value) { }

	[CompilerGenerated]
	private void set_SourceID(int value) { }

}
