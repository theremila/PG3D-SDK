namespace CubicId.Sdk.API.Models;

internal class UserResponse
{
	public class Account
	{
		[JsonProperty("id")]
		public int cubicId; //Field offset: 0x10
		[JsonProperty("consent")]
		public bool consent; //Field offset: 0x14
		[JsonProperty("consents")]
		public Consents consents; //Field offset: 0x18
		[JsonProperty("email")]
		public string email; //Field offset: 0x20
		[JsonProperty("links")]
		public Dictionary<String, String> links; //Field offset: 0x28

		public Account() { }

		internal ConsentState ToConsentState() { }

	}

	public class Consent
	{
		[JsonProperty("enabled")]
		public bool enabled; //Field offset: 0x10
		[JsonProperty("text_version")]
		public string textVersion; //Field offset: 0x18
		[JsonProperty("updated_at")]
		public string updatedAt; //Field offset: 0x20

		public Consent() { }

	}

	public class Consents
	{
		[JsonProperty("news")]
		public Consent news; //Field offset: 0x10
		[JsonProperty("partner_ads")]
		public Consent partnerAds; //Field offset: 0x18

		public Consents() { }

	}

	[JsonProperty("status")]
	public bool status; //Field offset: 0x10
	[JsonProperty("account")]
	public Account account; //Field offset: 0x18

	public UserResponse() { }

}
