namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 不丅东丝丄丕丛东不
{
	[JsonProperty("CC")]
	internal List<丑丑丗丂丝丗丕三专> coinsCommon; //Field offset: 0x10
	[JsonProperty("RC")]
	internal List<丑丑丗丂丝丗丕三专> coinsRare; //Field offset: 0x18
	[JsonProperty("EC")]
	internal List<丑丑丗丂丝丗丕三专> coinsEpic; //Field offset: 0x20
	[JsonProperty("LC")]
	internal List<丑丑丗丂丝丗丕三专> coinsLegendary; //Field offset: 0x28
	[JsonProperty("MC")]
	internal List<丑丑丗丂丝丗丕三专> coinsMythic; //Field offset: 0x30
	[JsonProperty("CG")]
	internal List<丑丑丗丂丝丗丕三专> gemsCommon; //Field offset: 0x38
	[JsonProperty("RG")]
	internal List<丑丑丗丂丝丗丕三专> gemsRare; //Field offset: 0x40
	[JsonProperty("EG")]
	internal List<丑丑丗丂丝丗丕三专> gemsEpic; //Field offset: 0x48
	[JsonProperty("LG")]
	internal List<丑丑丗丂丝丗丕三专> gemsLegendary; //Field offset: 0x50
	[JsonProperty("MG")]
	internal List<丑丑丗丂丝丗丕三专> gemsMythic; //Field offset: 0x58
	[JsonProperty("TE")]
	internal List<String> upgradeRarityToEpic; //Field offset: 0x60
	[JsonProperty("TL")]
	internal List<String> upgradeRarityToLegendary; //Field offset: 0x68
	[JsonProperty("TM")]
	internal List<String> upgradeRarityToMythic; //Field offset: 0x70

	public 不丅东丝丄丕丛东不() { }

}
