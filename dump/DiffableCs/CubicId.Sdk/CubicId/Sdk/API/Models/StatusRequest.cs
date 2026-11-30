namespace CubicId.Sdk.API.Models;

internal class StatusRequest
{
	[JsonProperty("player_id")]
	public string uid; //Field offset: 0x10
	[JsonProperty("project_id")]
	public string projectName; //Field offset: 0x18
	[JsonProperty("session_key")]
	public string sessionKey; //Field offset: 0x20

	public StatusRequest() { }

}
