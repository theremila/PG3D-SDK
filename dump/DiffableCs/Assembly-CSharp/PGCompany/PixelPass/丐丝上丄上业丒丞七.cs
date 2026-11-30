namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丐丝上丄上业丒丞七
{
	[JsonProperty("i")]
	internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
	[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Texture; //Field offset: 0x18
	[DefaultValue(null)]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Title; //Field offset: 0x20
	[DefaultValue(null)]
	[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Description; //Field offset: 0x28
	[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowProgress; //Field offset: 0x30
	[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal GameTaskActionSettings ActionSettings; //Field offset: 0x38
	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 业丌丛丑丆三丁丙一 TransitionSettings; //Field offset: 0x40
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x48

	public 丐丝上丄上业丒丞七() { }

}
