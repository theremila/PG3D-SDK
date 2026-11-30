namespace HuaweiMobileServices.IAP;

public class IsSandboxActivatedResult : JavaObjectWrapper
{

	public string ErrMsg
	{
		 get { } //Length: 103
	}

	public int ReturnCode
	{
		 get { } //Length: 103
	}

	public bool SandboxApk
	{
		 get { } //Length: 87
	}

	public bool SandboxUser
	{
		 get { } //Length: 87
	}

	public string VersionFrMarket
	{
		 get { } //Length: 103
	}

	public string VersionInApk
	{
		 get { } //Length: 103
	}

	public IsSandboxActivatedResult(AndroidJavaObject javaObject) { }

	public string get_ErrMsg() { }

	public int get_ReturnCode() { }

	public bool get_SandboxApk() { }

	public bool get_SandboxUser() { }

	public string get_VersionFrMarket() { }

	public string get_VersionInApk() { }

}
