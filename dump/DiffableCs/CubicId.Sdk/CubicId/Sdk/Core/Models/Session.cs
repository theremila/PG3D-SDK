namespace CubicId.Sdk.Core.Models;

public class Session
{
	[JsonProperty("user")]
	public UserData user; //Field offset: 0x10
	[JsonProperty("access_token")]
	public TokenData accessToken; //Field offset: 0x18
	[JsonProperty("refresh_token")]
	public TokenData refreshToken; //Field offset: 0x30

	public Session() { }

}
