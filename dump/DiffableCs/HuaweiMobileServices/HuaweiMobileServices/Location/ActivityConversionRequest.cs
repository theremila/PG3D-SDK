namespace HuaweiMobileServices.Location;

public class ActivityConversionRequest : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static ActivityConversionRequest() { }

	public ActivityConversionRequest(AndroidJavaObject javaObject) { }

	public ActivityConversionRequest() { }

	public ActivityConversionRequest(List<ActivityConversionInfo> activityConversions) { }

	public IList<ActivityConversionInfo> GetActivityConversions() { }

	public void SetActivityConversions(List<ActivityConversionInfo> list) { }

	public void SetDataToIntent(AndroidIntent intent) { }

}
