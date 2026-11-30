namespace HuaweiMobileServices.Ads;

public class RewardAd : JavaObjectWrapper
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public TaskCompletionSource<Int32> task; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal void <LoadAdAsync>b__0() { }

		internal void <LoadAdAsync>b__1(int errorCode) { }

	}

	private class LoadAdListener : IRewardAdLoadListener
	{
		private readonly Action mOnSuccess; //Field offset: 0x10
		private readonly Action<Int32> mOnError; //Field offset: 0x18

		public LoadAdListener(Action onSuccess, Action<Int32> onError) { }

		public override void OnRewardAdFailedToLoad(int errorCode) { }

		public override void OnRewardedLoaded() { }

	}

	private const string CLASS_NAME; //Field offset: 0x0
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <AdId>k__BackingField; //Field offset: 0x18

	public private string AdId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Data
	{
		 get { } //Length: 87
	}

	public bool Immersive
	{
		 get { } //Length: 103
	}

	public bool Loaded
	{
		 get { } //Length: 103
	}

	public IOnMetadataChangedListener OnMetadataChangedListener
	{
		 set { } //Length: 519
	}

	public Reward Reward
	{
		 get { } //Length: 103
	}

	public IRewardAdListener RewardAdListener
	{
		 set { } //Length: 247
	}

	public RewardVerifyConfig RewardVerifyConfig
	{
		 get { } //Length: 103
	}

	public string UserId
	{
		 get { } //Length: 87
	}

	private static RewardAd() { }

	public RewardAd(AndroidJavaObject javaObject) { }

	public RewardAd(string paramString) { }

	public static RewardAd CreateRewardAdInstance() { }

	public void Destroy() { }

	[CompilerGenerated]
	public string get_AdId() { }

	public string get_Data() { }

	public bool get_Immersive() { }

	public bool get_Loaded() { }

	public Reward get_Reward() { }

	public RewardVerifyConfig get_RewardVerifyConfig() { }

	public string get_UserId() { }

	public void LoadAd(AdParam paramAdParam, Action onSuccess, Action<Int32> onError) { }

	public void LoadAd(AdParam paramAdParam) { }

	public void LoadAd(string paramString, AdParam paramAdParam) { }

	public Task LoadAdAsync(AdParam paramAdParam) { }

	public void Pause() { }

	public void Resume() { }

	[CompilerGenerated]
	private void set_AdId(string value) { }

	public void set_OnMetadataChangedListener(IOnMetadataChangedListener value) { }

	public void set_RewardAdListener(IRewardAdListener value) { }

	public void SetMobileDataAlertSwitch(bool alertSwitch) { }

	public void Show(IRewardAdStatusListener paramRewardAdStatusListener, bool paramBoolean) { }

	public void Show() { }

	public void Show(IRewardAdStatusListener paramRewardAdStatusListener) { }

}
