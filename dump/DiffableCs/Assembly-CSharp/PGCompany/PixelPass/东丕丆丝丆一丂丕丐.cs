namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 东丕丆丝丆一丂丕丐
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<三丟不丙丗东丆丞丗> Types; //Field offset: 0x18
	[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 TaskId; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 NeededCount; //Field offset: 0x28
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x30

	public 东丕丆丝丆一丂丕丐() { }

}
