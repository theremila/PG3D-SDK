namespace com.amazon.mas.cpt.ads;

public abstract class AmazonMobileAdsImpl : IAmazonMobileAds
{
	private abstract class AmazonMobileAdsBase : AmazonMobileAdsImpl
	{
		private static readonly object startLock; //Field offset: 0x0
		private static bool startCalled; //Field offset: 0x8

		private static AmazonMobileAdsBase() { }

		public AmazonMobileAdsBase() { }

		public virtual void AddAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

		public virtual void AddAdDismissedListener(AdDismissedDelegate responseDelegate) { }

		public virtual void AddAdExpandedListener(AdExpandedDelegate responseDelegate) { }

		public virtual void AddAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

		public virtual void AddAdLoadedListener(AdLoadedDelegate responseDelegate) { }

		public virtual void AddAdResizedListener(AdResizedDelegate responseDelegate) { }

		public virtual IsEqual AreAdsEqual(AdPair adPair) { }

		private string AreAdsEqualJson(string jsonMessage) { }

		public virtual void CloseFloatingBannerAd(Ad ad) { }

		private string CloseFloatingBannerAdJson(string jsonMessage) { }

		public virtual Ad CreateFloatingBannerAd(Placement placement) { }

		private string CreateFloatingBannerAdJson(string jsonMessage) { }

		public virtual Ad CreateInterstitialAd() { }

		private string CreateInterstitialAdJson(string jsonMessage) { }

		public virtual void EnableGeoLocation(ShouldEnable shouldEnable) { }

		private string EnableGeoLocationJson(string jsonMessage) { }

		public virtual void EnableLogging(ShouldEnable shouldEnable) { }

		private string EnableLoggingJson(string jsonMessage) { }

		public virtual void EnableTesting(ShouldEnable shouldEnable) { }

		private string EnableTestingJson(string jsonMessage) { }

		protected abstract void Init() { }

		public virtual IsReady IsInterstitialAdReady() { }

		private string IsInterstitialAdReadyJson(string jsonMessage) { }

		public virtual LoadingStarted LoadAndShowFloatingBannerAd(Ad ad) { }

		private string LoadAndShowFloatingBannerAdJson(string jsonMessage) { }

		public virtual LoadingStarted LoadInterstitialAd() { }

		private string LoadInterstitialAdJson(string jsonMessage) { }

		protected abstract string NativeAreAdsEqualJson(string jsonMessage) { }

		protected abstract string NativeCloseFloatingBannerAdJson(string jsonMessage) { }

		protected abstract string NativeCreateFloatingBannerAdJson(string jsonMessage) { }

		protected abstract string NativeCreateInterstitialAdJson(string jsonMessage) { }

		protected abstract string NativeEnableGeoLocationJson(string jsonMessage) { }

		protected abstract string NativeEnableLoggingJson(string jsonMessage) { }

		protected abstract string NativeEnableTestingJson(string jsonMessage) { }

		protected abstract string NativeIsInterstitialAdReadyJson(string jsonMessage) { }

		protected abstract string NativeLoadAndShowFloatingBannerAdJson(string jsonMessage) { }

		protected abstract string NativeLoadInterstitialAdJson(string jsonMessage) { }

		protected abstract string NativeRegisterApplicationJson(string jsonMessage) { }

		protected abstract string NativeSetApplicationKeyJson(string jsonMessage) { }

		protected abstract string NativeShowInterstitialAdJson(string jsonMessage) { }

		public virtual void RegisterApplication() { }

		private string RegisterApplicationJson(string jsonMessage) { }

		protected abstract void RegisterCallback() { }

		protected abstract void RegisterCrossPlatformTool() { }

		protected abstract void RegisterEventListener() { }

		public virtual void RemoveAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

		public virtual void RemoveAdDismissedListener(AdDismissedDelegate responseDelegate) { }

		public virtual void RemoveAdExpandedListener(AdExpandedDelegate responseDelegate) { }

		public virtual void RemoveAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

		public virtual void RemoveAdLoadedListener(AdLoadedDelegate responseDelegate) { }

		public virtual void RemoveAdResizedListener(AdResizedDelegate responseDelegate) { }

		public virtual void SetApplicationKey(ApplicationKey applicationKey) { }

		private string SetApplicationKeyJson(string jsonMessage) { }

		public virtual AdShown ShowInterstitialAd() { }

		private string ShowInterstitialAdJson(string jsonMessage) { }

		protected void Start() { }

		public virtual void UnityFireEvent(string jsonMessage) { }

	}

	private class AmazonMobileAdsDefault : AmazonMobileAdsBase
	{

		public AmazonMobileAdsDefault() { }

		protected virtual void Init() { }

		protected virtual string NativeAreAdsEqualJson(string jsonMessage) { }

		protected virtual string NativeCloseFloatingBannerAdJson(string jsonMessage) { }

		protected virtual string NativeCreateFloatingBannerAdJson(string jsonMessage) { }

