namespace Xsolla.Auth;

public static class XsollaAuth
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <AuthWithSocialNetworkAccessToken>b__0(LoginLink link) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public Action onSuccess; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal void <SignInConsoleAccount>b__0(AccessTokenResponse response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Action onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal void <SilentAuth>b__0(LoginLink response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public Action<SocialNetworkLinks> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18
		public string locale; //Field offset: 0x20
		public Action <>9__2; //Field offset: 0x28

		public <>c__DisplayClass19_0() { }

		internal void <GetLinksForSocialAuth>b__0(List<SocialNetworkLink> list) { }

		internal void <GetLinksForSocialAuth>b__1(Error error) { }

		internal void <GetLinksForSocialAuth>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Action<LoginLink> onSuccess; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal void <Register>b__0(UnityWebRequest webRequest) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Action onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <RefreshToken>b__0(TokenResponse response) { }

		internal void <RefreshToken>b__1(Error error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public Action onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <ExchangeCodeToToken>b__0(TokenResponse response) { }

		internal void <ExchangeCodeToToken>b__1(Error error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Action onSuccess; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <SignIn>b__0(TokenResponse response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <CompleteAuthByEmail>b__0(LoginLink response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Action onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <CompleteAuthByPhoneNumber>b__0(LoginLink response) { }

	}

	private const string BASE_URL; //Field offset: 0x0

	public static void AuthViaDeviceID(Action onSuccess, Action<Error> onError, DeviceInfo deviceInfo = null, string redirectUri = null, string state = null) { }

	public static bool AuthViaSavedToken() { }

	public static void AuthViaSocialNetwork(SocialProvider provider, Action onSuccess, Action<Error> onError, Action onCancel) { }

	public static void AuthViaXsollaLauncher(Action onSuccess, Action<Error> onError) { }

	public static void AuthWithSocialNetworkAccessToken(string accessToken, string accessTokenSecret, string openId, string provider, Action onSuccess, Action<Error> onError, string redirectUri = null, string state = null) { }

	public static void AuthWithXsollaWidget(Action onSuccess, Action<Error> onError, Action onCancel) { }

	public static void CompleteAuthByEmail(string email, string confirmationCode, string operationId, Action onSuccess, Action<Error> onError) { }

	public static void CompleteAuthByPhoneNumber(string phoneNumber, string confirmationCode, string operationId, Action onSuccess, Action<Error> onError) { }

	public static void ExchangeCodeToToken(string code, Action onSuccess, Action<Error> onError, string redirectUri = null) { }

	public static void GetLinksForSocialAuth(Action<SocialNetworkLinks> onSuccess, Action<Error> onError, string locale = null) { }

	private static string GetResponseType() { }

	private static string GetScope() { }

	public static string GetSocialNetworkAuthUrl(SocialProvider provider, string redirectUri = null, string state = null) { }

	private static string GetState(string oauthState) { }

	public static void GetUserInfo(Action<UserInfo> onSuccess, Action<Error> onError) { }

	public static bool IsUserAuthenticated() { }

	public static void Logout(Action onSuccess, Action<Error> onError, LogoutType logoutType = 1) { }

	private static void ParseCodeFromUrlAndExchangeToToken(string url, Action onSuccess, Action<Error> onError) { }

	public static void RefreshToken(Action onSuccess, Action<Error> onError, string redirectUri = null) { }

	public static void Register(string username, string password, string email, Action<LoginLink> onSuccess, Action<Error> onError, string redirectUri = null, string state = null, string locale = null, Nullable<Boolean> acceptConsent = null, Nullable<Boolean> promoEmailAgreement = null, List<String> fields = null) { }

	public static void ResendConfirmationLink(string username, Action onSuccess, Action<Error> onError, string redirectUri = null, string state = null, string locale = null) { }

	public static void ResetPassword(string email, Action onSuccess, Action<Error> onError, string redirectUri = null, string locale = null) { }

	public static void SignIn(string username, string password, Action onSuccess, Action<Error> onError, string redirectUri = null) { }

	public static void SignInConsoleAccount(string userId, string platform, Action onSuccess, Action<Error> onError) { }

	public static void SilentAuth(string providerName, string appId, string sessionTicket, Action onSuccess, Action<Error> onError, string redirectUri = null, string state = null, string code = null) { }

	public static void StartAuthByEmail(string email, Action<OperationId> onSuccess, Action<Error> onError, string redirectUri = null, string state = null, string locale = null, Nullable<Boolean> sendLink = null, string linkUrl = null) { }

	public static void StartAuthByPhoneNumber(string phoneNumber, Action<OperationId> onSuccess, Action<Error> onError, string redirectUri = null, string state = null, Nullable<Boolean> sendLink = null, string linkUrl = null) { }

}
