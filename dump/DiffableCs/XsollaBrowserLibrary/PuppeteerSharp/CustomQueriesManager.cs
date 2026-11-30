namespace PuppeteerSharp;

internal class CustomQueriesManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, InternalQueryHandler>, String> <>9__7_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, InternalQueryHandler>, InternalQueryHandler> <>9__7_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__7_0(KeyValuePair<String, InternalQueryHandler> entry) { }

		internal InternalQueryHandler <.ctor>b__7_1(KeyValuePair<String, InternalQueryHandler> entry) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		private struct <<MakeQueryHandler>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IElementHandle> <>t__builder; //Field offset: 0x8
			public IElementHandle element; //Field offset: 0x20
			public <>c__DisplayClass13_0 <>4__this; //Field offset: 0x28
			public string selector; //Field offset: 0x30
			private ConfiguredTaskAwaiter<IJSHandle> <>u__1; //Field offset: 0x38
			private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x48

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<MakeQueryHandler>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IElementHandle> <>t__builder; //Field offset: 0x8
			public IElementHandle root; //Field offset: 0x20
			public <>c__DisplayClass13_0 <>4__this; //Field offset: 0x28
			public string selector; //Field offset: 0x30
			public WaitForSelectorOptions options; //Field offset: 0x38
			private Frame <frame>5__2; //Field offset: 0x40
			private ConfiguredTaskAwaiter<IElementHandle> <>u__1; //Field offset: 0x48

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<MakeQueryHandler>b__2>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IElementHandle[]> <>t__builder; //Field offset: 0x8
			public IElementHandle element; //Field offset: 0x20
			public <>c__DisplayClass13_0 <>4__this; //Field offset: 0x28
			public string selector; //Field offset: 0x30
			private ConfiguredTaskAwaiter<IJSHandle> <>u__1; //Field offset: 0x38
			private ConfiguredTaskAwaiter<Dictionary<String, IJSHandle>> <>u__2; //Field offset: 0x48

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<MakeQueryHandler>b__3>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IJSHandle> <>t__builder; //Field offset: 0x8
			public IElementHandle element; //Field offset: 0x20
			public <>c__DisplayClass13_0 <>4__this; //Field offset: 0x28
			public string selector; //Field offset: 0x30
			private ConfiguredTaskAwaiter<IJSHandle> <>u__1; //Field offset: 0x38

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public CustomQueryHandler handler; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		[AsyncStateMachine(typeof(<<MakeQueryHandler>b__0>d))]
		internal Task<IElementHandle> <MakeQueryHandler>b__0(IElementHandle element, string selector) { }

		[AsyncStateMachine(typeof(<<MakeQueryHandler>b__1>d))]
		internal Task<IElementHandle> <MakeQueryHandler>b__1(IElementHandle root, string selector, WaitForSelectorOptions options) { }

		[AsyncStateMachine(typeof(<<MakeQueryHandler>b__2>d))]
		internal Task<IElementHandle[]> <MakeQueryHandler>b__2(IElementHandle element, string selector) { }

		[AsyncStateMachine(typeof(<<MakeQueryHandler>b__3>d))]
		internal Task<IJSHandle> <MakeQueryHandler>b__3(IElementHandle element, string selector) { }

	}

	private readonly Dictionary<String, InternalQueryHandler> _queryHandlers; //Field offset: 0x10
	private readonly InternalQueryHandler _pierceHandler; //Field offset: 0x18
	private readonly InternalQueryHandler _ariaHandler; //Field offset: 0x20
	private readonly Dictionary<String, InternalQueryHandler> _builtInHandlers; //Field offset: 0x28
	private readonly Regex _customQueryHandlerNameRegex; //Field offset: 0x30
	private readonly Regex _customQueryHandlerParserRegex; //Field offset: 0x38
	private readonly InternalQueryHandler _defaultHandler; //Field offset: 0x40

	public CustomQueriesManager() { }

	private static InternalQueryHandler MakeQueryHandler(CustomQueryHandler handler) { }

}
