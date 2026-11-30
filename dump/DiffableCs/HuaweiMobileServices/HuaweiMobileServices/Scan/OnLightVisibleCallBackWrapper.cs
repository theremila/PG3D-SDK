namespace HuaweiMobileServices.Scan;

internal class OnLightVisibleCallBackWrapper : JavaObjectWrapper
{
	private class OnLightVisibleCallBackInterfaceWrapper : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public OnLightVisibleCallBackInterfaceWrapper <>4__this; //Field offset: 0x10
			public bool visible; //Field offset: 0x18

			public <>c__DisplayClass2_0() { }

			internal void <OnVisibleChanged>b__0() { }

		}

		private readonly IOnLightVisibleCallBack mListener; //Field offset: 0x20

		public OnLightVisibleCallBackInterfaceWrapper(IOnLightVisibleCallBack listener) { }

		public void OnVisibleChanged(bool visible) { }

	}


	public OnLightVisibleCallBackWrapper(IOnLightVisibleCallBack listener) { }

}
