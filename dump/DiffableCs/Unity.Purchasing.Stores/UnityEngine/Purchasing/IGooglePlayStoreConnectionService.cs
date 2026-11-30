namespace UnityEngine.Purchasing;

internal interface IGooglePlayStoreConnectionService
{

	public void Connect() { }

	public void SetConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}
