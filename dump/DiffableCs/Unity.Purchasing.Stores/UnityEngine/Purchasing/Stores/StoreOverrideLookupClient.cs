namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class StoreOverrideLookupClient : IStoreOverrideLookupClient
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, StoreOverrideMatch>, Boolean> <>9__5_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, StoreOverrideMatch>, String> <>9__5_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, StoreOverrideMatch>, StoreOverrideMatch> <>9__5_3; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Lookup>b__5_1(KeyValuePair<String, StoreOverrideMatch> kv) { }

		[NullableContext(0)]
		internal string <Lookup>b__5_2(KeyValuePair<String, StoreOverrideMatch> kv) { }

		[NullableContext(0)]
		internal StoreOverrideMatch <Lookup>b__5_3(KeyValuePair<String, StoreOverrideMatch> kv) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public string store; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <Lookup>b__0(KeyValuePair<String, Dictionary`2<String, StoreOverrideMatch>> kv) { }

	}

	[CompilerGenerated]
	private struct <Lookup>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncTaskMethodBuilder<Dictionary`2<String, StoreOverrideMatch>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string store; //Field offset: 0x20
		[Nullable(0)]
		public StoreOverrideLookupClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass5_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private TaskAwaiter<Response`1<Dictionary`2<String, Dictionary`2<String, StoreOverrideMatch>>>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private PaymentProviderApiClient m_ApiClient; //Field offset: 0x10
	[Nullable(2)]
	private Configuration m_Configuration; //Field offset: 0x18
	[Nullable(2)]
	private string m_ProjectId; //Field offset: 0x20

	public StoreOverrideLookupClient() { }

	[AsyncStateMachine(typeof(<Lookup>d__5))]
	public override Task<Dictionary`2<String, StoreOverrideMatch>> Lookup(string store) { }

	private static string ResolveHost(IProjectConfiguration cfg) { }

	private bool TryEnsureClient() { }

}
