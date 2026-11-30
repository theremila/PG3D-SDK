namespace CubicId.Sdk.API.Models;

internal class RefreshRequest
{
	[JsonProperty("refresh_token")]
	public string refreshToken; //Field offset: 0x10
	[JsonProperty("project_id")]
	public string projectName; //Field offset: 0x18
	[JsonProperty("device_id")]
	public string deviceId; //Field offset: 0x20

	public RefreshRequest() { }

}
