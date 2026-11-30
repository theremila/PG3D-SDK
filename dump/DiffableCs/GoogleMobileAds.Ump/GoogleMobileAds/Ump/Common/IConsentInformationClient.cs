namespace GoogleMobileAds.Ump.Common;

public interface IConsentInformationClient
{

	public int GetConsentStatus() { }

	public int GetPrivacyOptionsRequirementStatus() { }

	public bool IsConsentFormAvailable() { }

	public void Update(ConsentRequestParameters consentRequestParameters, Action onConsentInfoUpdateSuccessCallback, Action<FormError> onConsentInfoUpdateFailureCallback) { }

}
