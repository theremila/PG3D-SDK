namespace HuaweiMobileServices.Base;

internal class OnFailureListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public OnFailureListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject javaException; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <onFailure>b__0() { }

	}

	private readonly Action<HMSException> mListener; //Field offset: 0x20

	internal OnFailureListenerWrapper(Action<HMSException> listener) { }

	public void onFailure(AndroidJavaObject javaException) { }

}
