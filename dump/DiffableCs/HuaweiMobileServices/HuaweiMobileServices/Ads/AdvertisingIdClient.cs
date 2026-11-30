namespace HuaweiMobileServices.Ads;

public class AdvertisingIdClient
{
	internal class Info : JavaObjectWrapper
	{

		public string Id
		{
			 get { } //Length: 87
		}

		public bool LimitAdTrackingEnabled
		{
			 get { } //Length: 103
		}

		public Info(AndroidJavaObject javaObject) { }

		public string get_Id() { }

		public bool get_LimitAdTrackingEnabled() { }

	}

	private const string CLASS_NAME; //Field offset: 0x0
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public static Info AdVertisingIdInfo
	{
		 get { } //Length: 302
	}

	private static AdvertisingIdClient() { }

	public AdvertisingIdClient() { }

	public static Info get_AdVertisingIdInfo() { }

	public static bool VerifyAdId(string adId, bool isLimitAdTracking) { }

}
