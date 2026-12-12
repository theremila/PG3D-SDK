namespace PGCompany.DataObjects;

internal class 与丂丗丈丗丈丅丈丝
{
	[JsonProperty("FString")]
	internal string FString; //Field offset: 0x10
	[JsonProperty("FInt")]
	internal int FInt; //Field offset: 0x18
	[JsonProperty("FFloat")]
	internal float FFloat; //Field offset: 0x1C
	[JsonProperty("FOfferItemType")]
	internal OfferItemType FOfferItemType; //Field offset: 0x20
	[JsonProperty("FItemParams")]
	internal 上丕丂业丈丐七丆上 FItemParams; //Field offset: 0x28
	[JsonProperty("FItemPrice")]
	internal 丘丒七万丁丅下且丆 FItemPrice; //Field offset: 0x68
	[JsonProperty("FSaltedInt")]
	internal 丑丑丗丂丝丗丕三专 FSaltedInt; //Field offset: 0x70
	[JsonProperty("FCompoundTag")]
	internal 下丏丘丌丑东丞丅东 FCompoundTag; //Field offset: 0x78
	[JsonProperty("LInt")]
	internal List<Int32> LInt; //Field offset: 0x80
	[JsonProperty("LOfferItemType")]
	internal List<OfferItemType> LOfferItemType; //Field offset: 0x88
	[JsonProperty("LCompoundTag")]
	internal List<下丏丘丌丑东丞丅东> LCompoundTag; //Field offset: 0x90
	[JsonProperty("LItemPrice")]
	internal List<丘丒七万丁丅下且丆> LItemPrice; //Field offset: 0x98
	[JsonProperty("LSaltedInt")]
	internal List<丑丑丗丂丝丗丕三专> LSaltedInt; //Field offset: 0xA0
	[JsonProperty("DIntInt")]
	internal Dictionary<Int32, Int32> DIntInt; //Field offset: 0xA8
	[JsonProperty("DIntOfferItemType")]
	internal Dictionary<Int32, OfferItemType> DIntOfferItemType; //Field offset: 0xB0
	[JsonProperty("DOfferItemTypeItemPrice")]
	internal Dictionary<OfferItemType, 丘丒七万丁丅下且丆> DOfferItemTypeItemPrice; //Field offset: 0xB8
	[JsonProperty("DStringSaltedInt")]
	internal Dictionary<String, 丑丑丗丂丝丗丕三专> DStringSaltedInt; //Field offset: 0xC0

	public 与丂丗丈丗丈丅丈丝() { }

}
