namespace HuaweiMobileServices.Ads;

internal class OnMetadataChangedListener : JavaObjectWrapper
{
	private class OnMetadataChangedListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly IOnMetadataChangedListener mListener; //Field offset: 0x20

		public OnMetadataChangedListenerInterfaceWrapper(IOnMetadataChangedListener listener) { }

		[CompilerGenerated]
		private void <onMetadataChanged>b__2_0() { }

		public void onMetadataChanged() { }

	}


	public OnMetadataChangedListener(IOnMetadataChangedListener listener) { }

}
