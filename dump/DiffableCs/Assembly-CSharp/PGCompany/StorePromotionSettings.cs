namespace PGCompany;

internal class StorePromotionSettings
{
	[JsonProperty("tlc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string TitleLocKey; //Field offset: 0x10
	[JsonProperty("dlc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string DescriptionLocKey; //Field offset: 0x18
	[JsonProperty("adlc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string AditionalDescriptionLocKey; //Field offset: 0x20
	[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string TexturePath; //Field offset: 0x28
	[JsonProperty("dht", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 且丆且丁上丗丗丅丟 DescriptionHandlerType; //Field offset: 0x30
	[JsonProperty("mpn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string MainPrefabName; //Field offset: 0x38
	[JsonProperty("ipn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string InfoPrefabName; //Field offset: 0x40
	[JsonProperty("bpn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string BannerPrefabName; //Field offset: 0x48
	[JsonProperty("epn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ExtendPrefabName; //Field offset: 0x50
	[JsonProperty("rpn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string RewardPrefabName; //Field offset: 0x58
	[JsonProperty("ps", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal StorePromotionPurchaseSettings PurchaseSettings; //Field offset: 0x60
	[JsonProperty("cst", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 三三七与世下丙丏世 CountStorageType; //Field offset: 0x68
	[JsonProperty("acc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丌丙丁丕与丁一丅丈 ObtainCurrencyCause; //Field offset: 0x6C
	[JsonProperty("scc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丐专一下丙丒丛且七 SpendCurrencyCause; //Field offset: 0x70
	[JsonProperty("ucc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 专业丒丛上且下丌一 UpdateCurrencyCause; //Field offset: 0x74
	[JsonProperty(PropertyName = "its", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> ItemsParams; //Field offset: 0x78
	[JsonIgnore]
	internal List<丁丁专丙丐东与丛丅> Rewards; //Field offset: 0x80
	[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丁丕三丟业丟七专不 StartTime; //Field offset: 0x88
	[JsonProperty("et", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丁丕三丟业丟七专不 EndTime; //Field offset: 0x90
	[JsonProperty("csi", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ComingSoonIcon; //Field offset: 0x98
	[JsonProperty("cp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal decimal ContentPrice; //Field offset: 0xA0
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 且丏丕上丗丝下三丞 Tag; //Field offset: 0xB0
	[JsonProperty("cpr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal IntInterval CollectProgress; //Field offset: 0xB8
	[JsonProperty("ipna", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string InfoPrefabNameAlternative; //Field offset: 0xC0
	[JsonProperty("iop", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丒下且丟丌丗业丙丅 ItemObtainPlace; //Field offset: 0xC8
	[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丁丕三丟业丟七专不 Level; //Field offset: 0xCC
	[JsonProperty("ir")]
	internal List<丁丁专丙丐东与丛丅> ItemRewards; //Field offset: 0xD8
	[JsonProperty("pt", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丁丕三丟业丟七专不 PresentationTime; //Field offset: 0xE0
	[JsonProperty("owc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 且三丐下业世丈丛丕 ObtainWeaponCause; //Field offset: 0xE8
	[JsonProperty("ms", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string GuiStyleMain; //Field offset: 0xF0
	[JsonProperty("bs", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string BackgroundTexture; //Field offset: 0xF8
	[JsonProperty("ifb", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string IconFullBanner; //Field offset: 0x100
	[JsonProperty("imbl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string IconMiniBannerLobby; //Field offset: 0x108
	[JsonProperty("ibc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string IconBankCell; //Field offset: 0x110
	[JsonProperty("tlk", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string TimerLocKey; //Field offset: 0x118
	[JsonProperty("bblk", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ButtonBuyLocKey; //Field offset: 0x120
	[JsonProperty("plk", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string PriceLocKey; //Field offset: 0x128
	[JsonProperty("slc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string SaleLocKey; //Field offset: 0x130
	[JsonProperty("oplk", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string OldPriceLocKey; //Field offset: 0x138
	[JsonProperty("ssv", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string SaleStringValue; //Field offset: 0x140
	[JsonProperty("oldp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丂七丙丟丛东丄丑丑 OldPrice; //Field offset: 0x148
	internal int OldCount; //Field offset: 0x188
	[JsonProperty("mbpn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string MiniBannerPrefabName; //Field offset: 0x190
	[JsonProperty("lba", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丞专万与丕丅与专且> Lockers; //Field offset: 0x198
	[JsonProperty("uec", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 万上丛丂与上丁世丂 UpdateExperienceCause; //Field offset: 0x1A0
	[JsonProperty("ios", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 万三上丌上丟丝三丄 ItemObtainSource; //Field offset: 0x1A8
	[JsonProperty("urp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丄丄三不上丘丁丙万 UniversalRewardParams; //Field offset: 0x1B0
	[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string AnalyticsPrefix; //Field offset: 0x1B8
	[JsonProperty("dllc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string DescriptionLongLocKey; //Field offset: 0x1C0
	[JsonProperty("twid", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int TemporaryWeaponId; //Field offset: 0x1C8
	[JsonProperty("p2k", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Pv2SourceKind; //Field offset: 0x1D0
	[JsonProperty("p2i", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Pv2SourceId; //Field offset: 0x1D8
	[JsonProperty("p2n", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal Nullable<Int32> Pv2SourceStep; //Field offset: 0x1E0

	public StorePromotionSettings() { }

}
