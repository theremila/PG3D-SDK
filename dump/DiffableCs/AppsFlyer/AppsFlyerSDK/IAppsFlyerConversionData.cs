namespace AppsFlyerSDK;

public interface IAppsFlyerConversionData
{

	public void onAppOpenAttribution(string attributionData) { }

	public void onAppOpenAttributionFailure(string error) { }

	public void onConversionDataFail(string error) { }

	public void onConversionDataSuccess(string conversionData) { }

}
