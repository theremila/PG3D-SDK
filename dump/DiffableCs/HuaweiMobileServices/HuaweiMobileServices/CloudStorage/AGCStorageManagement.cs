namespace HuaweiMobileServices.CloudStorage;

public class AGCStorageManagement : JavaObjectWrapper
{
	private static AndroidJavaClass sJavaClass; //Field offset: 0x0

	public string Area
	{
		 get { } //Length: 103
	}

	public long MaxDownloadTimeout
	{
		 get { } //Length: 103
		 set { } //Length: 222
	}

	public long MaxRequestTimeout
	{
		 get { } //Length: 103
		 set { } //Length: 222
	}

	public long MaxUploadTimeout
	{
		 get { } //Length: 103
		 set { } //Length: 222
	}

	public int RetryTimes
	{
		 get { } //Length: 103
		 set { } //Length: 220
	}

	private static AGCStorageManagement() { }

	public AGCStorageManagement(AndroidJavaObject javaObject) { }

	public string get_Area() { }

	public long get_MaxDownloadTimeout() { }

	public long get_MaxRequestTimeout() { }

	public long get_MaxUploadTimeout() { }

	public int get_RetryTimes() { }

	public static AGCStorageManagement GetInstance(string bucketName) { }

	public static AGCStorageManagement GetInstance(AGConnectInstance instance, string bucketName) { }

	public static AGCStorageManagement GetInstance() { }

	public StorageReference GetReferenceFromUrl(AGConnectInstance instance, string fullUrl) { }

	public StorageReference GetStorageReference() { }

	public StorageReference GetStorageReference(string objectPath) { }

	public void set_MaxDownloadTimeout(long value) { }

	public void set_MaxRequestTimeout(long value) { }

	public void set_MaxUploadTimeout(long value) { }

	public void set_RetryTimes(int value) { }

}
