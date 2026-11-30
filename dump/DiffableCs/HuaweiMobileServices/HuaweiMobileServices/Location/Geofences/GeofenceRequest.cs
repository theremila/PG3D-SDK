namespace HuaweiMobileServices.Location.Geofences;

public class GeofenceRequest : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public GeofenceRequest Build() { }

		public Builder CreateGeofence(Geofence geofence) { }

		public Builder CreateGeofenceList(IList<Geofence> geofences) { }

		public Builder SetCoordinateType(int coordinateType) { }

		public Builder SetInitConversions(int initConversions) { }

	}

	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public static int COORDINATE_TYPE_GCJ_02
	{
		 get { } //Length: 130
	}

	public static int COORDINATE_TYPE_WGS_84
	{
		 get { } //Length: 130
	}

	public static int DWELL_INIT_CONVERSION
	{
		 get { } //Length: 130
	}

	public static int ENTER_INIT_CONVERSION
	{
		 get { } //Length: 130
	}

	public static int EXIT_INIT_CONVERSION
	{
		 get { } //Length: 130
	}

	public int GetCoordinateType
	{
		 get { } //Length: 103
	}

	public int GetInitConversions
	{
		 get { } //Length: 103
	}

	private static GeofenceRequest() { }

	public GeofenceRequest(AndroidJavaObject javaObject) { }

	public static int get_COORDINATE_TYPE_GCJ_02() { }

	public static int get_COORDINATE_TYPE_WGS_84() { }

	public static int get_DWELL_INIT_CONVERSION() { }

	public static int get_ENTER_INIT_CONVERSION() { }

	public static int get_EXIT_INIT_CONVERSION() { }

	public int get_GetCoordinateType() { }

	public int get_GetInitConversions() { }

	public IList<Geofence> GetGeofences() { }

}
