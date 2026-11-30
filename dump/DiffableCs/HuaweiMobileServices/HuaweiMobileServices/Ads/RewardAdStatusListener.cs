namespace HuaweiMobileServices.Ads;

internal class RewardAdStatusListener : JavaObjectWrapper
{
	private class RewardAdStatusListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly IRewardAdStatusListener mListener; //Field offset: 0x20

		public RewardAdStatusListenerInterfaceWrapper(IRewardAdStatusListener listener) { }

		public void onRewardAdClosed() { }

		public void onRewardAdFailedToShow(int errorCode) { }

		public void onRewardAdOpened() { }

		public void onRewarded(AndroidJavaObject reward) { }

	}


	public RewardAdStatusListener(IRewardAdStatusListener listener) { }

}
