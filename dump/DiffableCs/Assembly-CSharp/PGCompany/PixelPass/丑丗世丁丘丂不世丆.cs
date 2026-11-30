namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丑丗世丁丘丂不世丆
{
	[JsonProperty("i")]
	internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
	[JsonProperty("sd")]
	internal 丁丕三丟业丟七专不 StartDay; //Field offset: 0x18
	[JsonProperty("ti")]
	internal 丁丕三丟业丟七专不 TaskId; //Field offset: 0x20
	[DefaultValue(丅三东且东且上丟上::Daily (1))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅三东且东且上丟上 Type; //Field offset: 0x28
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 NeededCount; //Field offset: 0x2C
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 IsFree; //Field offset: 0x34
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 Ads; //Field offset: 0x3C
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x48

	public 丑丗世丁丘丂不世丆() { }

}
