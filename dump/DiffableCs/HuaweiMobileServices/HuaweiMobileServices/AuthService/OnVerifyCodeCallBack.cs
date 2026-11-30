namespace HuaweiMobileServices.AuthService;

public interface OnVerifyCodeCallBack
{

	public void onVerifyFailure(Exception exception) { }

	public void onVerifySuccess(string paramString1, string paramString2) { }

}
