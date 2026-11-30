namespace PuppeteerSharp.Messaging;

internal class RequestWillBeSentPayload
{
	[CompilerGenerated]
	private string <RequestId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <LoaderId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Payload <Request>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ResponsePayload <RedirectResponse>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ResourceType <Type>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <FrameId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <RedirectHasExtraInfo>k__BackingField; //Field offset: 0x40

	public string FrameId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string LoaderId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool RedirectHasExtraInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ResponsePayload RedirectResponse
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Payload Request
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string RequestId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ResourceType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[CompilerGenerated]
	public string get_FrameId() { }

	[CompilerGenerated]
	public string get_LoaderId() { }

	[CompilerGenerated]
	public bool get_RedirectHasExtraInfo() { }

	[CompilerGenerated]
	public ResponsePayload get_RedirectResponse() { }

	[CompilerGenerated]
	public Payload get_Request() { }

	[CompilerGenerated]
	public string get_RequestId() { }

	[CompilerGenerated]
	public ResourceType get_Type() { }

}
