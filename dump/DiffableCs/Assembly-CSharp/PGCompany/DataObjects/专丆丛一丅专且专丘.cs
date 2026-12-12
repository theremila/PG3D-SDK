namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::GemsHarvester (188), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 专丆丛一丅专且专丘
{
	public sealed class 七丏丁丒丟丂丏丐七
	{
		[JsonProperty("g")]
		internal List<与丁东一丛丕不丄丞> GameModes; //Field offset: 0x10

		public 七丏丁丒丟丂丏丐七() { }

	}

	public sealed class 丒丌且丕万丑万丒丛
	{
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Count; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Seconds; //Field offset: 0x20
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Defeat; //Field offset: 0x28
		[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Victory; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x38
		[DefaultValue(null)]
		[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string SimpleTexture; //Field offset: 0x40
		[DefaultValue(null)]
		[JsonProperty("ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Icon; //Field offset: 0x48

		public 丒丌且丕万丑万丒丛() { }

	}

	[JsonProperty("id")]
	internal List<丒丌且丕万丑万丒丛> ItemDatas; //Field offset: 0x10
	[JsonProperty("cs")]
	internal 七丏丁丒丟丂丏丐七 CommonSetting; //Field offset: 0x18

	public 专丆丛一丅专且专丘() { }

}
