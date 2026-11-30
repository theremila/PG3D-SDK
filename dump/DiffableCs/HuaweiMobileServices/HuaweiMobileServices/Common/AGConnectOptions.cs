namespace HuaweiMobileServices.Common;

public class AGConnectOptions : JavaObjectWrapper
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static AGConnectOptions() { }

	public AGConnectOptions(AndroidJavaObject javaObject) { }

	public string GetPackageName() { }

	public AGCRoutePolicy GetRoutePolicy() { }

	public string GetString(string path) { }

	public string GetString(string path, string def) { }

}
