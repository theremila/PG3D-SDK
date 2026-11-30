namespace HuaweiMobileServices.Location;

public class LocationManager : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public static string EXTRA_LOCATION_ENABLED
	{
		 get { } //Length: 130
	}

	public static string EXTRA_PROVIDER_ENABLED
	{
		 get { } //Length: 130
	}

	public static string EXTRA_PROVIDER_NAME
	{
		 get { } //Length: 130
	}

	public static string GPS_PROVIDER
	{
		 get { } //Length: 130
	}

	public static string KEY_LOCATION_CHANGED
	{
		 get { } //Length: 130
	}

	public static string KEY_PROVIDER_ENABLED
	{
		 get { } //Length: 130
	}

	public static string KEY_PROXIMITY_ENTERING
	{
		 get { } //Length: 130
	}

	private static LocationManager() { }

	public LocationManager(AndroidJavaObject javaObject) { }

	public static string get_EXTRA_LOCATION_ENABLED() { }

	public static string get_EXTRA_PROVIDER_ENABLED() { }

	public static string get_EXTRA_PROVIDER_NAME() { }

	public static string get_GPS_PROVIDER() { }

	public static string get_KEY_LOCATION_CHANGED() { }

	public static string get_KEY_PROVIDER_ENABLED() { }

	public static string get_KEY_PROXIMITY_ENTERING() { }

}
