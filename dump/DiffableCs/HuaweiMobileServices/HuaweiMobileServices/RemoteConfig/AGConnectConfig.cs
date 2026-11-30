namespace HuaweiMobileServices.RemoteConfig;

public class AGConnectConfig
{
	internal static class DEFAULT
	{
		private static AndroidJavaClass sJavaClass; //Field offset: 0x0

		public static bool BOOLEAN_VALUE
		{
			 get { } //Length: 130
		}

		public static Byte[] BYTE_ARRAY_VALUE
		{
			 get { } //Length: 130
		}

		public static double DOUBLE_VALUE
		{
			 get { } //Length: 130
		}

		public static long LONG_VALUE
		{
			 get { } //Length: 130
		}

		public static string STRING_VALUE
		{
			 get { } //Length: 130
		}

		private static DEFAULT() { }

		public static bool get_BOOLEAN_VALUE() { }

		public static Byte[] get_BYTE_ARRAY_VALUE() { }

		public static double get_DOUBLE_VALUE() { }

		public static long get_LONG_VALUE() { }

		public static string get_STRING_VALUE() { }

	}

	private static AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static IAGConnectConfig agc; //Field offset: 0x8

	private static AGConnectConfig() { }

	public AGConnectConfig() { }

	public static IAGConnectConfig GetInstance() { }

}
