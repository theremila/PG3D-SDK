namespace HuaweiMobileServices.AppLinking;

public class ShortAppLinking : JavaObjectWrapper
{
	internal class LenghtWrapper : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass javaClass; //Field offset: 0x0
		public static readonly LenghtWrapper LONG; //Field offset: 0x8
		public static readonly LenghtWrapper SHORT; //Field offset: 0x10

		private static LenghtWrapper() { }

		public LenghtWrapper(AndroidJavaObject javaObject) { }

		public static LenghtWrapper GetShortAppLinkingLENGTH(LENGTH length) { }

	}

	internal enum LENGTH : int
	{
		LONG = 0,
		SHORT = 1,
	}

	private static readonly AndroidJavaClass androidJavaClass; //Field offset: 0x0

	private static ShortAppLinking() { }

	public ShortAppLinking(AndroidJavaObject javaObject) { }

	public string GetShortUrl() { }

	public string GetTestUrl() { }

}
