namespace HuaweiMobileServices.Drive;

public class DriveCredential : JavaObjectWrapper
{
	internal interface AccessMethod
	{

		public string refreshToken() { }

	}

	internal class Builder : JavaObjectWrapper
	{

		public Builder() { }

		public Builder(string unionID, AccessMethod refreshToken) { }

		public DriveCredential Build() { }

	}


	public DriveCredential(AndroidJavaObject javaObject) { }

	public DriveCredential Clone() { }

	public string GetAccessToken() { }

	public long GetExpirationTimeMilliseconds() { }

	public string GetUnionID() { }

	public void Initialize(AndroidJavaObject request) { }

	public void Intercept(AndroidJavaObject request) { }

	public bool RefreshToken() { }

	public DriveCredential SetAccessToken(string accessToken) { }

	public DriveCredential SetExpiresInSeconds(long expiresIn) { }

}
