namespace HuaweiMobileServices.Common;

public sealed class AGCRoutePolicy : JavaObjectWrapper
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static readonly AGCRoutePolicy UNKNOWN; //Field offset: 0x8
	public static readonly AGCRoutePolicy CHINA; //Field offset: 0x10
	public static readonly AGCRoutePolicy GERMANY; //Field offset: 0x18
	public static readonly AGCRoutePolicy RUSSIA; //Field offset: 0x20
	public static readonly AGCRoutePolicy SINGAPORE; //Field offset: 0x28

	public int Route
	{
		 get { } //Length: 279
	}

	private static AGCRoutePolicy() { }

	public AGCRoutePolicy(AndroidJavaObject javaObject) { }

	public int get_Route() { }

	private int getRouteValue(string route) { }

}
