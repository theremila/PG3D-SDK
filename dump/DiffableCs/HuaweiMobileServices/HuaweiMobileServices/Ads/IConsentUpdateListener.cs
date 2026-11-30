namespace HuaweiMobileServices.Ads;

public interface IConsentUpdateListener
{

	public void OnFail(string desc) { }

	public void OnSuccess(ConsentStatus consentStatus, bool isNeedConsent, IList<AdProvider> adProviders) { }

}
