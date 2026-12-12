namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丑丙丙丆丆丘丄丐业
{
	[JsonProperty("l")]
	internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0x10
	[DefaultValue(丈丈业上丂丛丆丈丘::Regular (2))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丈丈业上丂丛丆丈丘 Type; //Field offset: 0x18
	[JsonProperty("p")]
	internal 丑丑丗丂丝丗丕三专 NumPage; //Field offset: 0x1C
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 Exp; //Field offset: 0x24
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x30
	[JsonProperty(PropertyName = "ar", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丕丂业丈丐七丆上> AlternativeRewards; //Field offset: 0x38
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 IsFree; //Field offset: 0x40
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsCool; //Field offset: 0x48
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsVeryCool; //Field offset: 0x49
	[JsonProperty("sb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丐下万丆七丕丑万丘 ShowOnBuyCard; //Field offset: 0x4C

	public 丑丙丙丆丆丘丄丐业() { }

}
