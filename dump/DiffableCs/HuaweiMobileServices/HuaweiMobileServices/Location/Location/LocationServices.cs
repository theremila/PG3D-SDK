namespace HuaweiMobileServices.Location.Location;

public class LocationServices : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationServices() { }

	public LocationServices(AndroidJavaObject javaObject) { }

	public static FusedLocationProviderClient GetFusedLocationProviderClient() { }

	public static GeocoderService GetGeocoderService(Locale locale) { }

	public static GeofenceService GetGeofenceService() { }

	public static SettingsClient GetSettingsClient() { }

}
