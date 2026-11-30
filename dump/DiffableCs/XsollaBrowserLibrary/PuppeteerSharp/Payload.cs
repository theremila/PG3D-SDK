namespace PuppeteerSharp;

internal class Payload
{
	[CompilerGenerated]
	private HttpMethod <Method>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <PostData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<String, String> <Headers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Url>k__BackingField; //Field offset: 0x28

	public Dictionary<String, String> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonConverter(typeof(HttpMethodConverter))]
	public HttpMethod Method
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string PostData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public Dictionary<String, String> get_Headers() { }

	[CompilerGenerated]
	public HttpMethod get_Method() { }

	[CompilerGenerated]
	public string get_PostData() { }

	[CompilerGenerated]
	public string get_Url() { }

}
