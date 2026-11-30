namespace HuaweiMobileServices.Location.Location;

public class LocationSettingsStates : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationSettingsStates() { }

	public LocationSettingsStates(AndroidJavaObject javaObject) { }

	public LocationSettingsStates() { }

	public static LocationSettingsStates FromIntent(AndroidIntent intent) { }

	public bool IsBleUsable() { }

	public bool IsGnssPresent() { }

	public bool IsGnssUsable() { }

	public bool IsHMSLocationPresent() { }

	public bool IsHMSLocationUsable() { }

	public bool IsLocationPresent() { }

	public bool IsLocationUsable() { }

	public bool IsNetworkLocationPresent() { }

	public bool IsNetworkLocationUsable() { }

	public void SetBlePresent(bool blePresent) { }

	public void SetBleUsable(bool bleUsable) { }

	public void SetGnssPresent(bool gnssPresent) { }

	public void SetGnssUsable(bool gnssUsable) { }

	public void SetHMSLocationPresent(bool hmsLocationPresent) { }

	public void SetHMSLocationUsable(bool hmsLocationUsable) { }

	public void SetLocationPresent(bool locationPresent) { }

	public void SetLocationUsable(bool locationUsable) { }

	public void SetNetworkLocationPresent(bool networkLocationPresent) { }

	public void SetNetworkLocationUsable(bool networkLocationUsable) { }

}
