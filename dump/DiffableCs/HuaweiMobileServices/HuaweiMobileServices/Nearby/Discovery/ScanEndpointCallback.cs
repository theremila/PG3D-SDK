namespace HuaweiMobileServices.Nearby.Discovery;

public class ScanEndpointCallback : JavaObjectWrapper
{
	private class ScanEndpointCallbackInterface : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public ScanEndpointCallbackInterface <>4__this; //Field offset: 0x10
			public string p0; //Field offset: 0x18
			public AndroidJavaObject p1; //Field offset: 0x20

			public <>c__DisplayClass2_0() { }

			internal void <onFound>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public ScanEndpointCallbackInterface <>4__this; //Field offset: 0x10
			public string p0; //Field offset: 0x18

			public <>c__DisplayClass3_0() { }

			internal void <onLost>b__0() { }

		}

		private readonly IScanEndpointCallback mListener; //Field offset: 0x20

		public ScanEndpointCallbackInterface(IScanEndpointCallback listener) { }

		public void onFound(string p0, AndroidJavaObject p1) { }

		public void onLost(string p0) { }

	}


	public ScanEndpointCallback(IScanEndpointCallback listener) { }

}
