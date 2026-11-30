namespace HuaweiMobileServices.AuthService;

public class PhoneAuthProvider
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static PhoneAuthProvider() { }

	public PhoneAuthProvider() { }

	public static AGConnectAuthCredential CredentialWithPassword(string paramString1, string paramString2, string paramString3) { }

	public static AGConnectAuthCredential CredentialWithVerifyCode(string paramString1, string paramString2, string paramString3, string paramString4) { }

	[Obsolete("Deprecated use AGConnectAuth.requestVerifyCode(String countryCode, String phoneNumber, VerifyCodeSettings settings) instead.")]
	public static ITask<VerifyCodeResult> RequestVerifyCode(string countryCode, string phoneNumber, VerifyCodeSettings paramVerifyCodeSettings) { }

	[Obsolete("Deprecated use AGConnectAuth.requestVerifyCode(String countryCode, String phoneNumber, VerifyCodeSettings settings) instead.")]
	public static void VerifyPhoneCode(string countryCode, string phoneNumber, VerifyCodeSettings paramVerifyCodeSettings, OnVerifyCodeCallBack paramOnVerifyCodeCallBack) { }

}
