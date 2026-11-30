namespace HuaweiMobileServices.CloudDB;

public class CloudDBZone : JavaObjectWrapper
{

	public CloudDBZone(AndroidJavaObject javaObject) { }

	public CloudDBZone(CloudDBZoneConfig paramCloudDBZoneConfig) { }

	public ITask<Double> ExecuteAverageQuery(CloudDBZoneQuery cloudDBZoneQuery, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<Int64> ExecuteCountQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<Int32> ExecuteDelete(ICloudDBZoneObject cloudDBZoneObject) { }

	public ITask<Int32> ExecuteDelete(IList<AndroidJavaObject> objectList) { }

	public ITask<Int32> ExecuteMaximumQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<Int32> ExecuteMinimalQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<CloudDBZoneSnapshot`1<T>> ExecuteQuery(CloudDBZoneQuery cloudDBZoneQuery, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<CloudDBZoneSnapshot`1<T>> ExecuteQueryUnsynced(CloudDBZoneQuery cloudDBZoneQuery) { }

	public ITask<Int32> ExecuteSumQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<Int32> ExecuteUpsert(IList<AndroidJavaObject> objectList) { }

	public ITask<Int32> ExecuteUpsert(ICloudDBZoneObject cloudDBZoneObject) { }

	public CloudDBZoneConfig GetCloudDBZoneConfig() { }

	public ListenerHandler SubscribeSnapshot(CloudDBZoneQuery cloudDBZoneQuery, CloudDBZoneQueryPolicy cloudDBZoneQueryPolicy, Action<CloudDBZoneSnapshot`1<T>> mCloudDBZoneSnapshot, Action<AGConnectCloudDBException> mAGConnectCloudDBException) { }

}
