namespace CubicId.Sdk.API.Models;

internal class NewsConsentRequest
{
	[JsonProperty("project_id")]
	public string projectName; //Field offset: 0x10
	[JsonProperty("consents")]
	public ConsentsPayload consents; //Field offset: 0x18
	[JsonProperty("text_version", NullValueHandling = NullValueHandling::Ignore (1))]
	public string textVersion; //Field offset: 0x20

	public NewsConsentRequest() { }

}
