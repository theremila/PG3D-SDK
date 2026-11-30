namespace PuppeteerSharp;

internal class AriaQueryHandlerFactory
{
	[CompilerGenerated]
	private sealed class <>c
	{
		private struct <<Create>b__2_0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<Object> <>t__builder; //Field offset: 0x8
			public string selector; //Field offset: 0x20
			public IElementHandle element; //Field offset: 0x28
			private ConfiguredTaskAwaiter<IEnumerable<AXTreeNode>> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<Create>b__2_3>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IElementHandle[]> <>t__builder; //Field offset: 0x8
			public IElementHandle element; //Field offset: 0x20
			public string selector; //Field offset: 0x28
			private <>c__DisplayClass2_2 <>8__1; //Field offset: 0x30
			private ConfiguredTaskAwaiter<IEnumerable<AXTreeNode>> <>u__1; //Field offset: 0x38
			private ConfiguredTaskAwaiter<IElementHandle[]> <>u__2; //Field offset: 0x48

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IElementHandle, String, Task`1<Object>> <>9__2_0; //Field offset: 0x8
		public static Func<IElementHandle, String, Task`1<IElementHandle[]>> <>9__2_3; //Field offset: 0x10
		public static Func<AXTreeNode, Boolean> <>9__3_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[AsyncStateMachine(typeof(<<Create>b__2_0>d))]
		internal Task<Object> <Create>b__2_0(IElementHandle element, string selector) { }

		[AsyncStateMachine(typeof(<<Create>b__2_3>d))]
		internal Task<IElementHandle[]> <Create>b__2_3(IElementHandle element, string selector) { }

		internal bool <QueryAXTreeAsync>b__3_0(AXTreeNode node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		private struct <<Create>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IElementHandle> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass2_0 <>4__this; //Field offset: 0x20
			public IElementHandle element; //Field offset: 0x28
			public string selector; //Field offset: 0x30
			private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x38
			private ConfiguredTaskAwaiter<IElementHandle> <>u__2; //Field offset: 0x48

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<Create>b__2>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IElementHandle> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass2_0 <>4__this; //Field offset: 0x20
			public IElementHandle root; //Field offset: 0x28
			private <>c__DisplayClass2_1 <>8__1; //Field offset: 0x30
			public string selector; //Field offset: 0x38
			public WaitForSelectorOptions options; //Field offset: 0x40
			private Frame <frame>5__2; //Field offset: 0x48
			private ConfiguredTaskAwaiter<IElementHandle> <>u__1; //Field offset: 0x50

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<Create>b__4>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IJSHandle> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass2_0 <>4__this; //Field offset: 0x20
			public IElementHandle element; //Field offset: 0x28
			public string selector; //Field offset: 0x30
			private ConfiguredTaskAwaiter<IElementHandle[]> <>u__1; //Field offset: 0x38
			private ConfiguredTaskAwaiter<IJSHandle> <>u__2; //Field offset: 0x48

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public Func<IElementHandle, String, Task`1<Object>> queryOneId; //Field offset: 0x10
		public Func<IElementHandle, String, Task`1<IElementHandle>> queryOne; //Field offset: 0x18
		public Func<IElementHandle, String, Task`1<IElementHandle[]>> queryAll; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		[AsyncStateMachine(typeof(<<Create>b__1>d))]
		internal Task<IElementHandle> <Create>b__1(IElementHandle element, string selector) { }

		[AsyncStateMachine(typeof(<<Create>b__2>d))]
		internal Task<IElementHandle> <Create>b__2(IElementHandle root, string selector, WaitForSelectorOptions options) { }

		[AsyncStateMachine(typeof(<<Create>b__4>d))]
		internal Task<IJSHandle> <Create>b__4(IElementHandle element, string selector) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public IElementHandle element; //Field offset: 0x10
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass2_1() { }

		internal Task<IElementHandle> <Create>b__5(string selector) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_2
	{
		public DOMWorld world; //Field offset: 0x10

		public <>c__DisplayClass2_2() { }

		internal Task<IElementHandle> <Create>b__6(AXTreeNode axNode) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public String[] knownAriaAttributes; //Field offset: 0x10
		public AriaQueryOption queryOptions; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal string <ParseAriaSelector>b__1(Match match) { }

	}

	[CompilerGenerated]
	private struct <QueryAXTreeAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable`1<AXTreeNode>> <>t__builder; //Field offset: 0x8
		public CDPSession client; //Field offset: 0x20
		public IElementHandle element; //Field offset: 0x28
		public string accessibleName; //Field offset: 0x30
		public string role; //Field offset: 0x38
		private ConfiguredTaskAwaiter<AccessibilityQueryAXTreeResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Regex _ariaSelectorAttributeRegEx; //Field offset: 0x0
	private static readonly Regex _normalizedRegex; //Field offset: 0x8

	private static AriaQueryHandlerFactory() { }

	[CompilerGenerated]
	internal static string <ParseAriaSelector>g__NormalizeValue|4_0(string value) { }

	internal static InternalQueryHandler Create() { }

	private static AriaQueryOption ParseAriaSelector(string selector) { }

	[AsyncStateMachine(typeof(<QueryAXTreeAsync>d__3))]
	private static Task<IEnumerable`1<AXTreeNode>> QueryAXTreeAsync(CDPSession client, IElementHandle element, string accessibleName, string role) { }

}
