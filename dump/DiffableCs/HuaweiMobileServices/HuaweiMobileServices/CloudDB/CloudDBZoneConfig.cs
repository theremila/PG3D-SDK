namespace HuaweiMobileServices.CloudDB;

public class CloudDBZoneConfig : JavaObjectWrapper
{
	internal class CloudDBZoneAccessProperty : JavaObjectWrapper
	{
		private static AndroidJavaClass sJavaClass; //Field offset: 0x0

		public static CloudDBZoneAccessProperty CLOUDDBZONE_PUBLIC
		{
			 get { } //Length: 117
		}

		private static CloudDBZoneAccessProperty() { }

		public CloudDBZoneAccessProperty(AndroidJavaObject javaObject) { }

		public CloudDBZoneAccessProperty() { }

		public static CloudDBZoneAccessProperty get_CLOUDDBZONE_PUBLIC() { }

	}

	internal class CloudDBZoneSyncProperty : JavaObjectWrapper
	{
		private static AndroidJavaClass sJavaClass; //Field offset: 0x0

		public static CloudDBZoneSyncProperty CLOUDDBZONE_CLOUD_CACHE
		{
			 get { } //Length: 117
		}

		public static CloudDBZoneSyncProperty CLOUDDBZONE_LOCAL_ONLY
		{
			 get { } //Length: 117
		}

		private static CloudDBZoneSyncProperty() { }

		public CloudDBZoneSyncProperty(AndroidJavaObject javaObject) { }

		public CloudDBZoneSyncProperty() { }

		public static CloudDBZoneSyncProperty get_CLOUDDBZONE_CLOUD_CACHE() { }

		public static CloudDBZoneSyncProperty get_CLOUDDBZONE_LOCAL_ONLY() { }

	}


	public CloudDBZoneAccessProperty AccessProperty
	{
		 get { } //Length: 103
	}

	public long Capacity
	{
		 get { } //Length: 103
		 set { } //Length: 222
	}

	public string CloudDBZoneName
	{
		 get { } //Length: 103
	}

	public bool PersistenceEnabled
	{
		 get { } //Length: 103
		 set { } //Length: 222
	}

	public CloudDBZoneSyncProperty SyncProperty
	{
		 get { } //Length: 103
	}

	public CloudDBZoneConfig(AndroidJavaObject javaObject) { }

	public CloudDBZoneConfig(string cloudDBZoneNameSource, CloudDBZoneSyncProperty cloudDBZoneSyncProperty, CloudDBZoneAccessProperty cloudDBZoneAccessProperty) { }

	public CloudDBZoneAccessProperty get_AccessProperty() { }

	public long get_Capacity() { }

	public string get_CloudDBZoneName() { }

	public bool get_PersistenceEnabled() { }

	public CloudDBZoneSyncProperty get_SyncProperty() { }

	public bool IsEncrypted() { }

	public void set_Capacity(long value) { }

	public void set_PersistenceEnabled(bool value) { }

	public void SetEncryptedKey(string key, string rekey) { }

}
