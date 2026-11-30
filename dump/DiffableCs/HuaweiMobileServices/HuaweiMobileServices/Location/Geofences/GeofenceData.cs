namespace HuaweiMobileServices.Location.Geofences;

public class GeofenceData : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public int GetConversion
	{
		 get { } //Length: 103
	}

	public int GetErrorCode
	{
		 get { } //Length: 103
	}

	public bool IsFailure
	{
		 get { } //Length: 103
	}

	public bool IsSuccess
	{
		 get { } //Length: 103
	}

	private static GeofenceData() { }

	public GeofenceData(AndroidJavaObject javaObject) { }

	public int get_GetConversion() { }

	public int get_GetErrorCode() { }

	public bool get_IsFailure() { }

	public bool get_IsSuccess() { }

	public IList<Geofence> GetConvertingGeofenceList() { }

	public Location GetConvertingLocation() { }

	public static GeofenceData GetDataFromIntent(AndroidIntent intent) { }

}
