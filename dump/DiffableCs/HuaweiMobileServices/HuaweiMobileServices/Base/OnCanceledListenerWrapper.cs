namespace HuaweiMobileServices.Base;

internal class OnCanceledListenerWrapper : AndroidJavaProxy
{
	private readonly Action mListener; //Field offset: 0x20

	internal OnCanceledListenerWrapper(Action listener) { }

	[CompilerGenerated]
	private void <onCanceled>b__2_0() { }

	public void onCanceled() { }

}
