namespace HuaweiMobileServices.Nearby.Discovery;

public interface IScanEndpointCallback
{

	public void onFound(string endpointId, ScanEndpointInfo info) { }

	public void onLost(string endpointId) { }

}
