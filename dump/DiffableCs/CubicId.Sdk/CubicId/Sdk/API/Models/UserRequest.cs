namespace CubicId.Sdk.API.Models;

internal class UserRequest
{
	[JsonProperty("project_id")]
	public string projectName; //Field offset: 0x10

	public UserRequest() { }

}
