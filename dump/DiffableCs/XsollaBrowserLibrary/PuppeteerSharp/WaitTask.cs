namespace PuppeteerSharp;

internal class WaitTask : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Task`1<Boolean>, Boolean> <>9__21_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Rerun>b__21_1(Task<Boolean> task) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public WaitTask <>4__this; //Field offset: 0x10
		public int timeout; //Field offset: 0x18
		public string title; //Field offset: 0x20

		public <>c__DisplayClass17_0() { }

		internal void <.ctor>b__0(Task _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_1
	{
		public PageBinding binding; //Field offset: 0x10

		public <>c__DisplayClass17_1() { }

		internal Delegate <.ctor>b__1(string _, Delegate __) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public WaitTask <>4__this; //Field offset: 0x10
		public ExecutionContext context; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal Task <Rerun>b__0(PageBinding binding) { }

	}

	[CompilerGenerated]
	private struct <Rerun>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WaitTask <>4__this; //Field offset: 0x20
		private <>c__DisplayClass21_0 <>8__1; //Field offset: 0x28
		private int <runCount>5__2; //Field offset: 0x30
		private IJSHandle <success>5__3; //Field offset: 0x38
		private Exception <exception>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<ExecutionContext> <>u__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x58
		private ConfiguredTaskAwaiter<IJSHandle> <>u__3; //Field offset: 0x68
		private ConfiguredValueTaskAwaiter <>u__4; //Field offset: 0x78
		private ConfiguredTaskAwaiter<Boolean> <>u__5; //Field offset: 0x88

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly DOMWorld _world; //Field offset: 0x10
	private readonly string _predicateBody; //Field offset: 0x18
	private readonly WaitForFunctionPollingOption _polling; //Field offset: 0x20
	private readonly Nullable<Int32> _pollingInterval; //Field offset: 0x24
	private readonly int _timeout; //Field offset: 0x2C
	private readonly Object[] _args; //Field offset: 0x30
	private readonly string _title; //Field offset: 0x38
	private readonly Task _timeoutTimer; //Field offset: 0x40
	private readonly IElementHandle _root; //Field offset: 0x48
	private readonly bool _predicateAcceptsContextElement; //Field offset: 0x50
	private readonly CancellationTokenSource _cts; //Field offset: 0x58
	private readonly TaskCompletionSource<IJSHandle> _taskCompletion; //Field offset: 0x60
	private readonly PageBinding[] _bindings; //Field offset: 0x68
	private int _runCount; //Field offset: 0x70
	private bool _terminated; //Field offset: 0x74
	private bool _isDisposing; //Field offset: 0x75

	internal Task<IJSHandle> Task
	{
		internal get { } //Length: 61
	}

	internal WaitTask(DOMWorld domWorld, string predicateBody, bool isExpression, string title, WaitForFunctionPollingOption polling, Nullable<Int32> pollingInterval, int timeout, IElementHandle root, PageBinding[] bidings = null, Object[] args = null, bool predicateAcceptsContextElement = false) { }

	private void Cleanup() { }

	public override void Dispose() { }

	protected override void Dispose(bool dispose) { }

	internal Task<IJSHandle> get_Task() { }

	[AsyncStateMachine(typeof(<Rerun>d__21))]
	internal Task Rerun() { }

	internal void Terminate(Exception exception) { }

}
