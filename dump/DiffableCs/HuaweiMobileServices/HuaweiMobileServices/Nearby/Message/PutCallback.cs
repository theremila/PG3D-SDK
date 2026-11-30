namespace HuaweiMobileServices.Nearby.Message;

public class PutCallback : AndroidJavaProxy
{
	private Action OnTimeout; //Field offset: 0x20

	public PutCallback(Action onTimeout) { }

	[CompilerGenerated]
	private void <onTimeout>b__2_0() { }

	public void onTimeout() { }

}
