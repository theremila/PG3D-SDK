namespace HuaweiMobileServices.Id;

public class AccountAuthResult : JavaObjectWrapper
{

	public AuthAccount AuthResult
	{
		 get { } //Length: 103
	}

	public bool Success
	{
		 get { } //Length: 103
	}

	public AccountAuthResult(AndroidJavaObject javaObject) { }

	public AuthAccount get_AuthResult() { }

	public bool get_Success() { }

	public void SetAuthAccount(AuthAccount authAccount) { }

}
