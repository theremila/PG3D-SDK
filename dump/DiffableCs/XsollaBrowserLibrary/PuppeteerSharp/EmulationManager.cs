namespace PuppeteerSharp;

internal class EmulationManager
{
	[CompilerGenerated]
	private struct <EmulateViewportAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ViewPortOptions viewport; //Field offset: 0x20
		public EmulationManager <>4__this; //Field offset: 0x28
		private bool <mobile>5__2; //Field offset: 0x30
		private bool <hasTouch>5__3; //Field offset: 0x31
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CDPSession _client; //Field offset: 0x10
	private bool _hasTouch; //Field offset: 0x18
	private bool _emulatingMobile; //Field offset: 0x19

	public EmulationManager(CDPSession client) { }

	[AsyncStateMachine(typeof(<EmulateViewportAsync>d__4))]
	internal Task<Boolean> EmulateViewportAsync(ViewPortOptions viewport) { }

}
