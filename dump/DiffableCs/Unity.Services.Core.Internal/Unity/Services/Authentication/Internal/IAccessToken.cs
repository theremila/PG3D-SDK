namespace Unity.Services.Authentication.Internal;

public interface IAccessToken : IServiceComponent
{

	public string AccessToken
	{
		 get { } //Length: 0
	}

	public string get_AccessToken() { }

}
