namespace PuppeteerSharp.Input;

internal class Mouse : IMouse
{
	[CompilerGenerated]
	private struct <ClickAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ClickOptions options; //Field offset: 0x20
		public Mouse <>4__this; //Field offset: 0x28
		public decimal x; //Field offset: 0x30
		public decimal y; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <MoveAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public MoveOptions options; //Field offset: 0x20
		public Mouse <>4__this; //Field offset: 0x28
		public decimal x; //Field offset: 0x30
		public decimal y; //Field offset: 0x40
		private decimal <fromX>5__2; //Field offset: 0x50
		private decimal <fromY>5__3; //Field offset: 0x60
		private int <steps>5__4; //Field offset: 0x70
		private int <i>5__5; //Field offset: 0x74
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CDPSession _client; //Field offset: 0x10
	private readonly Keyboard _keyboard; //Field offset: 0x18
	private decimal _x; //Field offset: 0x20
	private decimal _y; //Field offset: 0x30
	private MouseButton _button; //Field offset: 0x40

	public Mouse(CDPSession client, Keyboard keyboard) { }

	[AsyncStateMachine(typeof(<ClickAsync>d__7))]
	public override Task ClickAsync(decimal x, decimal y, ClickOptions options = null) { }

	public override Task DownAsync(ClickOptions options = null) { }

	[AsyncStateMachine(typeof(<MoveAsync>d__6))]
	public override Task MoveAsync(decimal x, decimal y, MoveOptions options = null) { }

	public override Task UpAsync(ClickOptions options = null) { }

}
