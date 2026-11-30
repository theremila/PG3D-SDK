namespace HuaweiMobileServices.Location;

public class LocationBroadcastReceiver : JavaObjectWrapper
{
	private static AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static LocationBroadcastReceiver() { }

	public LocationBroadcastReceiver(AndroidJavaObject javaObject) { }

	public static AndroidPendingIntent GetPendingIntent() { }

	public static void SetLocationCallbackListener(BroadcastListener listener) { }

}
