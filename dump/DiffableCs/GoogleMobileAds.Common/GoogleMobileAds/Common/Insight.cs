namespace GoogleMobileAds.Common;

public class Insight
{
	internal enum AdFormat : int
	{
		Unknown = 0,
		Banner = 1,
		Interstitial = 2,
		Rewarded = 3,
		RewardedInterstitial = 4,
		AppOpen = 5,
		Native = 6,
	}

	internal enum AdPlatform : int
	{
		Unknown = 0,
		Android = 1,
		Ios = 2,
		Unity = 3,
	}

	internal enum CuiName : int
	{
		Unknown = 0,
		SdkInitialized = 1,
		AdRequested = 2,
		AdLoaded = 3,
		AdFailedToLoad = 4,
		AdShown = 5,
		AdClosed = 6,
		AdClicked = 7,
		AdOpened = 8,
		AdPaid = 9,
		AdShowedFullScreenContent = 10,
		AdDismissedFullScreenContent = 11,
		UserEarnedReward = 12,
	}

	internal class TracingActivity
	{
		public string OperationName; //Field offset: 0x10
		public string Id; //Field offset: 0x18
		public string ParentId; //Field offset: 0x20
		public long DurationMillis; //Field offset: 0x28
		public bool HasEnded; //Field offset: 0x30

		public TracingActivity() { }

	}

	internal static readonly DateTime UnixEpoch; //Field offset: 0x0
	private static AdPlatform _platform; //Field offset: 0x8
	private static string _appId; //Field offset: 0x10
	private static string _appVersionName; //Field offset: 0x18
	private static string _unityVersion; //Field offset: 0x20
	private static string _osVersion; //Field offset: 0x28
	private static string _deviceModel; //Field offset: 0x30
	public CuiName Name; //Field offset: 0x10
	public bool Success; //Field offset: 0x14
	public long StartTimeEpochMillis; //Field offset: 0x18
	public string SdkVersion; //Field offset: 0x20
	public string AppId; //Field offset: 0x28
	public string AdUnitId; //Field offset: 0x30
	public AdFormat Format; //Field offset: 0x38
	public AdPlatform Platform; //Field offset: 0x3C
	public string AppVersionName; //Field offset: 0x40
	public string UnityVersion; //Field offset: 0x48
	public string OSVersion; //Field offset: 0x50
	public string DeviceModel; //Field offset: 0x58
	public List<String> Tags; //Field offset: 0x60
	public TracingActivity Tracing; //Field offset: 0x68
	public string Details; //Field offset: 0x70

	private static Insight() { }

	public Insight() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void CacheBaseProperties() { }

	public virtual string ToString() { }

}
