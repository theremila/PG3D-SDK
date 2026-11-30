namespace HuaweiMobileServices.Nearby.Transfer;

public class Data : JavaObjectWrapper
{
	internal static class Type
	{
		private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

		public static int BYTES
		{
			 get { } //Length: 130
		}

		public static int STREAM
		{
			 get { } //Length: 130
		}

		private static Type() { }

		public static int get_BYTES() { }

		public static int get_STREAM() { }

	}

	private static readonly AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public Byte[] AsBytes
	{
		 get { } //Length: 103
	}

	public int DataType
	{
		 get { } //Length: 103
	}

	public long ID
	{
		 get { } //Length: 103
	}

	private static Data() { }

	public Data(AndroidJavaObject javaObject) { }

	public static Data FromBytes(Byte[] bytes) { }

	public Byte[] get_AsBytes() { }

	public int get_DataType() { }

	public long get_ID() { }

}
