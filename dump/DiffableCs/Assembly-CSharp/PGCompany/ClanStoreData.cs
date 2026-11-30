namespace PGCompany;

internal class ClanStoreData
{
	[JsonProperty("krs")]
	internal List<String> KitRefreshSchedule; //Field offset: 0x10
	[JsonProperty(PropertyName = "krp", ItemConverterType = typeof(与丁丄丕丘上丁业丏))]
	internal List<丂七丙丟丛东丄丑丑> KitRefreshPrices; //Field offset: 0x18
	[JsonProperty("grs")]
	internal List<String> GiftRefreshSchedule; //Field offset: 0x20
	[JsonProperty(PropertyName = "grp", ItemConverterType = typeof(与丁丄丕丘上丁业丏))]
	internal List<丂七丙丟丛东丄丑丑> GiftRefreshPrices; //Field offset: 0x28
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("rch")]
	internal 丁丕三丟业丟七专不 RetentionChestRefreshInterval; //Field offset: 0x30
	[JsonProperty("ge")]
	internal bool CanGiveGadget; //Field offset: 0x38

	public ClanStoreData() { }

	internal 丏丕下不丗东七丝丒 丈不丐上一且丂丆丕(ClanStoreTab 丌丏不丛丗丕丆丁丁) { }

	internal List<丂七丙丟丛东丄丑丑> 三且丄世丛丌丅丅丙(ClanStoreTab 丌丏不丛丗丕丆丁丁) { }

	internal List<String> 世与丄丁丑不丗上丞(ClanStoreTab 丌丏不丛丗丕丆丁丁) { }

	internal 丏丕下不丗东七丝丒 东丞丞丗丒丞丆且与(ClanStoreTab 丌丏不丛丗丕丆丁丁) { }

}
