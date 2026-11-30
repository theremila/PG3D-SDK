namespace CubicId.Sdk.Core.Models;

public class UserData
{
	[JsonProperty("uid")]
	public int uid; //Field offset: 0x10
	[JsonProperty("email")]
	public string email; //Field offset: 0x18
	[JsonProperty("cubic_id")]
	public int cubicId; //Field offset: 0x20
	[JsonProperty("social_data")]
	public SocialData socialData; //Field offset: 0x28

	public UserData() { }

}
