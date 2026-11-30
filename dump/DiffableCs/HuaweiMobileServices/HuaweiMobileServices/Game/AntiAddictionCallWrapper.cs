namespace HuaweiMobileServices.Game;

public class AntiAddictionCallWrapper : AndroidJavaProxy
{
	private readonly IAntiAddictionCallback mListener; //Field offset: 0x20

	public AntiAddictionCallWrapper(IAntiAddictionCallback listener) { }

	public void onExit() { }

}
