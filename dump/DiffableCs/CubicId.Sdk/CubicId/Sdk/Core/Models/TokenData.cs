namespace CubicId.Sdk.Core.Models;

public struct TokenData
{
	[JsonProperty("token")]
	public string token; //Field offset: 0x0
	[JsonProperty("expires_in")]
	public int expiresIn; //Field offset: 0x8
	[JsonProperty("start_time")]
	internal DateTime tokenStartTime; //Field offset: 0x10

	internal bool IsExpired
	{
		internal get { } //Length: 117
	}

	internal bool get_IsExpired() { }

}
