namespace CubicId.Sdk.API.Models;

internal class RefreshResponse
{
	[JsonProperty("status")]
	public bool status; //Field offset: 0x10
	[JsonProperty("access")]
	public AccessTokenResponse accessToken; //Field offset: 0x18
	[JsonProperty("refresh")]
	public RefreshTokenResponse refreshToken; //Field offset: 0x20

	public RefreshResponse() { }

}
