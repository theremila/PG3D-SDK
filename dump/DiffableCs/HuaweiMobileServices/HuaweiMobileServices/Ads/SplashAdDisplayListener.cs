namespace HuaweiMobileServices.Ads;

public class SplashAdDisplayListener : JavaObjectWrapper
{
	private class SplashAdDisplayListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly Action m_OnAdShowed; //Field offset: 0x20
		private readonly Action m_OnAdClick; //Field offset: 0x28

		public SplashAdDisplayListenerInterfaceWrapper(Action onAdShowed, Action onAdClick) { }

		public void onAdClick() { }

		public void onAdShowed() { }

	}


	public SplashAdDisplayListener(Action onAdShowed, Action onAdClick) { }

}
