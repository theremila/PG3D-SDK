namespace HuaweiMobileServices.Location.Location;

public class LocationSettingsStatusCodes : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public static int RESOLUTION_REQUIRED
	{
		 get { } //Length: 130
	}

	public static int SETTINGS_CHANGE_UNAVAILABLE
	{
		 get { } //Length: 130
	}

	private static LocationSettingsStatusCodes() { }

	public LocationSettingsStatusCodes(AndroidJavaObject javaObject) { }

	public static int get_RESOLUTION_REQUIRED() { }

	public static int get_SETTINGS_CHANGE_UNAVAILABLE() { }

}
