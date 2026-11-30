namespace HuaweiMobileServices.IAP;

public class EnvReadyResult : JavaObjectWrapper
{

	public int AccountFlag
	{
		 get { } //Length: 103
	}

	public string CarrierId
	{
		 get { } //Length: 87
	}

	public string Country
	{
		 get { } //Length: 87
	}

	public int ReturnCode
	{
		 get { } //Length: 103
	}

	public EnvReadyResult(AndroidJavaObject javaObject) { }

	public int get_AccountFlag() { }

	public string get_CarrierId() { }

	public string get_Country() { }

	public int get_ReturnCode() { }

}
