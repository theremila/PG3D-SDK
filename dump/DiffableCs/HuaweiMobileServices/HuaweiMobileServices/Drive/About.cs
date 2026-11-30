namespace HuaweiMobileServices.Drive;

public class About : JavaObjectWrapper
{
	internal class StorageQuota : JavaObjectWrapper
	{

		public StorageQuota(AndroidJavaObject javaObject) { }

		public StorageQuota() { }

		public StorageQuota Clone() { }

		public Nullable<Int64> GetUsedSpace() { }

		public Nullable<Int64> GetUserCapacity() { }

		public StorageQuota Set(string var1, AndroidJavaObject var2) { }

		public StorageQuota SetUsedSpace(long var1) { }

		public StorageQuota SetUserCapacity(long var1) { }

	}


	public About(AndroidJavaObject javaObject) { }

	public About() { }

	public About Clone() { }

	public string GetCategory() { }

	public Nullable<Int64> GetMaxFileUploadSize() { }

	public Nullable<Int64> GetMaxThumbnailSize() { }

	public StorageQuota GetStorageQuota() { }

	public string GetUpdateUrl() { }

	public User GetUser() { }

	public bool IsNeedUpdate() { }

	public About Set(string var1, AndroidJavaObject var2) { }

	public About SetCategory(string var1) { }

	public About SetMaxFileUploadSize(long var1) { }

	public About SetMaxThumbnailSize(long var1) { }

	public About SetNeedUpdate(bool var1) { }

	public About SetStorageQuota(StorageQuota var1) { }

	public About SetUpdateUrl(string var1) { }

	public About SetUser(User var1) { }

}
