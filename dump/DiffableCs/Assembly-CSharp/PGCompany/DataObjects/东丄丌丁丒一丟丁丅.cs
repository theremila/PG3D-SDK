namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::TaskHubB (213), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::TaskHub (197), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 东丄丌丁丒一丟丁丅
{
	public class 下丁世世丘东丟业东
	{
		[JsonProperty(PropertyName = "tr", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> FirstEnterRewards; //Field offset: 0x10
		[JsonProperty("xrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 X2RewardsCount; //Field offset: 0x18
		[JsonProperty("nv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool NewVersion; //Field offset: 0x20

		public 下丁世世丘东丟业东() { }

	}

	public class 丞三一世丘与丛且一
	{
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丆三丟三丙下下且丟 Type; //Field offset: 0x10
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

		public 丞三一世丘与丛且一() { }

	}

	[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 下丁世世丘东丟业东 CommonSetting; //Field offset: 0x10
	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丞三一世丘与丛且一> TabSettings; //Field offset: 0x18

	public 东丄丌丁丒一丟丁丅() { }

}
