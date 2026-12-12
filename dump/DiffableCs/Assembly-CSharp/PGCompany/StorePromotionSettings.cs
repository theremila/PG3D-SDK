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
	internal 丗丄一丝七丗丌丐下 DescriptionHandlerType; //Field offset: 0x30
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
	internal 一丅丄上丌三三世丗 CountStorageType; //Field offset: 0x68
	[JsonProperty("acc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 与丅七丝丑一一万丄 ObtainCurrencyCause; //Field offset: 0x6C
	[JsonProperty("scc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丈东丏一下丟丛丏业 SpendCurrencyCause; //Field offset: 0x70
	[JsonProperty("ucc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 世丌一丗丑丘丏上丁 UpdateCurrencyCause; //Field offset: 0x74
	[JsonProperty(PropertyName = "its", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> ItemsParams; //Field offset: 0x78
	[JsonIgnore]
	internal List<不丟丄三丞丑丛丏丘> Rewards; //Field offset: 0x80
	[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 StartTime; //Field offset: 0x88
	[JsonProperty("et", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 EndTime; //Field offset: 0x90
	[JsonProperty("csi", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ComingSoonIcon; //Field offset: 0x98
	[JsonProperty("cp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal decimal ContentPrice; //Field offset: 0xA0
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 下丏丘丌丑东丞丅东 Tag; //Field offset: 0xB0
	[JsonProperty("cpr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal IntInterval CollectProgress; //Field offset: 0xB8
	[JsonProperty("ipna", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string InfoPrefabNameAlternative; //Field offset: 0xC0
	[JsonProperty("iop", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丛与丆丂世丞上丕万 ItemObtainPlace; //Field offset: 0xC8
	[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0xCC
	[JsonProperty("ir")]
	internal List<不丟丄三丞丑丛丏丘> ItemRewards; //Field offset: 0xD8
	[JsonProperty("pt", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 PresentationTime; //Field offset: 0xE0
	[JsonProperty("owc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丏丁丅丝东专丗丕丗 ObtainWeaponCause; //Field offset: 0xE8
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
	internal 上丕丂业丈丐七丆上 OldPrice; //Field offset: 0x148
	internal int OldCount; //Field offset: 0x188
	[JsonProperty("mbpn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string MiniBannerPrefabName; //Field offset: 0x190
	[JsonProperty("lba", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丞与丛丅专丞世丘世> Lockers; //Field offset: 0x198
	[JsonProperty("uec", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丁世丒七丐三丅业丏 UpdateExperienceCause; //Field offset: 0x1A0
	[JsonProperty("ios", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丄丄丈下丈丄丆三 ItemObtainSource; //Field offset: 0x1A8
	[JsonProperty("urp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 与丛丘丝世三与世不 UniversalRewardParams; //Field offset: 0x1B0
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
