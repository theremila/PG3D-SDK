namespace HuaweiMobileServices.AppMessaging;

public class DismissType : JavaObjectWrapper
{
	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static DismissType AUTO
	{
		 get { } //Length: 117
	}

	public static DismissType BACK_BUTTON
	{
		 get { } //Length: 117
	}

	public static DismissType CLICK
	{
		 get { } //Length: 117
	}

	public static DismissType CLICK_OUTSIDE
	{
		 get { } //Length: 117
	}

	public static DismissType UNKNOWN_DISMISS_TYPE
	{
		 get { } //Length: 117
	}

	private static DismissType() { }

	public DismissType(AndroidJavaObject javaObject) { }

	public static DismissType get_AUTO() { }

	public static DismissType get_BACK_BUTTON() { }

	public static DismissType get_CLICK() { }

	public static DismissType get_CLICK_OUTSIDE() { }

	public static DismissType get_UNKNOWN_DISMISS_TYPE() { }

}
