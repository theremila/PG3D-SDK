namespace HuaweiMobileServices.Ads.InstallReferrer;

public interface IInstallReferrerStateCallback
{

	public void onInstallReferrerServiceDisconnected() { }

	public void onInstallReferrerSetupFinished(int responseCode) { }

}
