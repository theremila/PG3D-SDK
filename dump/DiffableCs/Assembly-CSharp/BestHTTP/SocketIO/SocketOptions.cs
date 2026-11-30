namespace BestHTTP.SocketIO;

public sealed class SocketOptions
{
	[CompilerGenerated]
	private string <DebugName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private TransportTypes <ConnectWith>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <Reconnection>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <ReconnectionAttempts>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private TimeSpan <ReconnectionDelay>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private TimeSpan <ReconnectionDelayMax>k__BackingField; //Field offset: 0x30
	private float randomizationFactor; //Field offset: 0x38
	[CompilerGenerated]
	private TimeSpan <Timeout>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <AutoConnect>k__BackingField; //Field offset: 0x48
	private 东上丒东万丌世业丙<String, String> additionalQueryParams; //Field offset: 0x50
	[CompilerGenerated]
	private bool <QueryParamsOnlyForHandshake>k__BackingField; //Field offset: 0x58
	private string BuiltQueryParams; //Field offset: 0x60

	public 东上丒东万丌世业丙<String, String> AdditionalQueryParams
	{
		 get { } //Length: 5
		 set { } //Length: 270
	}

	public bool AutoConnect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TransportTypes ConnectWith
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string DebugName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool QueryParamsOnlyForHandshake
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float RandomizationFactor
	{
		 get { } //Length: 6
		 set { } //Length: 115
	}

	public bool Reconnection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ReconnectionAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TimeSpan ReconnectionDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TimeSpan ReconnectionDelayMax
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TimeSpan Timeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public SocketOptions() { }

	private void AdditionalQueryParams_CollectionChanged(object sender, 丈且业丅与与专丙一 e) { }

	internal string BuildQueryParams() { }

	public 东上丒东万丌世业丙<String, String> get_AdditionalQueryParams() { }

	[CompilerGenerated]
	public bool get_AutoConnect() { }

	[CompilerGenerated]
	public TransportTypes get_ConnectWith() { }

	[CompilerGenerated]
	public string get_DebugName() { }

	[CompilerGenerated]
	public bool get_QueryParamsOnlyForHandshake() { }

	public float get_RandomizationFactor() { }

	[CompilerGenerated]
	public bool get_Reconnection() { }

	[CompilerGenerated]
	public int get_ReconnectionAttempts() { }

	[CompilerGenerated]
	public TimeSpan get_ReconnectionDelay() { }

	[CompilerGenerated]
	public TimeSpan get_ReconnectionDelayMax() { }

	[CompilerGenerated]
	public TimeSpan get_Timeout() { }

	public void set_AdditionalQueryParams(东上丒东万丌世业丙<String, String> value) { }

	[CompilerGenerated]
	public void set_AutoConnect(bool value) { }

	[CompilerGenerated]
	public void set_ConnectWith(TransportTypes value) { }

	[CompilerGenerated]
	public void set_DebugName(string value) { }

	[CompilerGenerated]
	public void set_QueryParamsOnlyForHandshake(bool value) { }

	public void set_RandomizationFactor(float value) { }

	[CompilerGenerated]
	public void set_Reconnection(bool value) { }

	[CompilerGenerated]
	public void set_ReconnectionAttempts(int value) { }

	[CompilerGenerated]
	public void set_ReconnectionDelay(TimeSpan value) { }

	[CompilerGenerated]
	public void set_ReconnectionDelayMax(TimeSpan value) { }

	[CompilerGenerated]
	public void set_Timeout(TimeSpan value) { }

}
