namespace HuaweiMobileServices.AppLinking;

public class AGConnectAppLinking : JavaObjectWrapper
{
	private static AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static AGConnectAppLinking agc; //Field offset: 0x8

	private static AGConnectAppLinking() { }

	public AGConnectAppLinking(AndroidJavaObject javaObject) { }

	public ITask<ResolvedLinkData> GetAppLinking() { }

	public static AGConnectAppLinking GetInstance() { }

	public static LinkType GetLinkType(ResolvedLinkData resolvedLinkData) { }

	public static void ShareLink(string agcLink) { }

}
