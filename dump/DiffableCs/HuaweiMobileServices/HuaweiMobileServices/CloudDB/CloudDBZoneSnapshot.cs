namespace HuaweiMobileServices.CloudDB;

public class CloudDBZoneSnapshot : JavaObjectWrapper
{

	public CloudDBZoneSnapshot() { }

	public CloudDBZoneSnapshot(AndroidJavaObject javaObject) { }

	public CloudDBZoneObjectList GetDeletedObjects() { }

	public CloudDBZoneObjectList GetSnapshotObjects() { }

	public CloudDBZoneObjectList GetUpsertedObjects() { }

	public bool HasPendingWrites() { }

	public bool IsFromCloud() { }

	public void Release() { }

}
