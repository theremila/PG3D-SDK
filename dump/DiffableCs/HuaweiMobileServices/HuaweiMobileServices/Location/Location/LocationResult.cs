namespace HuaweiMobileServices.Location.Location;

public class LocationResult : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationResult() { }

	public LocationResult(AndroidJavaObject javaObject) { }

	public static LocationResult Create(List<HWLocation> locations) { }

	public static LocationResult ExtractResult(AndroidIntent intent) { }

	public IList<HWLocation> GetHWLocationList() { }

	public HWLocation GetLastHWLocation() { }

	public Location GetLastLocation() { }

	public IList<Location> GetLocations() { }

	public static bool HasResult(AndroidIntent intent) { }

}
