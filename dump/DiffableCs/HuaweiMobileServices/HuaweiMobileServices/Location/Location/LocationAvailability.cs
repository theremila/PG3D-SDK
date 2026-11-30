namespace HuaweiMobileServices.Location.Location;

public class LocationAvailability : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public int GetLocationStatus
	{
		 get { } //Length: 103
	}

	public bool IsLocationAvailable
	{
		 get { } //Length: 103
	}

	private static LocationAvailability() { }

	public LocationAvailability(AndroidJavaObject javaObject) { }

	public LocationAvailability() { }

	public static LocationAvailability ExtractLocationAvailability(AndroidIntent intent) { }

	public int get_GetLocationStatus() { }

	public bool get_IsLocationAvailable() { }

	public static bool HasLocationAvailability(AndroidIntent intent) { }

	public void SetLocationStatus(int locationStatus) { }

}
