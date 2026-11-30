namespace HuaweiMobileServices.Ads;

internal class AdListenerWrapper : JavaObjectWrapper
{
	private class AdListenerInterfaceWrapper : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public AdListenerInterfaceWrapper <>4__this; //Field offset: 0x10
			public int paramInt; //Field offset: 0x18

			public <>c__DisplayClass3_0() { }

			internal void <onAdFailed>b__0() { }

		}

		private readonly IAdListener mListener; //Field offset: 0x20

		public AdListenerInterfaceWrapper(IAdListener listener) { }

		[CompilerGenerated]
		private void <onAdClicked>b__7_0() { }

		[CompilerGenerated]
		private void <onAdClosed>b__2_0() { }

		[CompilerGenerated]
		private void <onAdImpression>b__8_0() { }

		[CompilerGenerated]
		private void <onAdLeave>b__4_0() { }

		[CompilerGenerated]
		private void <onAdLoaded>b__6_0() { }

		[CompilerGenerated]
		private void <onAdOpened>b__5_0() { }

		public void onAdClicked() { }

		public void onAdClosed() { }

		public void onAdFailed(int paramInt) { }

		public void onAdImpression() { }

		public void onAdLeave() { }

		public void onAdLoaded() { }

		public void onAdOpened() { }

	}


	public AdListenerWrapper(IAdListener listener) { }

}
