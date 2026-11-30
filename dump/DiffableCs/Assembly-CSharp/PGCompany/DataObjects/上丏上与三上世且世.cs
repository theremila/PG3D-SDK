namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::GMHRecommendation (200), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 上丏上与三上世且世
{
	public sealed class 丁丕与丛丘万丙下业
	{
		[JsonProperty("nt")]
		internal 丟丁下上下丛丛丆丑 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Enable; //Field offset: 0x14
		[JsonProperty("mil", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 MinLevel; //Field offset: 0x18
		[JsonProperty("mal", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 MaxLevel; //Field offset: 0x20
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Cooldown; //Field offset: 0x28
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 MatchLose; //Field offset: 0x30
		[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丙丏丟丐丌一丑丏丞> RuleTypes; //Field offset: 0x38

		public 丁丕与丛丘万丙下业() { }

	}

	public sealed class 丂专丟丞业且丒丐丗
	{
		[JsonProperty("t")]
		internal 丅不丙丆东丟丐丞丞 Type; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int Priority; //Field offset: 0x14

		public 丂专丟丞业且丒丐丗() { }

	}

	public sealed class 丙丏丟丐丌一丑丏丞
	{
		[JsonProperty("t")]
		internal 丘一万丌丛三上丐东 Type; //Field offset: 0x10
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<OfferItemType> ItemTypes; //Field offset: 0x18

		public 丙丏丟丐丌一丑丏丞() { }

	}

	public sealed class 丝一专丅七丏丏丘七
	{
		[JsonProperty("pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval PlayerLevel; //Field offset: 0x10
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Group; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丘一万丌丛三上丐东 Type; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Priority; //Field offset: 0x24
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		[丘不丁丐丟一丑丐七(1)]
		internal 丁丕三丟业丟七专不 Weight; //Field offset: 0x2C
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七世万丘丑丛七丒丗 ItemType; //Field offset: 0x34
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

		public 丝一专丅七丏丏丘七() { }

	}

	[JsonProperty("rs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝一专丅七丏丏丘七> RuleSettings; //Field offset: 0x10
	[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂专丟丞业且丒丐丗> TipsRewardSettings; //Field offset: 0x18
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丁丕与丛丘万丙下业> TooltipRuleSettings; //Field offset: 0x20

	public 上丏上与三上世且世() { }

}
