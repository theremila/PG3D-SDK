namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Aghanim (216), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丝丒业不丙一丈丈万
{
	public sealed class 且且丌丂丟万且东丌
	{
		[JsonProperty(PropertyName = "payment_number", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PaymentNumber; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_per_dollar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BonusPerDollar; //Field offset: 0x18
		[JsonProperty(PropertyName = "value_badge_percent", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int ValueBadgePercent; //Field offset: 0x28

		internal bool 丆万丘丗丐丑丕丏丅
		{
			internal get { } //Length: 67
		}

		public 且且丌丂丟万且东丌() { }

		internal bool 下丑上业丐丕丛丕丗() { }

		internal bool 业七万上业业三且丏(out int 丙丙万专专丄丄丁万) { }

	}

	public sealed class 丝下三上丙丌丆万丗
	{
		[DefaultValue(True)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> AvailableCountries; //Field offset: 0x18
		[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> UnavailableCountries; //Field offset: 0x20
		[DefaultValue(世专丟东丞下且不丈::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 世专丟东丞下且不丈 PlatformType; //Field offset: 0x28
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒三丝丆万与且丄且> Platforms; //Field offset: 0x30
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x38
		[JsonProperty(PropertyName = "u", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Uri; //Field offset: 0x40
		[DefaultValue("hub")]
		[JsonProperty(PropertyName = "ft", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Feature; //Field offset: 0x48
		[JsonProperty(PropertyName = "iab", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool UseInAppBrowser; //Field offset: 0x50

		public 丝下三上丙丌丆万丗() { }

	}

	public sealed class 丝丗丈丘三丈业世一
	{
		[JsonProperty(PropertyName = "bonus_item_id", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusItemId; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_icon_url", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusIconUrl; //Field offset: 0x18
		[JsonProperty(PropertyName = "bonus_tiers", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<且且丌丂丟万且东丌> BonusTiers; //Field offset: 0x20

		public 丝丗丈丘三丈业世一() { }

		internal bool 丂丌丆丛丌丈丈不东(out int 东三丑丗丟丟丑丘与) { }

		internal 且且丌丂丟万且东丌 东丑丁上丈上丄丗丈(int 丙丙万专专丄丄丁万) { }

	}

	internal const string 丆丗丛丝丑丕且一三; //Field offset: 0x0
	internal const string 与丘丙业丄丞丗世丘; //Field offset: 0x0
	internal const string 丄丞与丒业丅丐丏丝; //Field offset: 0x0
	[JsonProperty("rs")]
	internal List<丝下三上丙丌丆万丗> RuleSetting; //Field offset: 0x10
	[JsonProperty(PropertyName = "bonus", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝丗丈丘三丈业世一 BonusSetting; //Field offset: 0x18

	public 丝丒业不丙一丈丈万() { }

}
