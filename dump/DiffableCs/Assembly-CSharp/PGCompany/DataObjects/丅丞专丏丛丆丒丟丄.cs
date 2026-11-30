namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::GemsHarvester (188), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丅丞专丏丛丆丒丟丄
{
	public sealed class 丁丌万且上丒丁专丝
	{
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Count; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Seconds; //Field offset: 0x20
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Defeat; //Field offset: 0x28
		[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Victory; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x38
		[DefaultValue(null)]
		[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string SimpleTexture; //Field offset: 0x40
		[DefaultValue(null)]
		[JsonProperty("ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Icon; //Field offset: 0x48

		public 丁丌万且上丒丁专丝() { }

	}

	public sealed class 下丁世世丘东丟业东
	{
		[JsonProperty("g")]
		internal List<业与东丞七丛万且丝> GameModes; //Field offset: 0x10

		public 下丁世世丘东丟业东() { }

	}

	[JsonProperty("id")]
	internal List<丁丌万且上丒丁专丝> ItemDatas; //Field offset: 0x10
	[JsonProperty("cs")]
	internal 下丁世世丘东丟业东 CommonSetting; //Field offset: 0x18

	public 丅丞专丏丛丆丒丟丄() { }

}
