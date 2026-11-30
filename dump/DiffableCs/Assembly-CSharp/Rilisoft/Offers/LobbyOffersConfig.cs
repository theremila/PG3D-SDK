namespace Rilisoft.Offers;

internal class LobbyOffersConfig
{
	[JsonProperty("i_ver")]
	internal int Version; //Field offset: 0x10
	[JsonProperty("i_season")]
	internal int SeasonId; //Field offset: 0x14
	[JsonProperty("i_level")]
	internal int StartLevel; //Field offset: 0x18
	[JsonProperty("i_time_repeat")]
	internal int SeasonTimeRepeat; //Field offset: 0x1C
	[JsonProperty("d_start")]
	internal DateTime TimeStart; //Field offset: 0x20
	[JsonProperty("d_end")]
	internal DateTime TimeEnd; //Field offset: 0x28
	[JsonProperty("i_life_time")]
	internal int LifeTime; //Field offset: 0x30
	[JsonProperty("o")]
	internal List<LobbyOfferParameters> Offers; //Field offset: 0x38

	public LobbyOffersConfig() { }

}
