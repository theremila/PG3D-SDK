namespace HuaweiMobileServices.Nearby.Discovery;

public class DiscoveryEngine : JavaObjectWrapper
{

	public DiscoveryEngine(AndroidJavaObject javaObject) { }

	public ITask<Void> AcceptConnect(string endpointId, IDataCallback dataCallback) { }

	public void Disconnect(string endpointId) { }

	public void DisconnectAll() { }

	public ITask<Void> RejectConnect(string endpointId) { }

	public ITask<Void> RequestConnect(string name, string endpointId, IConnectCallBack connectCallback) { }

	public ITask<Void> RequestConnectEx(string name, string endpointId, IConnectCallBack connectCallback, ConnectOption option) { }

	public ITask<Void> StartBroadcasting(string name, string serviceId, IConnectCallBack connectCallback, BroadcastOption option) { }

	public ITask<Void> StartScan(string serviceId, IScanEndpointCallback scanEndpointCallback, ScanOption option) { }

	public void StopBroadcasting() { }

	public void StopScan() { }

}
