namespace BestHTTP.SocketIO;

[DefaultMember("Item")]
public sealed class SocketManager : IHeartbeat, IManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Byte, Byte, Byte> <>9__76_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal byte <BestHTTP.SocketIO.IManager.OnTransportConnected>b__76_0(byte b1, byte b2) { }

	}

	internal enum States : int
	{
		Initial = 0,
		Closed = 1,
		Opening = 2,
		Open = 3,
		Paused = 4,
		Reconnecting = 5,
	}

	public static IJsonEncoder DefaultEncoder; //Field offset: 0x0
	public const int MinProtocolVersion; //Field offset: 0x0
	private States state; //Field offset: 0x10
	[CompilerGenerated]
	private SocketOptions <Options>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <InSoftDisconnect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Uri <Uri>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private HandshakeData <Handshake>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ITransport <Transport>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ulong <RequestCounter>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <ReconnectAttempts>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private IJsonEncoder <Encoder>k__BackingField; //Field offset: 0x50
	private int nextAckId; //Field offset: 0x58
	[CompilerGenerated]
	private States <PreviousState>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private ITransport <UpgradingTransport>k__BackingField; //Field offset: 0x60
	private Dictionary<String, Socket> Namespaces; //Field offset: 0x68
	private List<Socket> Sockets; //Field offset: 0x70
	private List<Packet> OfflinePackets; //Field offset: 0x78
	private DateTime LastHeartbeat; //Field offset: 0x80
	private DateTime ReconnectAt; //Field offset: 0x88
	private DateTime ConnectionStarted; //Field offset: 0x90
	private bool closing; //Field offset: 0x98
	private bool IsWaitingPong; //Field offset: 0x99
	private 丙一丁丆七下丑丘丐 _extras; //Field offset: 0xA0

	public IJsonEncoder Encoder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal 丙一丁丆七下丑丘丐 Extras
	{
		internal get { } //Length: 139
	}

	public private HandshakeData Handshake
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool InSoftDisconnect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Socket Item
	{
		 get { } //Length: 8
	}

	internal int NextAckId
	{
		internal get { } //Length: 11
	}

	public private SocketOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal States PreviousState
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int ReconnectAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public internal ulong RequestCounter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public Socket Socket
	{
		 get { } //Length: 60
	}

	public private States State
	{
		 get { } //Length: 4
		private set { } //Length: 10
	}

	internal uint Timestamp
	{
		internal get { } //Length: 209
	}

	public private ITransport Transport
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal ITransport UpgradingTransport
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public private Uri Uri
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static SocketManager() { }

	public SocketManager(Uri uri) { }

	public SocketManager(Uri uri, SocketOptions options) { }

	private override void BestHTTP.Extensions.IHeartbeat.OnHeartbeatUpdate(TimeSpan dif) { }

	private override void BestHTTP.SocketIO.IManager.Close(bool removeSockets) { }

	private override void BestHTTP.SocketIO.IManager.EmitAll(string eventName, Object[] args) { }

	private override void BestHTTP.SocketIO.IManager.EmitError(SocketIOErrors errCode, string msg) { }

	private override void BestHTTP.SocketIO.IManager.EmitEvent(SocketIOEventTypes type, Object[] args) { }

	private override void BestHTTP.SocketIO.IManager.EmitEvent(string eventName, Object[] args) { }

	private override void BestHTTP.SocketIO.IManager.OnPacket(Packet packet) { }

	private override bool BestHTTP.SocketIO.IManager.OnTransportConnected(ITransport trans) { }

	private override void BestHTTP.SocketIO.IManager.OnTransportError(ITransport trans, string err) { }

	private override void BestHTTP.SocketIO.IManager.OnTransportProbed(ITransport trans) { }

	private override void BestHTTP.SocketIO.IManager.Remove(Socket socket) { }

	private override void BestHTTP.SocketIO.IManager.SendPacket(Packet packet) { }

	private override void BestHTTP.SocketIO.IManager.TryToReconnect() { }

	public void Close() { }

	public void EmitAll(string eventName, Object[] args) { }

	[CompilerGenerated]
	public IJsonEncoder get_Encoder() { }

	internal 丙一丁丆七下丑丘丐 get_Extras() { }

	[CompilerGenerated]
	public HandshakeData get_Handshake() { }

	[CompilerGenerated]
	public bool get_InSoftDisconnect() { }

	public Socket get_Item(string nsp) { }

	internal int get_NextAckId() { }

	[CompilerGenerated]
	public SocketOptions get_Options() { }

	[CompilerGenerated]
	internal States get_PreviousState() { }

	[CompilerGenerated]
	public int get_ReconnectAttempts() { }

	[CompilerGenerated]
	public ulong get_RequestCounter() { }

	public Socket get_Socket() { }

	public States get_State() { }

	internal uint get_Timestamp() { }

	[CompilerGenerated]
	public ITransport get_Transport() { }

	[CompilerGenerated]
	internal ITransport get_UpgradingTransport() { }

	[CompilerGenerated]
	public Uri get_Uri() { }

	public Socket GetSocket(string nsp) { }

	public Socket GetSocket() { }

	public void Open() { }

	private ITransport SelectTransport() { }

	private void SendOfflinePackets() { }

	[CompilerGenerated]
	public void set_Encoder(IJsonEncoder value) { }

	[CompilerGenerated]
	private void set_Handshake(HandshakeData value) { }

	[CompilerGenerated]
	private void set_InSoftDisconnect(bool value) { }

	[CompilerGenerated]
	private void set_Options(SocketOptions value) { }

	[CompilerGenerated]
	private void set_PreviousState(States value) { }

	[CompilerGenerated]
	private void set_ReconnectAttempts(int value) { }

	[CompilerGenerated]
	internal void set_RequestCounter(ulong value) { }

	private void set_State(States value) { }

	[CompilerGenerated]
	private void set_Transport(ITransport value) { }

	[CompilerGenerated]
	internal void set_UpgradingTransport(ITransport value) { }

	[CompilerGenerated]
	private void set_Uri(Uri value) { }

	public virtual string ToString() { }

}
