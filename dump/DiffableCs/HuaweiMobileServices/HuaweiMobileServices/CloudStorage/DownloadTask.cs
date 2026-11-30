namespace HuaweiMobileServices.CloudStorage;

public class DownloadTask : StorageTask<DownloadResult>
{
	internal class DownloadResult : TimePointStateBase<DownloadResult>
	{

		public long BytesTransferred
		{
			 get { } //Length: 103
		}

		public long TotalByteCount
		{
			 get { } //Length: 103
		}

		public DownloadResult(AndroidJavaObject javaObject) { }

		public long get_BytesTransferred() { }

		public long get_TotalByteCount() { }

		public static DownloadResult op_Explicit(AndroidJavaObject v) { }

	}


	public DownloadTask(AndroidJavaObject javaObject) { }

}
