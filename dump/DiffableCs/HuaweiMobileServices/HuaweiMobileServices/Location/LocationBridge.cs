namespace HuaweiMobileServices.Location;

public class LocationBridge : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationBridge() { }

	public LocationBridge(AndroidJavaObject javaObject) { }

	public static LocationCallback GetLocationResult() { }

	public static void SetLocationCallbackListener(LocationCallbackListener listener) { }

}
