namespace CubicId.Sdk.API.Models;

internal class LoginRequest
{
	[JsonProperty("email")]
	public string email; //Field offset: 0x10
	[JsonProperty("otp")]
	public string otp; //Field offset: 0x18
	[JsonProperty("device_id")]
	public string deviceId; //Field offset: 0x20
	[JsonProperty("project_id")]
	public string projectName; //Field offset: 0x28
	[JsonProperty("player_id")]
	public string uid; //Field offset: 0x30
	[JsonProperty("session_key")]
	public string sessionKey; //Field offset: 0x38
	[JsonProperty("consents", NullValueHandling = NullValueHandling::Ignore (1))]
	public ConsentsPayload consents; //Field offset: 0x40
	[JsonProperty("text_version", NullValueHandling = NullValueHandling::Ignore (1))]
	public string textVersion; //Field offset: 0x48

	[JsonIgnore]
	public Nullable<Boolean> newsSubscription
	{
		 get { } //Length: 15
		 set { } //Length: 14
	}

	public LoginRequest() { }

	public Nullable<Boolean> get_newsSubscription() { }

	public void set_newsSubscription(Nullable<Boolean> value) { }

	internal void SetConsent(CubicIdConsentKind kind, Nullable<Boolean> enabled) { }

}
