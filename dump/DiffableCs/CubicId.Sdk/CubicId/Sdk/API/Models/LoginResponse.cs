namespace CubicId.Sdk.API.Models;

internal class LoginResponse
{
	[JsonProperty("status")]
	public bool status; //Field offset: 0x10
	[JsonProperty("account")]
	public AccountResponse account; //Field offset: 0x18
	[JsonProperty("access")]
	public AccessTokenResponse accessToken; //Field offset: 0x20
	[JsonProperty("refresh")]
	public RefreshTokenResponse refreshToken; //Field offset: 0x28
	[JsonProperty("error")]
	public Error error; //Field offset: 0x30

	public LoginResponse() { }

}
