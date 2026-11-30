namespace PGCompany.DeviceAttestation;

internal abstract class 专万丂丙丂丙丞丟丕 : 丂且丄丞丛丄丐丑一
{
	[CompilerGenerated]
	private struct 丘丞且专丏丁与一丁 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<与丞七一丐丄上不丆> <>t__builder; //Field offset: 0x8
		public 专万丂丙丂丙丞丟丕 <>4__this; //Field offset: 0x40
		public bool forceRefresh; //Field offset: 0x48
		private string <tag>5__2; //Field offset: 0x50
		private 与丞七一丐丄上不丆 <result>5__3; //Field offset: 0x58
		private int <delayMilliseconds>5__4; //Field offset: 0x80
		private Awaiter<Int32> <>u__1; //Field offset: 0x88
		private int <attempt>5__5; //Field offset: 0x98
		private Awaiter<与丞七一丐丄上不丆> <>u__2; //Field offset: 0xA0
		private Awaiter <>u__3; //Field offset: 0xD8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丘丟不丗丟丙下丐一 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"timedOut", "result"})]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<Boolean, T>> <>t__builder; //Field offset: 0x0
		public UniTask<T> task; //Field offset: 0x0
		public string timeoutLogMessage; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, T>> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	protected const int 世丗世世丞丐丐不丟; //Field offset: 0x0
	private const int 世东丈不与专丁丅下; //Field offset: 0x0
	private const int 丘丈丁一丑丐丈丑丂; //Field offset: 0x0
	private const int 万丄丗专丗东不不东; //Field offset: 0x0

	protected 专万丂丙丂丙丞丟丕() { }

	protected abstract UniTask<与丞七一丐丄上不丆> 一丁丆下丟不业丒丞(bool 且丌丆丝丗丅丑丝丝) { }

	[AsyncStateMachine(typeof(丘丟不丗丟丙下丐一))]
	protected static UniTask<ValueTuple`2<Boolean, T>> 七下丄与丟世丆三丝(UniTask<T> 一专丂丏丝丞与不丐, string 不丏丆与丄东一丏丆) { }

	protected static 与丞七一丐丄上不丆 与丙丞丑丐且不丟丙(Exception 丆丒丂七不丝丞丕丁) { }

	protected override UniTask 丒专丏世丆丒丒万三() { }

	[AsyncStateMachine(typeof(丘丞且专丏丁与一丁))]
	public override UniTask<与丞七一丐丄上不丆> 专世丌丝丂世且且丛(bool 且丌丆丝丗丅丑丝丝) { }

}
