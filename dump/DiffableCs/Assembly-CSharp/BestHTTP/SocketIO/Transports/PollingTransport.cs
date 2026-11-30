namespace BestHTTP.SocketIO.Transports;

internal sealed class PollingTransport : ITransport
{
	private enum PayloadTypes : byte
	{
		Text = 0,
		Binary = 1,
	}

	[CompilerGenerated]
	private TransportStates <State>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SocketManager <Manager>k__BackingField; //Field offset: 0x18
	private HTTPRequest LastRequest; //Field offset: 0x20
	private HTTPRequest PollRequest; //Field offset: 0x28
	private Packet PacketWithAttachment; //Field offset: 0x30
	private List<Packet> lonelyPacketList; //Field offset: 0x38

	public override bool IsPollingInProgress
	{
		 get { } //Length: 9
	}

	public override bool IsRequestInProgress
	{
		 get { } //Length: 9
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
		 get { } //Length: 3
	}

	public PollingTransport(SocketManager manager) { }

	public override void Close() { }

	public override bool get_IsPollingInProgress() { }

	public override bool get_IsRequestInProgress() { }

	[CompilerGenerated]
	public override SocketManager get_Manager() { }

	[CompilerGenerated]
	public override TransportStates get_State() { }

	public override TransportTypes get_Type() { }

	private void OnPacket(Packet packet) { }

	private void OnPollRequestFinished(HTTPRequest req, HTTPResponse resp) { }

	private void OnRequestFinished(HTTPRequest req, HTTPResponse resp) { }

	public override void Open() { }

	private void ParseResponse(HTTPResponse resp) { }

	public override void Poll() { }

	public override void Send(List<Packet> packets) { }

	public override void Send(Packet packet) { }

	[CompilerGenerated]
	private void set_Manager(SocketManager value) { }

	[CompilerGenerated]
	private void set_State(TransportStates value) { }

}
