namespace PuppeteerSharp.Helpers;

internal class AsyncDictionaryHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0
		public static Action <>9__5_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <TryGetItemAsync>b__5_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public AsyncDictionaryHelper<TKey, TValue> <>4__this; //Field offset: 0x0
		public TKey key; //Field offset: 0x0

		public <>c__DisplayClass4_0() { }

		internal void <GetItemAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <GetItemAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<TValue> <>t__builder; //Field offset: 0x0
		public AsyncDictionaryHelper<TKey, TValue> <>4__this; //Field offset: 0x0
		public TKey key; //Field offset: 0x0
		private ConfiguredTaskAwaiter<TValue> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryGetItemAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<TValue> <>t__builder; //Field offset: 0x0
		public AsyncDictionaryHelper<TKey, TValue> <>4__this; //Field offset: 0x0
		public TKey key; //Field offset: 0x0
		private ConfiguredTaskAwaiter<TValue> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string _timeoutMessage; //Field offset: 0x0
	private readonly MultiMap<TKey, TaskCompletionSource`1<TValue>> _pendingRequests; //Field offset: 0x0
	private readonly ConcurrentDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

	public AsyncDictionaryHelper`2(ConcurrentDictionary<TKey, TValue> dictionary, string timeoutMessage) { }

	internal void AddItem(TKey key, TValue value) { }

	[AsyncStateMachine(typeof(<GetItemAsync>d__4))]
	internal Task<TValue> GetItemAsync(TKey key) { }

	[AsyncStateMachine(typeof(<TryGetItemAsync>d__5))]
	internal Task<TValue> TryGetItemAsync(TKey key) { }

}
