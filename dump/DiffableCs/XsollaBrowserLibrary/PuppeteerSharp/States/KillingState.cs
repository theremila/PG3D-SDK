namespace PuppeteerSharp.States;

internal class KillingState : State
{
	[CompilerGenerated]
	private struct <EnterFromAsync>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public KillingState <>4__this; //Field offset: 0x20
		public LauncherBase p; //Field offset: 0x28
		public State fromState; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public KillingState(StateManager stateManager) { }

	[AsyncStateMachine(typeof(<EnterFromAsync>d__1))]
	public virtual Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeout) { }

	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public virtual Task KillAsync(LauncherBase p) { }

}
