namespace Cysharp.Threading.Tasks;

[Extension]
public static class UniTaskExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Task, Object> <>9__33_0; //Field offset: 0x8
		public static Action<Object> <>9__48_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <AsUniTask>b__33_0(Task x, object state) { }

		internal void <Forget>b__48_0(object state) { }

	}

	[CompilerGenerated]
	private sealed class <>c__32
	{
		public static readonly <>c__32<T> <>9; //Field offset: 0x0
		public static Action<Task`1<T>, Object> <>9__32_0; //Field offset: 0x0

		private static <>c__32`1() { }

		public <>c__32`1() { }

		internal void <AsUniTask>b__32_0(Task<T> x, object state) { }

	}

	[CompilerGenerated]
	private sealed class <>c__51
	{
		public static readonly <>c__51<T> <>9; //Field offset: 0x0
		public static Action<Object> <>9__51_0; //Field offset: 0x0

		private static <>c__51`1() { }

		public <>c__51`1() { }

		internal void <Forget>b__51_0(object state) { }

	}

	private sealed class ToCoroutineEnumerator : IEnumerator
	{
		[CompilerGenerated]
		private struct <RunTask>d__8 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x0
			public UniTask<T> task; //Field offset: 0x0
			public ToCoroutineEnumerator<T> <>4__this; //Field offset: 0x0
			private Awaiter<T> <>u__1; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private bool completed; //Field offset: 0x0
		private Action<T> resultHandler; //Field offset: 0x0
		private Action<Exception> exceptionHandler; //Field offset: 0x0
		private bool isStarted; //Field offset: 0x0
		private UniTask<T> task; //Field offset: 0x0
		private object current; //Field offset: 0x0
		private ExceptionDispatchInfo exception; //Field offset: 0x0

		public override object Current
		{
			 get { } //Length: 5
		}

		public ToCoroutineEnumerator`1(UniTask<T> task, Action<T> resultHandler, Action<Exception> exceptionHandler) { }

		public override object get_Current() { }

		public override bool MoveNext() { }

		[AsyncStateMachine(typeof(<RunTask>d__8))]
		private UniTaskVoid RunTask(UniTask<T> task) { }

		private override void System.Collections.IEnumerator.Reset() { }

	}


	[Extension]
	public static UniTask<T> AsUniTask(Task<T> task, bool useCurrentSynchronizationContext = true) { }

	[Extension]
	public static UniTask AsUniTask(Task task, bool useCurrentSynchronizationContext = true) { }

	[Extension]
	public static void Forget(UniTask task) { }

	[Extension]
	public static void Forget(UniTask<T> task) { }

	[Extension]
	public static IEnumerator ToCoroutine(UniTask<T> task, Action<T> resultHandler = null, Action<Exception> exceptionHandler = null) { }

}
