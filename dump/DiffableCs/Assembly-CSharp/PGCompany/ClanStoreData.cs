namespace PGCompany;

internal class ClanStoreData
{
	[JsonProperty("krs")]
	internal List<String> KitRefreshSchedule; //Field offset: 0x10
	[JsonProperty(PropertyName = "krp", ItemConverterType = typeof(丑丗与且丞丄丌业丞))]
	internal List<上丕丂业丈丐七丆上> KitRefreshPrices; //Field offset: 0x18
	[JsonProperty("grs")]
	internal List<String> GiftRefreshSchedule; //Field offset: 0x20
	[JsonProperty(PropertyName = "grp", ItemConverterType = typeof(丑丗与且丞丄丌业丞))]
	internal List<上丕丂业丈丐七丆上> GiftRefreshPrices; //Field offset: 0x28
	[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
	[JsonProperty("rch")]
	internal 丑丑丗丂丝丗丕三专 RetentionChestRefreshInterval; //Field offset: 0x30
	[JsonProperty("ge")]
	internal bool CanGiveGadget; //Field offset: 0x38

	public ClanStoreData() { }

	internal 东丞丞丁东丐一一丗 与与丘丞丅丝丑业与(ClanStoreTab 万万丁丝丄丕不且一) { }

	internal List<上丕丂业丈丐七丆上> 丐丛万世不世丝丙丏(ClanStoreTab 万万丁丝丄丕不且一) { }

	internal List<String> 且丟丆丛丛丏丞世丅(ClanStoreTab 万万丁丝丄丕不且一) { }

	internal 东丞丞丁东丐一一丗 丝且丈丛三丒东不丆(ClanStoreTab 万万丁丝丄丕不且一) { }

}
