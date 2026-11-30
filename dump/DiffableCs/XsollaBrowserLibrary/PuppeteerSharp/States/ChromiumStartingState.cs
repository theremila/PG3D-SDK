namespace PuppeteerSharp.States;

internal class ChromiumStartingState : State
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public StringBuilder output; //Field offset: 0x10
		public LauncherBase p; //Field offset: 0x18
		public ChromiumStartingState <>4__this; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <StartCoreAsync>g__OnProcessDataReceivedWhileStarting|0(object sender, DataReceivedEventArgs e) { }

		internal void <StartCoreAsync>g__OnProcessExited|2(object sender, EventArgs e) { }

		internal void <StartCoreAsync>g__OnProcessExitedWhileStarting|1(object sender, EventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public int timeout; //Field offset: 0x10
		public <>c__DisplayClass6_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass6_1() { }

		internal void <StartCoreAsync>b__3() { }

	}

	[CompilerGenerated]
	private struct <StartCoreAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LauncherBase p; //Field offset: 0x20
		public ChromiumStartingState <>4__this; //Field offset: 0x28
		private <>c__DisplayClass6_1 <>8__1; //Field offset: 0x30
		private <>c__DisplayClass6_0 <>8__2; //Field offset: 0x38
		private CancellationTokenSource <cts>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		private object <>7__wrap2; //Field offset: 0x58
		private int <>7__wrap3; //Field offset: 0x60
		private ConfiguredTaskAwaiter<String> <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public ChromiumStartingState(StateManager stateManager) { }

	public virtual void Dispose(LauncherBase p) { }

	public virtual Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeout) { }

	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public virtual Task KillAsync(LauncherBase p) { }

	public virtual Task StartAsync(LauncherBase p) { }

	[AsyncStateMachine(typeof(<StartCoreAsync>d__6))]
	protected override Task StartCoreAsync(LauncherBase p) { }

}
