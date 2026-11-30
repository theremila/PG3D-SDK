namespace HuaweiMobileServices.Nearby.Transfer;

public class DataCallback : JavaObjectWrapper
{
	private class DataCallbackInterface : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public DataCallbackInterface <>4__this; //Field offset: 0x10
			public string p0; //Field offset: 0x18
			public AndroidJavaObject p1; //Field offset: 0x20

			public <>c__DisplayClass2_0() { }

			internal void <onReceived>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public DataCallbackInterface <>4__this; //Field offset: 0x10
			public string p0; //Field offset: 0x18
			public AndroidJavaObject p1; //Field offset: 0x20

			public <>c__DisplayClass3_0() { }

			internal void <onTransferUpdate>b__0() { }

		}

		private readonly IDataCallback mListener; //Field offset: 0x20

		public DataCallbackInterface(IDataCallback listener) { }

		public void onReceived(string p0, AndroidJavaObject p1) { }

		public void onTransferUpdate(string p0, AndroidJavaObject p1) { }

	}


	public DataCallback(IDataCallback listener) { }

}
