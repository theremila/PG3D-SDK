namespace HuaweiMobileServices.Location.Location;

public class HWLocation : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public float GetAccuracy
	{
		 get { } //Length: 103
	}

	public double GetAltitude
	{
		 get { } //Length: 103
	}

	private static HWLocation() { }

	public HWLocation(AndroidJavaObject javaObject) { }

	public HWLocation() { }

	public float get_GetAccuracy() { }

	public double get_GetAltitude() { }

	public float GetBearing() { }

	public float GetBearingAccuracyDegrees() { }

	public string GetCity() { }

	public string GetCountryCode() { }

	public string GetCountryName() { }

	public string GetCounty() { }

	public long GetElapsedRealtimeNanos() { }

	public Map<String, Object> GetExtraInfo() { }

	public string GetFeatureName() { }

	public double GetLatitude() { }

	public double GetLongitude() { }

	public string GetPhone() { }

	public string GetPostalCode() { }

	public string GetProvider() { }

	public float GetSpeed() { }

	public float GetSpeedAccuracyMetersPerSecond() { }

	public string GetState() { }

	public string GetStreet() { }

	public long GetTime() { }

	public string GetUrl() { }

	public float GetVerticalAccuracyMeters() { }

	public void SetAccuracy(float mHorizontalAccuracy) { }

	public void SetAltitude(double mAltitude) { }

	public void SetBearing(float mBearing) { }

	public void SetBearingAccuracyDegrees(float mBearingAccuracy) { }

	public void SetCity(string mCity) { }

	public void SetCountryCode(string mCountryCode) { }

	public void SetCountryName(string mCountryName) { }

	public void SetCounty(string mCounty) { }

	public void SetElapsedRealtimeNanos(long mElapsedRealtimeNanos) { }

	public void SetExtraInfo(Map<String, Object> extraInfo) { }

	public void SetFeatureName(string mFeatureName) { }

	public void SetLatitude(double mLatitude) { }

	public void SetLongitude(double mLongitude) { }

	public void SetPhone(string mPhone) { }

	public void SetPostalCode(string mPostalCode) { }

	public void SetProvider(string mProvider) { }

	public void SetSpeed(float mSpeed) { }

	public void SetSpeedAccuracyMetersPerSecond(float mSpeedAccuracy) { }

	public void SetState(string mState) { }

	public void SetStreet(string mStreet) { }

	public void SetTime(long mTime) { }

	public void SetUrl(string mUrl) { }

	public void SetVerticalAccuracyMeters(float mVerticalAccuracy) { }

}
