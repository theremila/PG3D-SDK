namespace HuaweiMobileServices.Nearby.Discovery;

public interface IConnectCallBack
{

	public void onDisconnected(string p0) { }

	public void onEstablish(string p0, ConnectInfo p1) { }

	public void onResult(string p0, ConnectResult p1) { }

}
