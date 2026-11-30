namespace HuaweiMobileServices.Ads.InstallReferrer;

public class InstallReferrerStateListener : JavaObjectWrapper
{
	private class InstallReferrerStateCallbackInterface : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public InstallReferrerStateCallbackInterface <>4__this; //Field offset: 0x10
			public int responseCode; //Field offset: 0x18

			public <>c__DisplayClass2_0() { }

			internal void <OnInstallReferrerSetupFinished>b__0() { }

		}

		private readonly IInstallReferrerStateCallback mListener; //Field offset: 0x20

		public InstallReferrerStateCallbackInterface(IInstallReferrerStateCallback listener) { }

		[CompilerGenerated]
		private void <OnInstallReferrerServiceDisconnected>b__3_0() { }

		public void OnInstallReferrerServiceDisconnected() { }

		public void OnInstallReferrerSetupFinished(int responseCode) { }

	}


	public InstallReferrerStateListener(AndroidJavaObject javaObject) { }

	public InstallReferrerStateListener(IInstallReferrerStateCallback listener) { }

}
