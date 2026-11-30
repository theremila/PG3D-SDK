namespace PGCompany;

public static class 与丑业丒且丟丌一丐
{
	[CompilerGenerated]
	private struct 下丒与丝丙丐世世丘 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public string pathToFile; //Field offset: 0x20
		public string pixelId; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private MultipartFormDataContent <multipartContent>5__2; //Field offset: 0x38
		private Stream <fileStream>5__3; //Field offset: 0x40
		private StreamContent <streamContent>5__4; //Field offset: 0x48
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丗丒丝不丅世丙丌丈 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string pathToPrefsFile; //Field offset: 0x20
		public string pathToPlayerPrefsCopy; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private FileStream <fs>5__2; //Field offset: 0x38
		private FileStream <destinationStream>5__3; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丕下丂丐世下且丌丙 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public string pixelId; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 世万三丗专下丁丝七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public Action<Boolean, Exception> continuation; //Field offset: 0x28
		private Task<Boolean> <sendTask>5__2; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 世万三丗专下丁丝七(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static string 丟东七上丁与且丆万; //Field offset: 0x0
	private static readonly string 东丏丅不丒丞丑丗东; //Field offset: 0x8
	private static Coroutine 丗丈业丄丆丟东丈丝; //Field offset: 0x10
	private static CancellationTokenSource 丒丞七丁丒丂丕三上; //Field offset: 0x18
	private static HttpClient 丗丌丒业上丝丌丁丙; //Field offset: 0x20

	private static 与丑业丒且丟丌一丐() { }

	[AsyncStateMachine(typeof(下丒与丝丙丐世世丘))]
	private static Task<Boolean> 丁丑丗丂世三丕丟丏(string 丞且丗万丞专丂丟丁, string 丈丆上丘丞丗七业丛, CancellationToken 且丑三丗不丒与丘七) { }

	[AsyncStateMachine(typeof(丕下丂丐世下且丌丙))]
	private static Task<Boolean> 与丟丟下上丙丕丒且(string 丞且丗万丞专丂丟丁, CancellationToken 且丑三丗不丒与丘七) { }

	public static void 世丏丑丌一下丁丏丗() { }

	public static void 丘业与与丆丅上业三(Action<Boolean, Exception> 丘丟七丐不丟丏丏下) { }

	[IteratorStateMachine(typeof(世万三丗专下丁丝七))]
	private static IEnumerator 业且三业丅丏万丟丝(Action<Boolean, Exception> 丘丟七丐不丟丏丏下, CancellationToken 且丑三丗不丒与丘七) { }

	[AsyncStateMachine(typeof(丗丒丝不丅世丙丌丈))]
	private static Task 丟丙丈不丝丈且三丐(string 丞业不丗丙不丗下丆, string 丙世丗上七丆专且丐, CancellationToken 且丑三丗不丒与丘七) { }

}
