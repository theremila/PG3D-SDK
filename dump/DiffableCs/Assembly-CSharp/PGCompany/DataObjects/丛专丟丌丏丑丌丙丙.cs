namespace PGCompany.DataObjects;

internal class 丛专丟丌丏丑丌丙丙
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
	internal 丂七丙丟丛东丄丑丑 FItemParams; //Field offset: 0x28
	[JsonProperty("FItemPrice")]
	internal 七丈丂专丐丒丄专东 FItemPrice; //Field offset: 0x68
	[JsonProperty("FSaltedInt")]
	internal 丁丕三丟业丟七专不 FSaltedInt; //Field offset: 0x70
	[JsonProperty("FCompoundTag")]
	internal 且丏丕上丗丝下三丞 FCompoundTag; //Field offset: 0x78
	[JsonProperty("LInt")]
	internal List<Int32> LInt; //Field offset: 0x80
	[JsonProperty("LOfferItemType")]
	internal List<OfferItemType> LOfferItemType; //Field offset: 0x88
	[JsonProperty("LCompoundTag")]
	internal List<且丏丕上丗丝下三丞> LCompoundTag; //Field offset: 0x90
	[JsonProperty("LItemPrice")]
	internal List<七丈丂专丐丒丄专东> LItemPrice; //Field offset: 0x98
	[JsonProperty("LSaltedInt")]
	internal List<丁丕三丟业丟七专不> LSaltedInt; //Field offset: 0xA0
	[JsonProperty("DIntInt")]
	internal Dictionary<Int32, Int32> DIntInt; //Field offset: 0xA8
	[JsonProperty("DIntOfferItemType")]
	internal Dictionary<Int32, OfferItemType> DIntOfferItemType; //Field offset: 0xB0
	[JsonProperty("DOfferItemTypeItemPrice")]
	internal Dictionary<OfferItemType, 七丈丂专丐丒丄专东> DOfferItemTypeItemPrice; //Field offset: 0xB8
	[JsonProperty("DStringSaltedInt")]
	internal Dictionary<String, 丁丕三丟业丟七专不> DStringSaltedInt; //Field offset: 0xC0

	public 丛专丟丌丏丑丌丙丙() { }

}
