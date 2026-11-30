namespace PuppeteerSharp.Messaging;

internal class ResponseReceivedResponse
{
	[CompilerGenerated]
	private string <RequestId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ResponsePayload <Response>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HasExtraInfo>k__BackingField; //Field offset: 0x20

	public bool HasExtraInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string RequestId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ResponsePayload Response
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public bool get_HasExtraInfo() { }

	[CompilerGenerated]
	public string get_RequestId() { }

	[CompilerGenerated]
	public ResponsePayload get_Response() { }

}
