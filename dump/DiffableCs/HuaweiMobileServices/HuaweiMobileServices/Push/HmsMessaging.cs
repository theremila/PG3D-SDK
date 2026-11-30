namespace HuaweiMobileServices.Push;

public class HmsMessaging : JavaObjectWrapper
{
	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public bool AutoInitEnabled
	{
		 get { } //Length: 103
	}

	public static string DEFAULT_TOKEN_SCOPE
	{
		 get { } //Length: 130
	}

	private static HmsMessaging() { }

	public HmsMessaging(AndroidJavaObject javaObject) { }

	public bool get_AutoInitEnabled() { }

	public static string get_DEFAULT_TOKEN_SCOPE() { }

	public static HmsMessaging GetInstance() { }

	public void Send(RemoteMessage message) { }

	public void SetAutoInitEnabled(bool enable) { }

	public ITask<Void> Subscribe(string topic) { }

	public ITask<Void> TurnOffPush() { }

	public ITask<Void> TurnOnPush() { }

	public ITask<Void> UnSubscribe(string topic) { }

}
