namespace HuaweiMobileServices.Ads.InstallReferrer;

public class InstallReferrerStateCallbackListener : JavaObjectWrapper
{
	private class InstallReferrerStateCallbackListenerInterfaceWrapper : AndroidJavaProxy, IInstallReferrerStateCallback
	{
		private readonly Action<Int32> m_OnInstallReferrerSetupFinished; //Field offset: 0x20
		private readonly Action m_OnInstallReferrerServiceDisconnected; //Field offset: 0x28

		public InstallReferrerStateCallbackListenerInterfaceWrapper(Action<Int32> onInstallReferrerSetupFinished, Action onInstallReferrerServiceDisconnected) { }

		public override void onInstallReferrerServiceDisconnected() { }

		public override void onInstallReferrerSetupFinished(int responseCode) { }

	}


	public InstallReferrerStateCallbackListener(Action<Int32> onInstallReferrerSetupFinished, Action onInstallReferrerServiceDisconnected) { }

}
