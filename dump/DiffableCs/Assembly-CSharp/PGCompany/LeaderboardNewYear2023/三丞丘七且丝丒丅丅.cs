namespace PGCompany.LeaderboardNewYear2023;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 三丞丘七且丝丒丅丅
{
	[JsonProperty("f")]
	internal 丁丕三丟业丟七专不 placeFrom; //Field offset: 0x10
	[JsonProperty("t")]
	internal 丁丕三丟业丟七专不 placeTo; //Field offset: 0x18
	[CanBeNull]
	[JsonProperty("i")]
	internal List<丂七丙丟丛东丄丑丑> itemParams; //Field offset: 0x20
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool allPlaces; //Field offset: 0x28
	[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool winnerTeam; //Field offset: 0x29

	public 三丞丘七且丝丒丅丅() { }

}
