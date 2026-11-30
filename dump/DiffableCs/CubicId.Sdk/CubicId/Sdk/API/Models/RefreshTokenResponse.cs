namespace CubicId.Sdk.API.Models;

internal class RefreshTokenResponse
{
	[JsonProperty("token")]
	public string token; //Field offset: 0x10
	[JsonProperty("expires_in")]
	public int expiresIn; //Field offset: 0x18

	public RefreshTokenResponse() { }

}
