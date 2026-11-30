namespace PuppeteerSharp;

internal class Worker
{
	[CompilerGenerated]
	private struct <OnConsoleAPICalled>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public MessageEventArgs e; //Field offset: 0x20
		public Worker <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnMessageReceived>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MessageEventArgs e; //Field offset: 0x28
		public Worker <>4__this; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ILogger _logger; //Field offset: 0x10
	private readonly CDPSession _client; //Field offset: 0x18
	private readonly Func<ConsoleType, IJSHandle[], StackTrace, Task> _consoleAPICalled; //Field offset: 0x20
	private readonly Action<EvaluateExceptionResponseDetails> _exceptionThrown; //Field offset: 0x28
	private readonly TaskCompletionSource<ExecutionContext> _executionContextCallback; //Field offset: 0x30
	private ExecutionContext _executionContext; //Field offset: 0x38
	private Func<ExecutionContext, RemoteObject, IJSHandle> _jsHandleFactory; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x48

	internal Worker(CDPSession client, string url, Func<ConsoleType, IJSHandle[], StackTrace, Task> consoleAPICalled, Action<EvaluateExceptionResponseDetails> exceptionThrown) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0(Task<JObject> task) { }

	[CompilerGenerated]
	private void <.ctor>b__7_1(Task<JObject> task) { }

	[CompilerGenerated]
	private IJSHandle <OnConsoleAPICalled>b__19_0(RemoteObject i) { }

	[CompilerGenerated]
	private IJSHandle <OnExecutionContextCreated>b__20_0(ExecutionContext ctx, RemoteObject remoteObject) { }

	[AsyncStateMachine(typeof(<OnConsoleAPICalled>d__19))]
	private Task OnConsoleAPICalled(MessageEventArgs e) { }

	private void OnExceptionThrown(RuntimeExceptionThrownResponse e) { }

	private void OnExecutionContextCreated(RuntimeExecutionContextCreatedResponse e) { }

	[AsyncStateMachine(typeof(<OnMessageReceived>d__17))]
	internal void OnMessageReceived(object sender, MessageEventArgs e) { }

}
