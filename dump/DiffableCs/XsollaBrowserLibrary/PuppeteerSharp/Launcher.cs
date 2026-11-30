namespace PuppeteerSharp;

internal class Launcher
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ITarget, Boolean> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <LaunchAsync>b__8_0(ITarget t) { }

	}

	[CompilerGenerated]
	private struct <GetOrFetchBrowserExecutableAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public LaunchOptions options; //Field offset: 0x20
		public Launcher <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LaunchAsync>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IBrowser> <>t__builder; //Field offset: 0x8
		public LaunchOptions options; //Field offset: 0x20
		public Launcher <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30
		private object <>7__wrap1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48
		private Browser <browser>5__3; //Field offset: 0x58
		private ConfiguredTaskAwaiter<Connection> <>u__3; //Field offset: 0x60
		private ConfiguredTaskAwaiter<Browser> <>u__4; //Field offset: 0x70
		private ConfiguredTaskAwaiter<ITarget> <>u__5; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResolveExecutablePathAsync>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public Launcher <>4__this; //Field offset: 0x20
		private BrowserFetcher <browserFetcher>5__2; //Field offset: 0x28
		private ConfiguredTaskAwaiter<RevisionInfo> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ILoggerFactory _loggerFactory; //Field offset: 0x10
	private bool _processLaunched; //Field offset: 0x18
	private Product _product; //Field offset: 0x1C
	[CompilerGenerated]
	private LauncherBase <Process>k__BackingField; //Field offset: 0x20

	public private LauncherBase Process
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Launcher(ILoggerFactory loggerFactory = null) { }

	private void EnsureSingleLaunchOrConnect() { }

	[CompilerGenerated]
	public LauncherBase get_Process() { }

	[AsyncStateMachine(typeof(<GetOrFetchBrowserExecutableAsync>d__13))]
	private Task<String> GetOrFetchBrowserExecutableAsync(LaunchOptions options) { }

	[AsyncStateMachine(typeof(<LaunchAsync>d__8))]
	public Task<IBrowser> LaunchAsync(LaunchOptions options) { }

	[AsyncStateMachine(typeof(<ResolveExecutablePathAsync>d__14))]
	private Task<String> ResolveExecutablePathAsync() { }

	[CompilerGenerated]
	private void set_Process(LauncherBase value) { }

}
