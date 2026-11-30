namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 一东丌丟丐丒上丘世
{
	[JsonProperty("CC")]
	internal List<丁丕三丟业丟七专不> coinsCommon; //Field offset: 0x10
	[JsonProperty("RC")]
	internal List<丁丕三丟业丟七专不> coinsRare; //Field offset: 0x18
	[JsonProperty("EC")]
	internal List<丁丕三丟业丟七专不> coinsEpic; //Field offset: 0x20
	[JsonProperty("LC")]
	internal List<丁丕三丟业丟七专不> coinsLegendary; //Field offset: 0x28
	[JsonProperty("MC")]
	internal List<丁丕三丟业丟七专不> coinsMythic; //Field offset: 0x30
	[JsonProperty("CG")]
	internal List<丁丕三丟业丟七专不> gemsCommon; //Field offset: 0x38
	[JsonProperty("RG")]
	internal List<丁丕三丟业丟七专不> gemsRare; //Field offset: 0x40
	[JsonProperty("EG")]
	internal List<丁丕三丟业丟七专不> gemsEpic; //Field offset: 0x48
	[JsonProperty("LG")]
	internal List<丁丕三丟业丟七专不> gemsLegendary; //Field offset: 0x50
	[JsonProperty("MG")]
	internal List<丁丕三丟业丟七专不> gemsMythic; //Field offset: 0x58
	[JsonProperty("TE")]
	internal List<String> upgradeRarityToEpic; //Field offset: 0x60
	[JsonProperty("TL")]
	internal List<String> upgradeRarityToLegendary; //Field offset: 0x68
	[JsonProperty("TM")]
	internal List<String> upgradeRarityToMythic; //Field offset: 0x70

	public 一东丌丟丐丒上丘世() { }

}
