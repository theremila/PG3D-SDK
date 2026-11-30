namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class ConnectionsSettingsClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public TaskCompletionSource<String> tcs; //Field offset: 0x10
		[Nullable(0)]
		public UnityWebRequest request; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal void <PostAsync>b__0(AsyncOperation _) { }

	}

	[CompilerGenerated]
	private struct <FetchAndCacheAsync>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ConnectionsSettingsClient <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		private TaskAwaiter<HashSet`1<String>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchEnabledAttributesAsync>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncTaskMethodBuilder<HashSet`1<String>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ConnectionsSettingsClient <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly HashSet<String> k_Empty; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private static HashSet<String> s_Cached; //Field offset: 0x8
	private static bool s_FetchInProgress; //Field offset: 0x10
	private readonly ICoreRegistryHelper m_CoreRegistry; //Field offset: 0x10

	public HashSet<String> CachedEnabledAttributes
	{
		 get { } //Length: 207
	}

	private static ConnectionsSettingsClient() { }

	internal ConnectionsSettingsClient(ICoreRegistryHelper coreRegistry) { }

	public void EnsureFetched() { }

	[AsyncStateMachine(typeof(<FetchAndCacheAsync>d__15))]
	private Task FetchAndCacheAsync() { }

	[AsyncStateMachine(typeof(<FetchEnabledAttributesAsync>d__17))]
	protected override Task<HashSet`1<String>> FetchEnabledAttributesAsync() { }

	public HashSet<String> get_CachedEnabledAttributes() { }

	internal static HashSet<String> ParseEnabledAttributes(string json) { }

	private static Task<String> PostAsync(string url, string body) { }

	internal string ResolveHost() { }

}
