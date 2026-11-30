namespace HuaweiMobileServices.Scan;

internal class OnResultCallbackWrapper : JavaObjectWrapper
{
	private class OnResultCallbackInterfaceWrapper : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public OnResultCallbackInterfaceWrapper <>4__this; //Field offset: 0x10
			public HmsScan[] result; //Field offset: 0x18

			public <>c__DisplayClass2_0() { }

			internal void <OnResult>b__0() { }

		}

		private readonly IOnResultCallback mListener; //Field offset: 0x20

		public OnResultCallbackInterfaceWrapper(IOnResultCallback listener) { }

		public void OnResult(HmsScan[] result) { }

	}


	public OnResultCallbackWrapper(IOnResultCallback listener) { }

}
