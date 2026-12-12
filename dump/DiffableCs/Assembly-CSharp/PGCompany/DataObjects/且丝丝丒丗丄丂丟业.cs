namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::TaskHub (197), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::TaskHubB (213), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 且丝丝丒丗丄丂丟业
{
	public class 七丏丁丒丟丂丏丐七
	{
		[JsonProperty(PropertyName = "tr", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> FirstEnterRewards; //Field offset: 0x10
		[JsonProperty("xrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 X2RewardsCount; //Field offset: 0x18
		[JsonProperty("nv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool NewVersion; //Field offset: 0x20

		public 七丏丁丒丟丂丏丐七() { }

	}

	public class 丝三世世丛丈丕东丝
	{
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七世七上下万丛不不 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x14
		[DefaultValue(null)]
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("tk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TitleKey; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("mtk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TasksTitleKey; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("ipn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string InfoPrefabName; //Field offset: 0x38

		public 丝三世世丛丈丕东丝() { }

	}

	[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七丏丁丒丟丂丏丐七 CommonSetting; //Field offset: 0x10
	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝三世世丛丈丕东丝> TabSettings; //Field offset: 0x18

	public 且丝丝丒丗丄丂丟业() { }

}
