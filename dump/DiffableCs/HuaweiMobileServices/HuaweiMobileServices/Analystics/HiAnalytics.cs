namespace HuaweiMobileServices.Analystics;

public class HiAnalytics : JavaObjectWrapper
{
	private static AndroidJavaClass analyticsClass; //Field offset: 0x0
	private static HiAnalyticsInstance hiAnalyticsInstance; //Field offset: 0x8

	private static HiAnalytics() { }

	public HiAnalytics() { }

	public static HiAnalyticsInstance GetInstance(AndroidJavaObject context) { }

	public static HiAnalyticsInstance GetInstance(AndroidJavaObject context, string routePolicy) { }

}
