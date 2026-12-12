namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 下与丝东丏丅七专且
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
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
	internal 万丕丁世专三七丑下 TransitionSettings; //Field offset: 0x40
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x48

	public 下与丝东丏丅七专且() { }

}
