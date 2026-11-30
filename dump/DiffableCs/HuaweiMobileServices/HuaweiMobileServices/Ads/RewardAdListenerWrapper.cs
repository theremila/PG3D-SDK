namespace HuaweiMobileServices.Ads;

internal class RewardAdListenerWrapper : AndroidJavaProxy
{
	private readonly IRewardAdListener mListener; //Field offset: 0x20

	public RewardAdListenerWrapper(IRewardAdListener listener) { }

	public void onRewardAdClosed() { }

	public void onRewardAdCompleted() { }

	public void onRewardAdFailedToLoad(int errorCode) { }

	public void onRewardAdLeftApp() { }

	public void onRewardAdLoaded() { }

	public void onRewardAdOpened() { }

	public void onRewardAdStarted() { }

	public void onRewarded(AndroidJavaObject reward) { }

}
