//Type is in global namespace

internal static class BrowserFactory
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static DownloadProgressChangedEventHandler <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <FetchBrowser>b__7_0(object sender, DownloadProgressChangedEventArgs e) { }

	}

	[CompilerGenerated]
	private struct <CreateBrowser>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IBrowser> <>t__builder; //Field offset: 0x8
		public BrowserFetcherOptions fetcherOptions; //Field offset: 0x20
		public LaunchBrowserOptions launchOptions; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30
		private TaskAwaiter<IBrowser> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchBrowser>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BrowserFetcherOptions fetcherOptions; //Field offset: 0x20
		private TaskAwaiter<RevisionInfo> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LaunchBrowser>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IBrowser> <>t__builder; //Field offset: 0x8
		public LaunchBrowserOptions launchOptions; //Field offset: 0x20
		private TaskAwaiter<IBrowser> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitingForTheDownloadToFinish>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BrowserFetcherOptions fetcherOptions; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static Action<Int32> DownloadProgressEvent; //Field offset: 0x0
	public static Action<String> LogEvent; //Field offset: 0x8
	private static BrowserFetcher BrowserFetcher; //Field offset: 0x10
	private static bool loadingInProgress; //Field offset: 0x18
	private static readonly object browserLocker; //Field offset: 0x20

	private static BrowserFactory() { }

	[AsyncStateMachine(typeof(<CreateBrowser>d__5))]
	public static Task<IBrowser> CreateBrowser(LaunchBrowserOptions launchOptions = null, BrowserFetcherOptions fetcherOptions = null) { }

	[AsyncStateMachine(typeof(<FetchBrowser>d__7))]
	private static Task FetchBrowser(BrowserFetcherOptions fetcherOptions) { }

	private static string GetWindowSizeFrom(LaunchBrowserOptions launchOptions = null) { }

	[AsyncStateMachine(typeof(<LaunchBrowser>d__8))]
	private static Task<IBrowser> LaunchBrowser(LaunchBrowserOptions launchOptions = null) { }

	private static void Log(string message) { }

	[AsyncStateMachine(typeof(<WaitingForTheDownloadToFinish>d__6))]
	private static Task WaitingForTheDownloadToFinish(BrowserFetcherOptions fetcherOptions = null) { }

}
