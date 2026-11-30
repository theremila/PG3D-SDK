namespace HuaweiMobileServices.AuthService;

internal class BaseUser : JavaObjectWrapper
{

	public string Password
	{
		 get { } //Length: 103
	}

	public string VerifyCode
	{
		 get { } //Length: 103
	}

	public BaseUser(AndroidJavaObject javaObject) { }

	public BaseUser() { }

	public string get_Password() { }

	public string get_VerifyCode() { }

}
