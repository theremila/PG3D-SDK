namespace HuaweiMobileServices.Nearby.Discovery;

public class ConnectOption : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public ConnectOption Build() { }

		public Builder SetPolicy(ChannelPolicy policy) { }

	}


	public ChannelPolicy Policy
	{
		 get { } //Length: 103
	}

	public ConnectOption(AndroidJavaObject javaObject) { }

	public ChannelPolicy get_Policy() { }

}
