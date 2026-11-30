namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::RatingConfig (43), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丐丐世与丅丝丂东丞
{
	[JsonProperty("s")]
	internal Dictionary<业与东丞七丛万且丝, List`1<List`1<丁丕三丟业丟七专不>>> ScoreResult; //Field offset: 0x10
	[JsonProperty("p")]
	internal List<Single> leavePenalty; //Field offset: 0x18
	[JsonProperty("fp")]
	internal List<Int32> leavePenaltyFixed; //Field offset: 0x20

	public 丐丐世与丅丝丂东丞() { }

	internal int 丁丐丐业丘专丁世丄(业与东丞七丛万且丝 与下丝专丒上丅业丙, RatingLeague 专丏不专丅世丙丂丘, int 三三三丛丒丂丙丟丒) { }

	internal int 丛丏丝万丂世丂丒下(业与东丞七丛万且丝 与下丝专丒上丅业丙, RatingLeague 专丏不专丅世丙丂丘) { }

}
