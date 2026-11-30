namespace PuppeteerSharp;

internal class FrameManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		private struct <<Client_MessageReceived>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass53_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public MessageEventArgs e; //Field offset: 0x10
		public FrameManager <>4__this; //Field offset: 0x18
		public object sender; //Field offset: 0x20

		public <>c__DisplayClass53_0() { }

		[AsyncStateMachine(typeof(<<Client_MessageReceived>b__0>d))]
		internal Task <Client_MessageReceived>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass67_0
	{
		public CDPSession session; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass67_0() { }

		internal bool <EnsureIsolatedWorldAsync>b__0(Frame frame) { }

		internal Task<JObject> <EnsureIsolatedWorldAsync>b__1(Frame frame) { }

	}

	[CompilerGenerated]
	private struct <EnsureIsolatedWorldAsync>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CDPSession session; //Field offset: 0x20
		public string name; //Field offset: 0x28
		public FrameManager <>4__this; //Field offset: 0x30
		private <>c__DisplayClass67_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter<JObject[]> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleFrameTreeAsync>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public FrameTree frameTree; //Field offset: 0x20
		public FrameManager <>4__this; //Field offset: 0x28
		public CDPSession session; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38
		private Enumerator<FrameTree> <>7__wrap1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitializeAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CDPSession client; //Field offset: 0x20
		public FrameManager <>4__this; //Field offset: 0x28
		private Task<PageGetFrameTreeResponse> <getFrameTreeTask>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <NavigateAsync>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CDPSession client; //Field offset: 0x20
		public string url; //Field offset: 0x28
		public string referrer; //Field offset: 0x30
		public string frameId; //Field offset: 0x38
		public FrameManager <>4__this; //Field offset: 0x40
		private ConfiguredTaskAwaiter<PageNavigateResponse> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <NavigateFrameAsync>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IResponse> <>t__builder; //Field offset: 0x8
		public NavigationOptions options; //Field offset: 0x20
		public FrameManager <>4__this; //Field offset: 0x28
		public Frame frame; //Field offset: 0x30
		public string url; //Field offset: 0x38
		private LifecycleWatcher <watcher>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnExecutionContextCreatedAsync>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ContextPayload contextPayload; //Field offset: 0x20
		public FrameManager <>4__this; //Field offset: 0x28
		public CDPSession session; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Frame> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnFrameNavigatedAsync>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public FramePayload framePayload; //Field offset: 0x20
		public FrameManager <>4__this; //Field offset: 0x28
		private bool <isMainFrame>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Frame> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForFrameNavigationAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IResponse> <>t__builder; //Field offset: 0x8
		public NavigationOptions options; //Field offset: 0x20
		public FrameManager <>4__this; //Field offset: 0x28
		public Frame frame; //Field offset: 0x30
		private LifecycleWatcher <watcher>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ConcurrentDictionary<String, ExecutionContext> _contextIdToContext; //Field offset: 0x10
	private readonly ILogger _logger; //Field offset: 0x18
	private readonly ConcurrentDictionary<String, Frame> _frames; //Field offset: 0x20
	private readonly AsyncDictionaryHelper<String, Frame> _asyncFrames; //Field offset: 0x28
	private readonly List<String> _isolatedWorlds; //Field offset: 0x30
	private readonly TaskQueue _eventsQueue; //Field offset: 0x38
	private bool _ensureNewDocumentNavigation; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameAttached; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameDetached; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameSwapped; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameNavigated; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> FrameNavigatedWithinDocument; //Field offset: 0x68
	[CompilerGenerated]
	private EventHandler<FrameEventArgs> LifecycleEvent; //Field offset: 0x70
	[CompilerGenerated]
	private readonly CDPSession <Client>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly NetworkManager <NetworkManager>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Frame <MainFrame>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Page <Page>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly TimeoutSettings <TimeoutSettings>k__BackingField; //Field offset: 0x98

	internal event EventHandler<FrameEventArgs> FrameAttached
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<FrameEventArgs> FrameDetached
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<FrameEventArgs> FrameNavigated
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<FrameEventArgs> FrameNavigatedWithinDocument
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<FrameEventArgs> FrameSwapped
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<FrameEventArgs> LifecycleEvent
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal CDPSession Client
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal Frame MainFrame
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal NetworkManager NetworkManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal Page Page
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal TimeoutSettings TimeoutSettings
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal FrameManager(CDPSession client, Page page, bool ignoreHTTPSErrors, TimeoutSettings timeoutSettings) { }

	[CompilerGenerated]
	internal void add_FrameAttached(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void add_FrameDetached(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void add_FrameNavigated(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void add_FrameNavigatedWithinDocument(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void add_FrameSwapped(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void add_LifecycleEvent(EventHandler<FrameEventArgs> value) { }

	private void Client_MessageReceived(object sender, MessageEventArgs e) { }

	[AsyncStateMachine(typeof(<EnsureIsolatedWorldAsync>d__67))]
	private Task EnsureIsolatedWorldAsync(CDPSession session, string name) { }

	internal ExecutionContext ExecutionContextById(int contextId, CDPSession session = null) { }

	[CompilerGenerated]
	internal CDPSession get_Client() { }

	[CompilerGenerated]
	internal Frame get_MainFrame() { }

	[CompilerGenerated]
	internal NetworkManager get_NetworkManager() { }

	[CompilerGenerated]
	internal Page get_Page() { }

	[CompilerGenerated]
	internal TimeoutSettings get_TimeoutSettings() { }

	internal Task<Frame> GetFrameAsync(string frameId) { }

	internal Frame[] GetFrames() { }

	[AsyncStateMachine(typeof(<HandleFrameTreeAsync>d__66))]
	private Task HandleFrameTreeAsync(CDPSession session, FrameTree frameTree) { }

	[AsyncStateMachine(typeof(<InitializeAsync>d__46))]
	internal Task InitializeAsync(CDPSession client = null) { }

	[AsyncStateMachine(typeof(<NavigateAsync>d__52))]
	private Task NavigateAsync(CDPSession client, string url, string referrer, string frameId) { }

	[AsyncStateMachine(typeof(<NavigateFrameAsync>d__44))]
	public Task<IResponse> NavigateFrameAsync(Frame frame, string url, NavigationOptions options) { }

	internal void OnAttachedToTarget(TargetChangedArgs e) { }

	[AsyncStateMachine(typeof(<OnExecutionContextCreatedAsync>d__59))]
	private Task OnExecutionContextCreatedAsync(ContextPayload contextPayload, CDPSession session) { }

	private void OnExecutionContextDestroyed(int contextId, CDPSession session) { }

	private void OnExecutionContextsCleared(CDPSession session) { }

	private void OnFrameAttached(CDPSession session, string frameId, string parentFrameId) { }

	private void OnFrameAttached(CDPSession session, PageFrameAttachedResponse frameAttached) { }

	private void OnFrameDetached(PageFrameDetachedResponse e) { }

	[AsyncStateMachine(typeof(<OnFrameNavigatedAsync>d__61))]
	private Task OnFrameNavigatedAsync(FramePayload framePayload) { }

	private void OnFrameNavigatedWithinDocument(NavigatedWithinDocumentResponse e) { }

	private void OnFrameStartedLoading(BasicFrameResponse e) { }

	private void OnFrameStoppedLoading(BasicFrameResponse e) { }

	private void OnLifeCycleEvent(LifecycleEventResponse e) { }

	[CompilerGenerated]
	internal void remove_FrameAttached(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_FrameDetached(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_FrameNavigated(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_FrameNavigatedWithinDocument(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_FrameSwapped(EventHandler<FrameEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_LifecycleEvent(EventHandler<FrameEventArgs> value) { }

	private void RemoveFramesRecursively(IFrame frame) { }

	[CompilerGenerated]
	internal void set_MainFrame(Frame value) { }

	internal Task<Frame> TryGetFrameAsync(string frameId) { }

	[AsyncStateMachine(typeof(<WaitForFrameNavigationAsync>d__45))]
	public Task<IResponse> WaitForFrameNavigationAsync(Frame frame, NavigationOptions options = null) { }

}
