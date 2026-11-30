namespace HuaweiMobileServices.Nearby.Message;

public class GetCallback : AndroidJavaProxy
{
	private Action OnTimeout; //Field offset: 0x20

	public GetCallback(Action onTimeout) { }

	[CompilerGenerated]
	private void <onTimeout>b__2_0() { }

	public void onTimeout() { }

}
