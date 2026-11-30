namespace HuaweiMobileServices.Location.Geofences;

public class Geofence : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public Geofence Build() { }

		public Builder SetConversions(int conversions) { }

		public Builder SetDwellDelayTime(int dwellDelayTime) { }

		public Builder SetNotificationInterval(int notificationInterval) { }

		public Builder SetRoundArea(double latitude, double longitude, float radius) { }

		public Builder SetUniqueId(string uniqueId) { }

		public Builder SetValidContinueTime(long validContinueTime) { }

	}

	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0
	public const int ENTER_GEOFENCE_CONVERSION; //Field offset: 0x0
	public const int EXIT_GEOFENCE_CONVERSION; //Field offset: 0x0
	public const int DWELL_GEOFENCE_CONVERSION; //Field offset: 0x0
	public const long GEOFENCE_NEVER_EXPIRE; //Field offset: 0x0

	private static Geofence() { }

	public Geofence(AndroidJavaObject javaObject) { }

	public string GetUniqueId() { }

}
