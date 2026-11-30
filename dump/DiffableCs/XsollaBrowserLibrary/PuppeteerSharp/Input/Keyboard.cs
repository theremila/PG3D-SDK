namespace PuppeteerSharp.Input;

internal class Keyboard : IKeyboard
{
	[CompilerGenerated]
	private struct <PressAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Keyboard <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		public PressOptions options; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CDPSession _client; //Field offset: 0x10
	private readonly HashSet<String> _pressedKeys; //Field offset: 0x18
	[CompilerGenerated]
	private int <Modifiers>k__BackingField; //Field offset: 0x20

	internal int Modifiers
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal Keyboard(CDPSession client) { }

	public override Task DownAsync(string key, DownOptions options = null) { }

	[CompilerGenerated]
	internal int get_Modifiers() { }

	private KeyDefinition KeyDescriptionForString(string keyString) { }

	private int ModifierBit(string key) { }

	[AsyncStateMachine(typeof(<PressAsync>d__11))]
	public override Task PressAsync(string key, PressOptions options = null) { }

	[CompilerGenerated]
	internal void set_Modifiers(int value) { }

	public override Task UpAsync(string key) { }

}
