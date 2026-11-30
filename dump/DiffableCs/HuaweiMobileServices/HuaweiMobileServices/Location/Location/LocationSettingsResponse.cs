namespace HuaweiMobileServices.Location.Location;

public class LocationSettingsResponse : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationSettingsResponse() { }

	public LocationSettingsResponse(AndroidJavaObject javaObject) { }

	public LocationSettingsResponse(LocationSettingsResult locationSettingsResultt) { }

	public LocationSettingsStates GetLocationSettingsStates() { }

}
