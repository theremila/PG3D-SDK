namespace HuaweiMobileServices.IAP;

[Extension]
public static class IapApiExceptionUtils
{

	[Extension]
	public static IapApiException AsIapApiException(HMSException exception) { }

	[Extension]
	public static bool IsIapApiException(HMSException exception) { }

}
