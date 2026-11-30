namespace BestHTTP.SocketIO.Transports;

internal sealed class WebSocketTransport : ITransport
{
	[CompilerGenerated]
	private TransportStates <State>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SocketManager <Manager>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private WebSocket <Implementation>k__BackingField; //Field offset: 0x20
	private Packet PacketWithAttachment; //Field offset: 0x28
	private Byte[] Buffer; //Field offset: 0x30

	public private WebSocket Implementation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool IsPollingInProgress
	{
		 get { } //Length: 3
	}

	public override bool IsRequestInProgress
	{
		 get { } //Length: 3
	}

	public private override SocketManager Manager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override TransportStates State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override TransportTypes Type
	{
		 get { } //Length: 6
	}

	public WebSocketTransport(SocketManager manager) { }

	public override void Close() { }

	[CompilerGenerated]
	public WebSocket get_Implementation() { }

	public override bool get_IsPollingInProgress() { }

	public override bool get_IsRequestInProgress() { }

	[CompilerGenerated]
	public override SocketManager get_Manager() { }

	[CompilerGenerated]
	public override TransportStates get_State() { }

	public override TransportTypes get_Type() { }

	private void LogRecieve(Packet packet) { }

	private void LogSend(Packet packet, StringBuilder sendLog) { }

	private void OnBinary(WebSocket ws, Byte[] data) { }

	private void OnClosed(WebSocket ws, ushort code, string message) { }

	private void OnError(WebSocket ws, Exception ex) { }

	private void OnMessage(WebSocket ws, string message) { }

	private void OnOpen(WebSocket ws) { }

	private void OnPacket(Packet packet) { }

	public override void Open() { }

	public override void Poll() { }

	public override void Send(Packet packet) { }

	public override void Send(List<Packet> packets) { }

	[CompilerGenerated]
	private void set_Implementation(WebSocket value) { }

	[CompilerGenerated]
	private void set_Manager(SocketManager value) { }

	[CompilerGenerated]
	private void set_State(TransportStates value) { }

}
