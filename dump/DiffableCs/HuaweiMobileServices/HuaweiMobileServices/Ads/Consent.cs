namespace HuaweiMobileServices.Ads;

public class Consent : JavaObjectWrapper
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0

	public string TestDeviceId
	{
		 get { } //Length: 103
	}

	private static Consent() { }

	public Consent(AndroidJavaObject javaObject) { }

	public void AddTestDeviceId(string testDeviceId) { }

	public string get_TestDeviceId() { }

	public static Consent GetInstance() { }

	public void RequestConsentUpdate(IConsentUpdateListener listener) { }

	public void SetConsentStatus(ConsentStatusWrapper consentStatus) { }

	public void SetDebugNeedConsent(DebugNeedConsentWrapper debugNeedConsent) { }

	public void SetUnderAgeOfPromise(bool underAgeOfPromise) { }

}
