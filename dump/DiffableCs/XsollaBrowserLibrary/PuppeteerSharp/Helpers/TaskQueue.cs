namespace PuppeteerSharp.Helpers;

internal class TaskQueue : IDisposable, IAsyncDisposable
{
	[CompilerGenerated]
	private struct <DisposeAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TaskQueue <>4__this; //Field offset: 0x28
		private ValueTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DisposeAsyncCore>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TaskQueue <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Enqueue>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public TaskQueue <>4__this; //Field offset: 0x0
		public Func<Task`1<T>> taskGenerator; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Enqueue>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TaskQueue <>4__this; //Field offset: 0x20
		public Func<Task> taskGenerator; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly SemaphoreSlim _semaphore; //Field offset: 0x10
	private bool _isDisposed; //Field offset: 0x18

	internal TaskQueue() { }

	[CompilerGenerated]
	private ValueTask <Dispose>b__7_0() { }

	public override void Dispose() { }

	protected override void Dispose(bool dispose) { }

	[AsyncStateMachine(typeof(<DisposeAsync>d__4))]
	public override ValueTask DisposeAsync() { }

	[AsyncStateMachine(typeof(<DisposeAsyncCore>d__8))]
	protected override ValueTask DisposeAsyncCore() { }

	[AsyncStateMachine(typeof(<Enqueue>d__5`1))]
	internal Task<T> Enqueue(Func<Task`1<T>> taskGenerator) { }

	[AsyncStateMachine(typeof(<Enqueue>d__6))]
	internal Task Enqueue(Func<Task> taskGenerator) { }

}
