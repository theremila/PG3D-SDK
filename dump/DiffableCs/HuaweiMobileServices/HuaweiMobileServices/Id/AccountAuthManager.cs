namespace HuaweiMobileServices.Id;

public static class AccountAuthManager
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public static AuthAccount AuthResult
	{
		 get { } //Length: 153
	}

	private static AccountAuthManager() { }

	public static AuthAccount get_AuthResult() { }

	public static AuthAccount GetAuthResultWithScopes(IList<Scope> paramList) { }

	public static AccountAuthService GetService(AccountAuthParams paramHuaweiIdAuthParams) { }

	public static ITask<AuthAccount> ParseAuthResultFromIntent(AndroidIntent paramIntent) { }

}
