namespace HuaweiMobileServices.AuthService;

public class ProfileRequest : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public ProfileRequest Build() { }

		public Builder SetDisplayName(string displayName) { }

		public Builder SetPhotoUrl(string photoUrl) { }

	}


	public string DisplayName
	{
		 get { } //Length: 103
	}

	public string PhotoUrl
	{
		 get { } //Length: 103
	}

	public ProfileRequest(AndroidJavaObject javaObject) { }

	public ProfileRequest() { }

	public string get_DisplayName() { }

	public string get_PhotoUrl() { }

}
