namespace HuaweiMobileServices.Location;

public class ActivityConversionResponse : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static ActivityConversionResponse() { }

	public ActivityConversionResponse(AndroidJavaObject javaObject) { }

	public ActivityConversionResponse() { }

	public ActivityConversionResponse(List<ActivityConversionData> activityConversionDatas) { }

	public static bool ContainDataFromIntent(AndroidIntent intent) { }

	public IList<ActivityConversionData> GetActivityConversionDatas() { }

	public static ActivityConversionResponse GetDataFromIntent(AndroidIntent intent) { }

}
