namespace HuaweiMobileServices.Ads;

public class Location : JavaObjectWrapper
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static int FORMAT_DEGREES; //Field offset: 0x8
	public static int FORMAT_MINUTES; //Field offset: 0xC
	public static int FORMAT_SECONDS; //Field offset: 0x10

	private static Location() { }

	public Location(AndroidJavaObject javaObject) { }

	public Location(string provider) { }

	public Location(Location l) { }

	public float BearingTo(Location dest) { }

	public static double Convert(string coordinate) { }

	public static string Convert(double coordinate, int outputType) { }

	public int DescribeContents() { }

	public static void DistanceBetween(double startLatitude, double startLongitude, double endLatitude, double endLongitude, Single[] results) { }

	public float DistanceTo(Location dest) { }

	public bool Equals(AndroidJavaObject obj) { }

	public float GetAccuracy() { }

	public double GetAltitude() { }

	public float GetBearing() { }

	public float GetBearingAccuracyDegrees() { }

	public long GetElapsedRealtimeNanos() { }

	public double GetElapsedRealtimeUncertaintyNanos() { }

	public AndroidBundle GetExtras() { }

	public double GetLatitude() { }

	public double GetLongitude() { }

	public string GetProvider() { }

	public float GetSpeed() { }

	public float GetSpeedAccuracyMetersPerSecond() { }

	public long GetTime() { }

	public float GetVerticalAccuracyMeters() { }

	public bool HasAccuracy() { }

	public bool HasAltitude() { }

	public bool HasBearing() { }

	public bool HasBearingAccuracy() { }

	public bool HasElapsedRealtimeUncertaintyNanos() { }

	public int HashCode() { }

	public bool HasSpeed() { }

	public bool HasSpeedAccuracy() { }

	public bool HasVerticalAccuracy() { }

	public bool IsFromMockProvider() { }

	public bool IsMock() { }

	public void RemoveAccuracy() { }

	public void RemoveAltitude() { }

	public void RemoveBearing() { }

	public void RemoveSpeed() { }

	public void Reset() { }

	public void Set(Location l) { }

	public void SetAccuracy(float horizontalAccuracy) { }

	public void SetAltitude(double altitude) { }

	public void SetBearing(float bearing) { }

	public void SetBearingAccuracyDegrees(float bearingAccuracyDegrees) { }

	public void SetElapsedRealtimeNanos(long time) { }

	public void SetElapsedRealtimeUncertaintyNanos(double time) { }

	public void SetExtras(AndroidBundle extras) { }

	public void SetLatitude(double latitude) { }

	public void SetLongitude(double longitude) { }

	public void SetMock(bool mock) { }

	public void SetProvider(string provider) { }

	public void SetSpeed(float speed) { }

	public void SetSpeedAccuracyMetersPerSecond(float speedAccuracyMeterPerSecond) { }

	public void SetTime(long time) { }

	public void SetVerticalAccuracyMeters(float verticalAccuracyMeters) { }

	public string ToString() { }

}
