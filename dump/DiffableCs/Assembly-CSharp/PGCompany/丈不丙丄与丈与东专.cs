namespace PGCompany;

[丑丗丐丈下丂丑丕与(ConfigId::PersonalOffers (267), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丈不丙丄与丈与东专
{
	public sealed class 万东七丘万三丑丂丐
	{
		[JsonProperty("i")]
		internal int Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "n", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x18
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x20
		[JsonProperty(PropertyName = "ca", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string ConditionAttr; //Field offset: 0x28

		public 万东七丘万三丑丂丐() { }

	}

	public sealed class 专丑上丑丒丛丙万万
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

		public 专丑上丑丒丛丙万万() { }

	}

	public sealed class 且丒丄丆下丑不专一
	{
		[JsonProperty("cd")]
		internal int Cooldown; //Field offset: 0x10
		[JsonProperty("cdb")]
		internal int CooldownOnBuy; //Field offset: 0x14
		[JsonProperty("ml")]
		internal int MinLevel; //Field offset: 0x18

		public 且丒丄丆下丑不专一() { }

	}

	internal const int 丘丙丝丑丞七丏丛业; //Field offset: 0x0
	internal const int 丕世与丙丘与丕丙丟; //Field offset: 0x0
	internal const int 下丁丄丑丈下丙丒世; //Field offset: 0x0
	internal const int 丏下丒且丟丂七世丟; //Field offset: 0x0
	internal static readonly Int32[] 业丛丕下丁丐上丐丑; //Field offset: 0x0
	[JsonProperty(PropertyName = "gr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<万东七丘万三丑丂丐> Groups; //Field offset: 0x10
	[JsonProperty(PropertyName = "of", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<专丑上丑丒丛丙万万> Offers; //Field offset: 0x18
	[JsonProperty(PropertyName = "st", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 且丒丄丆下丑不专一 Settings; //Field offset: 0x20

	private static 丈不丙丄与丈与东专() { }

	public 丈不丙丄与丈与东专() { }

}
