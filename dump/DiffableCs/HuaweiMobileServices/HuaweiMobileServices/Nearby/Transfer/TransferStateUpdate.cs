namespace HuaweiMobileServices.Nearby.Transfer;

public class TransferStateUpdate : JavaObjectWrapper
{
	internal static class Status
	{
		private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

		public static int TRANSFER_STATE_CANCELED
		{
			 get { } //Length: 130
		}

		public static int TRANSFER_STATE_FAILURE
		{
			 get { } //Length: 130
		}

		public static int TRANSFER_STATE_IN_PROGRESS
		{
			 get { } //Length: 130
		}

		public static int TRANSFER_STATE_SUCCESS
		{
			 get { } //Length: 130
		}

		private static Status() { }

		public static int get_TRANSFER_STATE_CANCELED() { }

		public static int get_TRANSFER_STATE_FAILURE() { }

		public static int get_TRANSFER_STATE_IN_PROGRESS() { }

		public static int get_TRANSFER_STATE_SUCCESS() { }

	}


	public long BytesTransferred
	{
		 get { } //Length: 103
	}

	public long DataId
	{
		 get { } //Length: 103
	}

	public long TotalBytes
	{
		 get { } //Length: 103
	}

	public int TransferStatus
	{
		 get { } //Length: 103
	}

	public TransferStateUpdate(AndroidJavaObject javaObject) { }

	public long get_BytesTransferred() { }

	public long get_DataId() { }

	public long get_TotalBytes() { }

	public int get_TransferStatus() { }

}
