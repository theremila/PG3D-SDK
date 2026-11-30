namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::TemplateEventsForB (219), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::TemplateEvents (180), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丁丏三丙世丙丆丑丟
{
	public sealed class 一七丕专七万丗丏东
	{
		[JsonProperty("ei")]
		internal 丁丕三丟业丟七专不 EventId; //Field offset: 0x10
		[JsonProperty("ci")]
		internal 丁丕三丟业丟七专不 CurrencyId; //Field offset: 0x18

		public 一七丕专七万丗丏东() { }

	}

	public sealed class 丁丕上七丕丙丕丆丅
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 TaskId; //Field offset: 0x18
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 NeededCount; //Field offset: 0x20
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 TaskPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x68
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Group; //Field offset: 0x70
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Priority; //Field offset: 0x78
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("cd")]
		internal 丁丕三丟业丟七专不 CoolDown; //Field offset: 0x80
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x88
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x90

		public 丁丕上七丕丙丕丆丅() { }

	}

	public class 丂丈丌一丌丑万世丂
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("t")]
		internal 丏丂丌丌丞七丈丆丄 Type; //Field offset: 0x18
		[JsonProperty("so", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 StartOffset; //Field offset: 0x1C
		[JsonProperty("iso", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IgnoreStartOffsetByPremium; //Field offset: 0x24
		[JsonProperty("cu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromUSD; //Field offset: 0x28
		[JsonProperty("cg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromGems; //Field offset: 0x38
		[JsonProperty("cc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromCoins; //Field offset: 0x48
		[JsonProperty("cpp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromPixelPassCurrency; //Field offset: 0x58
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("ixp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 ItemForXP; //Field offset: 0x68
		[JsonProperty("apn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointName; //Field offset: 0xA8
		[JsonProperty("apna", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForAnalytic; //Field offset: 0xB0
		[JsonProperty("apnc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForCell; //Field offset: 0xB8
		[JsonProperty("pm1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 PriceMultiplier1; //Field offset: 0xC0
		[JsonProperty("pm2", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 PriceMultiplier2; //Field offset: 0xD4
		[JsonProperty("scs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowCurrencyInStore; //Field offset: 0xE8
		[JsonConverter(typeof(丒丒丙丘七不东丞丏), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ocp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 OpenCellPrice; //Field offset: 0xF0
		[JsonConverter(typeof(丒丒丙丘七不东丞丏), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("gp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 GemsOpenCellPrice; //Field offset: 0x130
		[JsonProperty("tgm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业与东丞七丛万且丝 ToGameMode; //Field offset: 0x170
		[JsonProperty("c")]
		internal List<丙丐丘丂不丁三且不> Cells; //Field offset: 0x178
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> MainRewards; //Field offset: 0x180
		[JsonProperty(PropertyName = "mra", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> MainRewardsAlternative; //Field offset: 0x188
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x190
		[JsonProperty("mrbu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsMainRewardBuyUnlimited; //Field offset: 0x191
		[JsonProperty(PropertyName = "isp", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> ItemsShowInPreview; //Field offset: 0x198
		[JsonProperty("hwp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅一丟丐且丌丒丛丏 HowItWorkPlace; //Field offset: 0x1A0
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("ie", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 ItemExp; //Field offset: 0x1A8
		[JsonProperty("bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Boost; //Field offset: 0x1E8
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("ctx")]
		internal 丂七丙丟丛东丄丑丑 CurrencyToXP; //Field offset: 0x1F0
		[JsonProperty("lp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<东丟丘且下丘一与万> LockParams; //Field offset: 0x230
		[JsonProperty("en", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Endless; //Field offset: 0x238
		[JsonProperty("in", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> IgnoredNotifications; //Field offset: 0x240
		[JsonProperty("spt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三下丁七丝丏七不下 SpinType; //Field offset: 0x248
		[JsonProperty(PropertyName = "bgs", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> GoldenSquareReward; //Field offset: 0x250
		[JsonProperty(PropertyName = "bgsa", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> GoldenSquareRewardAlternative; //Field offset: 0x258
		[JsonProperty("bwon", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Decimal> BingoOnBoardWeight; //Field offset: 0x260
		[JsonProperty("bwoff", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Decimal> BingoOffBoardWeight; //Field offset: 0x268
		[JsonProperty("bwmin", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BingoMinWeight; //Field offset: 0x270
		[JsonProperty("trm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丈与丑丁丘丞且丈不 TailRepeatMode; //Field offset: 0x280
		[JsonProperty("tol", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 TailOpenLimit; //Field offset: 0x284
		[JsonProperty("tcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 TailCompletionCellId; //Field offset: 0x28C
		[JsonProperty("trpm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 TailRepeatPriceMultiplier; //Field offset: 0x294
		[JsonProperty("wpt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅且丕丘丑丛丐丆上 WheelPriceType; //Field offset: 0x2A8
		[JsonProperty("wsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 WheelSpinCount; //Field offset: 0x2AC
		[JsonProperty("wbn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 WheelBattlesPerSpin; //Field offset: 0x2B4
		[JsonProperty("wbb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool WheelBattlesBeforeCount; //Field offset: 0x2BC
		[JsonProperty("wip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelInAppProduct; //Field offset: 0x2C0
		[JsonProperty("wnx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 WheelNext; //Field offset: 0x2C8
		[JsonProperty("wvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三不丙丛丁专丝丞专 WheelVisual; //Field offset: 0x2D0
		[JsonProperty("wdk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelDescriptionKey; //Field offset: 0x2D8

		public 丂丈丌一丌丑万世丂() { }

		public bool 丌专万丑丒丂丛与与() { }

	}

	public sealed class 七不丛七丗丐丅丝业
	{
		internal readonly List<丂七丙丟丛东丄丑丑> 丏丌丛下丌丟丑丟丂; //Field offset: 0x10
		internal readonly List<String> 丌丅丟丗丏世上丁丅; //Field offset: 0x18

		public 七不丛七丗丐丅丝业() { }

		internal static 七不丛七丗丐丅丝业 三业丕下丞丕业业丁(string 丛丁且不丏丑七丛丁) { }

	}

	public sealed class 丄丁丅七丏万世丑丏
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("w")]
		internal 丁丕三丟业丟七专不 Weapon; //Field offset: 0x18
		[JsonProperty("sw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 StartWeight; //Field offset: 0x20
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 Growth; //Field offset: 0x34
		[JsonProperty("op", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string OfferPrice; //Field offset: 0x48

		public 丄丁丅七丏万世丑丏() { }

	}

	public class 丄丏丁业万业丕丅下
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x18
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x20
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowProgress; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业丌丛丑丆三丁丙一 TransitionSettings; //Field offset: 0x38

		public 丄丏丁业万业丕丅下() { }

	}

	public sealed class 丄丘丏专与丑丂万丒
	{
		[JsonProperty("o")]
		internal 丁丕三丟业丟七专不 Order; //Field offset: 0x10
		[JsonProperty("t")]
		internal string WeaponType; //Field offset: 0x18
		[JsonProperty("sc")]
		internal 丁丕三丟业丟七专不 ShowCount; //Field offset: 0x20
		[JsonProperty("ps")]
		internal string PoolSheet; //Field offset: 0x28

		public 丄丘丏专与丑丂万丒() { }

	}

	public sealed class 上丆丗丄且业丐专丌
	{
		[JsonProperty("s")]
		internal 丝与丑丞东七丆东且 Settings; //Field offset: 0x10
		[JsonProperty("wt")]
		internal List<丄丘丏专与丑丂万丒> WeaponTypes; //Field offset: 0x18
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<东三丅丁上丅丅丌丕> Pools; //Field offset: 0x20
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏专上丒丄丑丞丐上 Loadout; //Field offset: 0x28

		public 上丆丗丄且业丐专丌() { }

	}

	public sealed class 丏专上丒丄丑丞丐上
	{
		[JsonProperty("wl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WeaponLevel; //Field offset: 0x10
		[JsonProperty("wr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WeaponRarity; //Field offset: 0x18
		[JsonProperty("ms", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleSlots; //Field offset: 0x20
		[JsonProperty("mr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleRarity; //Field offset: 0x28
		[JsonProperty("mul", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleUpLevel; //Field offset: 0x30
		[JsonProperty("mt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleTypes; //Field offset: 0x38

		public 丏专上丒丄丑丞丐上() { }

	}

	public class 丑丈万丆丙丝丞上上
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x18
		[JsonProperty("as")]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x20
		[JsonProperty("rt")]
		internal 下丒丕丝东与丏丕丄 RewardAlgorithmType; //Field offset: 0x28
		[JsonProperty("xp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丕三丟业丟七专不> XPTaskComplete; //Field offset: 0x30
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丕三丟业丟七专不> ProxyTaskComplete; //Field offset: 0x38

		public 丑丈万丆丙丝丞上上() { }

	}

	public sealed class 丑丕丁专上世三丒丘
	{
		internal readonly List<String> 丌丅丟丗丏世上丁丅; //Field offset: 0x10
		internal 丙与专与丕丄丐与丗 一丄一丕丏丙且七丝; //Field offset: 0x18
		internal int 丕世与丁丕不三丗专; //Field offset: 0x1C

		public 丑丕丁专上世三丒丘() { }

		internal static 丑丕丁专上世三丒丘 三业丕下丞丕业业丁(string 丛丁且不丏丑七丛丁) { }

		private void 上丂东世丛丆丅下业(string 丛丁且不丏丑七丛丁) { }

		private void 丞丑丐丗丈丘丑丄丛(string 丛丁且不丏丑七丛丁) { }

	}

	public class 丒丝七丞丟下丏丙丈
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 EventId; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20

		public 丒丝七丞丟下丏丙丈() { }

	}

	public class 专三上丄丌一丗丕丆
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 EventId; //Field offset: 0x10
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁七业丂七丅丐丏丅 Type; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x20
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 LevelOpen; //Field offset: 0x28
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 BannerLevelOpen; //Field offset: 0x30
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丕三丟业丟七专不> MechanicIds; //Field offset: 0x38
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("isd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 InfoStageDuration; //Field offset: 0x40
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("acsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ActiveStageDuration; //Field offset: 0x48
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("adsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 AddedStageDuration; //Field offset: 0x50
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 TimeUntilEndActiveStageForPopUp; //Field offset: 0x58
		[JsonProperty("mpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string MainPrefabName; //Field offset: 0x60
		[JsonProperty("npn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string NotificationPrefabName; //Field offset: 0x68
		[JsonProperty("ipn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string InfoPrefabName; //Field offset: 0x70
		[JsonProperty("lbpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyButtonPrefabName; //Field offset: 0x78
		[JsonProperty("lvpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewPrefabName; //Field offset: 0x80
		[JsonProperty("lvpn1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewAdditional1PrefabName; //Field offset: 0x88
		[JsonProperty("lvpn2", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewAdditional2PrefabName; //Field offset: 0x90
		[JsonProperty("rtm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ReRollTasksCount; //Field offset: 0x98
		[JsonProperty("p")]
		internal List<丂丈丌一丌丑万世丂> Progresses; //Field offset: 0xA0
		[JsonProperty("ta", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丛丌世丛七万下丏丙> TaskAlgorithmSettings; //Field offset: 0xA8
		[JsonProperty("ms", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丗不丒丐丙一丆丗一> MechanicsSchedule; //Field offset: 0xB0
		[JsonProperty("nbe", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丄丂丐丒丟丆丐丈丘> NotificationBannerEnabled; //Field offset: 0xB8
		[JsonProperty("tfs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HasTransitionFormStore; //Field offset: 0xC0
		[JsonProperty("tu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TimeUpdate; //Field offset: 0xC8
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("ttco", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 TimeToCheckOutEvent; //Field offset: 0xD0
		[JsonProperty("ckc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int СongratulationKeysCount; //Field offset: 0xD8
		[JsonProperty("cmes", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒与丞丏不丘丗三上> CanMoveToEventStages; //Field offset: 0xE0
		[JsonProperty("slbs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒与丞丏不丘丗三上> ShowLobbyButtonStages; //Field offset: 0xE8
		[JsonProperty("slvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒与丞丏不丘丗三上> ShowLobbyViewStages; //Field offset: 0xF0
		[JsonProperty("ecs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒与丞丏不丘丗三上> EnableCashbackStages; //Field offset: 0xF8
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("ppop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 PremiumPackOnePrice; //Field offset: 0x100
		[JsonProperty(PropertyName = "ppob", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> PremiumPackOneBonus; //Field offset: 0x140
		[JsonProperty("ppos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackOneSale; //Field offset: 0x148
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("pptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 PremiumPackTwoPrice; //Field offset: 0x150
		[JsonProperty(PropertyName = "pptb", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> PremiumPackTwoBonus; //Field offset: 0x190
		[JsonProperty("ppts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackTwoSale; //Field offset: 0x198
		[JsonProperty("ppv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业丄世一丗一业丕丕 PremiumPassView; //Field offset: 0x19C
		[JsonProperty(PropertyName = "ppr", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> PremiumPassRewards; //Field offset: 0x1A0
		[JsonProperty(PropertyName = "ppbr", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> PremiumPassBasicBuyRewards; //Field offset: 0x1A8
		[JsonProperty(PropertyName = "ppar", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> PremiumPassAdvancedBuyRewards; //Field offset: 0x1B0
		[JsonProperty("plml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumLimitMultiplier; //Field offset: 0x1B8
		[JsonProperty("prml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumRewardMultiplier; //Field offset: 0x1BC
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("bnst", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferNotificationStart; //Field offset: 0x1C0
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("bnet", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferNotificationEnd; //Field offset: 0x1C8
		[JsonProperty("onpi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferNotificationProgressId; //Field offset: 0x1D0
		[JsonProperty("onpcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferNotificationPurchasedCellsCount; //Field offset: 0x1D8
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("bpop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 BoosterPackOnePrice; //Field offset: 0x1E0
		[JsonProperty(PropertyName = "bpob", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> BoosterPackOneBonus; //Field offset: 0x220
		[JsonProperty("bpos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackOneSale; //Field offset: 0x228
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("bptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 BoosterPackTwoPrice; //Field offset: 0x230
		[JsonProperty(PropertyName = "bptb", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> BoosterPackTwoBonus; //Field offset: 0x270
		[JsonProperty("bpts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackTwoSale; //Field offset: 0x278
		[JsonProperty("bml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterMultiplier; //Field offset: 0x27C
		[JsonProperty("agra")]
		internal bool AutoGiveRewardInAddedStage; //Field offset: 0x280
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> MainRewards; //Field offset: 0x288
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x290
		[JsonProperty("sis", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丟丕上丕丙丛丒万丞> ShopItems; //Field offset: 0x298
		[JsonProperty(PropertyName = "ippr", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> InfoPopupPreviewRewards; //Field offset: 0x2A0
		[JsonProperty("ppd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupData; //Field offset: 0x2A8
		[JsonProperty("ppg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupGift; //Field offset: 0x2B0
		[JsonProperty("lmaaec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool LeaveMechanicsActiveAfterEventCompletion; //Field offset: 0x2B8
		[JsonProperty("lmp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool DisableMechanicsByProgress; //Field offset: 0x2B9
		[JsonProperty("cpdm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 CompletedProgressToDisableMechanics; //Field offset: 0x2BC
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("btc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 TicketCurrency; //Field offset: 0x2C8
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("bsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 SelectorCurrency; //Field offset: 0x308
		[JsonProperty("bcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 CounterCurrency; //Field offset: 0x348
		[JsonProperty("bshc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ShopCurrency; //Field offset: 0x350
		[JsonProperty("lec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 LinkedEventCurrency; //Field offset: 0x358
		[JsonProperty("lei", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 LinkedEventId; //Field offset: 0x360
		[JsonProperty("csrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<一七丕专七万丗丏东> CurrencySources; //Field offset: 0x368
		[JsonProperty("cmod", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> ColumnModules; //Field offset: 0x370
		[JsonProperty("run", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丆丗丄且业丐专丌 Run; //Field offset: 0x378
		[JsonProperty("its", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTiedToSchedule; //Field offset: 0x380
		[JsonProperty("exs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 下丄不丞丌七七与丏 ExpSource; //Field offset: 0x384
		[JsonProperty("lxa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 LapExpAmount; //Field offset: 0x388
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("wrp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 WheelRefreshPeriod; //Field offset: 0x390
		[JsonProperty("wfw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 WheelFirst; //Field offset: 0x398

		public 专三上丄丌一丗丕丆() { }

		internal 业丄世一丗一业丕丕 丘丙丈丙丙丑丗丄且() { }

	}

	public sealed class 丗不丒丐丙一丆丗一
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20

		public 丗不丒丐丙一丆丗一() { }

	}

	public class 丙丐丘丂不丁三且不
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonConverter(typeof(丒丒丙丘七不东丞丏), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("r")]
		internal 丂七丙丟丛东丄丑丑 Reward; //Field offset: 0x18
		[JsonConverter(typeof(丒丒丙丘七不东丞丏), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ar")]
		internal 丂七丙丟丛东丄丑丑 AlternateReward; //Field offset: 0x58
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("adr")]
		internal 丂七丙丟丛东丄丑丑 AdditionalReward; //Field offset: 0x98
		[JsonProperty("xa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 XPAmount; //Field offset: 0xD8
		[JsonConverter(typeof(丒丒丙丘七不东丞丏), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 Price; //Field offset: 0xE0
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Size; //Field offset: 0x120
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 BuyLimit; //Field offset: 0x128
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 DropChance; //Field offset: 0x130
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Cool; //Field offset: 0x144
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowInPreview; //Field offset: 0x145
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x146
		[JsonProperty("ci", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丕三丟业丟七专不> CellIds; //Field offset: 0x148
		[JsonProperty("coi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ColumnIndex; //Field offset: 0x150
		[JsonProperty("hr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HideReward; //Field offset: 0x158
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool AutoPurchase; //Field offset: 0x159
		[JsonProperty("sl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowLabel; //Field offset: 0x15A
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTail; //Field offset: 0x15B

		public 丙丐丘丂不丁三且不() { }

	}

	public sealed class 丛丌世丛七万下丏丙
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丆丁丁不丕丂丏丌丝 AlgorithmType; //Field offset: 0x18
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丕上七丕丙丕丆丅> TaskSettings; //Field offset: 0x20

		public 丛丌世丛七万下丏丙() { }

	}

	public sealed class 东三丅丁上丅丅丌丕
	{
		[JsonProperty("n")]
		internal string PoolSheet; //Field offset: 0x10
		[JsonProperty("w")]
		internal List<丄丁丅七丏万世丑丏> Weapons; //Field offset: 0x18

		public 东三丅丁上丅丅丌丕() { }

	}

	public class 东丟丘且下丘一与万
	{
		[JsonProperty("lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丐丝世丗丞丈丒丒丁 LockType; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 IntParam; //Field offset: 0x14

		public 东丟丘且下丘一与万() { }

	}

	public sealed class 丝与丑丞东七丆东且
	{
		[JsonProperty("tc")]
		internal string RunTicketCurrency; //Field offset: 0x10
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("rd")]
		internal 丁丕三丟业丟七专不 RunDuration; //Field offset: 0x18
		[JsonProperty("wls")]
		internal 丁丕三丟业丟七专不 WinLadderSize; //Field offset: 0x20
		[JsonProperty("lls")]
		internal 丁丕三丟业丟七专不 LossLadderSize; //Field offset: 0x28
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("wrr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 WinRunReward; //Field offset: 0x30
		[JsonProperty("fert", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string FreeEntryResetTime; //Field offset: 0x70
		[JsonProperty("gee", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool GemEntryEnabled; //Field offset: 0x78
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("gep", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 GemEntryPrice; //Field offset: 0x80
		[JsonProperty("gem", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 GemEntryMultiplier; //Field offset: 0xC0
		[JsonProperty("gel", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 GemEntryLimit; //Field offset: 0xD4
		[JsonProperty("sw")]
		internal 丁丕三丟业丟七专不 SuccessWins; //Field offset: 0xDC
		[JsonProperty("oer", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferEveryRuns; //Field offset: 0xE4
		[JsonProperty("odl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferDailyLimit; //Field offset: 0xEC
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("od", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferDuration; //Field offset: 0xF4
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("omut", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 OfferMinUseTime; //Field offset: 0xFC
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 PlayoutTime; //Field offset: 0x104
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("ct")]
		internal 丁丕三丟业丟七专不 ClaimTime; //Field offset: 0x10C

		public 丝与丑丞东七丆东且() { }

	}

	public sealed class 丟丕上丕丙丛丒万丞
	{
		[JsonProperty("i")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("oi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丕三丟业丟七专不> OfferIds; //Field offset: 0x18
		[JsonProperty("ubp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int UnlockByProgress; //Field offset: 0x20

		public 丟丕上丕丙丛丒万丞() { }

	}

	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒丝七丞丟下丏丙丈> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专三上丄丌一丗丕丆> Events; //Field offset: 0x18
	[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丑丈万丆丙丝丞上上> Mechanics; //Field offset: 0x20
	[JsonProperty("tb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丄丏丁业万业丕丅下> TasksBase; //Field offset: 0x28

	public 丁丏三丙世丙丆丑丟() { }

}
