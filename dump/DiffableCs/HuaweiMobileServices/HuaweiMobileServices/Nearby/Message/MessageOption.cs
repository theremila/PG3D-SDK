namespace HuaweiMobileServices.Nearby.Message;

public class MessageOption : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public GetOption Build() { }

		public Builder SetPermissions(int permissions) { }

	}


	public int Permissions
	{
		 get { } //Length: 103
	}

	public MessageOption(AndroidJavaObject javaObject) { }

	public int get_Permissions() { }

}
