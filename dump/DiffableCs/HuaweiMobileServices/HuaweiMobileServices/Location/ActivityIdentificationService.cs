namespace HuaweiMobileServices.Location;

public class ActivityIdentificationService : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static ActivityIdentificationService() { }

	public ActivityIdentificationService(AndroidJavaObject javaObject) { }

	public ITask<Void> CreateActivityConversionUpdates(ActivityConversionRequest activityConversionRequest, AndroidPendingIntent pendingIntent) { }

	public ITask<Void> CreateActivityIdentificationUpdates(long intervalMillis, AndroidPendingIntent callbackIntent) { }

	public ITask<Void> DeleteActivityConversionUpdates(AndroidPendingIntent pendingIntent) { }

	public ITask<Void> DeleteActivityIdentificationUpdates(AndroidPendingIntent callbackIntent) { }

}
