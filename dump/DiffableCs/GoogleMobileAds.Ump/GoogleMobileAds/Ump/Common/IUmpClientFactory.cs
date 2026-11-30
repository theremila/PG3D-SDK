namespace GoogleMobileAds.Ump.Common;

public interface IUmpClientFactory
{

	public IConsentFormClient ConsentFormClient() { }

	public IConsentInformationClient ConsentInformationClient() { }

}
