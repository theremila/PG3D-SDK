namespace HuaweiMobileServices.Location.Location;

public class FusedLocationProviderClient : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public static string KEY_MOCK_LOCATION
	{
		 get { } //Length: 130
	}

	public static string KEY_VERTICAL_ACCURACY
	{
		 get { } //Length: 130
	}

	private static FusedLocationProviderClient() { }

	public FusedLocationProviderClient(AndroidJavaObject javaObject) { }

	public static string get_KEY_MOCK_LOCATION() { }

	public static string get_KEY_VERTICAL_ACCURACY() { }

	public ITask<Location> GetLastLocation() { }

	public ITask<HWLocation> GetLastLocationWithAddress(LocationRequest locationRequest) { }

	public ITask<LocationAvailability> GetLocationAvailability() { }

	public ITask<Void> RemoveLocationUpdates(LocationCallback locationCallBack) { }

	public ITask<Void> RemoveLocationUpdates(AndroidPendingIntent pendingIntent) { }

	public ITask<Void> RequestLocationUpdates(LocationRequest request, LocationCallback callback, Looper looper) { }

	public ITask<Void> RequestLocationUpdates(LocationRequest request, AndroidPendingIntent callbackIntent) { }

	public ITask<Void> SetMockLocation(Location mockLocation) { }

	public ITask<Void> SetMockMode(bool isMockMode) { }

}
