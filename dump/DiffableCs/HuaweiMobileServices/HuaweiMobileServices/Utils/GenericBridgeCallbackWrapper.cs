namespace HuaweiMobileServices.Utils;

internal class GenericBridgeCallbackWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public GenericBridgeCallbackWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject intent; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <onSuccess>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public GenericBridgeCallbackWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject exception; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <onFailure>b__0() { }

	}

	private Action<AndroidIntent> mOnSuccessListener; //Field offset: 0x20
	private Action<HMSException> mOnFailureListener; //Field offset: 0x28

	public GenericBridgeCallbackWrapper() { }

	public GenericBridgeCallbackWrapper AddOnFailureListener(Action<HMSException> onFailureListener) { }

	public GenericBridgeCallbackWrapper AddOnSuccessListener(Action<AndroidIntent> onSuccessListener) { }

	public void onFailure(AndroidJavaObject exception) { }

	public void onSuccess(AndroidJavaObject intent) { }

}
