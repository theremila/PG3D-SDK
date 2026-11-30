namespace RecipeSystem;

internal sealed class 丏丄丐丒下三丘上丘
{
	[JsonProperty("i")]
	internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
	[JsonProperty("ii", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> ItemInput; //Field offset: 0x18
	[JsonProperty("t")]
	internal 丁丕三丟业丟七专不 Time; //Field offset: 0x20
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty("ir")]
	internal 丂七丙丟丛东丄丑丑 ItemReward; //Field offset: 0x28

	public 丏丄丐丒下三丘上丘() { }

}
