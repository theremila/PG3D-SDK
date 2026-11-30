namespace HuaweiMobileServices.Ads;

public static class HwAds
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public static RequestOptions RequestOptions
	{
		 get { } //Length: 153
		 set { } //Length: 282
	}

	public static string SDKVersion
	{
		 get { } //Length: 163
	}

	private static HwAds() { }

	public static RequestOptions get_RequestOptions() { }

	public static string get_SDKVersion() { }

	public static int GetAppActivateStyle() { }

	public static void Init() { }

	public static void Init(string appCode) { }

	public static bool IsAppInstalledNotify() { }

	public static void set_RequestOptions(RequestOptions value) { }

	public static void SetAppActivateStyle(int value) { }

	public static void SetAppInstalledNotify(bool value) { }

	public static void SetConsent(string param1String) { }

}
