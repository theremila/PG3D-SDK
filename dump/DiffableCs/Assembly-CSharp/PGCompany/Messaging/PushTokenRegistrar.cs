namespace PGCompany.Messaging;

internal sealed class PushTokenRegistrar
{
	[CompilerGenerated]
	private struct 丄丆丐丏丄下丈不丆 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x10
		private int <attempt>5__2; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丏丝丄且丆丑丝丂丘
	{
		public UniTaskCompletionSource<丙不丒业万丆丁丛丐> completion; //Field offset: 0x10

		public 丏丝丄且丆丑丝丂丘() { }

		internal void 丑丁丞丝丝丐三丙万(Dictionary<String, Object> serverResponse, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

	}

	[CompilerGenerated]
	private struct 丒不与丅丏下专丁丂 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public float seconds; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public int attempt; //Field offset: 0x28
		private float <startTime>5__2; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 专丛丁丏丏丑丏丗丆 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		private bool <completed>5__2; //Field offset: 0x20
		private bool <available>5__3; //Field offset: 0x21
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, Boolean>> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class 丙不丒业万丆丁丛丐
	{
		internal bool 丐丆丑专上丙下丌且; //Field offset: 0x10
		internal string 丘与丙下世专丞与丆; //Field offset: 0x18

		public 丙不丒业万丆丁丛丐() { }

	}

	[CompilerGenerated]
	private struct 业丕丕不业丂丐上东 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Task<String> <tokenFuture>5__2; //Field offset: 0x28
		private bool <completed>5__3; //Field offset: 0x30
		private string <token>5__4; //Field offset: 0x38
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, String>> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丝上业丞丅丁丆三丁 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int attempt; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private string <playerId>5__2; //Field offset: 0x28
		private string <source>5__3; //Field offset: 0x30
		private string <tokenFilePath>5__4; //Field offset: 0x38
		private 丐万七业丙丌丆丕丝 <tokenMetadata>5__5; //Field offset: 0x40
		private bool <received>5__6; //Field offset: 0x48
		private 丙不丒业万丆丁丛丐 <response>5__7; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58
		private Awaiter<String> <>u__2; //Field offset: 0x68
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, 丙不丒业万丆丁丛丐>> <>u__3; //Field offset: 0x80
		private Awaiter <>u__4; //Field offset: 0xA0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string 东丗丒不且下七丌三; //Field offset: 0x0
	private static readonly Single[] 业丙丞丑丐且七业上; //Field offset: 0x0
	private const string 丒丟丅丌丌丐丈丁丗; //Field offset: 0x0
	private const string 丒丝东不三丐丁下且; //Field offset: 0x0
	private const float 且丈丑东丈丗不丅丁; //Field offset: 0x0
	private const float 七丞下万一三丙与上; //Field offset: 0x0
	private const float 丗丕业丈万丈丙丑丂; //Field offset: 0x0
	private const int 七丂下业丈丙丑丞丝; //Field offset: 0x0
	private const string 世丄丆丗上丑丘丟下; //Field offset: 0x0
	private const string 丒丆上三丗丁下一丗; //Field offset: 0x0
	private const string 与丆丛与丑且一不丞; //Field offset: 0x0
	private const string 七一丝与丞且丆丛丑; //Field offset: 0x0
	private const string 丞丙丂专丈与上世丟; //Field offset: 0x0
	private const string 丅丌丛丘丁一不且丄; //Field offset: 0x0
	private const float 上丆丙世丟七丕下丌; //Field offset: 0x0
	private static CancellationTokenSource 三丑业丆丘丂丆与业; //Field offset: 0x8
	private static bool 七丙专丈丅且丐丝丌; //Field offset: 0x10
	private static bool 业丑丘丕丘丞丘专下; //Field offset: 0x11
	private static bool 丗下三丟丙下专丙丛; //Field offset: 0x12
	private static bool 丄丁一上丐丈三丄业; //Field offset: 0x13
	private static int 三丝丅丗丂三丂丌丅; //Field offset: 0x14
	internal static bool 三丂丆专不业丌丐不; //Field offset: 0x18

	private static CultureInfo 上专东下丏万下一七
	{
		private get { } //Length: 64
	}

	private static bool 丌上丆一丐丆丟三东
	{
		private get { } //Length: 128
	}

	private static bool 丕丄丌丟丘丙丞上丂
	{
		private get { } //Length: 130
	}

	private static PushTokenRegistrar() { }

	private PushTokenRegistrar() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	internal static void EnsureStarted() { }

	[AsyncStateMachine(typeof(丄丆丐丏丄下丈不丆))]
	private static UniTaskVoid 丂一丌丂丅业不世丂(CancellationToken 且丑三丗不丒与丘七) { }

	private static void 丂丌七丞丂万丙丄丈(string 丞丘下三丗且七丄丏, 丐万七业丙丌丆丕丝 丆丈丞丘丆且丌丌丆, string 丕丄上丏丙丄丟万一) { }

	private static void 丂丏业且丏与丌世丑() { }

	private static string 七丏丄与专丏一与丏() { }

	private static Task<String> 七丐丟业丆三三丆三() { }

	private static void 丆丏业丒丏七丘丟丒(bool 丈丆丄丛上且丌丁丞) { }

	private static string 丆丘丛丞东丂上丙丅() { }

	private static bool 三丄万东丁丈不丁七(string 丞丘下三丗且七丄丏, DateTime 不丂丑丙丈丒丟丐不, string 丏丈与丒专丞丐丌一, int 丟七丞丑丈万七丗丌, string 丙三丏与丞三三东丌) { }

	private static void 三万丑七与下丂丈丛() { }

	private static void 三且丌万不丐丂丄三(string 且与丆丐业丗丒丟丝, int 丝下丑下丂下业丑丁) { }

	[AsyncStateMachine(typeof(丝上业丞丅丁丆三丁))]
	private static UniTask 下且丐世上丟丟丝丁(int 丝下丑下丂下业丑丁, CancellationToken 且丑三丗不丒与丘七) { }

	private static Task<Boolean> 丌三丑丘一丝世丘不() { }

	private static bool 不丌世丘丂丅丕丙专() { }

	private static string 与万丙丟丐丘上不丗(string 丙三丏与丞三三东丌) { }

	private static float 与丑丛且专专且丞丟(int 丝下丑下丂下业丑丁) { }

	private static bool 与专业丝与东丒丟丟() { }

	private static CultureInfo 丏一三丈丝与一丐丂() { }

	private static bool 专丄丐丞与丛丁丑丂() { }

	[AsyncStateMachine(typeof(丒不与丅丏下专丁丂))]
	private static UniTask 专万丛丐丄业丗丕不(float 丘三丘万丐与丐丂丗, int 丝下丑下丂下业丑丁, CancellationToken 且丑三丗不丒与丘七) { }

	[AsyncStateMachine(typeof(业丕丕不业丂丐上东))]
	private static UniTask<String> 世业业丒丙且业下与(CancellationToken 且丑三丗不丒与丘七) { }

	private static void 丘一丏丞七三业万东() { }

	private static string 丘丆专丅丗且世一丏(out string 丕丄上丏丙丄丟万一) { }

	private static void 丘下丄万丐一且丙业(string 与七万丘且上丅丘丌, int 丝下丑下丂下业丑丁, string 且与丆丐业丗丒丟丝) { }

	[AsyncStateMachine(typeof(专丛丁丏丏丑丏丗丆))]
	private static UniTask 东丘七不丝世业丕丟(CancellationToken 且丑三丗不丒与丘七) { }

	private static void 丞丅七丒丙丘七与下() { }

	private static bool 丞丒丝不三丗丑丅与(string 丄上业丆丑七且丞不, out string 丙三丏与丞三三东丌) { }

	private static void 丟丏丒丒丁丅丛丁业() { }

	private static void 丟丑业丕丝丘七丄与(object 丂且一丙丅丄丆丕下, TokenReceivedEventArgs 三丆专丒丆丙丗丕上) { }

	private static string 丟丗与丈丏丛丙专不() { }

	private static bool 丟丟丐丕丂丆丗丒专(string 丞丘下三丗且七丄丏, string 丙三丏与丞三三东丌, DateTime 不丂丑丙丈丒丟丐不, string 丏丈与丒专丞丐丌一, int 丟七丞丑丈万七丗丌, UniTaskCompletionSource<丙不丒业万丆丁丛丐> 丝丆与且与丅丈丂丄, out 丐万七业丙丌丆丕丝 丆丈丞丘丆且丌丌丆) { }

}
