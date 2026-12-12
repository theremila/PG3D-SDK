namespace PGCompany;

[一七七丙丕丘丏东下(ConfigId::PersonalOffers (267), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 专丙丈丐丒丟丑丂世
{
	public sealed class 丏丁丕丄丗与丈丐三
	{
		[JsonProperty("cd")]
		internal int Cooldown; //Field offset: 0x10
		[JsonProperty("cdb")]
		internal int CooldownOnBuy; //Field offset: 0x14
		[JsonProperty("ml")]
		internal int MinLevel; //Field offset: 0x18

		public 丏丁丕丄丗与丈丐三() { }

	}

	public sealed class 丑东丒业丟丈上丏丄
	{
		[JsonProperty("i")]
		internal int Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "n", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x18
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x20
		[JsonProperty(PropertyName = "ca", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string ConditionAttr; //Field offset: 0x28

		public 丑东丒业丟丈上丏丄() { }

	}

	public sealed class 丒丈万与不丝一丝上
	{
		[JsonProperty("g")]
		internal int Group; //Field offset: 0x10
		[JsonProperty("o")]
		internal int Order; //Field offset: 0x14
		[JsonProperty("p")]
		internal int GameOffer; //Field offset: 0x18
		[JsonProperty("lt")]
		internal int Lifetime; //Field offset: 0x1C
		[JsonProperty(PropertyName = "cd", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Cooldown; //Field offset: 0x20
		[JsonProperty(PropertyName = "cdb", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> CooldownOnBuy; //Field offset: 0x28

		public 丒丈万与不丝一丝上() { }

	}

	internal const int 丌丛丙下丙且丆丁丙; //Field offset: 0x0
	internal const int 丐上丑三丕丟丌丆丒; //Field offset: 0x0
	internal const int 丈不丑丏丞丑丗丒丕; //Field offset: 0x0
	internal const int 东三丌万丘与一丅丄; //Field offset: 0x0
	internal static readonly Int32[] 丛丁且丄丝与万且丞; //Field offset: 0x0
	[JsonProperty(PropertyName = "gr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<丑东丒业丟丈上丏丄> Groups; //Field offset: 0x10
	[JsonProperty(PropertyName = "of", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<丒丈万与不丝一丝上> Offers; //Field offset: 0x18
	[JsonProperty(PropertyName = "st", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 丏丁丕丄丗与丈丐三 Settings; //Field offset: 0x20

	private static 专丙丈丐丒丟丑丂世() { }

	public 专丙丈丐丒丟丑丂世() { }

}
