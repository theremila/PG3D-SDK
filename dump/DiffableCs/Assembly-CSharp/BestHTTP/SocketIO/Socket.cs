namespace BestHTTP.SocketIO;

public sealed class Socket : ISocket
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, Boolean> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Emit>b__28_0(object x) { }

	}

	[CompilerGenerated]
	private SocketManager <Manager>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Namespace>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsOpen>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <AutoDecodePayload>k__BackingField; //Field offset: 0x29
	private Dictionary<Int32, SocketIOAckCallback> AckCallbacks; //Field offset: 0x30
	private EventTable EventCallbacks; //Field offset: 0x38
	private List<Object> arguments; //Field offset: 0x40

	public bool AutoDecodePayload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private SocketManager Manager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string Namespace
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal Socket(string nsp, SocketManager manager) { }

	private override void BestHTTP.SocketIO.ISocket.Disconnect(bool remove) { }

	private override void BestHTTP.SocketIO.ISocket.EmitError(SocketIOErrors errCode, string msg) { }

	private override void BestHTTP.SocketIO.ISocket.EmitEvent(string eventName, Object[] args) { }

	private override void BestHTTP.SocketIO.ISocket.EmitEvent(SocketIOEventTypes type, Object[] args) { }

	private override void BestHTTP.SocketIO.ISocket.OnPacket(Packet packet) { }

	private override void BestHTTP.SocketIO.ISocket.Open() { }

	public void Disconnect() { }

	public Socket Emit(string eventName, SocketIOAckCallback callback, Object[] args) { }

	public Socket Emit(string eventName, Object[] args) { }

	public Socket EmitAck(Packet originalPacket, Object[] args) { }

	[CompilerGenerated]
	public bool get_AutoDecodePayload() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public bool get_IsOpen() { }

	[CompilerGenerated]
	public SocketManager get_Manager() { }

	[CompilerGenerated]
	public string get_Namespace() { }

	public void Off(string eventName, SocketIOCallback callback) { }

	public void Off(SocketIOEventTypes type, SocketIOCallback callback) { }

	public void Off(SocketIOEventTypes type) { }

	public void Off(string eventName) { }

	public void Off() { }

	public void On(string eventName, SocketIOCallback callback) { }

	public void On(SocketIOEventTypes type, SocketIOCallback callback, bool autoDecodePayload) { }

	public void On(string eventName, SocketIOCallback callback, bool autoDecodePayload) { }

	public void On(SocketIOEventTypes type, SocketIOCallback callback) { }

	public void Once(SocketIOEventTypes type, SocketIOCallback callback) { }

	public void Once(string eventName, SocketIOCallback callback, bool autoDecodePayload) { }

	public void Once(SocketIOEventTypes type, SocketIOCallback callback, bool autoDecodePayload) { }

	public void Once(string eventName, SocketIOCallback callback) { }

	private void OnTransportOpen(Socket socket, Packet packet, Object[] args) { }

	[CompilerGenerated]
	public void set_AutoDecodePayload(bool value) { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	[CompilerGenerated]
	private void set_IsOpen(bool value) { }

	[CompilerGenerated]
	private void set_Manager(SocketManager value) { }

	[CompilerGenerated]
	private void set_Namespace(string value) { }

}
