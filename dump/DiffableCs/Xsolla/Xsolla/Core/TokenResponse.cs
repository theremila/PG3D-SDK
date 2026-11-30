namespace Xsolla.Core;

internal class TokenResponse
{
	public string access_token; //Field offset: 0x10
	public string token_type; //Field offset: 0x18
	public int expires_in; //Field offset: 0x20
	public string refresh_token; //Field offset: 0x28
	public string scope; //Field offset: 0x30

	public TokenResponse() { }

}
