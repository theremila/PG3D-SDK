namespace HuaweiMobileServices.CloudStorage;

public class StreamDownloadTask : JavaObjectWrapper
{
	internal class StreamDownloadResult : JavaObjectWrapper
	{

		public long BytesTransferred
		{
			 get { } //Length: 103
		}

		public InputStream Stream
		{
			 get { } //Length: 103
		}

		public long TotalByteCount
		{
			 get { } //Length: 103
		}

		public StreamDownloadResult(AndroidJavaObject javaObject) { }

		public long get_BytesTransferred() { }

		public InputStream get_Stream() { }

		public long get_TotalByteCount() { }

	}

	internal class StreamHandler : JavaObjectWrapper
	{

		public StreamHandler(AndroidJavaObject javaObject) { }

		public void ReadStream(StreamDownloadResult state, InputStream stream) { }

	}


	public StreamDownloadTask(AndroidJavaObject javaObject) { }

}
