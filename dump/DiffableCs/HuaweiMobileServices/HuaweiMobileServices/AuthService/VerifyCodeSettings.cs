namespace HuaweiMobileServices.AuthService;

public class VerifyCodeSettings : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public Builder Action(int arg0) { }

		public VerifyCodeSettings Build() { }

		public Builder Locale(Locale arg0) { }

		public Builder SendInterval(int arg0) { }

	}

	public static AndroidJavaClass sJavaClass; //Field offset: 0x0

	public int Action
	{
		 get { } //Length: 103
	}

	public static int ACTION_REGISTER_LOGIN
	{
		 get { } //Length: 130
	}

	public static int ACTION_RESET_PASSWORD
	{
		 get { } //Length: 130
	}

	public string Lang
	{
		 get { } //Length: 103
	}

	public int SendInterval
	{
		 get { } //Length: 103
	}

	private static VerifyCodeSettings() { }

	public VerifyCodeSettings(AndroidJavaObject javaObject) { }

	public VerifyCodeSettings(int paramInt1, string paramString1, int paramInt2) { }

	public int get_Action() { }

	public static int get_ACTION_REGISTER_LOGIN() { }

	public static int get_ACTION_RESET_PASSWORD() { }

	public string get_Lang() { }

	public int get_SendInterval() { }

}
