namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::OfferWall (185), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::OfferWallForB (186), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 一丑不丛且东丟丆七
{
	public class 丅一丑七丄丛丌下上
	{
		[JsonProperty("t")]
		internal 丏七专一下丗丟丝世 Type; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x20
		[JsonProperty("bc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BannerCooldown; //Field offset: 0x28

		public 丅一丑七丄丛丌下上() { }

	}

	public class 丐丏丕与丕丐不业丛
	{
		[JsonProperty("p")]
		internal 丅丕丑世且丌且万丘 ProviderId; //Field offset: 0x10
		[JsonProperty("pi")]
		internal string PlacementNameIos; //Field offset: 0x18
		[JsonProperty("pa")]
		internal string PlacementNameAndroid; //Field offset: 0x20
		[JsonProperty("i")]
		internal int ItemIndex; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ExpressionEnabled; //Field offset: 0x38
		[JsonProperty("sh")]
		internal List<丒丝七丞丟下丏丙丈> Schedule; //Field offset: 0x40
		[JsonProperty("vs")]
		internal List<丅一丑七丄丛丌下上> ViewSettings; //Field offset: 0x48

		public 丐丏丕与丕丐不业丛() { }

	}

	public class 丒丝七丞丟下丏丙丈
	{
		[JsonProperty("s")]
		internal DateTime Start; //Field offset: 0x10
		[JsonProperty("e")]
		internal DateTime End; //Field offset: 0x18
		[JsonProperty("m")]
		internal 丁丕三丟业丟七专不 Multiplayer; //Field offset: 0x20
		[JsonProperty("vt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丏七专一下丗丟丝世> ViewTypes; //Field offset: 0x28

		public 丒丝七丞丟下丏丙丈() { }

	}

	[JsonProperty("ps")]
	internal List<丐丏丕与丕丐不业丛> PlacementSettings; //Field offset: 0x10

	public 一丑不丛且东丟丆七() { }

}
