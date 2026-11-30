namespace HuaweiMobileServices.Push;

public static class PushManager
{
	public static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static readonly AndroidJavaClass pushBridgeJavaClass; //Field offset: 0x8

	public static IPushListener Listener
	{
		 set { } //Length: 378
	}

	public static NotificationData NotificationDataOnStart
	{
		 get { } //Length: 303
	}

	public static string Token
	{
		 get { } //Length: 453
	}

	private static PushManager() { }

	public static NotificationData get_NotificationDataOnStart() { }

	public static string get_Token() { }

	public static void RegisterOnNotificationMessage(Action<NotificationData> action) { }

	public static void set_Listener(IPushListener value) { }

}
