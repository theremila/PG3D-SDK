namespace PuppeteerSharp.Helpers;

[Extension]
internal static class TaskHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Object> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Exception <.cctor>b__10_0(TimeSpan timeout) { }

		internal void <TimeoutTask>b__9_0(object s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Func<TimeSpan, Exception> exceptionFactory; //Field offset: 0x10
		public TimeSpan timeout; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal Task <WithTimeout>b__0() { }

	}

	[CompilerGenerated]
	private struct <TimeoutTask>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public TimeSpan timeout; //Field offset: 0x20
		public Task task; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		private CancellationTokenSource <cancellationToken>5__2; //Field offset: 0x40
		private CancellationTokenRegistration <>7__wrap2; //Field offset: 0x48
		private object <>7__wrap3; //Field offset: 0x60
		private ConfiguredTaskAwaiter<Task> <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WithTimeout>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public Func<Task> timeoutAction; //Field offset: 0x28
		public TimeSpan timeout; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WithTimeout>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Task<T> task; //Field offset: 0x0
		public Action timeoutAction; //Field offset: 0x0
		public TimeSpan timeout; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WithTimeout>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Task<T> task; //Field offset: 0x0
		public TimeSpan timeout; //Field offset: 0x0
		public Func<TimeSpan, Exception> exceptionFactory; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Func<TimeSpan, Exception> DefaultExceptionFactory; //Field offset: 0x0

	private static TaskHelper() { }

	[AsyncStateMachine(typeof(<TimeoutTask>d__9))]
	private static Task<Boolean> TimeoutTask(Task task, TimeSpan timeout) { }

	[Extension]
	public static Task WithTimeout(Task task, int milliseconds = 1000, Func<TimeSpan, Exception> exceptionFactory = null, CancellationToken cancellationToken = null) { }

	[Extension]
	public static Task WithTimeout(Task task, TimeSpan timeout, Func<TimeSpan, Exception> exceptionFactory = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<WithTimeout>d__4))]
	[Extension]
	public static Task WithTimeout(Task task, Func<Task> timeoutAction, TimeSpan timeout, CancellationToken cancellationToken) { }

	[Extension]
	public static Task<T> WithTimeout(Task<T> task, Action timeoutAction, int milliseconds = 1000) { }

	[AsyncStateMachine(typeof(<WithTimeout>d__6`1))]
	[Extension]
	public static Task<T> WithTimeout(Task<T> task, Action timeoutAction, TimeSpan timeout) { }

	[Extension]
	public static Task<T> WithTimeout(Task<T> task, int milliseconds = 1000, Func<TimeSpan, Exception> exceptionFactory = null) { }

	[AsyncStateMachine(typeof(<WithTimeout>d__8`1))]
	[Extension]
	public static Task<T> WithTimeout(Task<T> task, TimeSpan timeout, Func<TimeSpan, Exception> exceptionFactory = null) { }

}
