namespace HuaweiMobileServices.Nearby.WifiShare;

public class WifiShareEngine : JavaObjectWrapper
{

	public WifiShareEngine(AndroidJavaObject javaObject) { }

	public ITask<Void> ShareWifiConfig(string endPointID) { }

	public ITask<Void> StartWifiSharee(WifiShareCallback callback, WifiSharePolicy policy) { }

	public ITask<Void> StopWifiSharee() { }

}
