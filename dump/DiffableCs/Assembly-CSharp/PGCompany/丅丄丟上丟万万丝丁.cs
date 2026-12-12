namespace PGCompany;

public static class 丅丄丟上丟万万丝丁
{
	[CompilerGenerated]
	private struct 丂不丌丄丐丝一丝且 : IAsyncStateMachine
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
	private struct 丅下不东丆丈丆上上 : IAsyncStateMachine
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
	private sealed class 丑丟丐丒丙丅丙丌丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丟丐丒丙丅丙丌丏(int <>1__state) { }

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

	[CompilerGenerated]
	private struct 丛丁下三且丛万专上 : IAsyncStateMachine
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

	private static string 上东丑丁与一丂丐丝; //Field offset: 0x0
	private static readonly string 丘丟丒世丕丆七七一; //Field offset: 0x8
	private static Coroutine 丑东万丛丛丒七丂专; //Field offset: 0x10
	private static CancellationTokenSource 不丁丙三丐丕丏七丂; //Field offset: 0x18
	private static HttpClient 世东丛上丌丒丛丞丌; //Field offset: 0x20

	private static 丅丄丟上丟万万丝丁() { }

	[AsyncStateMachine(typeof(丅下不东丆丈丆上上))]
	private static Task 七丁丁丝丙不丕一一(string 七丐专丕与丝丕专丗, string 丏丅丌七丆专丗万丁, CancellationToken 丝世丄三丅下七丙上) { }

	[AsyncStateMachine(typeof(丂不丌丄丐丝一丝且))]
	private static Task<Boolean> 丅丑丅丕丅丛丌丛七(string 丘专丝丄一三不丁丂, string 一丘世七东丏丗丐丆, CancellationToken 丝世丄三丅下七丙上) { }

	[AsyncStateMachine(typeof(丛丁下三且丛万专上))]
	private static Task<Boolean> 丆丈丂丐上丆丒丆丕(string 丘专丝丄一三不丁丂, CancellationToken 丝世丄三丅下七丙上) { }

	[IteratorStateMachine(typeof(丑丟丐丒丙丅丙丌丏))]
	private static IEnumerator 万丐丅世上丟业丛且(Action<Boolean, Exception> 丛专丂七上丙丂丗丝, CancellationToken 丝世丄三丅下七丙上) { }

	public static void 三丆丒丅丏丌丕丘丗() { }

	public static void 不丁七且丒丏丄一东(Action<Boolean, Exception> 丛专丂七上丙丂丗丝) { }

}
