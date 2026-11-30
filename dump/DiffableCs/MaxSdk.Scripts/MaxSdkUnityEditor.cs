//Type is in global namespace

public class MaxSdkUnityEditor : MaxSdkBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <InitializeSdk>b__13_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public string adUnitIdentifier; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal void <CreateBanner>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public string adUnitIdentifier; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal void <LoadBanner>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public string adUnitIdentifier; //Field offset: 0x10

		public <>c__DisplayClass47_0() { }

		internal void <CreateMRec>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public string adUnitIdentifier; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		internal void <LoadMRec>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		public string adUnitIdentifier; //Field offset: 0x10

		public <>c__DisplayClass61_0() { }

		internal void <LoadInterstitial>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass67_0
	{
		public string adUnitIdentifier; //Field offset: 0x10

		public <>c__DisplayClass67_0() { }

		internal void <LoadAppOpenAd>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		public string adUnitIdentifier; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		internal void <LoadRewardedAd>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <ExecuteAction>d__98 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float seconds; //Field offset: 0x20
		public Action action; //Field offset: 0x28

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
		public <ExecuteAction>d__98(int <>1__state) { }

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

	private static bool _isInitialized; //Field offset: 0x0
	private static bool _hasUserConsent; //Field offset: 0x1
	private static bool _isUserConsentSet; //Field offset: 0x2
	private static bool _doNotSell; //Field offset: 0x3
	private static bool _isDoNotSellSet; //Field offset: 0x4
	private static bool _showStubAds; //Field offset: 0x5
	private static SafeAreaInsets _safeAreaInsets; //Field offset: 0x8
	private static readonly HashSet<String> RequestedAdUnits; //Field offset: 0x10
	private static readonly HashSet<String> ReadyAdUnits; //Field offset: 0x18
	private static readonly Dictionary<String, GameObject> StubBanners; //Field offset: 0x20
	private static readonly Dictionary<String, Object> BannerPlacements; //Field offset: 0x28
	private static readonly Dictionary<String, Object> MRecPlacements; //Field offset: 0x30
	private static bool isMuted; //Field offset: 0x38

	private static MaxSdkUnityEditor() { }

	public MaxSdkUnityEditor() { }

	private static void AddReadyAdUnit(string adUnitId) { }

	[Obsolete("This API has been deprecated and will be removed in a future release. Please use CreateBanner(string adUnitIdentifier, AdViewConfiguration configuration) instead.")]
	public static void CreateBanner(string adUnitIdentifier, float x, float y) { }

	[Obsolete("This API has been deprecated and will be removed in a future release. Please use CreateBanner(string adUnitIdentifier, AdViewConfiguration configuration) instead.")]
	public static void CreateBanner(string adUnitIdentifier, BannerPosition bannerPosition) { }

	public static void CreateBanner(string adUnitIdentifier, AdViewConfiguration configuration) { }

	private static Dictionary<String, String> CreateBaseEventPropsDictionary(string eventName, string adUnitId, string placement = null) { }

	[Obsolete("This API has been deprecated and will be removed in a future release. Please use CreateMRec(string adUnitIdentifier, AdViewConfiguration configuration) instead.")]
	public static void CreateMRec(string adUnitIdentifier, float x, float y) { }

	[Obsolete("This API has been deprecated and will be removed in a future release. Please use CreateMRec(string adUnitIdentifier, AdViewConfiguration configuration) instead.")]
	public static void CreateMRec(string adUnitIdentifier, AdViewPosition mrecPosition) { }

	public static void CreateMRec(string adUnitIdentifier, AdViewConfiguration configuration) { }

	private static void CreateStubBanner(string adUnitIdentifier, AdViewPosition bannerPosition) { }

	public static void DestroyBanner(string adUnitIdentifier) { }

	public static void DestroyMRec(string adUnitIdentifier) { }

	public static void DisableStubAds() { }

	private static void EnsureInitialized() { }

	[IteratorStateMachine(typeof(<ExecuteAction>d__98))]
	private static IEnumerator ExecuteAction(float seconds, Action action) { }

	private static void ExecuteWithDelay(float seconds, Action action) { }

	public static string GetAdValue(string adUnitIdentifier, string key) { }

	public static List<MediatedNetworkInfo> GetAvailableMediatedNetworks() { }

	public static Rect GetBannerLayout(string adUnitIdentifier) { }

	public static Rect GetMRecLayout(string adUnitIdentifier) { }

	public static SafeAreaInsets GetSafeAreaInsets() { }

	public static SdkConfiguration GetSdkConfiguration() { }

	public static bool HasUserConsent() { }

	public static void HideBanner(string adUnitIdentifier) { }

	public static void HideMRec(string adUnitIdentifier) { }

	[RuntimeInitializeOnLoadMethod]
	public static void InitializeMaxSdkUnityEditorOnLoad() { }

	public static void InitializeSdk(String[] adUnitIds = null) { }

	private static bool IsAdUnitReady(string adUnitId) { }

	private static bool IsAdUnitRequested(string adUnitId) { }

	public static bool IsAppOpenAdReady(string adUnitIdentifier) { }

	public static bool IsDoNotSell() { }

	public static bool IsDoNotSellSet() { }

	public static bool IsInitialized() { }

	public static bool IsInterstitialReady(string adUnitIdentifier) { }

	public static bool IsMuted() { }

	public static bool IsRewardedAdReady(string adUnitIdentifier) { }

	public static bool IsUserConsentSet() { }

	public static bool IsVerboseLoggingEnabled() { }

	public static void LoadAppOpenAd(string adUnitIdentifier) { }

	public static void LoadBanner(string adUnitIdentifier) { }

	public static void LoadInterstitial(string adUnitIdentifier) { }

	public static void LoadMRec(string adUnitIdentifier) { }

	public static void LoadRewardedAd(string adUnitIdentifier) { }

	private static void RemoveReadyAdUnit(string adUnitId) { }

	private static void RequestAdUnit(string adUnitId) { }

	public static void SetAppOpenAdExtraParameter(string adUnitIdentifier, string key, string value) { }

	public static void SetAppOpenAdLocalExtraParameter(string adUnitIdentifier, string key, object value) { }

	public static void SetBannerBackgroundColor(string adUnitIdentifier, Color color) { }

	public static void SetBannerCustomData(string adUnitIdentifier, string customData) { }

	public static void SetBannerExtraParameter(string adUnitIdentifier, string key, string value) { }

	public static void SetBannerLocalExtraParameter(string adUnitIdentifier, string key, object value) { }

	public static void SetBannerPlacement(string adUnitIdentifier, string placement) { }

	public static void SetBannerWidth(string adUnitIdentifier, float width) { }

	public static void SetCreativeDebuggerEnabled(bool enabled) { }

	public static void SetDoNotSell(bool doNotSell) { }

	public static void SetExceptionHandlerEnabled(bool enabled) { }

	public static void SetExtraParameter(string key, string value) { }

	public static void SetHasUserConsent(bool hasUserConsent) { }

	public static void SetInterstitialExtraParameter(string adUnitIdentifier, string key, string value) { }

	public static void SetInterstitialLocalExtraParameter(string adUnitIdentifier, string key, object value) { }

	public static void SetMRecCustomData(string adUnitIdentifier, string customData) { }

	public static void SetMRecExtraParameter(string adUnitIdentifier, string key, string value) { }

	public static void SetMRecLocalExtraParameter(string adUnitIdentifier, string key, object value) { }

	public static void SetMRecPlacement(string adUnitIdentifier, string placement) { }

	public static void SetMuted(bool muted) { }

	public static void SetRewardedAdExtraParameter(string adUnitIdentifier, string key, string value) { }

	public static void SetRewardedAdLocalExtraParameter(string adUnitIdentifier, string key, object value) { }

	[Obsolete("This API has been deprecated and will be removed in a future release. Please set your SDK key in the AppLovin Integration Manager.")]
	public static void SetSdkKey(string sdkKey) { }

	public static void SetSegmentCollection(MaxSegmentCollection segmentCollection) { }

	public static void SetTestDeviceAdvertisingIdentifiers(String[] advertisingIdentifiers) { }

	public static void SetUserData(MaxUserData userData) { }

	public static void SetUserId(string userId) { }

	public static void SetVerboseLogging(bool enabled) { }

	public static void ShowAppOpenAd(string adUnitIdentifier, string placement = null, string customData = null) { }

	public static void ShowBanner(string adUnitIdentifier) { }

	public static void ShowCreativeDebugger() { }

	public static void ShowInterstitial(string adUnitIdentifier, string placement = null, string customData = null) { }

	public static void ShowMediationDebugger() { }

	public static void ShowMRec(string adUnitIdentifier) { }

	public static void ShowRewardedAd(string adUnitIdentifier, string placement = null, string customData = null) { }

	private static void ShowStubAppOpenAd(string adUnitIdentifier, string placement) { }

	private static void ShowStubInterstitial(string adUnitIdentifier, string placement) { }

	private static void ShowStubRewardedAd(string adUnitIdentifier, string placement) { }

	public static void StartBannerAutoRefresh(string adUnitIdentifier) { }

	public static void StartMRecAutoRefresh(string adUnitIdentifier) { }

	public static void StopBannerAutoRefresh(string adUnitIdentifier) { }

	public static void StopMRecAutoRefresh(string adUnitIdentifier) { }

	public static void TrackEvent(string name, IDictionary<String, String> parameters = null) { }

	[Obsolete("This API has been deprecated and will be removed in a future release. Please use UpdateBannerPosition(string adUnitIdentifier, AdViewPosition bannerPosition) instead.")]
	public static void UpdateBannerPosition(string adUnitIdentifier, BannerPosition bannerPosition) { }

	public static void UpdateBannerPosition(string adUnitIdentifier, AdViewPosition bannerPosition) { }

	public static void UpdateBannerPosition(string adUnitIdentifier, float x, float y) { }

	public static void UpdateMRecPosition(string adUnitIdentifier, AdViewPosition mrecPosition) { }

	public static void UpdateMRecPosition(string adUnitIdentifier, float x, float y) { }

}
