namespace RemoteConfiguration;

internal sealed class RemoteConfigService
{
	[CompilerGenerated]
	private struct 丌丂专丝丟丕上世丆 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task fetching; //Field offset: 0x20
		public RemoteConfigService <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 且丌丕丆丗三丘丛丘 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RemoteConfigService <>4__this; //Field offset: 0x20
		private Task <fetching>5__2; //Field offset: 0x28
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30
		private TaskAwaiter<Task> <>u__2; //Field offset: 0x38
		private TaskAwaiter <>u__3; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string 东丗丒不且下七丌三; //Field offset: 0x0
	private const int 丕万不一丁三丗丕丈; //Field offset: 0x0
	private static RemoteConfigService 丝丞丛丆东丐且丌丌; //Field offset: 0x0
	private static SynchronizationContext 丒丐东丏万世东上专; //Field offset: 0x8
	private readonly 丈丌东丕丗且丒世丟 且丗万与丏丁下丘丟; //Field offset: 0x10
	private readonly TaskCompletionSource<Boolean> 专万丙丟丙丙不万下; //Field offset: 0x18
	private bool 下三丐专东专丝东业; //Field offset: 0x20
	[CompilerGenerated]
	private Action 与万东丁世丘不丆丆; //Field offset: 0x28

	internal event Action 与万东丁世丘不丆丆
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static RemoteConfigService 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 447
	}

	internal Task<Boolean> 丙业丒下丏丐上与东
	{
		internal get { } //Length: 61
	}

	private RemoteConfigService() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Bootstrap() { }

	private void 丁丄丈丐丐不丛专丁() { }

	[AsyncStateMachine(typeof(丌丂专丝丟丕上世丆))]
	private Task 丅丄业丅丌三丗业丏(Task 七世丆丄丈且与丐丁) { }

	[CompilerGenerated]
	internal void 丆丒上丛丁下丙丝丞(Action 丞丟丟上七丗不下丐) { }

	[AsyncStateMachine(typeof(且丌丕丆丗三丘丛丘))]
	internal Task 丈东丁七丕万丒且下() { }

	private static 七丑丌丐丙三与丙一 上丗不丐丙世丏与丌() { }

	[CompilerGenerated]
	internal void 下丏丑丁世东丆三丞(Action 丞丟丟上七丗不下丐) { }

	internal static RemoteConfigService 丑下与丕一丈丅丁丛() { }

	private void 丒与丁丅不三东丈与() { }

	internal string 丗丑丝世丟丁丟丕下(string 丞丝丒万丄上丒丅丑) { }

	[CompilerGenerated]
	private void 丗丞专万丑丌不丘下(object 丏丙下下万世丒丏七) { }

	internal Task<Boolean> 东一东丏丅丏且丝不() { }

}
