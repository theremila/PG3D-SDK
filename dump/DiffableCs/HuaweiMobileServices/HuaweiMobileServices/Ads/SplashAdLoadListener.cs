namespace HuaweiMobileServices.Ads;

public class SplashAdLoadListener : JavaObjectWrapper
{
	private class SplashAdLoadListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly Action m_OnAdDismissed; //Field offset: 0x20
		private readonly Action<Int32> m_OnAdFailedToLoad; //Field offset: 0x28
		private readonly Action m_OnAdLoaded; //Field offset: 0x30

		public SplashAdLoadListenerInterfaceWrapper(Action onAdDismissed, Action<Int32> onAdFailedToLoad, Action onAdLoaded) { }

		public void onAdDismissed() { }

		public void onAdFailedToLoad(int errorCode) { }

		public void onAdLoaded() { }

	}


	public SplashAdLoadListener(Action onAdDismissed, Action<Int32> onAdFailedToLoad, Action onAdLoaded) { }

}
