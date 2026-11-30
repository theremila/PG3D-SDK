namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
internal class FirebaseAnalyticsClient : IFirebaseAnalyticsClient
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String> <>9__11_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String> <>9__13_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<String> <>9__14_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <FetchAppIdAsync>b__14_0() { }

		[NullableContext(0)]
		internal string <FetchAppInstanceIdAsync>b__11_0() { }

		[NullableContext(0)]
		internal string <FetchSessionIdValueAsync>b__13_0() { }

	}

	[CompilerGenerated]
	private struct <FetchAppIdAsync>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchAppInstanceIdAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchSessionIdAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 2})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sessionId", "timedOut"})]
		public AsyncTaskMethodBuilder<ValueTuple`2<String, Boolean>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FirebaseAnalyticsClient <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchSessionIdValueAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static AndroidJavaClass s_AnalyticsClass; //Field offset: 0x0
	[Nullable(2)]
	private static AndroidJavaClass s_TasksClass; //Field offset: 0x8
	[Nullable(2)]
	private static AndroidJavaClass s_FirebaseAppClass; //Field offset: 0x10
	private static Nullable<Boolean> s_FirebaseAvailable; //Field offset: 0x18

	public FirebaseAnalyticsClient() { }

	[AsyncStateMachine(typeof(<FetchAppIdAsync>d__14))]
	public override Task<String> FetchAppIdAsync() { }

	[AsyncStateMachine(typeof(<FetchAppInstanceIdAsync>d__11))]
	public override Task<String> FetchAppInstanceIdAsync() { }

	[AsyncStateMachine(typeof(<FetchSessionIdAsync>d__12))]
	public override Task<ValueTuple`2<String, Boolean>> FetchSessionIdAsync() { }

	[AsyncStateMachine(typeof(<FetchSessionIdValueAsync>d__13))]
	private Task<String> FetchSessionIdValueAsync() { }

	private static bool FirebaseAvailable() { }

	private static AndroidJavaClass GetAnalyticsClass() { }

	private static AndroidJavaClass GetFirebaseAppClass() { }

	private static AndroidJavaClass GetTasksClass() { }

}
