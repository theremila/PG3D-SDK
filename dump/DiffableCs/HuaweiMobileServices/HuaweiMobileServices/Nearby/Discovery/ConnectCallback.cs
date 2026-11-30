namespace HuaweiMobileServices.Nearby.Discovery;

public class ConnectCallback : JavaObjectWrapper
{
	private class ConnectCallbackInterface : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public ConnectCallbackInterface <>4__this; //Field offset: 0x10
			public string p0; //Field offset: 0x18
			public AndroidJavaObject p1; //Field offset: 0x20

			public <>c__DisplayClass2_0() { }

			internal void <onEstablish>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public ConnectCallbackInterface <>4__this; //Field offset: 0x10
			public string p0; //Field offset: 0x18
			public AndroidJavaObject p1; //Field offset: 0x20

			public <>c__DisplayClass3_0() { }

			internal void <onResult>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public ConnectCallbackInterface <>4__this; //Field offset: 0x10
			public string p0; //Field offset: 0x18

			public <>c__DisplayClass4_0() { }

			internal void <onDisconnected>b__0() { }

		}

		private readonly IConnectCallBack mListener; //Field offset: 0x20

		public ConnectCallbackInterface(IConnectCallBack listener) { }

		public void onDisconnected(string p0) { }

		public void onEstablish(string p0, AndroidJavaObject p1) { }

		public void onResult(string p0, AndroidJavaObject p1) { }

	}


	public ConnectCallback(IConnectCallBack listener) { }

}
