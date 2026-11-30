namespace HuaweiMobileServices.Scan;

internal class ScanBridgeCallbackWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public ScanBridgeCallbackWrapper <>4__this; //Field offset: 0x10
		public string scanText; //Field offset: 0x18
		public AndroidJavaObject hmsScan; //Field offset: 0x20

		public <>c__DisplayClass5_0() { }

		internal void <onSuccess>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public ScanBridgeCallbackWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject exception; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <onFailure>b__0() { }

	}

	private Action<String, HmsScan> mOnSuccessListener; //Field offset: 0x20
	private Action<HMSException> mOnFailureListener; //Field offset: 0x28

	public ScanBridgeCallbackWrapper() { }

	public ScanBridgeCallbackWrapper AddOnFailureListener(Action<HMSException> onFailureListener) { }

	public ScanBridgeCallbackWrapper AddOnSuccessListener(Action<String, HmsScan> onSuccessListener) { }

	public void onFailure(AndroidJavaObject exception) { }

	public void onSuccess(string scanText, AndroidJavaObject hmsScan) { }

}
