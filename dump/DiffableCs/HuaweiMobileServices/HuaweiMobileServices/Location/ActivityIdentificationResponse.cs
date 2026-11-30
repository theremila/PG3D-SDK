namespace HuaweiMobileServices.Location;

public class ActivityIdentificationResponse : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static ActivityIdentificationResponse() { }

	public ActivityIdentificationResponse(AndroidJavaObject javaObject) { }

	public ActivityIdentificationResponse() { }

	public ActivityIdentificationResponse(ActivityIdentificationData mostActivityIdentificationData, long time, long elapsedTimeFromReboot) { }

	public ActivityIdentificationResponse(List<ActivityIdentificationData> activityIdentificationDatas, long time, long elapsedTimeFromReboot) { }

	public static bool ContainDataFromIntent(AndroidIntent intent) { }

	public IList<ActivityIdentificationData> GetActivityIdentificationDatas() { }

	public int GetActivityPossibility(int activityType) { }

	public static ActivityIdentificationResponse GetDataFromIntent(AndroidIntent intent) { }

	public long GetElapsedTimeFromReboot() { }

	public ActivityIdentificationData GetMostActivityIdentification() { }

	public long GetTime() { }

	public void SetElapsedTimeFromReboot(long elapsedTimeFromReboot) { }

	public void SetTime(long time) { }

}
