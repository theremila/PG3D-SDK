namespace HuaweiMobileServices.AuthService;

public class AGConnectAuth : JavaObjectWrapper
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static AGConnectAuth() { }

	public AGConnectAuth(AndroidJavaObject javaObject) { }

	public ITask<SignInResult> CreateUser(EmailUser paramEmailUser) { }

	public ITask<SignInResult> CreateUser(PhoneUser paramPhoneUser) { }

	public ITask<Void> DeleteUser() { }

	public AGConnectUser GetCurrentUser() { }

	public static AGConnectAuth GetInstance(AGConnectInstance instance) { }

	public static AGConnectAuth GetInstance() { }

	public IList<Int32> GetSupportedAuthList() { }

	public ITask<VerifyCodeResult> RequestVerifyCode(string countryCode, string phoneNumber, VerifyCodeSettings settings) { }

	public ITask<VerifyCodeResult> RequestVerifyCode(string email, VerifyCodeSettings settings) { }

	public ITask<Void> ResetPassword(string email, string newPassword, string verifyCode) { }

	public ITask<Void> ResetPassword(string countryCode, string phoneNumber, string newPassword, string verifyCode) { }

	public ITask<SignInResult> SignIn(AGConnectAuthCredential paramAGConnectAuthCredential) { }

	public ITask<SignInResult> SignIn(int provider) { }

	public ITask<SignInResult> SignInAnonymously() { }

	public void SignOut() { }

}
