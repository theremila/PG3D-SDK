namespace CubicId.Sdk.UI;

internal struct OtpWindowParams
{
	[JsonProperty("email")]
	public string email; //Field offset: 0x0
	[JsonProperty("news")]
	public bool news; //Field offset: 0x8
	[JsonProperty("partner_ads")]
	public bool partnerAds; //Field offset: 0x9
	[JsonProperty("subscribe_news")]
	public bool legacySubscribeNews; //Field offset: 0xA
	[JsonProperty("submit_type")]
	public OtpSubmitType submitType; //Field offset: 0xC
	[JsonProperty("otp_data")]
	public OtpCodeModel otpCodeModel; //Field offset: 0x10

	[JsonIgnore]
	internal ConsentState Consents
	{
		internal get { } //Length: 146
		internal set { } //Length: 155
	}

	internal ConsentState get_Consents() { }

	internal void set_Consents(ConsentState value) { }

}
