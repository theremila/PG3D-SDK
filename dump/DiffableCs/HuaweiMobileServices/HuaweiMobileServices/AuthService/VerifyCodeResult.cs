namespace HuaweiMobileServices.AuthService;

public class VerifyCodeResult : JavaObjectWrapper
{

	public string ShortestInterval
	{
		 get { } //Length: 103
	}

	public string ValidityPeriod
	{
		 get { } //Length: 103
	}

	public VerifyCodeResult(AndroidJavaObject javaObject) { }

	public VerifyCodeResult(string paramString1, string paramString2) { }

	public string get_ShortestInterval() { }

	public string get_ValidityPeriod() { }

}
