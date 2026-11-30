namespace HuaweiMobileServices.Push;

public class NotificationData : JavaObjectWrapper
{
	private static AndroidJavaClass sJavaClass; //Field offset: 0x0

	public string CmdType
	{
		 get { } //Length: 130
	}

	public string KeyValueJSON
	{
		 get { } //Length: 130
	}

	public string MsgId
	{
		 get { } //Length: 130
	}

	public int NotifyId
	{
		 get { } //Length: 130
	}

	private static NotificationData() { }

	public NotificationData(AndroidJavaObject javaObject) { }

	public string get_CmdType() { }

	public string get_KeyValueJSON() { }

	public string get_MsgId() { }

	public int get_NotifyId() { }

}
