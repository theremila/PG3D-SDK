namespace BestHTTP;

public sealed class HTTPProxy
{
	[CompilerGenerated]
	private Uri <Address>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Credentials <Credentials>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsTransparent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <SendWholeUri>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private bool <NonTransparentForHTTPS>k__BackingField; //Field offset: 0x22

	public Uri Address
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Credentials Credentials
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsTransparent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NonTransparentForHTTPS
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool SendWholeUri
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public HTTPProxy(Uri address) { }

	public HTTPProxy(Uri address, Credentials credentials) { }

	public HTTPProxy(Uri address, Credentials credentials, bool isTransparent) { }

	public HTTPProxy(Uri address, Credentials credentials, bool isTransparent, bool sendWholeUri) { }

	public HTTPProxy(Uri address, Credentials credentials, bool isTransparent, bool sendWholeUri, bool nonTransparentForHTTPS) { }

	[CompilerGenerated]
	public Uri get_Address() { }

	[CompilerGenerated]
	public Credentials get_Credentials() { }

	[CompilerGenerated]
	public bool get_IsTransparent() { }

	[CompilerGenerated]
	public bool get_NonTransparentForHTTPS() { }

	[CompilerGenerated]
	public bool get_SendWholeUri() { }

	[CompilerGenerated]
	public void set_Address(Uri value) { }

	[CompilerGenerated]
	public void set_Credentials(Credentials value) { }

	[CompilerGenerated]
	public void set_IsTransparent(bool value) { }

	[CompilerGenerated]
	public void set_NonTransparentForHTTPS(bool value) { }

	[CompilerGenerated]
	public void set_SendWholeUri(bool value) { }

}
