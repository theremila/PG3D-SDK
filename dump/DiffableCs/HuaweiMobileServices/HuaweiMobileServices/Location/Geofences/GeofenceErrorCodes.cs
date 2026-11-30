namespace HuaweiMobileServices.Location.Geofences;

public class GeofenceErrorCodes : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public static int GEOFENCE_INSUFFICIENT_PERMISSION
	{
		 get { } //Length: 130
	}

	public static int GEOFENCE_NUMBER_OVER_LIMIT
	{
		 get { } //Length: 130
	}

	public static int GEOFENCE_PENDINGINTENT_OVER_LIMIT
	{
		 get { } //Length: 130
	}

	public static int GEOFENCE_REQUEST_TOO_OFTEN
	{
		 get { } //Length: 130
	}

	public static int GEOFENCE_UNAVAILABLE
	{
		 get { } //Length: 130
	}

	private static GeofenceErrorCodes() { }

	public GeofenceErrorCodes(AndroidJavaObject javaObject) { }

	public static int get_GEOFENCE_INSUFFICIENT_PERMISSION() { }

	public static int get_GEOFENCE_NUMBER_OVER_LIMIT() { }

	public static int get_GEOFENCE_PENDINGINTENT_OVER_LIMIT() { }

	public static int get_GEOFENCE_REQUEST_TOO_OFTEN() { }

	public static int get_GEOFENCE_UNAVAILABLE() { }

	public static string GetErrorMessage(int statusCode) { }

}
