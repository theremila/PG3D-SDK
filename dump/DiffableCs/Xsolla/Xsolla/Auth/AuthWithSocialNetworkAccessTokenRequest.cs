namespace Xsolla.Auth;

internal class AuthWithSocialNetworkAccessTokenRequest
{
	public string access_token; //Field offset: 0x10
	public string access_token_secret; //Field offset: 0x18
	public string openId; //Field offset: 0x20

	public AuthWithSocialNetworkAccessTokenRequest() { }

}
