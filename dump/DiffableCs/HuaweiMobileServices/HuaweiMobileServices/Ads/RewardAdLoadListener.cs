namespace HuaweiMobileServices.Ads;

internal class RewardAdLoadListener : JavaObjectWrapper
{
	private class RewardAdLoadListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly IRewardAdLoadListener mListener; //Field offset: 0x20

		public RewardAdLoadListenerInterfaceWrapper(IRewardAdLoadListener listener) { }

		public void onRewardAdFailedToLoad(int errorCode) { }

		public void onRewardedLoaded() { }

	}


	public RewardAdLoadListener(IRewardAdLoadListener listener) { }

}
