namespace PuppeteerSharp.Messaging;

internal class ConnectionResponse
{
	[CompilerGenerated]
	private Nullable<Int32> <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ConnectionError <Error>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private JObject <Result>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Method>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private JToken <Params>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <SessionId>k__BackingField; //Field offset: 0x38

	public ConnectionError Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<Int32> Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Method
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JToken Params
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JObject Result
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public ConnectionError get_Error() { }

	[CompilerGenerated]
	public Nullable<Int32> get_Id() { }

	[CompilerGenerated]
	public string get_Method() { }

	[CompilerGenerated]
	public JToken get_Params() { }

	[CompilerGenerated]
	public JObject get_Result() { }

	[CompilerGenerated]
	public string get_SessionId() { }

}
