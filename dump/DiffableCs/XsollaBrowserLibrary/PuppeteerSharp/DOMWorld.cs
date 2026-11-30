namespace PuppeteerSharp;

internal class DOMWorld
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		private struct <<AddBindingToContextAsync>g__BindAsync|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public string name; //Field offset: 0x20
			public <>c__DisplayClass27_0 <>4__this; //Field offset: 0x28
			private string <expression>5__2; //Field offset: 0x30
			private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x38
			private ConfiguredTaskAwaiter<JToken> <>u__2; //Field offset: 0x48

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ExecutionContext context; //Field offset: 0x10
		public DOMWorld <>4__this; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		[AsyncStateMachine(typeof(<<AddBindingToContextAsync>g__BindAsync|0>d))]
		internal Task <AddBindingToContextAsync>g__BindAsync|0(string name) { }

	}

	[CompilerGenerated]
	private struct <AddBindingToContextAsync>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ExecutionContext context; //Field offset: 0x20
		public DOMWorld <>4__this; //Field offset: 0x28
		public string name; //Field offset: 0x30
		private <>c__DisplayClass27_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AdoptBackendNodeAsync>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IElementHandle> <>t__builder; //Field offset: 0x8
		public DOMWorld <>4__this; //Field offset: 0x20
		public object backendNodeId; //Field offset: 0x28
		private ExecutionContext <executionContext>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter<ExecutionContext> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<DomResolveNodeResponse> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AdoptHandleAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IElementHandle> <>t__builder; //Field offset: 0x8
		public DOMWorld <>4__this; //Field offset: 0x20
		public IElementHandle handle; //Field offset: 0x28
		private ConfiguredTaskAwaiter<ExecutionContext> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<DomDescribeNodeResponse> <>u__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter<IElementHandle> <>u__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Client_MessageReceived>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MessageEventArgs e; //Field offset: 0x28
		public DOMWorld <>4__this; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EvaluateExpressionAsync>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public DOMWorld <>4__this; //Field offset: 0x0
		public string script; //Field offset: 0x0
		private ConfiguredTaskAwaiter<ExecutionContext> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EvaluateFunctionAsync>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public DOMWorld <>4__this; //Field offset: 0x0
		public string script; //Field offset: 0x0
		public Object[] args; //Field offset: 0x0
		private ConfiguredTaskAwaiter<ExecutionContext> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBindingCalled>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BindingCalledResponse e; //Field offset: 0x20
		public DOMWorld <>4__this; //Field offset: 0x28
		private BindingCalledResponsePayload <payload>5__2; //Field offset: 0x30
		private ExecutionContext <context>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter<ExecutionContext> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter<Object> <>u__2; //Field offset: 0x50
		private ConfiguredTaskAwaiter<JToken> <>u__3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForFunctionAsync>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IJSHandle> <>t__builder; //Field offset: 0x8
		public DOMWorld <>4__this; //Field offset: 0x20
		public string script; //Field offset: 0x28
		public WaitForFunctionOptions options; //Field offset: 0x30
		public Object[] args; //Field offset: 0x38
		private WaitTask <waitTask>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter<IJSHandle> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForSelectorInPageAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IElementHandle> <>t__builder; //Field offset: 0x8
		public WaitForSelectorOptions options; //Field offset: 0x20
		public DOMWorld <>4__this; //Field offset: 0x28
		public string selector; //Field offset: 0x30
		public string queryOne; //Field offset: 0x38
		public PageBinding[] bindings; //Field offset: 0x40
		private WaitTask <waitTask>5__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter<IJSHandle> <>u__1; //Field offset: 0x50
		private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly FrameManager _frameManager; //Field offset: 0x10
	private readonly CustomQueriesManager _customQueriesManager; //Field offset: 0x18
	private readonly TimeoutSettings _timeoutSettings; //Field offset: 0x20
	private readonly CDPSession _client; //Field offset: 0x28
	private readonly ILogger _logger; //Field offset: 0x30
	private readonly List<String> _ctxBindings; //Field offset: 0x38
	private bool _detached; //Field offset: 0x40
	private TaskCompletionSource<ExecutionContext> _contextResolveTaskWrapper; //Field offset: 0x48
	private TaskCompletionSource<IElementHandle> _documentCompletionSource; //Field offset: 0x50
	private Task _settingUpBinding; //Field offset: 0x58
	private Task<ElementHandle> _documentTask; //Field offset: 0x60
	[CompilerGenerated]
	private ICollection<WaitTask> <WaitTasks>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Frame <Frame>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ILogger <Logger>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly ConcurrentDictionary<String, Delegate> <BoundFunctions>k__BackingField; //Field offset: 0x80

	internal ConcurrentDictionary<String, Delegate> BoundFunctions
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal Frame Frame
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal bool HasContext
	{
		internal get { } //Length: 78
	}

	internal ILogger Logger
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal ICollection<WaitTask> WaitTasks
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public DOMWorld(CDPSession client, FrameManager frameManager, Frame frame, TimeoutSettings timeoutSettings) { }

	[AsyncStateMachine(typeof(<AddBindingToContextAsync>d__27))]
	internal Task AddBindingToContextAsync(ExecutionContext context, string name) { }

	[AsyncStateMachine(typeof(<AdoptBackendNodeAsync>d__28))]
	internal Task<IElementHandle> AdoptBackendNodeAsync(object backendNodeId) { }

	[AsyncStateMachine(typeof(<AdoptHandleAsync>d__29))]
	internal Task<IElementHandle> AdoptHandleAsync(IElementHandle handle) { }

	[AsyncStateMachine(typeof(<Client_MessageReceived>d__60))]
	private void Client_MessageReceived(object sender, MessageEventArgs e) { }

	internal void Detach() { }

	[AsyncStateMachine(typeof(<EvaluateExpressionAsync>d__34`1))]
	internal Task<T> EvaluateExpressionAsync(string script) { }

	[AsyncStateMachine(typeof(<EvaluateFunctionAsync>d__36`1))]
	internal Task<T> EvaluateFunctionAsync(string script, Object[] args) { }

	[CompilerGenerated]
	internal ConcurrentDictionary<String, Delegate> get_BoundFunctions() { }

	[CompilerGenerated]
	internal Frame get_Frame() { }

	internal bool get_HasContext() { }

	[CompilerGenerated]
	internal ILogger get_Logger() { }

	[CompilerGenerated]
	internal ICollection<WaitTask> get_WaitTasks() { }

	private string GetBindingIdentifier(string name, int contextId) { }

	internal Task<ExecutionContext> GetExecutionContextAsync() { }

	private string MakePredicateString(string predicate, string predicateQueryHandler) { }

	[AsyncStateMachine(typeof(<OnBindingCalled>d__61))]
	private Task OnBindingCalled(BindingCalledResponse e) { }

	[CompilerGenerated]
	internal void set_WaitTasks(ICollection<WaitTask> value) { }

	internal void SetContext(ExecutionContext context) { }

	[AsyncStateMachine(typeof(<WaitForFunctionAsync>d__55))]
	internal Task<IJSHandle> WaitForFunctionAsync(string script, WaitForFunctionOptions options, Object[] args) { }

	[AsyncStateMachine(typeof(<WaitForSelectorInPageAsync>d__45))]
	internal Task<IElementHandle> WaitForSelectorInPageAsync(string queryOne, string selector, WaitForSelectorOptions options, PageBinding[] bindings = null) { }

}
