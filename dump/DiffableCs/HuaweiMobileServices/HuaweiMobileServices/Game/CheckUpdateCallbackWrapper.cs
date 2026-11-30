namespace HuaweiMobileServices.Game;

internal class CheckUpdateCallbackWrapper : AndroidJavaProxy
{
	private readonly ICheckUpdateCallback mListener; //Field offset: 0x20

	public CheckUpdateCallbackWrapper(ICheckUpdateCallback listener) { }

	public void onMarketInstallInfo(AndroidJavaObject intent) { }

	public void onMarketStoreError(int responseCode) { }

	public void onUpdateInfo(AndroidJavaObject intent) { }

	public void onUpdateStoreError(int responseCode) { }

}
