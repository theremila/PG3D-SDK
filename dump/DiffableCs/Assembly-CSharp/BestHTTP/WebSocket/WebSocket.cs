namespace BestHTTP.WebSocket;

public sealed class WebSocket
{
	[CompilerGenerated]
	private WebSocketStates <State>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <StartPingThread>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private int <PingFrequency>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private TimeSpan <CloseAfterNoMesssage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private HTTPRequest <InternalRequest>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IExtension[] <Extensions>k__BackingField; //Field offset: 0x28
	public OnWebSocketOpenDelegate OnOpen; //Field offset: 0x30
	public OnWebSocketMessageDelegate OnMessage; //Field offset: 0x38
	public OnWebSocketBinaryDelegate OnBinary; //Field offset: 0x40
	public OnWebSocketClosedDelegate OnClosed; //Field offset: 0x48
	public OnWebSocketErrorDelegate OnError; //Field offset: 0x50
	public OnWebSocketErrorDescriptionDelegate OnErrorDesc; //Field offset: 0x58
	public OnWebSocketIncompleteFrameDelegate OnIncompleteFrame; //Field offset: 0x60
	private bool requestSent; //Field offset: 0x68
	private WebSocketResponse webSocket; //Field offset: 0x70

	public int BufferedAmount
	{
		 get { } //Length: 29
	}

	public TimeSpan CloseAfterNoMesssage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public private IExtension[] Extensions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HTTPRequest InternalRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsOpen
	{
		 get { } //Length: 54
	}

	public int Latency
	{
		 get { } //Length: 196
	}

	public int PingFrequency
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool StartPingThread
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private WebSocketStates State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public WebSocket(Uri uri) { }

	public WebSocket(Uri uri, string origin, string protocol, IExtension[] extensions) { }

	[CompilerGenerated]
	private void <OnInternalRequestUpgraded>b__42_0(WebSocketResponse ws, string msg) { }

	[CompilerGenerated]
	private void <OnInternalRequestUpgraded>b__42_1(WebSocketResponse ws, Byte[] bin) { }

	[CompilerGenerated]
	private void <OnInternalRequestUpgraded>b__42_2(WebSocketResponse ws, ushort code, string msg) { }

	[CompilerGenerated]
	private void <OnInternalRequestUpgraded>b__42_3(WebSocketResponse ws, WebSocketFrameReader frame) { }

	public void Close(ushort code, string message) { }

	public void Close() { }

	public static Byte[] EncodeCloseData(ushort code, string message) { }

	public int get_BufferedAmount() { }

	[CompilerGenerated]
	public TimeSpan get_CloseAfterNoMesssage() { }

	[CompilerGenerated]
	public IExtension[] get_Extensions() { }

	[CompilerGenerated]
	public HTTPRequest get_InternalRequest() { }

	public bool get_IsOpen() { }

	public int get_Latency() { }

	[CompilerGenerated]
	public int get_PingFrequency() { }

	[CompilerGenerated]
	public bool get_StartPingThread() { }

	[CompilerGenerated]
	public WebSocketStates get_State() { }

	private string GetSecKey(Object[] from) { }

	private void OnInternalRequestCallback(HTTPRequest req, HTTPResponse resp) { }

	private void OnInternalRequestUpgraded(HTTPRequest req, HTTPResponse resp) { }

	public void Open() { }

	public void Send(string message) { }

	public void Send(Byte[] buffer) { }

	public void Send(Byte[] buffer, ulong offset, ulong count) { }

	public void Send(WebSocketFrame frame) { }

	[CompilerGenerated]
	public void set_CloseAfterNoMesssage(TimeSpan value) { }

	[CompilerGenerated]
	private void set_Extensions(IExtension[] value) { }

	[CompilerGenerated]
	private void set_InternalRequest(HTTPRequest value) { }

	[CompilerGenerated]
	public void set_PingFrequency(int value) { }

	[CompilerGenerated]
	public void set_StartPingThread(bool value) { }

	[CompilerGenerated]
	private void set_State(WebSocketStates value) { }

}
