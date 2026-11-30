namespace HuaweiMobileServices.AuthService;

public class AGConnectUser : JavaObjectWrapper
{

	public string DisplayName
	{
		 get { } //Length: 103
	}

	public string Email
	{
		 get { } //Length: 103
	}

	public string EmailVerified
	{
		 get { } //Length: 103
	}

	public string PasswordSetted
	{
		 get { } //Length: 103
	}

	public string Phone
	{
		 get { } //Length: 103
	}

	public string PhotoUrl
	{
		 get { } //Length: 103
	}

	public string ProviderId
	{
		 get { } //Length: 103
	}

	public string Uid
	{
		 get { } //Length: 103
	}

	public AGConnectUser(AndroidJavaObject javaObject) { }

	public string get_DisplayName() { }

	public string get_Email() { }

	public string get_EmailVerified() { }

	public string get_PasswordSetted() { }

	public string get_Phone() { }

	public string get_PhotoUrl() { }

	public string get_ProviderId() { }

	public string get_Uid() { }

	public List<Map`2<String, String>> GetProviderInfo() { }

	public ITask<TokenResult> GetToken(bool paramBoolean) { }

	public ITask<AGConnectUserExtra> GetUserExtra() { }

	public bool IsAnonymous() { }

	public ITask<SignInResult> Link(int provider) { }

	public ITask<SignInResult> Link(AGConnectAuthCredential paramAGConnectAuthCredential) { }

	public ITask<SignInResult> Reauthenticate(AGConnectAuthCredential paramAGConnectAuthCredential) { }

	public ITask<SignInResult> Unlink(int paramInt) { }

	public ITask<Void> UpdateEmail(string paramString1, string paramString2) { }

	public ITask<Void> UpdateEmail(string paramString1, string paramString2, Locale paramLocale) { }

	public ITask<Void> UpdatePassword(string paramString1, string paramString2, int paramInt) { }

	public ITask<Void> UpdatePhone(string paramString1, string paramString2, string paramString3) { }

	public ITask<Void> UpdatePhone(string paramString1, string paramString2, string paramString3, Locale paramLocale) { }

	public ITask<Void> UpdateProfile(ProfileRequest paramProfileRequest) { }

}
