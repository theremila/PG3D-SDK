namespace HuaweiMobileServices.AuthService;

public class EmailUser : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public EmailUser Build() { }

		public Builder SetEmail(string param1String) { }

		public Builder SetPassword(string param1String) { }

		public Builder SetVerifyCode(string param1String) { }

	}


	public string Email
	{
		 get { } //Length: 103
	}

	public EmailUser(AndroidJavaObject javaObject) { }

	public EmailUser(string paramString1, string paramString2, string paramString3) { }

	public string get_Email() { }

	public int VerifyEmailUser(bool paramBoolean) { }

}
