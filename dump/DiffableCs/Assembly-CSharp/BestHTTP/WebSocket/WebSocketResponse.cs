namespace BestHTTP.WebSocket;

public sealed class WebSocketResponse : HTTPResponse, IHeartbeat, IProtocol
{
	public static int RTTBufferCapacity; //Field offset: 0x0
	[CompilerGenerated]
	private WebSocket <WebSocket>k__BackingField; //Field offset: 0xD8
	public Action<WebSocketResponse, String> OnText; //Field offset: 0xE0
	public Action<WebSocketResponse, Byte[]> OnBinary; //Field offset: 0xE8
	public Action<WebSocketResponse, WebSocketFrameReader> OnIncompleteFrame; //Field offset: 0xF0
	public Action<WebSocketResponse, UInt16, String> OnClosed; //Field offset: 0xF8
	[CompilerGenerated]
	private TimeSpan <PingFrequnecy>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private ushort <MaxFragmentSize>k__BackingField; //Field offset: 0x108
	private int _bufferedAmount; //Field offset: 0x10C
	[CompilerGenerated]
	private int <Latency>k__BackingField; //Field offset: 0x110
	private List<WebSocketFrameReader> IncompleteFrames; //Field offset: 0x118
	private List<WebSocketFrameReader> CompletedFrames; //Field offset: 0x120
	private List<WebSocketFrameReader> frameCache; //Field offset: 0x128
	private WebSocketFrameReader CloseFrame; //Field offset: 0x130
	private object FrameLock; //Field offset: 0x138
	private object SendLock; //Field offset: 0x140
	private List<WebSocketFrame> unsentFrames; //Field offset: 0x148
	private AutoResetEvent newFrameSignal; //Field offset: 0x150
	private bool sendThreadCreated; //Field offset: 0x158
	private bool closeSent; //Field offset: 0x159
	private bool closed; //Field offset: 0x15A
	private DateTime lastPing; //Field offset: 0x160
	private DateTime lastMessage; //Field offset: 0x168
	private CircularBuffer<Int32> rtts; //Field offset: 0x170

	public int BufferedAmount
	{
		 get { } //Length: 7
	}

	public override bool IsClosed
	{
		 get { } //Length: 27
	}

	public private int Latency
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private ushort MaxFragmentSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private TimeSpan PingFrequnecy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public internal WebSocket WebSocket
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	private static WebSocketResponse() { }

	internal WebSocketResponse(HTTPRequest request, Stream stream, bool isStreamed, bool isFromCache) { }

	private override void BestHTTP.Extensions.IHeartbeat.OnHeartbeatUpdate(TimeSpan dif) { }

	private override void BestHTTP.IProtocol.HandleEvents() { }

	private int CalculateLatency() { }

	public void Close(ushort code, string msg) { }

	public void Close() { }

	internal void CloseStream() { }

	private void CloseWithError(string message) { }

	public int get_BufferedAmount() { }

	public override bool get_IsClosed() { }

	[CompilerGenerated]
	public int get_Latency() { }

	[CompilerGenerated]
	public ushort get_MaxFragmentSize() { }

	[CompilerGenerated]
	public TimeSpan get_PingFrequnecy() { }

	[CompilerGenerated]
	public WebSocket get_WebSocket() { }

	public void Insert(WebSocketFrame frame) { }

	private void OnApplicationForegroundStateChanged(bool isPaused) { }

	private void ReceiveThreadFunc(object param) { }

	public void Send(string message) { }

	public void Send(WebSocketFrame frame) { }

	public void Send(Byte[] data) { }

	public void Send(Byte[] data, ulong offset, ulong count) { }

	public void SendNow(WebSocketFrame frame) { }

	private void SendPing() { }

	private void SendThreadFunc(object param) { }

	[CompilerGenerated]
	private void set_Latency(int value) { }

	[CompilerGenerated]
	private void set_MaxFragmentSize(ushort value) { }

	[CompilerGenerated]
	private void set_PingFrequnecy(TimeSpan value) { }

	[CompilerGenerated]
	internal void set_WebSocket(WebSocket value) { }

	public void StartPinging(int frequency) { }

	internal void StartReceive() { }

}
