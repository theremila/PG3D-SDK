namespace PGCompany;

internal sealed class 丝丟丙丞上丌丄丈丕
{
	[JsonProperty(PropertyName = "i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PriceTier; //Field offset: 0x18
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty(PropertyName = "pi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丂七丙丟丛东丄丑丑 PriceItem; //Field offset: 0x20
	[JsonProperty(PropertyName = "st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime StartTime; //Field offset: 0x60
	[JsonProperty(PropertyName = "et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime EndTime; //Field offset: 0x68
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty(PropertyName = "lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 LifeTime; //Field offset: 0x70
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty(PropertyName = "cd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 Cooldown; //Field offset: 0x78
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty(PropertyName = "cdb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 CooldownOnBuy; //Field offset: 0x80
	[DefaultValue(1)]
	[JsonProperty(PropertyName = "go", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int GuiOrder; //Field offset: 0x88
	[JsonProperty(PropertyName = "bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 BuyLimit; //Field offset: 0x8C
	[JsonProperty(PropertyName = "gri", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 GroupIndex; //Field offset: 0x94
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 Priority; //Field offset: 0x9C
	[JsonProperty(PropertyName = "gui", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 GuiIndex; //Field offset: 0xA4
	[JsonProperty(PropertyName = "guid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 GuiIndexDouble; //Field offset: 0xAC
	[DefaultValue(上丏万丕丅丘丈七丞::All (1))]
	[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 上丏万丕丅丘丈七丞 PlatformType; //Field offset: 0xB4
	[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丟且丂三丘丑下丂> Platforms; //Field offset: 0xB8
	[DefaultValue(True)]
	[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnable; //Field offset: 0xC0
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0xC8
	[JsonProperty(PropertyName = "ar", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Dictionary<Int32, 丂七丙丟丛东丄丑丑> AlternateRewards; //Field offset: 0xD0
	[JsonProperty(PropertyName = "ma", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丘丕丌上东东丘下丆> ModifyAttributeDatas; //Field offset: 0xD8
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty(PropertyName = "lpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 LobbyPopupCooldown; //Field offset: 0xE0
	[JsonProperty(PropertyName = "igc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IgnoreGlobalAndGroupCooldown; //Field offset: 0xE8
	[JsonProperty(PropertyName = "pp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 PopupPriority; //Field offset: 0xEC
	[DefaultValue(世丁丘一业丒丆丄丐::Default (1))]
	[JsonProperty(PropertyName = "t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 世丁丘一业丒丆丄丐 Type; //Field offset: 0xF4
	[JsonProperty(PropertyName = "bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丁丕三丟业丟七专不> BindedOffers; //Field offset: 0xF8
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty(PropertyName = "prt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 OffsetPreviewTime; //Field offset: 0x100
	[JsonProperty(PropertyName = "sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 _showPreview; //Field offset: 0x108
	[DefaultValue(True)]
	[JsonProperty(PropertyName = "pos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool PopupOnStart; //Field offset: 0x110
	[DefaultValue(True)]
	[JsonProperty(PropertyName = "emb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool EnableMiniBanner; //Field offset: 0x111
	[JsonProperty(PropertyName = "omb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int OrderMiniBanner; //Field offset: 0x114
	[JsonProperty(PropertyName = "ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string AnalyticsPrefix; //Field offset: 0x118
	[DefaultValue(丌丙丁丕与丁一丅丈::MainStore (74))]
	[JsonProperty(PropertyName = "occ", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丌丙丁丕与丁一丅丈 ObtainCurrencyCause; //Field offset: 0x120
	[JsonProperty(PropertyName = "pts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丛丏丑丆丒丁丏丐丌> PlacesToShow; //Field offset: 0x128
	[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Expression; //Field offset: 0x130
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty(PropertyName = "tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 TimeRepeat; //Field offset: 0x138
	[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
	[JsonProperty(PropertyName = "sueb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 SecondsUntilEndToShowBanner; //Field offset: 0x140
	[JsonProperty(PropertyName = "ag", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool AsAGift; //Field offset: 0x148
	[JsonProperty(PropertyName = "aghn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool AsAGiftHideNick; //Field offset: 0x149
	[JsonProperty(PropertyName = "pso", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool PersonalOnly; //Field offset: 0x14A
	[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> AvailableCountries; //Field offset: 0x150
	[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> UnavailableCountries; //Field offset: 0x158
	[JsonProperty(PropertyName = "fdl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ForDeeplink; //Field offset: 0x160
	[JsonProperty(PropertyName = "soe", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowOnlyIfAvailableByExpression; //Field offset: 0x161
	[JsonProperty(PropertyName = "twid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int TemporaryWeaponId; //Field offset: 0x164
	[JsonProperty(PropertyName = "cbi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 ChainBalanceId; //Field offset: 0x168

	[JsonIgnore]
	internal bool 上与丈丄丟业丂丆一
	{
		internal get { } //Length: 88
	}

	public 丝丟丙丞上丌丄丈丕() { }

	internal bool 丐一不万丟业丑丙丂() { }

}
