namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 专上丆丌上上丆丕万
{
	[JsonProperty("i")]
	internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅三东且东且上丟上> Types; //Field offset: 0x18
	[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 TaskId; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 NeededCount; //Field offset: 0x28
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x30

	public 专上丆丌上上丆丕万() { }

}
