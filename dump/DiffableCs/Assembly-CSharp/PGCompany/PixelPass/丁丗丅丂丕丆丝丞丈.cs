namespace PGCompany.PixelPass;

internal sealed class 丁丗丅丂丕丆丝丞丈
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 SeasonId; //Field offset: 0x10
	[JsonProperty("sn")]
	internal string SeasonName; //Field offset: 0x18
	[JsonProperty("s")]
	internal DateTime StartDate; //Field offset: 0x20
	[JsonProperty("e")]
	internal DateTime EndDate; //Field offset: 0x28
	[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowPresentation; //Field offset: 0x30
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 VideoDailyCount; //Field offset: 0x34
	[JsonProperty(PropertyName = "etr", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> EliteTaskRewards; //Field offset: 0x40
	[JsonProperty(PropertyName = "etp", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> EliteTaskPreviewed; //Field offset: 0x48
	[JsonProperty(PropertyName = "tp", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> TaskPreviewed; //Field offset: 0x50
	[JsonProperty("etf", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 EliteTaskRewardsIsFree; //Field offset: 0x58
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("lp")]
	internal 上丕丂业丈丐七丆上 LevelPrice; //Field offset: 0x60
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("pp")]
	internal 上丕丂业丈丐七丆上 PremiumPrice; //Field offset: 0xA0
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("po")]
	internal 上丕丂业丈丐七丆上 PremiumPriceOld; //Field offset: 0xE0
	[JsonProperty("ps")]
	internal 丑丑丗丂丝丗丕三专 PremiumPriceSale; //Field offset: 0x120
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("ppb")]
	internal 上丕丂业丈丐七丆上 PremiumPackPrice; //Field offset: 0x128
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("ppo")]
	internal 上丕丂业丈丐七丆上 PremiumPackPriceOld; //Field offset: 0x168
	[JsonProperty("dpb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 PremiumPackPriceSale; //Field offset: 0x1A8
	[JsonProperty("pbl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 PremiumBuyLevels; //Field offset: 0x1B0
	[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
	[JsonProperty("sbpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 ShowBuyPremiumCooldown; //Field offset: 0x1B8
	[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
	[JsonProperty("hc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int HintCooldown; //Field offset: 0x1C0
	[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
	[JsonProperty("owc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int OfferWindowCooldown; //Field offset: 0x1C4
	[JsonProperty("bt")]
	internal string BannerType; //Field offset: 0x1C8
	[JsonProperty(PropertyName = "ppi", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> PremiumPackBonusItems; //Field offset: 0x1D0
	[JsonProperty("lpr")]
	internal List<业世丁专不丆丌丐一> LevelPriceRanges; //Field offset: 0x1D8
	[JsonProperty("bcp")]
	internal List<Int32> BonusChestPrices; //Field offset: 0x1E0
	[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
	[JsonProperty("lsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int LobbyShowBuyPremiumCooldown; //Field offset: 0x1E8
	[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
	[JsonProperty("twt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int TokenWarningTime; //Field offset: 0x1EC
	[JsonProperty("tc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TokenConversion; //Field offset: 0x1F0

	public 丁丗丅丂丕丆丝丞丈() { }

}
