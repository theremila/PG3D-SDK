namespace PGCompany.DeviceAttestation;

internal abstract class 丝三与与东丐丘业且 : 丁专丑业上丒七丈丌
{
	[CompilerGenerated]
	private struct 三丛丟丞世丗丂丝上 : IAsyncStateMachine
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

	[CompilerGenerated]
	private struct 专丒丛丏专上丛丙丈 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<丅丘上丆世丅丛丘上> <>t__builder; //Field offset: 0x8
		public 丝三与与东丐丘业且 <>4__this; //Field offset: 0x40
		public bool forceRefresh; //Field offset: 0x48
		private string <tag>5__2; //Field offset: 0x50
		private 丅丘上丆世丅丛丘上 <result>5__3; //Field offset: 0x58
		private int <delayMilliseconds>5__4; //Field offset: 0x80
		private Awaiter<Int32> <>u__1; //Field offset: 0x88
		private int <attempt>5__5; //Field offset: 0x98
		private Awaiter<丅丘上丆世丅丛丘上> <>u__2; //Field offset: 0xA0
		private Awaiter <>u__3; //Field offset: 0xD8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	protected const int 丛丁丌一不丕且丌丅; //Field offset: 0x0
	private const int 三丝丙丆丏且丗丁丘; //Field offset: 0x0
	private const int 丒七丕世丑不丑丕不; //Field offset: 0x0
	private const int 一丏丌三丞与丙丆且; //Field offset: 0x0

	protected 丝三与与东丐丘业且() { }

	protected static 丅丘上丆世丅丛丘上 丄丄丛丞一不丂丝丐(Exception 丞七世丗专七三丐下) { }

	protected override UniTask 且丄丈上丒三与丁丕() { }

	[AsyncStateMachine(typeof(专丒丛丏专上丛丙丈))]
	public override UniTask<丅丘上丆世丅丛丘上> 东丂丞七七丐丘丝世(bool 丑丁七丂丗丘专业丟) { }

	protected abstract UniTask<丅丘上丆世丅丛丘上> 东丗丌丌下丗丆丝万(bool 丑丁七丂丗丘专业丟) { }

	[AsyncStateMachine(typeof(三丛丟丞世丗丂丝上))]
	protected static UniTask<ValueTuple`2<Boolean, T>> 丟丆万上不业与专丗(UniTask<T> 丒丘丙丘丏丒丕丒丐, string 丕丐丑东丙丏丟丁丈) { }

}
