namespace CubicId.Sdk.API.Models;

internal class Error
{
	[JsonProperty("code")]
	public string code; //Field offset: 0x10
	[JsonProperty("details")]
	public string details; //Field offset: 0x18

	public Error() { }

}
