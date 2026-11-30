namespace PuppeteerSharp;

internal class FirefoxTargetManager : ITargetManager
{
	[CompilerGenerated]
	private struct <InitializeAsync>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public FirefoxTargetManager <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x28
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Connection _connection; //Field offset: 0x10
	private readonly Func<TargetInfo, CDPSession, Target> _targetFactoryFunc; //Field offset: 0x18
	private readonly Func<TargetInfo, Boolean> _targetFilterFunc; //Field offset: 0x20
	private readonly ILogger<FirefoxTargetManager> _logger; //Field offset: 0x28
	private readonly ConcurrentDictionary<ICDPConnection, List`1<TargetInterceptor>> _targetInterceptors; //Field offset: 0x30
	private readonly ConcurrentDictionary<String, Target> _availableTargetsByTargetId; //Field offset: 0x38
	private readonly ConcurrentDictionary<String, Target> _availableTargetsBySessionId; //Field offset: 0x40
	private readonly ConcurrentDictionary<String, TargetInfo> _discoveredTargetsByTargetId; //Field offset: 0x48
	private readonly TaskCompletionSource<Boolean> _initializeCompletionSource; //Field offset: 0x50
	private readonly List<String> _ignoredTargets; //Field offset: 0x58
	private List<String> _targetsIdsForInit; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetAvailable; //Field offset: 0x68
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetGone; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetChanged; //Field offset: 0x78
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetDiscovered; //Field offset: 0x80

	public override event EventHandler<TargetChangedArgs> TargetAvailable
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event EventHandler<TargetChangedArgs> TargetChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event EventHandler<TargetChangedArgs> TargetDiscovered
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override event EventHandler<TargetChangedArgs> TargetGone
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public FirefoxTargetManager(Connection connection, Func<TargetInfo, CDPSession, Target> targetFactoryFunc, Func<TargetInfo, Boolean> targetFilterFunc) { }

	[CompilerGenerated]
	public override void add_TargetAvailable(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void add_TargetChanged(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void add_TargetDiscovered(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void add_TargetGone(EventHandler<TargetChangedArgs> value) { }

	public override void AddTargetInterceptor(CDPSession session, TargetInterceptor interceptor) { }

	private void Connection_SessionDetached(object sender, SessionEventArgs e) { }

	private void FinishInitializationIfReady(string targetId = null) { }

	public override ConcurrentDictionary<String, Target> GetAvailableTargets() { }

	[AsyncStateMachine(typeof(<InitializeAsync>d__26))]
	public override Task InitializeAsync() { }

	private void OnAttachedToTarget(object sender, TargetAttachedToTargetResponse e) { }

	private void OnMessageReceived(object sender, MessageEventArgs e) { }

	private void OnTargetCreated(TargetCreatedResponse e) { }

	private void OnTargetDestroyed(TargetDestroyedResponse e) { }

	[CompilerGenerated]
	public override void remove_TargetAvailable(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void remove_TargetChanged(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void remove_TargetDiscovered(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public override void remove_TargetGone(EventHandler<TargetChangedArgs> value) { }

	public override void RemoveTargetInterceptor(CDPSession session, TargetInterceptor interceptor) { }

}
