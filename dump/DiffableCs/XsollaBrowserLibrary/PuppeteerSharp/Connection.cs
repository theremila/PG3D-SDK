namespace PuppeteerSharp;

internal class Connection : IDisposable, ICDPConnection
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public Connection <>4__this; //Field offset: 0x10
		public MessageReceivedEventArgs e; //Field offset: 0x18

		public <>c__DisplayClass58_0() { }

		internal Task <Transport_MessageReceived>b__0() { }

	}

	[CompilerGenerated]
	private struct <Create>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Connection> <>t__builder; //Field offset: 0x8
		public IConnectionOptions connectionOptions; //Field offset: 0x20
		public string url; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public ILoggerFactory loggerFactory; //Field offset: 0x38
		private ConfiguredTaskAwaiter<IConnectionTransport> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateSessionAsync>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<CDPSession> <>t__builder; //Field offset: 0x8
		public bool isAutoAttachEmulated; //Field offset: 0x20
		public Connection <>4__this; //Field offset: 0x28
		public TargetInfo targetInfo; //Field offset: 0x30
		private ConfiguredTaskAwaiter<TargetAttachToTargetResponse> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<CDPSession> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessMessage>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public MessageReceivedEventArgs e; //Field offset: 0x20
		public Connection <>4__this; //Field offset: 0x28
		private string <response>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JObject> <>t__builder; //Field offset: 0x8
		public Connection <>4__this; //Field offset: 0x20
		public string method; //Field offset: 0x28
		public bool waitForCallback; //Field offset: 0x30
		public object args; //Field offset: 0x38
		private MessageTask <callback>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter<JObject> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Connection <>4__this; //Field offset: 0x0
		public string method; //Field offset: 0x0
		public object args; //Field offset: 0x0
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Transport_MessageReceived>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Connection <>4__this; //Field offset: 0x28
		public MessageReceivedEventArgs e; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Obsolete("Use WebSocketTransport.DefaultWebSocketFactory instead")]
	public static readonly WebSocketFactory DefaultWebSocketFactory; //Field offset: 0x0
	private readonly ILogger _logger; //Field offset: 0x10
	private readonly TaskQueue _callbackQueue; //Field offset: 0x18
	private readonly ConcurrentDictionary<Int32, MessageTask> _callbacks; //Field offset: 0x20
	private readonly ConcurrentDictionary<String, CDPSession> _sessions; //Field offset: 0x28
	private readonly AsyncDictionaryHelper<String, CDPSession> _asyncSessions; //Field offset: 0x30
	private readonly List<String> _manuallyAttached; //Field offset: 0x38
	private int _lastId; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler Disconnected; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler<MessageEventArgs> MessageReceived; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler<SessionEventArgs> SessionAttached; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler<SessionEventArgs> SessionDetached; //Field offset: 0x60
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly int <Delay>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IConnectionTransport <Transport>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private bool <IsClosed>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private string <CloseReason>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly ILoggerFactory <LoggerFactory>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly AsyncMessageQueue <MessageQueue>k__BackingField; //Field offset: 0x98

	public event EventHandler Disconnected
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event EventHandler<MessageEventArgs> MessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event EventHandler<SessionEventArgs> SessionDetached
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public private string CloseReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public int Delay
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public internal bool IsClosed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public ILoggerFactory LoggerFactory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal AsyncMessageQueue MessageQueue
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public IConnectionTransport Transport
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static Connection() { }

	internal Connection(string url, int delay, bool enqueueAsyncMessages, IConnectionTransport transport, ILoggerFactory loggerFactory = null) { }

	[CompilerGenerated]
	public void add_Disconnected(EventHandler value) { }

	[CompilerGenerated]
	public override void add_MessageReceived(EventHandler<MessageEventArgs> value) { }

	[CompilerGenerated]
	internal void add_SessionDetached(EventHandler<SessionEventArgs> value) { }

	internal void Close(string closeReason) { }

	[AsyncStateMachine(typeof(<Create>d__47))]
	internal static Task<Connection> Create(string url, IConnectionOptions connectionOptions, ILoggerFactory loggerFactory = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<CreateSessionAsync>d__52))]
	internal Task<CDPSession> CreateSessionAsync(TargetInfo targetInfo, bool isAutoAttachEmulated) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public string get_CloseReason() { }

	[CompilerGenerated]
	public int get_Delay() { }

	[CompilerGenerated]
	public bool get_IsClosed() { }

	[CompilerGenerated]
	public ILoggerFactory get_LoggerFactory() { }

	[CompilerGenerated]
	internal AsyncMessageQueue get_MessageQueue() { }

	[CompilerGenerated]
	public IConnectionTransport get_Transport() { }

	internal int GetMessageID() { }

	internal CDPSession GetSession(string sessionId) { }

	internal Task<CDPSession> GetSessionAsync(string sessionId) { }

	internal bool IsAutoAttached(string targetId) { }

	private void ProcessIncomingMessage(ConnectionResponse obj) { }

	[AsyncStateMachine(typeof(<ProcessMessage>d__59))]
	private Task ProcessMessage(MessageReceivedEventArgs e) { }

	internal Task RawSendASync(int id, string method, object args, string sessionId = null) { }

	[CompilerGenerated]
	public void remove_Disconnected(EventHandler value) { }

	[CompilerGenerated]
	public override void remove_MessageReceived(EventHandler<MessageEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_SessionDetached(EventHandler<SessionEventArgs> value) { }

	[AsyncStateMachine(typeof(<SendAsync>d__46`1))]
	public override Task<T> SendAsync(string method, object args = null) { }

	[AsyncStateMachine(typeof(<SendAsync>d__45))]
	public override Task<JObject> SendAsync(string method, object args = null, bool waitForCallback = true) { }

	[CompilerGenerated]
	private void set_CloseReason(string value) { }

	[CompilerGenerated]
	internal void set_IsClosed(bool value) { }

	private void Transport_Closed(object sender, TransportClosedEventArgs e) { }

	[AsyncStateMachine(typeof(<Transport_MessageReceived>d__58))]
	private void Transport_MessageReceived(object sender, MessageReceivedEventArgs e) { }

}
