namespace HuaweiMobileServices.Nearby.Message;

public class MessagePicker : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public GetOption Build() { }

		public Builder IncludeAllTypes() { }

	}

	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static MessagePicker INCLUDE_ALL_TYPES
	{
		 get { } //Length: 117
	}

	private static MessagePicker() { }

	public MessagePicker(AndroidJavaObject javaObject) { }

	public static MessagePicker get_INCLUDE_ALL_TYPES() { }

}
