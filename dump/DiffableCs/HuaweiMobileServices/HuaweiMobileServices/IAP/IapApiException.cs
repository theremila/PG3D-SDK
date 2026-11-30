namespace HuaweiMobileServices.IAP;

public class IapApiException : HMSException
{

	public Status Status
	{
		 get { } //Length: 183
	}

	public IapApiException(AndroidJavaObject javaObject) { }

	public Status get_Status() { }

}
