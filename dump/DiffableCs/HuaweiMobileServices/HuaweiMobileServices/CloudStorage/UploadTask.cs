namespace HuaweiMobileServices.CloudStorage;

public class UploadTask : StorageTask<UploadResult>
{
	internal class UploadResult : TimePointStateBase<UploadResult>
	{

		public long BytesTransferred
		{
			 get { } //Length: 103
		}

		public FileMetadata MetaData
		{
			 get { } //Length: 103
		}

		public long TotalByteCount
		{
			 get { } //Length: 103
		}

		public UploadResult(AndroidJavaObject javaObject) { }

		public long get_BytesTransferred() { }

		public FileMetadata get_MetaData() { }

		public long get_TotalByteCount() { }

		public static UploadResult op_Explicit(AndroidJavaObject v) { }

	}

	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static UploadTask() { }

	public UploadTask(AndroidJavaObject javaObject) { }

	public void OnPaused() { }

}
