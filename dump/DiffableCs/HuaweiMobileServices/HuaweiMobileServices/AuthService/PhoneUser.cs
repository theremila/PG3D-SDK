namespace HuaweiMobileServices.AuthService;

public class PhoneUser : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public PhoneUser Build() { }

		public Builder SetCountryCode(string param1String) { }

		public Builder SetPassword(string param1String) { }

		public Builder SetPhoneNumber(string param1String) { }

		public Builder SetVerifyCode(string param1String) { }

	}


	public string Phone
	{
		 get { } //Length: 103
	}

	public PhoneUser(AndroidJavaObject javaObject) { }

	public PhoneUser(string paramString1, string paramString2, string paramString3, string paramString4) { }

	public string get_Phone() { }

	public int VerifyPhoneUser(bool paramBoolean) { }

}
