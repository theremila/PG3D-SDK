namespace HuaweiMobileServices.AuthService;

public class TokenResult : JavaObjectWrapper
{

	public long ExpirePeriod
	{
		 get { } //Length: 103
	}

	public string Token
	{
		 get { } //Length: 103
	}

	public TokenResult(AndroidJavaObject javaObject) { }

	public long get_ExpirePeriod() { }

	public string get_Token() { }

}
