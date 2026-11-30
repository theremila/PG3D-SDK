namespace CubicId.Sdk.API.Models;

internal class OtpRequest
{
	[JsonProperty("email")]
	public string email; //Field offset: 0x10
	[JsonProperty("project_id")]
	public string projectName; //Field offset: 0x18
	[JsonProperty("locale")]
	public string locale; //Field offset: 0x20

	public OtpRequest() { }

}
