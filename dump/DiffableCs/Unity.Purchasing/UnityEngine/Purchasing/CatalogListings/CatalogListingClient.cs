namespace UnityEngine.Purchasing.CatalogListings;

[Nullable(0)]
[NullableContext(1)]
internal class CatalogListingClient : ICatalogListingClient
{
	[CompilerGenerated]
	private struct <GetCatalogListings>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<CatalogListingResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CatalogListingClient <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private string <schemaUrlEncoded>5__2; //Field offset: 0x28
		[Nullable(0)]
		private ILiveContentAdapterService <liveContentService>5__3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<CatalogListingDto> <accumulated>5__4; //Field offset: 0x38
		[Nullable(0)]
		private string <cursor>5__5; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<ConfigContentData> <pageConfigs>5__6; //Field offset: 0x48
		private int <attempt>5__7; //Field offset: 0x50
		[Nullable(0)]
		private TaskAwaiter<List`1<ConfigContentData>> <>u__1; //Field offset: 0x58
		private TaskAwaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <WaitCoroutine>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		public float seconds; //Field offset: 0x20
		[Nullable(0)]
		public TaskCompletionSource<Boolean> tcs; //Field offset: 0x28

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
		public <WaitCoroutine>d__18(int <>1__state) { }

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

	private static readonly Single[] k_BackoffSecondsPerAttempt; //Field offset: 0x0
	private readonly ILiveContentAdapterClientWrapper m_LiveContentAdapterClientWrapper; //Field offset: 0x10
	private readonly ICatalogListingParser m_Parser; //Field offset: 0x18
	private readonly IUtil m_Util; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly Func<String> m_CloudEnvironmentProvider; //Field offset: 0x28

	private static CatalogListingClient() { }

	public CatalogListingClient(ILiveContentAdapterClientWrapper liveContentAdapterClientWrapper, ICatalogListingParser parser, IUtil util, Func<String> cloudEnvironmentProvider) { }

	[AsyncStateMachine(typeof(<GetCatalogListings>d__15))]
	public override Task<CatalogListingResult> GetCatalogListings() { }

	internal string ResolveSchemaUrl() { }

	[IteratorStateMachine(typeof(<WaitCoroutine>d__18))]
	private static IEnumerator WaitCoroutine(float seconds, TaskCompletionSource<Boolean> tcs) { }

	private Task WaitForSecondsAsync(float seconds) { }

}
