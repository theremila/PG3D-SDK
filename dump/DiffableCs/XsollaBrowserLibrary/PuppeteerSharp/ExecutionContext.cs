namespace PuppeteerSharp;

internal class ExecutionContext : IExecutionContext
{
	[CompilerGenerated]
	private struct <EvaluateFunctionHandleAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IJSHandle> <>t__builder; //Field offset: 0x8
		public ExecutionContext <>4__this; //Field offset: 0x20
		public string script; //Field offset: 0x28
		public Object[] args; //Field offset: 0x30
		private ConfiguredTaskAwaiter<RemoteObject> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExecuteEvaluationAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<RemoteObject> <>t__builder; //Field offset: 0x8
		public ExecutionContext <>4__this; //Field offset: 0x20
		public string method; //Field offset: 0x28
		public object args; //Field offset: 0x30
		private ConfiguredTaskAwaiter<EvaluateHandleResponse> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoteObjectTaskToObject>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Task<RemoteObject> remote; //Field offset: 0x0
		private ConfiguredTaskAwaiter<RemoteObject> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Regex _sourceUrlRegex; //Field offset: 0x0
	private readonly string _evaluationScriptSuffix; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <ContextId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ContextName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CDPSession <Client>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DOMWorld <World>k__BackingField; //Field offset: 0x30

	internal CDPSession Client
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal int ContextId
	{
		[CompilerGenerated]
		internal get { } //Length: 4
	}

	internal string ContextName
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public override IFrame Frame
	{
		 get { } //Length: 15
	}

	internal DOMWorld World
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	private static ExecutionContext() { }

	internal ExecutionContext(CDPSession client, ContextPayload contextPayload, DOMWorld world) { }

	internal IJSHandle CreateJSHandle(RemoteObject remoteObject) { }

	public override Task<T> EvaluateExpressionAsync(string script) { }

	public override Task<JToken> EvaluateExpressionAsync(string script) { }

	private Task<RemoteObject> EvaluateExpressionInternalAsync(bool returnByValue, string script) { }

	public override Task<T> EvaluateFunctionAsync(string script, Object[] args) { }

	public override Task<JToken> EvaluateFunctionAsync(string script, Object[] args) { }

	[AsyncStateMachine(typeof(<EvaluateFunctionHandleAsync>d__21))]
	public override Task<IJSHandle> EvaluateFunctionHandleAsync(string script, Object[] args) { }

	private Task<RemoteObject> EvaluateFunctionInternalAsync(bool returnByValue, string script, Object[] args) { }

	[AsyncStateMachine(typeof(<ExecuteEvaluationAsync>d__31))]
	private Task<RemoteObject> ExecuteEvaluationAsync(string method, object args) { }

	private object FormatArgument(object arg) { }

	[CompilerGenerated]
	internal CDPSession get_Client() { }

	[CompilerGenerated]
	internal int get_ContextId() { }

	[CompilerGenerated]
	internal string get_ContextName() { }

	public override IFrame get_Frame() { }

	[CompilerGenerated]
	internal DOMWorld get_World() { }

	private static string GetExceptionMessage(EvaluateExceptionResponseDetails exceptionDetails) { }

	[AsyncStateMachine(typeof(<RemoteObjectTaskToObject>d__28`1))]
	private Task<T> RemoteObjectTaskToObject(Task<RemoteObject> remote) { }

}
