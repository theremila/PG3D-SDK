namespace HuaweiMobileServices.Game;

public interface ICheckUpdateCallback
{

	public void OnMarketInstallInfo(AndroidIntent intent) { }

	public void OnMarketStoreError(int responseCode) { }

	public void OnUpdateInfo(AndroidIntent intent) { }

	public void OnUpdateStoreError(int responseCode) { }

}