		protected virtual string NativeCreateInterstitialAdJson(string jsonMessage) { }

		protected virtual string NativeEnableGeoLocationJson(string jsonMessage) { }

		protected virtual string NativeEnableLoggingJson(string jsonMessage) { }

		protected virtual string NativeEnableTestingJson(string jsonMessage) { }

		protected virtual string NativeIsInterstitialAdReadyJson(string jsonMessage) { }

		protected virtual string NativeLoadAndShowFloatingBannerAdJson(string jsonMessage) { }

		protected virtual string NativeLoadInterstitialAdJson(string jsonMessage) { }

		protected virtual string NativeRegisterApplicationJson(string jsonMessage) { }

		protected virtual string NativeSetApplicationKeyJson(string jsonMessage) { }

		protected virtual string NativeShowInterstitialAdJson(string jsonMessage) { }

		protected virtual void RegisterCallback() { }

		protected virtual void RegisterCrossPlatformTool() { }

		protected virtual void RegisterEventListener() { }

	}

	private abstract class AmazonMobileAdsDelegatesBase : AmazonMobileAdsBase
	{
		private const string CrossPlatformTool; //Field offset: 0x0
		protected CallbackDelegate callbackDelegate; //Field offset: 0x10
		protected CallbackDelegate eventDelegate; //Field offset: 0x18

		protected AmazonMobileAdsDelegatesBase() { }

		protected virtual void Init() { }

		protected abstract void NativeInit() { }

		protected abstract void NativeRegisterCallback(CallbackDelegate callback) { }

		protected abstract void NativeRegisterCrossPlatformTool(string crossPlatformTool) { }

		protected abstract void NativeRegisterEventListener(CallbackDelegate callback) { }

		protected virtual void RegisterCallback() { }

		protected virtual void RegisterCrossPlatformTool() { }

		protected virtual void RegisterEventListener() { }

		public virtual void UnityFireEvent(string jsonMessage) { }

	}

	private class Builder
	{
		internal static readonly IAmazonMobileAds instance; //Field offset: 0x0

		private static Builder() { }

		public Builder() { }

	}

	internal sealed class CallbackDelegate : MulticastDelegate
	{

		public CallbackDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string jsonMessage, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(string jsonMessage) { }

	}

	private static AmazonLogger logger; //Field offset: 0x0
	private static readonly Dictionary<String, IDelegator> callbackDictionary; //Field offset: 0x8
	private static readonly object callbackLock; //Field offset: 0x10
	private static readonly Dictionary<String, List`1<IDelegator>> eventListeners; //Field offset: 0x18
	private static readonly object eventLock; //Field offset: 0x20

	public static IAmazonMobileAds Instance
	{
		 get { } //Length: 78
	}

	private static AmazonMobileAdsImpl() { }

	private AmazonMobileAdsImpl() { }

	public abstract void AddAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

	public abstract void AddAdDismissedListener(AdDismissedDelegate responseDelegate) { }

	public abstract void AddAdExpandedListener(AdExpandedDelegate responseDelegate) { }

	public abstract void AddAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

	public abstract void AddAdLoadedListener(AdLoadedDelegate responseDelegate) { }

	public abstract void AddAdResizedListener(AdResizedDelegate responseDelegate) { }

	public abstract IsEqual AreAdsEqual(AdPair adPair) { }

	public static void callback(string jsonMessage) { }

	private static void callbackCaller(Dictionary<String, Object> response, string callerId) { }

	public abstract void CloseFloatingBannerAd(Ad ad) { }

	public abstract Ad CreateFloatingBannerAd(Placement placement) { }

	public abstract Ad CreateInterstitialAd() { }

	public abstract void EnableGeoLocation(ShouldEnable shouldEnable) { }

	public abstract void EnableLogging(ShouldEnable shouldEnable) { }

	public abstract void EnableTesting(ShouldEnable shouldEnable) { }

	public static void FireEvent(string jsonMessage) { }

	public static IAmazonMobileAds get_Instance() { }

	public abstract IsReady IsInterstitialAdReady() { }

	public abstract LoadingStarted LoadAndShowFloatingBannerAd(Ad ad) { }

	public abstract LoadingStarted LoadInterstitialAd() { }

	public abstract void RegisterApplication() { }

	public abstract void RemoveAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

	public abstract void RemoveAdDismissedListener(AdDismissedDelegate responseDelegate) { }

	public abstract void RemoveAdExpandedListener(AdExpandedDelegate responseDelegate) { }

	public abstract void RemoveAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

	public abstract void RemoveAdLoadedListener(AdLoadedDelegate responseDelegate) { }

	public abstract void RemoveAdResizedListener(AdResizedDelegate responseDelegate) { }

	public abstract void SetApplicationKey(ApplicationKey applicationKey) { }

	public abstract AdShown ShowInterstitialAd() { }

	public abstract void UnityFireEvent(string jsonMessage) { }

}
