namespace HuaweiMobileServices.AppMessaging;

public class AGConnectAppMessaging : JavaObjectWrapper
{
	private static readonly AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public bool DisplayEnable
	{
		 get { } //Length: 103
		 set { } //Length: 222
	}

	public bool FetchMessageEnable
	{
		 get { } //Length: 103
		 set { } //Length: 222
	}

	public static AGConnectAppMessaging Instance
	{
		 get { } //Length: 153
	}

	private static AGConnectAppMessaging() { }

	public AGConnectAppMessaging(AndroidJavaObject javaObject) { }

	public void AddOnClickListener(Action<AppMessage> listener) { }

	public void AddOnDismissListener(Action<AppMessage, DismissType> listener) { }

	public void AddOnDisplayListener(Action<AppMessage> listener) { }

	public bool get_DisplayEnable() { }

	public bool get_FetchMessageEnable() { }

	public static AGConnectAppMessaging get_Instance() { }

	public void RemoveCustomView() { }

	public void set_DisplayEnable(bool value) { }

	public void set_FetchMessageEnable(bool value) { }

	public void SetDisplayLocation(Location location) { }

	public void SetForceFetch() { }

	public void Trigger(string eventId) { }

}
