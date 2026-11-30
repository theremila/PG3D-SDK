namespace HuaweiMobileServices.Location.Activity;

public class ActivityConversionInfo : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public ActivityConversionInfo Build() { }

		public Builder SetActivityType(int activityType) { }

		public Builder SetConversionType(int conversionType) { }

	}

	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public static int ENTER_ACTIVITY_CONVERSION
	{
		 get { } //Length: 130
	}

	public static int EXIT_ACTIVITY_CONVERSION
	{
		 get { } //Length: 130
	}

	public int GetActivityType
	{
		 get { } //Length: 103
	}

	public int GetConversionType
	{
		 get { } //Length: 103
	}

	private static ActivityConversionInfo() { }

	public ActivityConversionInfo(AndroidJavaObject javaObject) { }

	public ActivityConversionInfo() { }

	public ActivityConversionInfo(int activityType, int conversionType) { }

	public static int get_ENTER_ACTIVITY_CONVERSION() { }

	public static int get_EXIT_ACTIVITY_CONVERSION() { }

	public int get_GetActivityType() { }

	public int get_GetConversionType() { }

	public void SetActivityType(int activityType) { }

	public void SetConversionType(int conversionType) { }

}
