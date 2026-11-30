namespace HuaweiMobileServices.Location;

public class ActivityConversionData : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public int GetActivityType
	{
		 get { } //Length: 103
	}

	public int GetConversionType
	{
		 get { } //Length: 103
	}

	public long GetElapsedTimeFromReboot
	{
		 get { } //Length: 103
	}

	private static ActivityConversionData() { }

	public ActivityConversionData(AndroidJavaObject javaObject) { }

	public ActivityConversionData() { }

	public ActivityConversionData(int activityType, int conversionType, long elapsedTimeFromReboot) { }

	public int get_GetActivityType() { }

	public int get_GetConversionType() { }

	public long get_GetElapsedTimeFromReboot() { }

}
