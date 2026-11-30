namespace CubicId.Sdk.Core.Models;

public struct SocialData
{
	[JsonProperty("icon_id")]
	public string iconIdentifier; //Field offset: 0x0
	[JsonProperty("name")]
	public string name; //Field offset: 0x8
	[JsonProperty("level")]
	public int level; //Field offset: 0x10

}
