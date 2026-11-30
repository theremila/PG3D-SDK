namespace HuaweiMobileServices.Ads;

internal class ConsentUpdateListener : AndroidJavaProxy
{
	private readonly IConsentUpdateListener mListener; //Field offset: 0x20

	public ConsentUpdateListener(IConsentUpdateListener listener) { }

	public void onFail(string desc) { }

	public void onSuccess(AndroidJavaObject consentStatus, bool isNeedConsent, AndroidJavaObject adProviderList) { }

}
