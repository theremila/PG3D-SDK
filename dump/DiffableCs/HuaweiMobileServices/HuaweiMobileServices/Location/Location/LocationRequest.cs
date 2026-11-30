namespace HuaweiMobileServices.Location.Location;

public class LocationRequest : JavaObjectWrapper
{
	public static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public bool IsFastestIntervalExplicitlySet
	{
		 get { } //Length: 103
	}

	public static int PRIORITY_BALANCED_POWER_ACCURACY
	{
		 get { } //Length: 130
	}

	public static int PRIORITY_HIGH_ACCURACY
	{
		 get { } //Length: 130
	}

	public static int PRIORITY_INDOOR
	{
		 get { } //Length: 130
	}

	public static int PRIORITY_LOW_POWER
	{
		 get { } //Length: 130
	}

	public static int PRIORITY_NO_POWER
	{
		 get { } //Length: 130
	}

	private static LocationRequest() { }

	public LocationRequest(AndroidJavaObject javaObject) { }

	public LocationRequest() { }

	public static LocationRequest Create() { }

	public bool get_IsFastestIntervalExplicitlySet() { }

	public static int get_PRIORITY_BALANCED_POWER_ACCURACY() { }

	public static int get_PRIORITY_HIGH_ACCURACY() { }

	public static int get_PRIORITY_INDOOR() { }

	public static int get_PRIORITY_LOW_POWER() { }

	public static int get_PRIORITY_NO_POWER() { }

	public LocationRequest SetCountryCode(string countryCode) { }

	public LocationRequest SetExpirationDuration(long millis) { }

	public LocationRequest SetExpirationTime(long millis) { }

	public LocationRequest SetFastestInterval(long millis) { }

	public LocationRequest SetInterval(long millis) { }

	public LocationRequest SetLanguage(string language) { }

	public LocationRequest SetMaxWaitTime(long millis) { }

	public LocationRequest SetNeedAddress(bool needAddress) { }

	public LocationRequest SetNumUpdates(int numUpdates) { }

	public LocationRequest SetSmallestDisplacement(float smallestDisplacement) { }

}
