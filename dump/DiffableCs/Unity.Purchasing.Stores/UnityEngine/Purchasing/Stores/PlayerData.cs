namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class PlayerData : IPlayerData
{
	[CompilerGenerated]
	private struct <CreatePlayerIdentityAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<PlayerIdentity> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PlayerData <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string impressionId; //Field offset: 0x28
		[Nullable(0)]
		private string <idfa>5__2; //Field offset: 0x30
		[Nullable(0)]
		private string <idfv>5__3; //Field offset: 0x38
		[Nullable(0)]
		private string <gaid>5__4; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 2, 2, 2})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"appInstanceId", "firebaseSessionId", "firebaseAppId"})]
		private TaskAwaiter<ValueTuple`3<String, String, String>> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchEnabledFirebaseIdsAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 2, 2, 2})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"appInstanceId", "firebaseSessionId", "firebaseAppId"})]
		public AsyncTaskMethodBuilder<ValueTuple`3<String, String, String>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PlayerData <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IFirebaseAnalyticsClient client; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private HashSet<String> <enabledAttributes>5__2; //Field offset: 0x30
		[Nullable(0)]
		private string <appInstanceId>5__3; //Field offset: 0x38
		[Nullable(0)]
		private string <firebaseSessionId>5__4; //Field offset: 0x40
		[Nullable(0)]
		private string <firebaseAppId>5__5; //Field offset: 0x48
		private bool <defaultAppConfigured>5__6; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 2})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sessionId", "timedOut"})]
		private TaskAwaiter<ValueTuple`2<String, Boolean>> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static String[] s_ConsentStatesStrings; //Field offset: 0x0
	private static readonly Dictionary<String, String> s_RegionTableCurrencyCorrections; //Field offset: 0x8
	[CompilerGenerated]
	private string <DisplayName>k__BackingField; //Field offset: 0x10
	private readonly ICoreRegistryHelper m_CoreRegistry; //Field offset: 0x18
	private readonly IUtil m_Util; //Field offset: 0x20
	private readonly IStoreLocationContext m_StoreLocationContext; //Field offset: 0x28
	private readonly Func<DeviceLocale> m_DeviceLocaleReader; //Field offset: 0x30
	[Nullable(2)]
	private IGoogleAdvertisingIdClient m_AdvertisingIdClient; //Field offset: 0x38
	[Nullable(2)]
	private IFirebaseAnalyticsClient m_FirebaseAnalyticsClient; //Field offset: 0x40
	[Nullable(2)]
	private ConnectionsSettingsClient m_ConnectionsSettingsClient; //Field offset: 0x48
	[Nullable(2)]
	private INativeAppleStore m_NativeStore; //Field offset: 0x50
	[Nullable(2)]
	private string m_CachedAppInstanceId; //Field offset: 0x58
	[Nullable(2)]
	private string m_CachedFirebaseSessionId; //Field offset: 0x60
	private bool m_FirebaseSessionIdTimedOut; //Field offset: 0x68
	[Nullable(2)]
	private string m_CachedFirebaseAppId; //Field offset: 0x70

	private ConsentState ConsentState
	{
		private get { } //Length: 7
	}

	private string ConsentStateAdsIntent
	{
		private get { } //Length: 116
	}

	private string ConsentStateAnalyticsIntent
	{
		private get { } //Length: 121
	}

	public override string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private HashSet<String> EnabledAttributes
	{
		private get { } //Length: 341
	}

	public override bool FirebaseDefaultAppConfigured
	{
		 get { } //Length: 324
	}

	private static bool IsApplePlatform
	{
		private get { } //Length: 144
	}

	[Nullable(2)]
	private string m_AnalyticsId
	{
		[NullableContext(2)]
		private get { } //Length: 3
	}

	[Nullable(2)]
	private string m_SessionId
	{
		[NullableContext(2)]
		private get { } //Length: 53
	}

	private static PlayerData() { }

	[Inject]
	[Preserve]
	internal PlayerData(ICoreRegistryHelper coreRegistry, IUtil util, IStoreLocationContext storeLocationContext) { }

	internal PlayerData(ICoreRegistryHelper coreRegistry, IUtil util, IStoreLocationContext storeLocationContext, Func<DeviceLocale> deviceLocaleReader) { }

	[AsyncStateMachine(typeof(<CreatePlayerIdentityAsync>d__29))]
	public override Task<PlayerIdentity> CreatePlayerIdentityAsync(string impressionId = null) { }

	[NullableContext(2)]
	internal static string CurrencyForCountry(string alpha2CountryCode) { }

	[NullableContext(2)]
	private static string CurrencyOf(RegionInfo region) { }

	[AsyncStateMachine(typeof(<FetchEnabledFirebaseIdsAsync>d__30))]
	internal Task<ValueTuple`3<String, String, String>> FetchEnabledFirebaseIdsAsync(IFirebaseAnalyticsClient client) { }

	private ConsentState get_ConsentState() { }

	private string get_ConsentStateAdsIntent() { }

	private string get_ConsentStateAnalyticsIntent() { }

	[CompilerGenerated]
	public override string get_DisplayName() { }

	private HashSet<String> get_EnabledAttributes() { }

	public override bool get_FirebaseDefaultAppConfigured() { }

	private static bool get_IsApplePlatform() { }

	[NullableContext(2)]
	private string get_m_AnalyticsId() { }

	[NullableContext(2)]
	private string get_m_SessionId() { }

	public override CheckoutLocation GetCheckoutLocation() { }

	[NullableContext(2)]
	private string GetCurrentLocaleCodeIfValid() { }

	[NullableContext(2)]
	private RegionInfo GetDefaultRegionInfo() { }

	[NullableContext(2)]
	private static string SelectCurrency(string storeCountry, string storeCurrency, DeviceLocale deviceLocale, RegionInfo defaultRegion) { }

}
