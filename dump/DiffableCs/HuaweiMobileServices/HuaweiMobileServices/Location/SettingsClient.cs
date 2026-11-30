namespace HuaweiMobileServices.Location;

public class SettingsClient : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static SettingsClient() { }

	public SettingsClient(AndroidJavaObject javaObject) { }

	public ITask<LocationSettingsResponse> CheckLocationSettings(LocationSettingsRequest locationSettingsRequest) { }

	public ITask<Void> SetLogConfig(LogConfig logConfig) { }

}
