namespace HuaweiMobileServices.Location.Location;

public class LocationSettingsResult : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationSettingsResult() { }

	public LocationSettingsResult(AndroidJavaObject javaObject) { }

	public LocationSettingsResult() { }

	public LocationSettingsStates GetLocationSettingsStates() { }

	public Status GetStatus() { }

	public void SetLocationSettingsStates(LocationSettingsStates locationSettingsStates) { }

	public void SetStatus(Status status) { }

}
