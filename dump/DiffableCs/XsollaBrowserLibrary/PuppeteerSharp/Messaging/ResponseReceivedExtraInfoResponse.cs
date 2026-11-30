namespace PuppeteerSharp.Messaging;

internal class ResponseReceivedExtraInfoResponse
{
	[CompilerGenerated]
	private string <RequestId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HttpStatusCode <StatusCode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<String, String> <Headers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <HeadersText>k__BackingField; //Field offset: 0x28

	public Dictionary<String, String> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string HeadersText
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string RequestId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HttpStatusCode StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[CompilerGenerated]
	public Dictionary<String, String> get_Headers() { }

	[CompilerGenerated]
	public string get_HeadersText() { }

	[CompilerGenerated]
	public string get_RequestId() { }

	[CompilerGenerated]
	public HttpStatusCode get_StatusCode() { }

}
