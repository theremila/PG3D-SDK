namespace RecipeSystem;

internal sealed class 丒丗丐万业丏丆丛万
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
	[JsonProperty("ii", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> ItemInput; //Field offset: 0x18
	[JsonProperty("t")]
	internal 丑丑丗丂丝丗丕三专 Time; //Field offset: 0x20
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("ir")]
	internal 上丕丂业丈丐七丆上 ItemReward; //Field offset: 0x28

	public 丒丗丐万业丏丆丛万() { }

}
