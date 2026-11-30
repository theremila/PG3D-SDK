namespace HuaweiMobileServices.Game;

public class AppParams : JavaObjectWrapper
{
	private static readonly string CLASS_NAME; //Field offset: 0x0

	public AntiAddictionCallWrapper AntiAddictionCallback
	{
		 get { } //Length: 103
		 set { } //Length: 285
	}

	public AccountAuthParams AuthScope
	{
		 get { } //Length: 103
		 set { } //Length: 313
	}

	private static AppParams() { }

	public AppParams(AndroidJavaObject javaObject) { }

	public AppParams(AccountAuthParams authScope) { }

	public AppParams(AccountAuthParams authScope, AntiAddictionCallWrapper antiAddictionCallback) { }

	public AntiAddictionCallWrapper get_AntiAddictionCallback() { }

	public AccountAuthParams get_AuthScope() { }

	public void set_AntiAddictionCallback(AntiAddictionCallWrapper value) { }

	public void set_AuthScope(AccountAuthParams value) { }

}
