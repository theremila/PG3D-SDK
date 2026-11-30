namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丐丂丏且丙下丙丆东
{
	[JsonProperty("l")]
	internal 丁丕三丟业丟七专不 Level; //Field offset: 0x10
	[DefaultValue(与一丏丘东专丕且丁::Regular (2))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 与一丏丘东专丕且丁 Type; //Field offset: 0x18
	[JsonProperty("p")]
	internal 丁丕三丟业丟七专不 NumPage; //Field offset: 0x1C
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 Exp; //Field offset: 0x24
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x30
	[JsonProperty(PropertyName = "ar", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂七丙丟丛东丄丑丑> AlternativeRewards; //Field offset: 0x38
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 IsFree; //Field offset: 0x40
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsCool; //Field offset: 0x48
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsVeryCool; //Field offset: 0x49
	[JsonProperty("sb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 且丘丞丕丟业一丆丛 ShowOnBuyCard; //Field offset: 0x4C

	public 丐丂丏且丙下丙丆东() { }

}
