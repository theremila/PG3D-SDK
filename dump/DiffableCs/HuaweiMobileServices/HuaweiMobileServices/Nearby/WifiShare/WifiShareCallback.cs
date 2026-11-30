namespace HuaweiMobileServices.Nearby.WifiShare;

public class WifiShareCallback : JavaObjectWrapper
{
	private class WifiShareCallbackInterface : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public WifiShareCallbackInterface <>4__this; //Field offset: 0x10
			public string endpointId; //Field offset: 0x18
			public AndroidJavaObject info; //Field offset: 0x20

			public <>c__DisplayClass2_0() { }

			internal void <onFound>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public WifiShareCallbackInterface <>4__this; //Field offset: 0x10
			public string endpointId; //Field offset: 0x18

			public <>c__DisplayClass3_0() { }

			internal void <onLost>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public WifiShareCallbackInterface <>4__this; //Field offset: 0x10
			public string endpointId; //Field offset: 0x18
			public string authCode; //Field offset: 0x20

			public <>c__DisplayClass4_0() { }

			internal void <onFetchAuthCode>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public WifiShareCallbackInterface <>4__this; //Field offset: 0x10
			public string endpointId; //Field offset: 0x18
			public int statusCode; //Field offset: 0x20

			public <>c__DisplayClass5_0() { }

			internal void <onWifiShareResult>b__0() { }

		}

		private readonly IWifiShareCallback mListener; //Field offset: 0x20

		public WifiShareCallbackInterface(IWifiShareCallback listener) { }

		public void onFetchAuthCode(string endpointId, string authCode) { }

		public void onFound(string endpointId, AndroidJavaObject info) { }

		public void onLost(string endpointId) { }

		public void onWifiShareResult(string endpointId, int statusCode) { }

	}


	public WifiShareCallback(IWifiShareCallback listener) { }

}
