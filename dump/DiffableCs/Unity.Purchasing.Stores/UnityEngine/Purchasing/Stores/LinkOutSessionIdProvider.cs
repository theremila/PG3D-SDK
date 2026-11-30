namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class LinkOutSessionIdProvider : ILinkOutSessionIdProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DateTime> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DateTime <.ctor>b__10_0() { }

	}

	[CompilerGenerated]
	private struct <FetchAndStoreWithNoRetries>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LinkOutSessionIdProvider <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IPlayerData playerData; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Func<DeviceInfo> deviceInfoFactory; //Field offset: 0x30
		[Nullable(0)]
		public string playerId; //Field offset: 0x38
		private DateTime <requestedAtUtc>5__2; //Field offset: 0x40
		private bool <firebaseDefaultAppConfigured>5__3; //Field offset: 0x48
		[Nullable(0)]
		private IPaymentProviderService <>7__wrap3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PlayerIdentity> <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private TaskAwaiter<String> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetLinkOutSessionId>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LinkOutSessionIdProvider <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IPlayerData playerData; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Func<DeviceInfo> deviceInfoFactory; //Field offset: 0x30
		[Nullable(0)]
		private string <playerId>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly TimeSpan k_SessionLifetime; //Field offset: 0x0
	private static readonly TimeSpan k_RefreshWindowBeforeExpiry; //Field offset: 0x8
	private readonly ICoreRegistryHelper m_CoreRegistryHelper; //Field offset: 0x10
	private readonly IPaymentProviderClientWrapper m_PaymentProviderClientWrapper; //Field offset: 0x18
	private readonly ILogger m_Logger; //Field offset: 0x20
	private readonly Func<DateTime> m_UtcNow; //Field offset: 0x28
	[Nullable(2)]
	private string m_CachedId; //Field offset: 0x30
	[Nullable(2)]
	private string m_CachedPlayerId; //Field offset: 0x38
	private DateTime m_CachedIdCreatedAtUtc; //Field offset: 0x40
	private bool m_CachedIdHasUnconfiguredFirebaseIds; //Field offset: 0x48

	private TimeSpan CachedIdAge
	{
		private get { } //Length: 122
	}

	private bool CachedIdAgeIsNegative
	{
		private get { } //Length: 107
	}

	private bool CachedIdHasExpired
	{
		private get { } //Length: 152
	}

	private TimeSpan CachedIdTimeUntilExpiry
	{
		private get { } //Length: 152
	}

	private bool HasCachedId
	{
		private get { } //Length: 9
	}

	private static LinkOutSessionIdProvider() { }

	[Inject]
	[Preserve]
	internal LinkOutSessionIdProvider(ICoreRegistryHelper coreRegistryHelper, IPaymentProviderClientWrapper paymentProviderClientWrapper, ILogger logger) { }

	internal LinkOutSessionIdProvider(ICoreRegistryHelper coreRegistryHelper, IPaymentProviderClientWrapper paymentProviderClientWrapper, ILogger logger, Func<DateTime> utcNow) { }

	private string CachedIdIfPlayerUnchanged(string playerId) { }

	private void Clear() { }

	[AsyncStateMachine(typeof(<FetchAndStoreWithNoRetries>d__25))]
	private Task<String> FetchAndStoreWithNoRetries(string playerId, IPlayerData playerData, Func<DeviceInfo> deviceInfoFactory) { }

	private TimeSpan get_CachedIdAge() { }

	private bool get_CachedIdAgeIsNegative() { }

	private bool get_CachedIdHasExpired() { }

	private TimeSpan get_CachedIdTimeUntilExpiry() { }

	private bool get_HasCachedId() { }

	[AsyncStateMachine(typeof(<GetLinkOutSessionId>d__22))]
	public override Task<String> GetLinkOutSessionId(IPlayerData playerData, Func<DeviceInfo> deviceInfoFactory) { }

	private void LogVerbose(string message, string className = "LinkOutSessionIdProvider", string callerName = "") { }

}
