namespace PuppeteerSharp;

[JsonConverter(typeof(JSHandleMethodConverter))]
internal class JSHandle : IJSHandle, IAsyncDisposable
{
	[CompilerGenerated]
	private struct <DisposeAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JSHandle <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetPropertiesAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Dictionary`2<String, IJSHandle>> <>t__builder; //Field offset: 0x8
		public JSHandle <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<RuntimeGetPropertiesResponse> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly ExecutionContext <ExecutionContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Disposed>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RemoteObject <RemoteObject>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CDPSession <Client>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ILogger <Logger>k__BackingField; //Field offset: 0x30

	internal CDPSession Client
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public private override bool Disposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ExecutionContext ExecutionContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected ILogger Logger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private override IExecutionContext PuppeteerSharp.IJSHandle.ExecutionContext
	{
		private get { } //Length: 5
	}

	public override RemoteObject RemoteObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal JSHandle(ExecutionContext context, CDPSession client, RemoteObject remoteObject) { }

	[AsyncStateMachine(typeof(<DisposeAsync>d__23))]
	public override ValueTask DisposeAsync() { }

	public override Task<IJSHandle> EvaluateFunctionHandleAsync(string pageFunction, Object[] args) { }

	[CompilerGenerated]
	internal CDPSession get_Client() { }

	[CompilerGenerated]
	public override bool get_Disposed() { }

	[CompilerGenerated]
	public ExecutionContext get_ExecutionContext() { }

	[CompilerGenerated]
	protected ILogger get_Logger() { }

	[CompilerGenerated]
	public override RemoteObject get_RemoteObject() { }

	[AsyncStateMachine(typeof(<GetPropertiesAsync>d__20))]
	public override Task<Dictionary`2<String, IJSHandle>> GetPropertiesAsync() { }

	private override IExecutionContext PuppeteerSharp.IJSHandle.get_ExecutionContext() { }

	[CompilerGenerated]
	private void set_Disposed(bool value) { }

	public virtual string ToString() { }

}
