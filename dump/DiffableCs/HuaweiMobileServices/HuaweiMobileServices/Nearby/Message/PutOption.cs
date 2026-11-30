namespace HuaweiMobileServices.Nearby.Message;

public class PutOption : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public GetOption Build() { }

		public Builder SetCallback(PutCallback callback) { }

		public Builder SetPolicy(Policy policy) { }

	}


	public PutCallback Callback
	{
		 get { } //Length: 103
	}

	public Policy Policy
	{
		 get { } //Length: 103
	}

	public PutOption(AndroidJavaObject javaObject) { }

	public PutCallback get_Callback() { }

	public Policy get_Policy() { }

}
