namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::OfferWallForB (186), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::OfferWall (185), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 一丌专上丗丂丆丝七
{
	public class 丌丆丏丆丙且丞丟一
	{
		[JsonProperty("s")]
		internal DateTime Start; //Field offset: 0x10
		[JsonProperty("e")]
		internal DateTime End; //Field offset: 0x18
		[JsonProperty("m")]
		internal 丑丑丗丂丝丗丕三专 Multiplayer; //Field offset: 0x20
		[JsonProperty("vt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丙与丞丛专丒上且丒> ViewTypes; //Field offset: 0x28

		public 丌丆丏丆丙且丞丟一() { }

	}

	public class 丏三丒丙东丆丄丌丐
	{
		[JsonProperty("t")]
		internal 丙与丞丛专丒上且丒 Type; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x20
		[JsonProperty("bc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BannerCooldown; //Field offset: 0x28

		public 丏三丒丙东丆丄丌丐() { }

	}

	public class 丙万上业丑不万丘丈
	{
		[JsonProperty("p")]
		internal 世不七不丌丏不丂丏 ProviderId; //Field offset: 0x10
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
		internal List<丌丆丏丆丙且丞丟一> Schedule; //Field offset: 0x40
		[JsonProperty("vs")]
		internal List<丏三丒丙东丆丄丌丐> ViewSettings; //Field offset: 0x48

		public 丙万上业丑不万丘丈() { }

	}

	[JsonProperty("ps")]
	internal List<丙万上业丑不万丘丈> PlacementSettings; //Field offset: 0x10

	public 一丌专上丗丂丆丝七() { }

}
