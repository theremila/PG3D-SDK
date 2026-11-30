namespace WebSocketSharp;

public class WebSocket : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17
	{
		public Action receive; //Field offset: 0x10
		public WebSocket <>4__this; //Field offset: 0x18

		public <>c__DisplayClass17() { }

		public void <startReceiving>b__14() { }

		public void <startReceiving>b__15(WebSocketFrame frame) { }

		private void <startReceiving>b__16(Exception ex) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1a
	{
		public string method; //Field offset: 0x10

		public <>c__DisplayClass1a() { }

		public bool <validateSecWebSocketExtensionsServerHeader>b__19(string t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1d
	{
		public string value; //Field offset: 0x10

		public <>c__DisplayClass1d() { }

		public bool <validateSecWebSocketProtocolServerHeader>b__1c(string p) { }

	}

	internal static readonly Byte[] EmptyBytes; //Field offset: 0x0
	internal static readonly int FragmentLength; //Field offset: 0x8
	internal static readonly RandomNumberGenerator RandomNumber; //Field offset: 0x10
	private AuthenticationChallenge _authChallenge; //Field offset: 0x10
	private string _base64Key; //Field offset: 0x18
	private bool _client; //Field offset: 0x20
	private Action _closeContext; //Field offset: 0x28
	private CompressionMethod _compression; //Field offset: 0x30
	private WebSocketContext _context; //Field offset: 0x38
	private CookieCollection _cookies; //Field offset: 0x40
	private NetworkCredential _credentials; //Field offset: 0x48
	private bool _emitOnPing; //Field offset: 0x50
	private bool _enableRedirection; //Field offset: 0x51
	private AutoResetEvent _exitReceiving; //Field offset: 0x58
	private string _extensions; //Field offset: 0x60
	private bool _extensionsRequested; //Field offset: 0x68
	private object _forConn; //Field offset: 0x70
	private object _forMessageEventQueue; //Field offset: 0x78
	private object _forSend; //Field offset: 0x80
	private MemoryStream _fragmentsBuffer; //Field offset: 0x88
	private bool _fragmentsCompressed; //Field offset: 0x90
	private Opcode _fragmentsOpcode; //Field offset: 0x91
	private bool _inContinuation; //Field offset: 0x92
	private bool _inMessage; //Field offset: 0x93
	private Logger _logger; //Field offset: 0x98
	private Action<MessageEventArgs> _message; //Field offset: 0xA0
	private Queue<MessageEventArgs> _messageEventQueue; //Field offset: 0xA8
	private uint _nonceCount; //Field offset: 0xB0
	private string _origin; //Field offset: 0xB8
	private bool _preAuth; //Field offset: 0xC0
	private string _protocol; //Field offset: 0xC8
	private String[] _protocols; //Field offset: 0xD0
	private bool _protocolsRequested; //Field offset: 0xD8
	private NetworkCredential _proxyCredentials; //Field offset: 0xE0
	private Uri _proxyUri; //Field offset: 0xE8
	private WebSocketState _readyState; //Field offset: 0xF0
	private AutoResetEvent _receivePong; //Field offset: 0xF8
	private bool _secure; //Field offset: 0x100
	private ClientSslConfiguration _sslConfig; //Field offset: 0x108
	private Stream _stream; //Field offset: 0x110
	private TcpClient _tcpClient; //Field offset: 0x118
	private Uri _uri; //Field offset: 0x120
	private TimeSpan _waitTime; //Field offset: 0x128
	private EventHandler<CloseEventArgs> OnClose; //Field offset: 0x130
	private EventHandler<ErrorEventArgs> OnError; //Field offset: 0x138
	private EventHandler<MessageEventArgs> OnMessage; //Field offset: 0x140
	private EventHandler OnOpen; //Field offset: 0x148

	public event EventHandler<CloseEventArgs> OnClose
	{
		 add { } //Length: 186
		 remove { } //Length: 186
	}

	public event EventHandler<ErrorEventArgs> OnError
	{
		 add { } //Length: 186
		 remove { } //Length: 186
	}

	public event EventHandler<MessageEventArgs> OnMessage
	{
		 add { } //Length: 186
		 remove { } //Length: 186
	}

	public event EventHandler OnOpen
	{
		 add { } //Length: 162
		 remove { } //Length: 162
	}

	internal bool HasMessage
	{
		internal get { } //Length: 161
	}

	public bool IsAlive
	{
		 get { } //Length: 274
	}

	public ClientSslConfiguration SslConfiguration
	{
		 get { } //Length: 178
	}

	private static WebSocket() { }

	public WebSocket(string url, String[] protocols) { }

	[CompilerGenerated]
	private void <open>b__f(IAsyncResult ar) { }

	public void add_OnClose(EventHandler<CloseEventArgs> value) { }

	public void add_OnError(EventHandler<ErrorEventArgs> value) { }

	public void add_OnMessage(EventHandler<MessageEventArgs> value) { }

	public void add_OnOpen(EventHandler value) { }

	private bool checkHandshakeResponse(HttpResponse response, out string message) { }

	private bool checkIfAvailable(bool client, bool server, bool connecting, bool open, bool closing, bool closed, out string message) { }

	private bool checkIfAvailable(bool connecting, bool open, bool closing, bool closed, out string message) { }

	private bool checkReceivedFrame(WebSocketFrame frame, out string message) { }

	internal static string CheckSendParameter(string data) { }

	private void close(CloseEventArgs e, bool send, bool receive, bool received) { }

	public void Close() { }

	private bool closeHandshake(Byte[] frameAsBytes, bool receive, bool received) { }

	private bool connect() { }

	public void Connect() { }

	internal static string CreateBase64Key() { }

	private string createExtensions() { }

	private HttpRequest createHandshakeRequest() { }

	internal static string CreateResponseKey(string base64Key) { }

	private bool doHandshake() { }

	private void enqueueToMessageEventQueue(MessageEventArgs e) { }

	private void error(string message, Exception exception) { }

	private void fatal(string message, Exception exception) { }

	private void fatal(string message, CloseStatusCode code) { }

	internal bool get_HasMessage() { }

	public bool get_IsAlive() { }

	public ClientSslConfiguration get_SslConfiguration() { }

	private void init() { }

	private void message() { }

	private void messagec(MessageEventArgs e) { }

	private void open() { }

	internal bool Ping(Byte[] frameAsBytes, TimeSpan timeout) { }

	public bool Ping() { }

	private bool processCloseFrame(WebSocketFrame frame) { }

	private void processCookies(CookieCollection cookies) { }

	private bool processDataFrame(WebSocketFrame frame) { }

	private bool processFragmentFrame(WebSocketFrame frame) { }

	private bool processPingFrame(WebSocketFrame frame) { }

	private bool processPongFrame(WebSocketFrame frame) { }

	private bool processReceivedFrame(WebSocketFrame frame) { }

	private void processSecWebSocketExtensionsServerHeader(string value) { }

	private bool processUnsupportedFrame(WebSocketFrame frame) { }

	private void releaseClientResources() { }

	private void releaseCommonResources() { }

	private void releaseResources() { }

	private void releaseServerResources() { }

	public void remove_OnClose(EventHandler<CloseEventArgs> value) { }

	public void remove_OnError(EventHandler<ErrorEventArgs> value) { }

	public void remove_OnMessage(EventHandler<MessageEventArgs> value) { }

	public void remove_OnOpen(EventHandler value) { }

	private bool send(Fin fin, Opcode opcode, Byte[] data, bool compressed) { }

	private bool send(Opcode opcode, Stream stream, bool compressed) { }

	private bool send(Opcode opcode, Stream stream) { }

	private bool send(Byte[] frameAsBytes) { }

	public void Send(string data) { }

	private bool sendBytes(Byte[] bytes) { }

	private HttpResponse sendHandshakeRequest() { }

	private HttpResponse sendHttpRequest(HttpRequest request, int millisecondsTimeout) { }

	private void sendProxyConnectRequest() { }

	private void setClientStream() { }

	private void startReceiving() { }

	private override void System.IDisposable.Dispose() { }

	private bool validateSecWebSocketAcceptHeader(string value) { }

	private bool validateSecWebSocketExtensionsServerHeader(string value) { }

	private bool validateSecWebSocketProtocolServerHeader(string value) { }

	private bool validateSecWebSocketVersionServerHeader(string value) { }

}
