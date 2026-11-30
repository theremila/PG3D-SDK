namespace PuppeteerSharp;

internal class TargetInfo
{
	[CompilerGenerated]
	private TargetType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Url>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <TargetId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <BrowserContextId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <OpenerId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <Attached>k__BackingField; //Field offset: 0x38

	[JsonProperty]
	public bool Attached
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonProperty]
	public string BrowserContextId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonProperty]
	public string OpenerId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonProperty]
	public string TargetId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonProperty]
	public TargetType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[JsonProperty]
	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public bool get_Attached() { }

	[CompilerGenerated]
	public string get_BrowserContextId() { }

	[CompilerGenerated]
	public string get_OpenerId() { }

	[CompilerGenerated]
	public string get_TargetId() { }

	[CompilerGenerated]
	public TargetType get_Type() { }

	[CompilerGenerated]
	public string get_Url() { }

}
