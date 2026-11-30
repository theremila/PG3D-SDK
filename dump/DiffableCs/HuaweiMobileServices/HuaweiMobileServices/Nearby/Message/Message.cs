namespace HuaweiMobileServices.Nearby.Message;

public class Message : JavaObjectWrapper
{
	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public Byte[] Content
	{
		 get { } //Length: 103
	}

	public static int MAX_CONTENT_SIZE
	{
		 get { } //Length: 130
	}

	public static int MAX_TYPE_LENGTH
	{
		 get { } //Length: 130
	}

	public static string MESSAGE_NAMESPACE_RESERVED
	{
		 get { } //Length: 130
	}

	public static string MESSAGE_TYPE_EDDYSTONE_UID
	{
		 get { } //Length: 130
	}

	public static string MESSAGE_TYPE_I_BEACON_ID
	{
		 get { } //Length: 130
	}

	public string MessageString
	{
		 get { } //Length: 103
	}

	public string NameSpace
	{
		 get { } //Length: 103
	}

	public string Type
	{
		 get { } //Length: 103
	}

	private static Message() { }

	public Message(AndroidJavaObject javaObject) { }

	public Byte[] get_Content() { }

	public static int get_MAX_CONTENT_SIZE() { }

	public static int get_MAX_TYPE_LENGTH() { }

	public static string get_MESSAGE_NAMESPACE_RESERVED() { }

	public static string get_MESSAGE_TYPE_EDDYSTONE_UID() { }

	public static string get_MESSAGE_TYPE_I_BEACON_ID() { }

	public string get_MessageString() { }

	public string get_NameSpace() { }

	public string get_Type() { }

}
