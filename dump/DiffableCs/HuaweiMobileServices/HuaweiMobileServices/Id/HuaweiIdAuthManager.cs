namespace HuaweiMobileServices.Id;

public static class HuaweiIdAuthManager
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public static AuthHuaweiId AuthResult
	{
		 get { } //Length: 153
	}

	private static HuaweiIdAuthManager() { }

	public static AuthHuaweiId get_AuthResult() { }

	public static AuthHuaweiId GetAuthResultWithScopes(IList<Scope> paramList) { }

	public static HuaweiIdAuthService GetService(HuaweiIdAuthParams paramHuaweiIdAuthParams) { }

	public static ITask<AuthHuaweiId> ParseAuthResultFromIntent(AndroidIntent paramIntent) { }

}
