namespace ExitGames.Client.Photon;

public abstract class IPhotonSocket
{
	protected private PeerBase peerBase; //Field offset: 0x10
	protected readonly ConnectionProtocol Protocol; //Field offset: 0x18
	public bool PollReceive; //Field offset: 0x19
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PhotonSocketState <State>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <ServerAddress>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <ServerPort>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <AddressResolvedAsIpv6>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <UrlProtocol>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <UrlPath>k__BackingField; //Field offset: 0x38

	public private bool AddressResolvedAsIpv6
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool Connected
	{
		 get { } //Length: 10
	}

	protected IPhotonPeerListener Listener
	{
		 get { } //Length: 29
	}

	protected private int MTU
	{
		private get { } //Length: 29
	}

	public string ServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int ServerPort
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PhotonSocketState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected string UrlPath
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected string UrlProtocol
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IPhotonSocket(PeerBase peerBase) { }

	[CompilerGenerated]
	private void <HandleException>b__43_0() { }

	public override bool Connect() { }

	public abstract bool Disconnect() { }

	public void EnqueueDebugReturn(DebugLevel debugLevel, string message) { }

	[CompilerGenerated]
	public bool get_AddressResolvedAsIpv6() { }

	public bool get_Connected() { }

	protected IPhotonPeerListener get_Listener() { }

	protected private int get_MTU() { }

	[CompilerGenerated]
	public string get_ServerAddress() { }

	[CompilerGenerated]
	public int get_ServerPort() { }

	[CompilerGenerated]
	public PhotonSocketState get_State() { }

	protected private static IPAddress GetIpAddress(string address) { }

	protected private void HandleException(StatusCode statusCode) { }

	public void HandleReceivedDatagram(Byte[] inBuffer, int length, bool willBeReused) { }

	protected private bool IsIpv6SimpleCheck(IPAddress address) { }

	public abstract PhotonSocketError Receive(out Byte[] data) { }

	public bool ReportDebugOfLevel(DebugLevel levelOfMessage) { }

	public abstract PhotonSocketError Send(Byte[] data, int length) { }

	[CompilerGenerated]
	protected private void set_AddressResolvedAsIpv6(bool value) { }

	[CompilerGenerated]
	protected void set_ServerAddress(string value) { }

	[CompilerGenerated]
	protected void set_ServerPort(int value) { }

	[CompilerGenerated]
	protected void set_State(PhotonSocketState value) { }

	[CompilerGenerated]
	protected void set_UrlPath(string value) { }

	[CompilerGenerated]
	protected void set_UrlProtocol(string value) { }

	protected private bool TryParseAddress(string url, out string address, out ushort port, out string urlProtocol, out string urlPath) { }

}
