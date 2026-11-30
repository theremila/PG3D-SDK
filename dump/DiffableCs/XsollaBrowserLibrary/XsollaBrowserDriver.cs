//Type is in global namespace

internal class XsollaBrowserDriver : IBrowserDriver, IDisposable
{
	[CompilerGenerated]
	private struct <CreateBrowserPage>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IBrowser> <>t__builder; //Field offset: 0x8
		public XsollaBrowserDriver <>4__this; //Field offset: 0x20
		private TaskAwaiter<IBrowser> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DriverThread>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public XsollaBrowserDriver <>4__this; //Field offset: 0x28
		private ConcurrentQueue<IBrowserCommand> <queue>5__2; //Field offset: 0x30
		private IBrowser <browser>5__3; //Field offset: 0x38
		private IPage <page>5__4; //Field offset: 0x40
		private TaskAwaiter<IBrowser> <>u__1; //Field offset: 0x48
		private TaskAwaiter<IPage> <>u__2; //Field offset: 0x50
		private TaskAwaiter <>u__3; //Field offset: 0x58
		private TaskAwaiter<String> <>u__4; //Field offset: 0x60
		private TaskAwaiter<JObject> <>u__5; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleBrowserPageCommandsQueue>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ConcurrentQueue<IBrowserCommand> commands; //Field offset: 0x20
		public IPage page; //Field offset: 0x28
		public XsollaBrowserDriver <>4__this; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IBrowserDriver driverCommands; //Field offset: 0x10
	public Action<String> LogEvent; //Field offset: 0x18
	public Action<Int32> FetchingProgressEvent; //Field offset: 0x20
	private readonly LaunchBrowserOptions launchBrowserOptions; //Field offset: 0x28
	private readonly BrowserFetcherOptions browserFetcherOptions; //Field offset: 0x30
	private readonly Thread driverThread; //Field offset: 0x38
	private bool needToBeClosed; //Field offset: 0x40

	public override IBrowserInput Input
	{
		 get { } //Length: 106
	}

	public override IBrowserNavigation Navigate
	{
		 get { } //Length: 109
	}

	public override IBrowserQuery Query
	{
		 get { } //Length: 109
	}

	public override IBrowserRender Render
	{
		 get { } //Length: 109
	}

	public XsollaBrowserDriver(LaunchBrowserOptions launchOptions = null, BrowserFetcherOptions fetcherOptions = null) { }

	[CompilerGenerated]
	private void <CreateBrowserPage>b__21_0(int progress) { }

	[AsyncStateMachine(typeof(<CreateBrowserPage>d__21))]
	private Task<IBrowser> CreateBrowserPage() { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<DriverThread>d__17))]
	private void DriverThread() { }

	public override IBrowserInput get_Input() { }

	public override IBrowserNavigation get_Navigate() { }

	public override IBrowserQuery get_Query() { }

	public override IBrowserRender get_Render() { }

	private IBrowserDriver GetBrowserDriver() { }

	private ConcurrentQueue<IBrowserCommand> GetCommandsQueue() { }

	[AsyncStateMachine(typeof(<HandleBrowserPageCommandsQueue>d__20))]
	private Task HandleBrowserPageCommandsQueue(IPage page, ConcurrentQueue<IBrowserCommand> commands) { }

	private void Log(string message, int lineNumber = 0, string caller = null) { }

}
