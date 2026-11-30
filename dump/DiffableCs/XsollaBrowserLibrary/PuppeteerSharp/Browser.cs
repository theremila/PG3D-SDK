namespace PuppeteerSharp;

internal class Browser : IBrowser, IDisposable, IAsyncDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TargetInfo, Boolean> <>9__9_0; //Field offset: 0x8
		public static Func<TargetInfo, Boolean> <>9__9_1; //Field offset: 0x10
		public static Func<String, String> <>9__9_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__9_0(TargetInfo _) { }

		internal bool <.ctor>b__9_1(TargetInfo target) { }

		internal string <.ctor>b__9_2(string contextId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass76_0
	{
		public Func<ITarget, Boolean> predicate; //Field offset: 0x10
		public TaskCompletionSource<ITarget> targetCompletionSource; //Field offset: 0x18

		public <>c__DisplayClass76_0() { }

		internal void <WaitForTargetAsync>g__TargetHandler|0(object sender, TargetChangedArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass95_0
	{
		public Browser <>4__this; //Field offset: 0x10
		public TargetInfo targetInfo; //Field offset: 0x18

		public <>c__DisplayClass95_0() { }

		internal Task<CDPSession> <CreateTarget>b__0(bool isAutoAttachEmulated) { }

	}

	[CompilerGenerated]
	private struct <CloseCoreAsync>d__91 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Browser <>4__this; //Field offset: 0x20
		private object <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30
		private Task <browserCloseTask>5__4; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Connection_Disconnected>d__92 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Browser <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateAsync>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Browser> <>t__builder; //Field offset: 0x8
		public Nullable<Product> product; //Field offset: 0x20
		public Connection connection; //Field offset: 0x28
		public String[] contextIds; //Field offset: 0x30
		public bool ignoreHTTPSErrors; //Field offset: 0x38
		public ViewPortOptions defaultViewPort; //Field offset: 0x40
		public LauncherBase launcher; //Field offset: 0x48
		public Func<Task> closeCallback; //Field offset: 0x50
		public Func<TargetInfo, Boolean> targetFilter; //Field offset: 0x58
		public Func<TargetInfo, Boolean> isPageTargetCallback; //Field offset: 0x60
		public Action<IBrowser> initAction; //Field offset: 0x68
		private Browser <browser>5__2; //Field offset: 0x70
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreatePageInContextAsync>d__84 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IPage> <>t__builder; //Field offset: 0x8
		public string contextId; //Field offset: 0x20
		public Browser <>4__this; //Field offset: 0x28
		private Target <target>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter<TargetCreateTargetResponse> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter<IPage> <>u__3; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TargetManager_TargetAvailable>d__90 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TargetChangedArgs e; //Field offset: 0x28
		public Browser <>4__this; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TargetManager_TargetGone>d__89 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TargetChangedArgs e; //Field offset: 0x28
		public Browser <>4__this; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForTargetAsync>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ITarget> <>t__builder; //Field offset: 0x8
		public Func<ITarget, Boolean> predicate; //Field offset: 0x20
		public WaitForOptions options; //Field offset: 0x28
		public Browser <>4__this; //Field offset: 0x30
		private <>c__DisplayClass76_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<ITarget> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ConcurrentDictionary<String, BrowserContext> _contexts; //Field offset: 0x10
	private readonly ILogger<Browser> _logger; //Field offset: 0x18
	private readonly Func<TargetInfo, Boolean> _targetFilterCallback; //Field offset: 0x20
	private readonly Func<TargetInfo, Boolean> _isPageTargetFunc; //Field offset: 0x28
	private readonly BrowserContext _defaultContext; //Field offset: 0x30
	private readonly CustomQueriesManager _customQueriesManager; //Field offset: 0x38
	private readonly Func<Task> _closeCallback; //Field offset: 0x40
	private Task _closeTask; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler Closed; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler Disconnected; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetChanged; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetCreated; //Field offset: 0x68
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetDestroyed; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetDiscovered; //Field offset: 0x78
	[CompilerGenerated]
	private bool <IgnoreHTTPSErrors>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private int <DefaultWaitForTimeout>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private TaskQueue <ScreenshotTaskQueue>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Connection <Connection>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly ViewPortOptions <DefaultViewport>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private LauncherBase <Launcher>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ITargetManager <TargetManager>k__BackingField; //Field offset: 0xA8

	public override event EventHandler<TargetChangedArgs> TargetChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event EventHandler<TargetChangedArgs> TargetCreated
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal Connection Connection
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal CustomQueriesManager CustomQueriesManager
	{
		internal get { } //Length: 5
	}

	internal ViewPortOptions DefaultViewport
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public override int DefaultWaitForTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public override bool IgnoreHTTPSErrors
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal LauncherBase Launcher
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal TaskQueue ScreenshotTaskQueue
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal ITargetManager TargetManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal Browser(Nullable<Product> product, Connection connection, String[] contextIds, bool ignoreHTTPSErrors, ViewPortOptions defaultViewport, LauncherBase launcher, Func<Task> closeCallback = null, Func<TargetInfo, Boolean> targetFilter = null, Func<TargetInfo, Boolean> isPageTargetFunc = null) { }

	[CompilerGenerated]
	private BrowserContext <.ctor>b__9_3(string contextId) { }

	[CompilerGenerated]
	private ValueTask <Dispose>b__86_0(Task _) { }

	[CompilerGenerated]
	public override void add_TargetChanged(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void add_TargetCreated(EventHandler<TargetChangedArgs> value) { }

	private Task AttachAsync() { }

	public override Task CloseAsync() { }

	[AsyncStateMachine(typeof(<CloseCoreAsync>d__91))]
	private Task CloseCoreAsync() { }

	[AsyncStateMachine(typeof(<Connection_Disconnected>d__92))]
	private void Connection_Disconnected(object sender, EventArgs e) { }

	[AsyncStateMachine(typeof(<CreateAsync>d__82))]
	internal static Task<Browser> CreateAsync(Nullable<Product> product, Connection connection, String[] contextIds, bool ignoreHTTPSErrors, ViewPortOptions defaultViewPort, LauncherBase launcher, Func<Task> closeCallback = null, Func<TargetInfo, Boolean> targetFilter = null, Func<TargetInfo, Boolean> isPageTargetCallback = null, Action<IBrowser> initAction = null) { }

	[AsyncStateMachine(typeof(<CreatePageInContextAsync>d__84))]
	internal Task<IPage> CreatePageInContextAsync(string contextId) { }

	private Target CreateTarget(TargetInfo targetInfo, CDPSession session) { }

	public override void Disconnect() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public override ValueTask DisposeAsync() { }

	[CompilerGenerated]
	internal Connection get_Connection() { }

	internal CustomQueriesManager get_CustomQueriesManager() { }

	[CompilerGenerated]
	internal ViewPortOptions get_DefaultViewport() { }

	[CompilerGenerated]
	public override int get_DefaultWaitForTimeout() { }

	[CompilerGenerated]
	public override bool get_IgnoreHTTPSErrors() { }

	[CompilerGenerated]
	internal LauncherBase get_Launcher() { }

	[CompilerGenerated]
	internal TaskQueue get_ScreenshotTaskQueue() { }

	[CompilerGenerated]
	internal ITargetManager get_TargetManager() { }

	public override Task<IPage> NewPageAsync() { }

	[CompilerGenerated]
	public override void remove_TargetChanged(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void remove_TargetCreated(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void set_IgnoreHTTPSErrors(bool value) { }

	[CompilerGenerated]
	internal void set_Launcher(LauncherBase value) { }

	[CompilerGenerated]
	internal void set_ScreenshotTaskQueue(TaskQueue value) { }

	[AsyncStateMachine(typeof(<TargetManager_TargetAvailable>d__90))]
	private void TargetManager_TargetAvailable(object sender, TargetChangedArgs e) { }

	private void TargetManager_TargetChanged(object sender, TargetChangedArgs e) { }

	private void TargetManager_TargetDiscovered(object sender, TargetChangedArgs e) { }

	[AsyncStateMachine(typeof(<TargetManager_TargetGone>d__89))]
	private void TargetManager_TargetGone(object sender, TargetChangedArgs e) { }

	public override ITarget[] Targets() { }

	[AsyncStateMachine(typeof(<WaitForTargetAsync>d__76))]
	public override Task<ITarget> WaitForTargetAsync(Func<ITarget, Boolean> predicate, WaitForOptions options = null) { }

}
