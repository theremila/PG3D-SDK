namespace PGCompany.PixelPass;

internal sealed class 丘万丈丂丂世丐上丛
{
	[JsonProperty("i")]
	internal 丁丕三丟业丟七专不 SeasonId; //Field offset: 0x10
	[JsonProperty("sn")]
	internal string SeasonName; //Field offset: 0x18
	[JsonProperty("s")]
	internal DateTime StartDate; //Field offset: 0x20
	[JsonProperty("e")]
	internal DateTime EndDate; //Field offset: 0x28
	[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowPresentation; //Field offset: 0x30
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 VideoDailyCount; //Field offset: 0x34
	[JsonProperty(PropertyName = "etr", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> EliteTaskRewards; //Field offset: 0x40
	[JsonProperty(PropertyName = "etp", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> EliteTaskPreviewed; //Field offset: 0x48
	[JsonProperty(PropertyName = "tp", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> TaskPreviewed; //Field offset: 0x50
	[JsonProperty("etf", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 EliteTaskRewardsIsFree; //Field offset: 0x58
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty("lp")]
	internal 丂七丙丟丛东丄丑丑 LevelPrice; //Field offset: 0x60
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty("pp")]
	internal 丂七丙丟丛东丄丑丑 PremiumPrice; //Field offset: 0xA0
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty("po")]
	internal 丂七丙丟丛东丄丑丑 PremiumPriceOld; //Field offset: 0xE0
	[JsonProperty("ps")]
	internal 丁丕三丟业丟七专不 PremiumPriceSale; //Field offset: 0x120
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty("ppb")]
	internal 丂七丙丟丛东丄丑丑 PremiumPackPrice; //Field offset: 0x128
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty("ppo")]
	internal 丂七丙丟丛东丄丑丑 PremiumPackPriceOld; //Field offset: 0x168
	[JsonProperty("dpb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 PremiumPackPriceSale; //Field offset: 0x1A8
	[JsonProperty("pbl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 PremiumBuyLevels; //Field offset: 0x1B0
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty("sbpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 ShowBuyPremiumCooldown; //Field offset: 0x1B8
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty("hc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int HintCooldown; //Field offset: 0x1C0
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty("owc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int OfferWindowCooldown; //Field offset: 0x1C4
	[JsonProperty("bt")]
	internal string BannerType; //Field offset: 0x1C8
	[JsonProperty(PropertyName = "ppi", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> PremiumPackBonusItems; //Field offset: 0x1D0
	[JsonProperty("lpr")]
	internal List<七丒上与丕丈丈丁丗> LevelPriceRanges; //Field offset: 0x1D8
	[JsonProperty("bcp")]
	internal List<Int32> BonusChestPrices; //Field offset: 0x1E0
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty("lsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int LobbyShowBuyPremiumCooldown; //Field offset: 0x1E8
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty("twt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int TokenWarningTime; //Field offset: 0x1EC
	[JsonProperty("tc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TokenConversion; //Field offset: 0x1F0

	public 丘万丈丂丂世丐上丛() { }

}
