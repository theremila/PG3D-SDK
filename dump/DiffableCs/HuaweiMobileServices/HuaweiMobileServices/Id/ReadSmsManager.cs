namespace HuaweiMobileServices.Id;

public class ReadSmsManager : JavaObjectWrapper
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public static ITask<Void> StartActivity
	{
		 get { } //Length: 302
	}

	public static ITask<Void> StartwithContext
	{
		 get { } //Length: 302
	}

	private static ReadSmsManager() { }

	public ReadSmsManager(AndroidJavaObject javaObject) { }

	public static ITask<Void> get_StartActivity() { }

	public static ITask<Void> get_StartwithContext() { }

	public static ITask<Void> StartConsent(string phoneNumber) { }

}
