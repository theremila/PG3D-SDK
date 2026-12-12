namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丄下丌七丄丐不丘上
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
	[JsonProperty("sd")]
	internal 丑丑丗丂丝丗丕三专 StartDay; //Field offset: 0x18
	[JsonProperty("ti")]
	internal 丑丑丗丂丝丗丕三专 TaskId; //Field offset: 0x20
	[DefaultValue(三丟不丙丗东丆丞丗::Daily (1))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 三丟不丙丗东丆丞丗 Type; //Field offset: 0x28
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 NeededCount; //Field offset: 0x2C
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 IsFree; //Field offset: 0x34
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 Ads; //Field offset: 0x3C
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x48

	public 丄下丌七丄丐不丘上() { }

}
