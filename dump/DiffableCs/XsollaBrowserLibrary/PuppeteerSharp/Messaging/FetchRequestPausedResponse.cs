namespace PuppeteerSharp.Messaging;

internal class FetchRequestPausedResponse
{
	[CompilerGenerated]
	private string <RequestId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Payload <Request>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <NetworkId>k__BackingField; //Field offset: 0x20

	public string NetworkId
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

	[CompilerGenerated]
	public string get_NetworkId() { }

	[CompilerGenerated]
	public Payload get_Request() { }

	[CompilerGenerated]
	public string get_RequestId() { }

}
