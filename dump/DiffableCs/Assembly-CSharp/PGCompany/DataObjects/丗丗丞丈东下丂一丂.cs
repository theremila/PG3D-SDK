namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Aghanim (216), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丗丗丞丈东下丂一丂
{
	public sealed class 丈丞下丆丘丈三且一
	{
		[JsonProperty(PropertyName = "bonus_item_id", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusItemId; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_icon_url", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusIconUrl; //Field offset: 0x18
		[JsonProperty(PropertyName = "bonus_tiers", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<下丅三丟上与丌丘丌> BonusTiers; //Field offset: 0x20

		public 丈丞下丆丘丈三且一() { }

		internal 下丅三丟上与丌丘丌 丘丄东丂丁丑丂且一(int 三丆丙七丂丒一且不) { }

		internal bool 丛且丐上丞与专丟一(out int 丏丛七专三丕丆世一) { }

	}

	public sealed class 下丅三丟上与丌丘丌
	{
		[JsonProperty(PropertyName = "payment_number", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PaymentNumber; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_per_dollar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BonusPerDollar; //Field offset: 0x18
		[JsonProperty(PropertyName = "value_badge_percent", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int ValueBadgePercent; //Field offset: 0x28

		internal bool 丄世与丏三丒世世丄
		{
			internal get { } //Length: 67
		}

		public 下丅三丟上与丌丘丌() { }

		internal bool 东丁且丞业三丌七丑(out int 三丆丙七丂丒一且不) { }

		internal bool 丞丛丗丝丆丄丄丛丞() { }

	}

	public sealed class 丏七不不丛与世与世
	{
		[DefaultValue(True)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> AvailableCountries; //Field offset: 0x18
		[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> UnavailableCountries; //Field offset: 0x20
		[DefaultValue(上丏万丕丅丘丈七丞::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丏万丕丅丘丈七丞 PlatformType; //Field offset: 0x28
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丟且丂三丘丑下丂> Platforms; //Field offset: 0x30
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x38
		[JsonProperty(PropertyName = "u", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Uri; //Field offset: 0x40
		[DefaultValue("hub")]
		[JsonProperty(PropertyName = "ft", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Feature; //Field offset: 0x48
		[JsonProperty(PropertyName = "iab", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool UseInAppBrowser; //Field offset: 0x50

		public 丏七不不丛与世与世() { }

	}

	internal const string 丑七丆且丘丈丟丂丏; //Field offset: 0x0
	internal const string 丁上丘丘丗丛丕丌丐; //Field offset: 0x0
	internal const string 丌上丄丁东专丒下丞; //Field offset: 0x0
	[JsonProperty("rs")]
	internal List<丏七不不丛与世与世> RuleSetting; //Field offset: 0x10
	[JsonProperty(PropertyName = "bonus", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丈丞下丆丘丈三且一 BonusSetting; //Field offset: 0x18

	public 丗丗丞丈东下丂一丂() { }

}
