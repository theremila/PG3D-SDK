namespace HuaweiMobileServices.Location.Geofences;

public class GeofenceService : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static GeofenceService() { }

	public GeofenceService(AndroidJavaObject javaObject) { }

	public ITask<Void> CreateGeofenceList(GeofenceRequest geofenceRequest, AndroidPendingIntent pendingIntent) { }

	public ITask<Void> DeleteGeofenceList(List<String> geofenceRequestIds) { }

	public ITask<Void> DeleteGeofenceList(AndroidPendingIntent pendingIntent) { }

}
