namespace HuaweiMobileServices.Ads;

public interface IRewardAdStatusListener
{

	public void OnRewardAdClosed() { }

	public void OnRewardAdFailedToShow(int errorCode) { }

	public void OnRewardAdOpened() { }

	public void OnRewarded(Reward reward) { }

}
