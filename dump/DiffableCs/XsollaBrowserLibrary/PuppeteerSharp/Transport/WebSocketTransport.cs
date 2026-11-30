namespace PuppeteerSharp.Transport;

internal class WebSocketTransport : IConnectionTransport, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public WebSocketTransport <>4__this; //Field offset: 0x10
		public ArraySegment<Byte> buffer; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal Task <SendAsync>g__SendCoreAsync|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public Func<CancellationToken, Task> taskFactory; //Field offset: 0x10
		public CancellationToken cancellationToken; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal Task <ScheduleTransportTask>b__0() { }

	}

	[CompilerGenerated]
	private struct <CreateDefaultTransport>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IConnectionTransport> <>t__builder; //Field offset: 0x8
		public IConnectionOptions connectionOptions; //Field offset: 0x20
		public Uri url; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter<WebSocket> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateDefaultWebSocket>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<WebSocket> <>t__builder; //Field offset: 0x8
		public Uri url; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ClientWebSocket <result>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetResponseAsync>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Object> <>t__builder; //Field offset: 0x8
		public WebSocketTransport <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Byte[] <buffer>5__2; //Field offset: 0x30
		private StringBuilder <response>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter<WebSocketReceiveResult> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly TransportFactory DefaultTransportFactory; //Field offset: 0x0
	public static readonly WebSocketFactory DefaultWebSocketFactory; //Field offset: 0x8
	public static readonly TransportTaskScheduler DefaultTransportScheduler; //Field offset: 0x10
	private readonly WebSocket _client; //Field offset: 0x10
	private readonly bool _queueRequests; //Field offset: 0x18
	private readonly TaskQueue _socketQueue; //Field offset: 0x20
	private CancellationTokenSource _readerCancellationSource; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler<TransportClosedEventArgs> Closed; //Field offset: 0x30
	[CompilerGenerated]
	private EventHandler<MessageReceivedEventArgs> MessageReceived; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsClosed>k__BackingField; //Field offset: 0x40

	public override event EventHandler<TransportClosedEventArgs> Closed
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event EventHandler<MessageReceivedEventArgs> MessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private override bool IsClosed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static WebSocketTransport() { }

	public WebSocketTransport(WebSocket client, TransportTaskScheduler scheduler, bool queueRequests) { }

	[CompilerGenerated]
	public override void add_Closed(EventHandler<TransportClosedEventArgs> value) { }

	[CompilerGenerated]
	public override void add_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	[AsyncStateMachine(typeof(<CreateDefaultTransport>d__23))]
	private static Task<IConnectionTransport> CreateDefaultTransport(Uri url, IConnectionOptions connectionOptions, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CreateDefaultWebSocket>d__22))]
	private static Task<WebSocket> CreateDefaultWebSocket(Uri url, IConnectionOptions options, CancellationToken cancellationToken) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	public override bool get_IsClosed() { }

	[AsyncStateMachine(typeof(<GetResponseAsync>d__25))]
	private Task<Object> GetResponseAsync(CancellationToken cancellationToken) { }

	private void OnClose(string closeReason) { }

	[CompilerGenerated]
	public override void remove_Closed(EventHandler<TransportClosedEventArgs> value) { }

	[CompilerGenerated]
	public override void remove_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	private static void ScheduleTransportTask(Func<CancellationToken, Task> taskFactory, CancellationToken cancellationToken) { }

	public override Task SendAsync(string message) { }

	[CompilerGenerated]
	private void set_IsClosed(bool value) { }

	public override void StopReading() { }

}
