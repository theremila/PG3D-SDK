namespace CubicId.Sdk.API.Models;

internal class AccountResponse
{
	[JsonProperty("id")]
	public int cubicId; //Field offset: 0x10
	[JsonProperty("links")]
	public Dictionary<String, String> links; //Field offset: 0x18

	public AccountResponse() { }

}
