namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class StoreOverrideReverseLookupService : IStoreOverrideReverseLookupService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IStoreOverrideLookupClient> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IStoreOverrideLookupClient <.ctor>b__5_0() { }

	}

	[CompilerGenerated]
	private struct <FetchAll>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncTaskMethodBuilder<Dictionary`2<String, StoreOverrideMatch>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public StoreOverrideReverseLookupService <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private TaskAwaiter<Dictionary`2<String, StoreOverrideMatch>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResolveAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ResolvedUSku> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string nativeId; //Field offset: 0x20
		[Nullable(0)]
		public StoreOverrideReverseLookupService <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private Task<Dictionary`2<String, StoreOverrideMatch>> <task>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private TaskAwaiter<Dictionary`2<String, StoreOverrideMatch>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Func<IStoreOverrideLookupClient> m_ClientFactory; //Field offset: 0x10
	private readonly string m_Store; //Field offset: 0x18
	private readonly object m_Lock; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	private Task<Dictionary`2<String, StoreOverrideMatch>> m_FetchTask; //Field offset: 0x28
	[Nullable(2)]
	private IStoreOverrideLookupClient m_Client; //Field offset: 0x30

	public StoreOverrideReverseLookupService(string store) { }

	internal StoreOverrideReverseLookupService(string store, Func<IStoreOverrideLookupClient> clientFactory) { }

	[AsyncStateMachine(typeof(<FetchAll>d__8))]
	private Task<Dictionary`2<String, StoreOverrideMatch>> FetchAll() { }

	[NullableContext(2)]
	private static ProductType MapProductType(string backendType) { }

	[AsyncStateMachine(typeof(<ResolveAsync>d__7))]
	[NullableContext(2)]
	public override Task<ResolvedUSku> ResolveAsync(string nativeId) { }

}
