namespace HuaweiMobileServices.AuthService;

public class EmailAuthProvider
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static EmailAuthProvider() { }

	public EmailAuthProvider() { }

	public static AGConnectAuthCredential CredentialWithPassword(string paramString1, string paramString2) { }

	public static AGConnectAuthCredential CredentialWithVerifyCode(string paramString1, string paramString2, string paramString3) { }

	[Obsolete("Deprecated use AGConnectAuth.requestVerifyCode(String email, VerifyCodeSettings settings) instead.")]
	public static ITask<VerifyCodeResult> RequestVerifyCode(string email, VerifyCodeSettings paramVerifyCodeSettings) { }

	[Obsolete("Deprecated use AGConnectAuth.requestVerifyCode(String email, VerifyCodeSettings settings) instead.")]
	public static void VerifyEmailCode(string email, VerifyCodeSettings paramVerifyCodeSettings, OnVerifyCodeCallBack paramOnVerifyCodeCallBack) { }

}
