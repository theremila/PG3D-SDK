namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::GMHRecommendation (200), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 业丈丟三丛丞丞三上
{
	public sealed class 丌丆丟且丄丂一丞丘
	{
		[JsonProperty("t")]
		internal 丞世丅丂丏业丙丏万 Type; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int Priority; //Field offset: 0x14

		public 丌丆丟且丄丂一丞丘() { }

	}

	public sealed class 丒上不丁丁七丌下丒
	{
		[JsonProperty("t")]
		internal 丒三业丙且丒丑丞丄 Type; //Field offset: 0x10
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<OfferItemType> ItemTypes; //Field offset: 0x18

		public 丒上不丁丁七丌下丒() { }

	}

	public sealed class 世业丌丅丐上丅且丌
	{
		[JsonProperty("nt")]
		internal 不丌万七丝丒丅东丟 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Enable; //Field offset: 0x14
		[JsonProperty("mil", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 MinLevel; //Field offset: 0x18
		[JsonProperty("mal", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 MaxLevel; //Field offset: 0x20
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Cooldown; //Field offset: 0x28
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 MatchLose; //Field offset: 0x30
		[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒上不丁丁七丌下丒> RuleTypes; //Field offset: 0x38

		public 世业丌丅丐上丅且丌() { }

	}

	public sealed class 丘上万丞丛丙下丑业
	{
		[JsonProperty("pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval PlayerLevel; //Field offset: 0x10
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Group; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丒三业丙且丒丑丞丄 Type; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Priority; //Field offset: 0x24
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		[一万丏丅专丂丕丘丏(1)]
		internal 丑丑丗丂丝丗丕三专 Weight; //Field offset: 0x2C
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 下东七丐丐丙丌丅丈 ItemType; //Field offset: 0x34
		[DefaultValue(null)]
		[JsonProperty("tg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ItemTag; //Field offset: 0x38
		[DefaultValue(CategoryNames::None (9990000))]
		[JsonProperty("ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal CategoryNames ItemCategory; //Field offset: 0x40
		[JsonProperty("cur", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool CanUpgradeRarity; //Field offset: 0x44
		[JsonProperty("cuml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool CanUpgradeManyLevels; //Field offset: 0x45

		public 丘上万丞丛丙下丑业() { }

	}

	[JsonProperty("rs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丘上万丞丛丙下丑业> RuleSettings; //Field offset: 0x10
	[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丌丆丟且丄丂一丞丘> TipsRewardSettings; //Field offset: 0x18
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<世业丌丅丐上丅且丌> TooltipRuleSettings; //Field offset: 0x20

	public 业丈丟三丛丞丞三上() { }

}
