namespace PuppeteerSharp;

[DebuggerDisplay("Target {Type} - {Url}")]
internal class Target : ITarget
{
	[CompilerGenerated]
	private struct <<-ctor>b__6_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task<Boolean> initializedTask; //Field offset: 0x20
		public Target <>4__this; //Field offset: 0x28
		private Page <openerPage>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter<IPage> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreatePageAsync>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IPage> <>t__builder; //Field offset: 0x8
		public Target <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<CDPSession> <>u__1; //Field offset: 0x28
		private ConfiguredTaskAwaiter<Page> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Func<Boolean, Task`1<CDPSession>> _sessionFactory; //Field offset: 0x10
	private readonly bool _ignoreHTTPSErrors; //Field offset: 0x18
	private readonly ViewPortOptions _defaultViewport; //Field offset: 0x20
	private readonly TaskQueue _screenshotTaskQueue; //Field offset: 0x28
	private readonly Func<TargetInfo, Boolean> _isPageTargetFunc; //Field offset: 0x30
	[CompilerGenerated]
	private readonly BrowserContext <BrowserContext>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TaskCompletionSource<Boolean> <InitializedTaskWrapper>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TaskCompletionSource<Boolean> <CloseTaskWrapper>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Task<IPage> <PageTask>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ITargetManager <TargetManager>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly CDPSession <Session>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private TargetInfo <TargetInfo>k__BackingField; //Field offset: 0x70

	public override IBrowser Browser
	{
		 get { } //Length: 27
	}

	internal BrowserContext BrowserContext
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal Task CloseTask
	{
		internal get { } //Length: 61
	}

	internal TaskCompletionSource<Boolean> CloseTaskWrapper
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal Task<Boolean> InitializedTask
	{
		internal get { } //Length: 61
	}

	internal TaskCompletionSource<Boolean> InitializedTaskWrapper
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal bool IsInitialized
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public override ITarget Opener
	{
		 get { } //Length: 370
	}

	internal Task<IPage> PageTask
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal CDPSession Session
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public override string TargetId
	{
		 get { } //Length: 27
	}

	internal TargetInfo TargetInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal ITargetManager TargetManager
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public override TargetType Type
	{
		 get { } //Length: 26
	}

	public override string Url
	{
		 get { } //Length: 27
	}

	internal Target(TargetInfo targetInfo, CDPSession session, BrowserContext context, ITargetManager targetManager, Func<Boolean, Task`1<CDPSession>> sessionFactory, bool ignoreHTTPSErrors, ViewPortOptions defaultViewport, TaskQueue screenshotTaskQueue, Func<TargetInfo, Boolean> isPageTargetFunc) { }

	[AsyncStateMachine(typeof(<<-ctor>b__6_0>d))]
	[CompilerGenerated]
	private Task <.ctor>b__6_0(Task<Boolean> initializedTask) { }

	[AsyncStateMachine(typeof(<CreatePageAsync>d__55))]
	private Task<IPage> CreatePageAsync() { }

	public override IBrowser get_Browser() { }

	[CompilerGenerated]
	internal BrowserContext get_BrowserContext() { }

	internal Task get_CloseTask() { }

	[CompilerGenerated]
	internal TaskCompletionSource<Boolean> get_CloseTaskWrapper() { }

	internal Task<Boolean> get_InitializedTask() { }

	[CompilerGenerated]
	internal TaskCompletionSource<Boolean> get_InitializedTaskWrapper() { }

	[CompilerGenerated]
	internal bool get_IsInitialized() { }

	public override ITarget get_Opener() { }

	[CompilerGenerated]
	internal Task<IPage> get_PageTask() { }

	[CompilerGenerated]
	internal CDPSession get_Session() { }

	public override string get_TargetId() { }

	[CompilerGenerated]
	internal TargetInfo get_TargetInfo() { }

	[CompilerGenerated]
	internal ITargetManager get_TargetManager() { }

	public override TargetType get_Type() { }

	public override string get_Url() { }

	public override Task<IPage> PageAsync() { }

	[CompilerGenerated]
	internal void set_IsInitialized(bool value) { }

	[CompilerGenerated]
	internal void set_PageTask(Task<IPage> value) { }

	[CompilerGenerated]
	internal void set_TargetInfo(TargetInfo value) { }

	internal void TargetInfoChanged(TargetInfo targetInfo) { }

}
