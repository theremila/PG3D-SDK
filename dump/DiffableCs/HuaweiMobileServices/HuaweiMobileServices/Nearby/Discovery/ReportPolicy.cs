namespace HuaweiMobileServices.Nearby.Discovery;

public class ReportPolicy : JavaObjectWrapper
{
	public static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static ReportPolicy ON_APP_LAUNCH_POLICY
	{
		 get { } //Length: 117
	}

	public static ReportPolicy ON_CACHE_THRESHOLD_POLICY
	{
		 get { } //Length: 117
	}

	public static ReportPolicy ON_MOVE_BACKGROUND_POLICY
	{
		 get { } //Length: 117
	}

	public static ReportPolicy ON_SCHEDULED_TIME_POLICY
	{
		 get { } //Length: 117
	}

	public long Threshold
	{
		 set { } //Length: 222
	}

	private static ReportPolicy() { }

	public ReportPolicy() { }

	public static ReportPolicy get_ON_APP_LAUNCH_POLICY() { }

	public static ReportPolicy get_ON_CACHE_THRESHOLD_POLICY() { }

	public static ReportPolicy get_ON_MOVE_BACKGROUND_POLICY() { }

	public static ReportPolicy get_ON_SCHEDULED_TIME_POLICY() { }

	public void set_Threshold(long value) { }

}
