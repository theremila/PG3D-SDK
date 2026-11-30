namespace Progress;

internal class OffersProgressData
{
	[JsonProperty("o")]
	internal Dictionary<String, OfferProgress> Offers; //Field offset: 0x10
	[JsonProperty("ad")]
	internal AdaptiveProgress Adaptive; //Field offset: 0x18
	[JsonProperty("dt")]
	internal DailyTierProgress DailyTier; //Field offset: 0x20
	[JsonProperty("sp")]
	internal StarterPackProgress StarterPack; //Field offset: 0x28
	[JsonProperty("lb")]
	internal LobbyProgress Lobby; //Field offset: 0x30
	[JsonProperty("c")]
	internal CommonProgress Common; //Field offset: 0x38

	public OffersProgressData() { }

}
