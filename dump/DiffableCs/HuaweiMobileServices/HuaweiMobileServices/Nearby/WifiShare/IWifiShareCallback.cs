namespace HuaweiMobileServices.Nearby.WifiShare;

public interface IWifiShareCallback
{

	public void onFetchAuthCode(string endpointId, string authCode) { }

	public void onFound(string endpointId, ScanEndpointInfo info) { }

	public void onLost(string endpointId) { }

	public void onWifiShareResult(string endpointId, int statusCode) { }

}
