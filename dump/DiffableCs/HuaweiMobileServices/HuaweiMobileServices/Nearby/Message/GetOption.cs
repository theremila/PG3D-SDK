namespace HuaweiMobileServices.Nearby.Message;

public class GetOption : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public GetOption Build() { }

		public Builder SetCallBack(GetCallback callback) { }

		public Builder SetPicker(MessagePicker picker) { }

		public Builder SetPolicy(Policy policy) { }

	}

	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public GetCallback Callback
	{
		 get { } //Length: 103
	}

	public static GetOption DEFAULT
	{
		 get { } //Length: 117
	}

	public MessagePicker MessagePicker
	{
		 get { } //Length: 103
	}

	public Policy Policy
	{
		 get { } //Length: 103
	}

	private static GetOption() { }

	public GetOption(AndroidJavaObject javaObject) { }

	public GetCallback get_Callback() { }

	public static GetOption get_DEFAULT() { }

	public MessagePicker get_MessagePicker() { }

	public Policy get_Policy() { }

}
