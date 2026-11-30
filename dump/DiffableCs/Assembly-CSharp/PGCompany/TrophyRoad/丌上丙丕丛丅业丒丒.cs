namespace PGCompany.TrophyRoad;

internal sealed class 丌上丙丕丛丅业丒丒
{
	[JsonProperty("trs")]
	internal List<丒丐丄三丘丅不三七> TutorRewards; //Field offset: 0x10
	[JsonProperty("prs")]
	internal List<丒丐丄三丘丅不三七> PatternRewards; //Field offset: 0x18
	[JsonProperty("irs")]
	internal Dictionary<Int32, Int32> IncreaseRewardsSettings; //Field offset: 0x20
	[JsonProperty("its")]
	internal List<丙上丑丑丑丌专专世> IncreaseTokensSettings; //Field offset: 0x28
	[JsonProperty("rrs")]
	internal List<七上丈下与不丆丅丒> ReplaceRewardSettings; //Field offset: 0x30

	public 丌上丙丕丛丅业丒丒() { }

}
