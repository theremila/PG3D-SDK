namespace PGCompany.DataObjects;

internal sealed class 业下丆丙丛一丆丅专
{
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Section; //Field offset: 0x10
	[JsonProperty("tlk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TitleLocKey; //Field offset: 0x18
	[JsonProperty("sn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Season; //Field offset: 0x20
	[DefaultValue("layout")]
	[JsonProperty("vv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ViewVariant; //Field offset: 0x28
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> Providers; //Field offset: 0x30
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string NavigationTag; //Field offset: 0x38
	[JsonIgnore]
	private 下丏丘丌丑东丞丅东 上东丑丁与一丂丐丝; //Field offset: 0x40
	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> ShopsInConfig; //Field offset: 0x48
	[JsonIgnore]
	private List<String> 丗丁丏东专丟专丄丟; //Field offset: 0x50
	[JsonProperty("et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnableTimer; //Field offset: 0x58

	[JsonIgnore]
	internal List<String> 丈一丑丐丙万丈东三
	{
		internal get { } //Length: 237
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal 下丏丘丌丑东丞丅东 丌丈丞丝上东丟丁专
	{
		internal get { } //Length: 235
		internal set { } //Length: 13
	}

	public 业下丆丙丛一丆丅专() { }

	internal List<String> 丁丝世丌丘三丈丄丗() { }

	internal void 丅丄业丑专不丐专丟(List<String> 丞丟丙丅下万丒丙七) { }

	internal 下丏丘丌丑东丞丅东 专万世丆丟丆与下东() { }

	internal void 丙丌丞丁丞丅丘丑世(下丏丘丌丑东丞丅东 丞丟丙丅下万丒丙七) { }

}
