namespace HuaweiMobileServices.CloudDB;

public class AGConnectCloudDB : JavaObjectWrapper
{
	private static AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static AGConnectCloudDB() { }

	public AGConnectCloudDB(AndroidJavaObject javaObject) { }

	public void CloseCloudDBZone(CloudDBZone zone) { }

	public void CreateObjectType(ObjectTypeInfo objectTypeInfo) { }

	public void DeleteCloudDBZone(string zoneName) { }

	public void DisableNetwork(string zoneName) { }

	public void EnableNetwork(string zoneName) { }

	public IList<CloudDBZoneConfig> GetCloudDBZoneConfigs() { }

	[Obsolete("Deprecated use getInstance(AGConnectInstance connectInstance, AGConnectAuth auth) instead.")]
	public static AGConnectCloudDB GetInstance() { }

	public static AGConnectCloudDB GetInstance(AGConnectInstance connectInstance, AGConnectAuth auth) { }

	public static void Initialize() { }

	public CloudDBZone OpenCloudDBZone(CloudDBZoneConfig config, bool isAllowToCreate) { }

	public ITask<CloudDBZone> OpenCloudDBZone2(CloudDBZoneConfig config, bool isAllowToCreate) { }

	[Obsolete("Deprecated use SetUserKey(final String userKey, String userReKey, final boolean needStrongCheck) instead.")]
	public ITask<Boolean> SetUserKey(string userKey, string userReKey) { }

	public ITask<Boolean> SetUserKey(string userKey, string userReKey, bool needStrongCheck) { }

	public ITask<Boolean> UpdateDataEncryptionKey() { }

}
