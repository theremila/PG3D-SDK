namespace HuaweiMobileServices.AppMessaging;

public class MessageType : JavaObjectWrapper
{
	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static MessageType BANNER
	{
		 get { } //Length: 117
	}

	public static MessageType CARD
	{
		 get { } //Length: 117
	}

	public static MessageType PICTURE
	{
		 get { } //Length: 117
	}

	public static MessageType UN_SUPPORT
	{
		 get { } //Length: 117
	}

	private static MessageType() { }

	public MessageType(AndroidJavaObject javaObject) { }

	public static MessageType get_BANNER() { }

	public static MessageType get_CARD() { }

	public static MessageType get_PICTURE() { }

	public static MessageType get_UN_SUPPORT() { }

}
