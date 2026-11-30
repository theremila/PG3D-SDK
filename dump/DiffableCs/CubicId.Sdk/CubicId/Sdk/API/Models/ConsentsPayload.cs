namespace CubicId.Sdk.API.Models;

internal class ConsentsPayload
{
	[JsonProperty("news", NullValueHandling = NullValueHandling::Ignore (1))]
	public Nullable<Boolean> news; //Field offset: 0x10
	[JsonProperty("partner_ads", NullValueHandling = NullValueHandling::Ignore (1))]
	public Nullable<Boolean> partnerAds; //Field offset: 0x12

	internal bool NothingSpecified
	{
		internal get { } //Length: 64
	}

	public ConsentsPayload() { }

	internal static ConsentsPayload From(ConsentState state) { }

	internal bool get_NothingSpecified() { }

	internal void Set(CubicIdConsentKind kind, bool enabled) { }

}
