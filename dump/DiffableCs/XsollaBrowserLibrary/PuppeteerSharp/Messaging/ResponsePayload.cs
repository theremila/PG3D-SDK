namespace PuppeteerSharp.Messaging;

internal class ResponsePayload
{
	[CompilerGenerated]
	private Dictionary<String, String> <Headers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HttpStatusCode <Status>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SecurityDetails <SecurityDetails>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <FromDiskCache>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <FromServiceWorker>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private string <StatusText>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <RemoteIPAddress>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <RemotePort>k__BackingField; //Field offset: 0x40

	public bool FromDiskCache
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool FromServiceWorker
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<String, String> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonProperty("remoteIPAddress")]
	public string RemoteIPAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RemotePort
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SecurityDetails SecurityDetails
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HttpStatusCode Status
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string StatusText
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public bool get_FromDiskCache() { }

	[CompilerGenerated]
	public bool get_FromServiceWorker() { }

	[CompilerGenerated]
	public Dictionary<String, String> get_Headers() { }

	[CompilerGenerated]
	public string get_RemoteIPAddress() { }

	[CompilerGenerated]
	public int get_RemotePort() { }

	[CompilerGenerated]
	public SecurityDetails get_SecurityDetails() { }

	[CompilerGenerated]
	public HttpStatusCode get_Status() { }

	[CompilerGenerated]
	public string get_StatusText() { }

}
