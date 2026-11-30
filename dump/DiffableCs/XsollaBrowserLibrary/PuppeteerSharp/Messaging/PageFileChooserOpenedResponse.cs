namespace PuppeteerSharp.Messaging;

internal class PageFileChooserOpenedResponse
{
	[CompilerGenerated]
	private string <Mode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <FrameId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private object <BackendNodeId>k__BackingField; //Field offset: 0x20

	public object BackendNodeId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string FrameId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Mode
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public object get_BackendNodeId() { }

	[CompilerGenerated]
	public string get_FrameId() { }

	[CompilerGenerated]
	public string get_Mode() { }

}
