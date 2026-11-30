namespace HuaweiMobileServices.Ads;

public interface IRewardAdListener
{

	public void OnRewardAdClosed() { }

	public void OnRewardAdCompleted() { }

	public void OnRewardAdFailedToLoad(int errorCode) { }

	public void OnRewardAdLeftApp() { }

	public void OnRewardAdLoaded() { }

	public void OnRewardAdOpened() { }

	public void OnRewardAdStarted() { }

	public void OnRewarded(Reward reward) { }

}
