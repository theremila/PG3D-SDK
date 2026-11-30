namespace HuaweiMobileServices.Nearby.Discovery;

public class ScanOption : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public ScanOption Build() { }

		public Builder SetPolicy(Policy policy) { }

	}


	public Policy Policy
	{
		 get { } //Length: 103
	}

	public ScanOption(AndroidJavaObject javaObject) { }

	public Policy get_Policy() { }

}
