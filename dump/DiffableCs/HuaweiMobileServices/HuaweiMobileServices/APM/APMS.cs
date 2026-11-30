namespace HuaweiMobileServices.APM;

public class APMS : JavaObjectWrapper
{
	public static readonly AndroidJavaClass apms; //Field offset: 0x0

	private static APMS() { }

	public APMS(AndroidJavaObject javaObject) { }

	public APMS() { }

	public CustomTrace CreateCustomTrace(string traceName) { }

	public NetworkMeasure CreateNetworkMeasure(string url, string httpMethod) { }

	public void EnableAnrMonitor(bool enable) { }

	public void EnableCollection(bool enable) { }

	public static APMS GetInstance() { }

	public void SetUserIdentifier(string userIdentifier) { }

}
