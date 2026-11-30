namespace Rilisoft.Offers;

internal class LobbyOfferParameters
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("nlk")]
	internal string NameLocKey; //Field offset: 0x18
	[JsonProperty("i")]
	internal List<String> ItemIds; //Field offset: 0x20
	[JsonProperty("c")]
	internal int CurrencyPercent; //Field offset: 0x28
	[JsonProperty("p")]
	internal int Price; //Field offset: 0x2C

	public LobbyOfferParameters() { }

}
