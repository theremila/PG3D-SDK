namespace PuppeteerSharp.States;

internal class ExitingState : State
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		private struct <<ExitAsync>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass2_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ExitingState <>4__this; //Field offset: 0x10
		public LauncherBase p; //Field offset: 0x18
		public TimeSpan timeout; //Field offset: 0x20
		public Task waitForExitTask; //Field offset: 0x28

		public <>c__DisplayClass2_0() { }

		[AsyncStateMachine(typeof(<<ExitAsync>b__0>d))]
		internal Task <ExitAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <ExitAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ExitingState <>4__this; //Field offset: 0x20
		public LauncherBase p; //Field offset: 0x28
		public TimeSpan timeout; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public ExitingState(StateManager stateManager) { }

	public virtual Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeout) { }

	[AsyncStateMachine(typeof(<ExitAsync>d__2))]
	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public virtual Task KillAsync(LauncherBase p) { }

}
