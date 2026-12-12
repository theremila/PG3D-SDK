namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::TemplateEvents (180), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::TemplateEventsForB (219), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 与丈上丘丆专万与丙
{
	public sealed class 丁下丄丁丒丘丗一丛
	{
		internal readonly List<上丕丂业丈丐七丆上> 丄三丅业丄丟丒丏丘; //Field offset: 0x10
		internal readonly List<String> 丙一丌丂丈丙专不一; //Field offset: 0x18

		public 丁下丄丁丒丘丗一丛() { }

		internal static 丁下丄丁丒丘丗一丛 一丐丛一下丑丝下专(string 丁丅七专东上丗丁与) { }

	}

	public class 七与专且一丄三丘丄
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("t")]
		internal 不丙下与丄世丘丑丐 Type; //Field offset: 0x18
		[JsonProperty("so", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 StartOffset; //Field offset: 0x1C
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
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("ixp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 ItemForXP; //Field offset: 0x68
		[JsonProperty("apn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointName; //Field offset: 0xA8
		[JsonProperty("apna", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForAnalytic; //Field offset: 0xB0
		[JsonProperty("apnc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForCell; //Field offset: 0xB8
		[JsonProperty("pm1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 PriceMultiplier1; //Field offset: 0xC0
		[JsonProperty("pm2", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 PriceMultiplier2; //Field offset: 0xD4
		[JsonProperty("scs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowCurrencyInStore; //Field offset: 0xE8
		[JsonConverter(typeof(丏丝且三与东丆丏万), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ocp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 OpenCellPrice; //Field offset: 0xF0
		[JsonConverter(typeof(丏丝且三与东丆丏万), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("gp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 GemsOpenCellPrice; //Field offset: 0x130
		[JsonProperty("tgm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与丁东一丛丕不丄丞 ToGameMode; //Field offset: 0x170
		[JsonProperty("c")]
		internal List<丑丌万丗丘专丌丄丒> Cells; //Field offset: 0x178
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> MainRewards; //Field offset: 0x180
		[JsonProperty(PropertyName = "mra", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> MainRewardsAlternative; //Field offset: 0x188
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x190
		[JsonProperty("mrbu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsMainRewardBuyUnlimited; //Field offset: 0x191
		[JsonProperty(PropertyName = "isp", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> ItemsShowInPreview; //Field offset: 0x198
		[JsonProperty("hwp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业上一与丝丒丗专一 HowItWorkPlace; //Field offset: 0x1A0
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("ie", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 ItemExp; //Field offset: 0x1A8
		[JsonProperty("bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Boost; //Field offset: 0x1E8
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("ctx")]
		internal 上丕丂业丈丐七丆上 CurrencyToXP; //Field offset: 0x1F0
		[JsonProperty("lp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<三东丞且丑丛丄上丘> LockParams; //Field offset: 0x230
		[JsonProperty("en", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Endless; //Field offset: 0x238
		[JsonProperty("in", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> IgnoredNotifications; //Field offset: 0x240
		[JsonProperty("spt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 世丟七一上丕万丈与 SpinType; //Field offset: 0x248
		[JsonProperty(PropertyName = "bgs", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> GoldenSquareReward; //Field offset: 0x250
		[JsonProperty(PropertyName = "bgsa", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> GoldenSquareRewardAlternative; //Field offset: 0x258
		[JsonProperty("bwon", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Decimal> BingoOnBoardWeight; //Field offset: 0x260
		[JsonProperty("bwoff", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Decimal> BingoOffBoardWeight; //Field offset: 0x268
		[JsonProperty("bwmin", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BingoMinWeight; //Field offset: 0x270
		[JsonProperty("trm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丄专七丄与丗丄丁丂 TailRepeatMode; //Field offset: 0x280
		[JsonProperty("tol", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 TailOpenLimit; //Field offset: 0x284
		[JsonProperty("tcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 TailCompletionCellId; //Field offset: 0x28C
		[JsonProperty("trpm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 TailRepeatPriceMultiplier; //Field offset: 0x294
		[JsonProperty("wpt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丟与上不丄丘丅万 WheelPriceType; //Field offset: 0x2A8
		[JsonProperty("wsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 WheelSpinCount; //Field offset: 0x2AC
		[JsonProperty("wbn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 WheelBattlesPerSpin; //Field offset: 0x2B4
		[JsonProperty("wbb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool WheelBattlesBeforeCount; //Field offset: 0x2BC
		[JsonProperty("wip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelInAppProduct; //Field offset: 0x2C0
		[JsonProperty("wnx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 WheelNext; //Field offset: 0x2C8
		[JsonProperty("wvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丝丑丒丘丁专丟丁 WheelVisual; //Field offset: 0x2D0
		[JsonProperty("wdk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelDescriptionKey; //Field offset: 0x2D8

		public 七与专且一丄三丘丄() { }

		public bool 与丅且丛与三丄丌丟() { }

	}

	public sealed class 七丐丂丘丁丕丂不丆
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 TaskId; //Field offset: 0x18
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 NeededCount; //Field offset: 0x20
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 TaskPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x68
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Group; //Field offset: 0x70
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Priority; //Field offset: 0x78
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("cd")]
		internal 丑丑丗丂丝丗丕三专 CoolDown; //Field offset: 0x80
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x88
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x90

		public 七丐丂丘丁丕丂不丆() { }

	}

	public sealed class 丆丗丂丑丙丒丒丅丘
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

		public 丆丗丂丑丙丒丒丅丘() { }

	}

	public class 丈七丕一丞三丙七丂
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x18
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x20
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowProgress; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丕丁世专三七丑下 TransitionSettings; //Field offset: 0x38

		public 丈七丕一丞三丙七丂() { }

	}

	public sealed class 三丁丆丁丁三丑丑丆
	{
		[JsonProperty("s")]
		internal 且丅专丂万上且丅丒 Settings; //Field offset: 0x10
		[JsonProperty("wt")]
		internal List<丘东七丛丏与丝丒丒> WeaponTypes; //Field offset: 0x18
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丌丅丒丕丅世丗丞丒> Pools; //Field offset: 0x20
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丆丗丂丑丙丒丒丅丘 Loadout; //Field offset: 0x28

		public 三丁丆丁丁三丑丑丆() { }

	}

	public class 三东丞且丑丛丄上丘
	{
		[JsonProperty("lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丕丄丅万一万丈丘东 LockType; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 IntParam; //Field offset: 0x14

		public 三东丞且丑丛丄上丘() { }

	}

	public sealed class 上丛丌下丁丒上丅丅
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20

		public 上丛丌下丁丒上丅丅() { }

	}

	public sealed class 下一上丄丅丞七丗丒
	{
		[JsonProperty("i")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("oi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丑丑丗丂丝丗丕三专> OfferIds; //Field offset: 0x18
		[JsonProperty("ubp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int UnlockByProgress; //Field offset: 0x20

		public 下一上丄丅丞七丗丒() { }

	}

	public sealed class 丌丅丒丕丅世丗丞丒
	{
		[JsonProperty("n")]
		internal string PoolSheet; //Field offset: 0x10
		[JsonProperty("w")]
		internal List<东专丁丛一上万业丞> Weapons; //Field offset: 0x18

		public 丌丅丒丕丅世丗丞丒() { }

	}

	public class 丌丆丏丆丙且丞丟一
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 EventId; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20

		public 丌丆丏丆丙且丞丟一() { }

	}

	public sealed class 与丘丂七丑丟丁丗七
	{
		internal readonly List<String> 丙一丌丂丈丙专不一; //Field offset: 0x10
		internal 一丗丅下丙且下丐业 丞丕丄丟丈丞丁丕丑; //Field offset: 0x18
		internal int 丏丞专丂丈丅世丗丏; //Field offset: 0x1C

		public 与丘丂七丑丟丁丗七() { }

		internal static 与丘丂七丑丟丁丗七 一丐丛一下丑丝下专(string 丁丅七专东上丗丁与) { }

		private void 万丂丑丂丕丘下丟丛(string 丁丅七专东上丗丁与) { }

		private void 丝三丙丆丈丒与丏丞(string 丁丅七专东上丗丁与) { }

	}

	public class 丏不万丙丒丙丒与丑
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 EventId; //Field offset: 0x10
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丈一丅专丝丅丞上丏 Type; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x20
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 LevelOpen; //Field offset: 0x28
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 BannerLevelOpen; //Field offset: 0x30
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丑丑丗丂丝丗丕三专> MechanicIds; //Field offset: 0x38
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("isd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 InfoStageDuration; //Field offset: 0x40
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("acsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ActiveStageDuration; //Field offset: 0x48
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("adsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 AddedStageDuration; //Field offset: 0x50
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 TimeUntilEndActiveStageForPopUp; //Field offset: 0x58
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
		internal 丑丑丗丂丝丗丕三专 ReRollTasksCount; //Field offset: 0x98
		[JsonProperty("p")]
		internal List<七与专且一丄三丘丄> Progresses; //Field offset: 0xA0
		[JsonProperty("ta", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丕丞万与下不丅丂丗> TaskAlgorithmSettings; //Field offset: 0xA8
		[JsonProperty("ms", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丛丌下丁丒上丅丅> MechanicsSchedule; //Field offset: 0xB0
		[JsonProperty("nbe", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丛三丂丆丑丛东丈> NotificationBannerEnabled; //Field offset: 0xB8
		[JsonProperty("tfs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HasTransitionFormStore; //Field offset: 0xC0
		[JsonProperty("tu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TimeUpdate; //Field offset: 0xC8
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("ttco", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 TimeToCheckOutEvent; //Field offset: 0xD0
		[JsonProperty("ckc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int СongratulationKeysCount; //Field offset: 0xD8
		[JsonProperty("cmes", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<万业丛丗三丑东下业> CanMoveToEventStages; //Field offset: 0xE0
		[JsonProperty("slbs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<万业丛丗三丑东下业> ShowLobbyButtonStages; //Field offset: 0xE8
		[JsonProperty("slvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<万业丛丗三丑东下业> ShowLobbyViewStages; //Field offset: 0xF0
		[JsonProperty("ecs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<万业丛丗三丑东下业> EnableCashbackStages; //Field offset: 0xF8
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("ppop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 PremiumPackOnePrice; //Field offset: 0x100
		[JsonProperty(PropertyName = "ppob", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> PremiumPackOneBonus; //Field offset: 0x140
		[JsonProperty("ppos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackOneSale; //Field offset: 0x148
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("pptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 PremiumPackTwoPrice; //Field offset: 0x150
		[JsonProperty(PropertyName = "pptb", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> PremiumPackTwoBonus; //Field offset: 0x190
		[JsonProperty("ppts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackTwoSale; //Field offset: 0x198
		[JsonProperty("ppv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丞一专丑三下丙万一 PremiumPassView; //Field offset: 0x19C
		[JsonProperty(PropertyName = "ppr", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> PremiumPassRewards; //Field offset: 0x1A0
		[JsonProperty(PropertyName = "ppbr", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> PremiumPassBasicBuyRewards; //Field offset: 0x1A8
		[JsonProperty(PropertyName = "ppar", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> PremiumPassAdvancedBuyRewards; //Field offset: 0x1B0
		[JsonProperty("plml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumLimitMultiplier; //Field offset: 0x1B8
		[JsonProperty("prml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumRewardMultiplier; //Field offset: 0x1BC
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("bnst", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferNotificationStart; //Field offset: 0x1C0
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("bnet", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferNotificationEnd; //Field offset: 0x1C8
		[JsonProperty("onpi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferNotificationProgressId; //Field offset: 0x1D0
		[JsonProperty("onpcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferNotificationPurchasedCellsCount; //Field offset: 0x1D8
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("bpop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 BoosterPackOnePrice; //Field offset: 0x1E0
		[JsonProperty(PropertyName = "bpob", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> BoosterPackOneBonus; //Field offset: 0x220
		[JsonProperty("bpos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackOneSale; //Field offset: 0x228
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("bptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 BoosterPackTwoPrice; //Field offset: 0x230
		[JsonProperty(PropertyName = "bptb", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> BoosterPackTwoBonus; //Field offset: 0x270
		[JsonProperty("bpts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackTwoSale; //Field offset: 0x278
		[JsonProperty("bml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterMultiplier; //Field offset: 0x27C
		[JsonProperty("agra")]
		internal bool AutoGiveRewardInAddedStage; //Field offset: 0x280
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> MainRewards; //Field offset: 0x288
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x290
		[JsonProperty("sis", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<下一上丄丅丞七丗丒> ShopItems; //Field offset: 0x298
		[JsonProperty(PropertyName = "ippr", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> InfoPopupPreviewRewards; //Field offset: 0x2A0
		[JsonProperty("ppd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupData; //Field offset: 0x2A8
		[JsonProperty("ppg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupGift; //Field offset: 0x2B0
		[JsonProperty("lmaaec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool LeaveMechanicsActiveAfterEventCompletion; //Field offset: 0x2B8
		[JsonProperty("lmp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool DisableMechanicsByProgress; //Field offset: 0x2B9
		[JsonProperty("cpdm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 CompletedProgressToDisableMechanics; //Field offset: 0x2BC
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("btc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 TicketCurrency; //Field offset: 0x2C8
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("bsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 SelectorCurrency; //Field offset: 0x308
		[JsonProperty("bcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 CounterCurrency; //Field offset: 0x348
		[JsonProperty("bshc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ShopCurrency; //Field offset: 0x350
		[JsonProperty("lec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 LinkedEventCurrency; //Field offset: 0x358
		[JsonProperty("lei", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 LinkedEventId; //Field offset: 0x360
		[JsonProperty("csrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丞专业丈丛丑下丄三> CurrencySources; //Field offset: 0x368
		[JsonProperty("cmod", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> ColumnModules; //Field offset: 0x370
		[JsonProperty("run", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三丁丆丁丁三丑丑丆 Run; //Field offset: 0x378
		[JsonProperty("its", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTiedToSchedule; //Field offset: 0x380
		[JsonProperty("exs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丁丒不一丒丕三丕 ExpSource; //Field offset: 0x384
		[JsonProperty("lxa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 LapExpAmount; //Field offset: 0x388
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("wrp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 WheelRefreshPeriod; //Field offset: 0x390
		[JsonProperty("wfw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 WheelFirst; //Field offset: 0x398

		public 丏不万丙丒丙丒与丑() { }

		internal 丞一专丑三下丙万一 下丐丂丅丗丒万上丏() { }

	}

	public class 丑七丛三专世三丑丐
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x18
		[JsonProperty("as")]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x20
		[JsonProperty("rt")]
		internal 与丏丏丒丙丏不丈且 RewardAlgorithmType; //Field offset: 0x28
		[JsonProperty("xp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丑丑丗丂丝丗丕三专> XPTaskComplete; //Field offset: 0x30
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丑丑丗丂丝丗丕三专> ProxyTaskComplete; //Field offset: 0x38

		public 丑七丛三专世三丑丐() { }

	}

	public class 丑丌万丗丘专丌丄丒
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonConverter(typeof(丏丝且三与东丆丏万), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("r")]
		internal 上丕丂业丈丐七丆上 Reward; //Field offset: 0x18
		[JsonConverter(typeof(丏丝且三与东丆丏万), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ar")]
		internal 上丕丂业丈丐七丆上 AlternateReward; //Field offset: 0x58
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("adr")]
		internal 上丕丂业丈丐七丆上 AdditionalReward; //Field offset: 0x98
		[JsonProperty("xa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 XPAmount; //Field offset: 0xD8
		[JsonConverter(typeof(丏丝且三与东丆丏万), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 Price; //Field offset: 0xE0
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Size; //Field offset: 0x120
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 BuyLimit; //Field offset: 0x128
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 DropChance; //Field offset: 0x130
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Cool; //Field offset: 0x144
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowInPreview; //Field offset: 0x145
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x146
		[JsonProperty("ci", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丑丑丗丂丝丗丕三专> CellIds; //Field offset: 0x148
		[JsonProperty("coi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ColumnIndex; //Field offset: 0x150
		[JsonProperty("hr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HideReward; //Field offset: 0x158
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool AutoPurchase; //Field offset: 0x159
		[JsonProperty("sl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowLabel; //Field offset: 0x15A
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTail; //Field offset: 0x15B

		public 丑丌万丗丘专丌丄丒() { }

	}

	public sealed class 且丅专丂万上且丅丒
	{
		[JsonProperty("tc")]
		internal string RunTicketCurrency; //Field offset: 0x10
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("rd")]
		internal 丑丑丗丂丝丗丕三专 RunDuration; //Field offset: 0x18
		[JsonProperty("wls")]
		internal 丑丑丗丂丝丗丕三专 WinLadderSize; //Field offset: 0x20
		[JsonProperty("lls")]
		internal 丑丑丗丂丝丗丕三专 LossLadderSize; //Field offset: 0x28
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("wrr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 WinRunReward; //Field offset: 0x30
		[JsonProperty("fert", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string FreeEntryResetTime; //Field offset: 0x70
		[JsonProperty("gee", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool GemEntryEnabled; //Field offset: 0x78
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("gep", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 GemEntryPrice; //Field offset: 0x80
		[JsonProperty("gem", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 GemEntryMultiplier; //Field offset: 0xC0
		[JsonProperty("gel", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 GemEntryLimit; //Field offset: 0xD4
		[JsonProperty("sw")]
		internal 丑丑丗丂丝丗丕三专 SuccessWins; //Field offset: 0xDC
		[JsonProperty("oer", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferEveryRuns; //Field offset: 0xE4
		[JsonProperty("odl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferDailyLimit; //Field offset: 0xEC
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("od", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferDuration; //Field offset: 0xF4
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("omut", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 OfferMinUseTime; //Field offset: 0xFC
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 PlayoutTime; //Field offset: 0x104
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("ct")]
		internal 丑丑丗丂丝丗丕三专 ClaimTime; //Field offset: 0x10C

		public 且丅专丂万上且丅丒() { }

	}

	public sealed class 丕丞万与下不丅丂丗
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂丟丐丘下丘万丛一 AlgorithmType; //Field offset: 0x18
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丐丂丘丁丕丂不丆> TaskSettings; //Field offset: 0x20

		public 丕丞万与下不丅丂丗() { }

	}

	public sealed class 丘东七丛丏与丝丒丒
	{
		[JsonProperty("o")]
		internal 丑丑丗丂丝丗丕三专 Order; //Field offset: 0x10
		[JsonProperty("t")]
		internal string WeaponType; //Field offset: 0x18
		[JsonProperty("sc")]
		internal 丑丑丗丂丝丗丕三专 ShowCount; //Field offset: 0x20
		[JsonProperty("ps")]
		internal string PoolSheet; //Field offset: 0x28

		public 丘东七丛丏与丝丒丒() { }

	}

	public sealed class 东专丁丛一上万业丞
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("w")]
		internal 丑丑丗丂丝丗丕三专 Weapon; //Field offset: 0x18
		[JsonProperty("sw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 StartWeight; //Field offset: 0x20
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 Growth; //Field offset: 0x34
		[JsonProperty("op", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string OfferPrice; //Field offset: 0x48

		public 东专丁丛一上万业丞() { }

	}

	public sealed class 丞专业丈丛丑下丄三
	{
		[JsonProperty("ei")]
		internal 丑丑丗丂丝丗丕三专 EventId; //Field offset: 0x10
		[JsonProperty("ci")]
		internal 丑丑丗丂丝丗丕三专 CurrencyId; //Field offset: 0x18

		public 丞专业丈丛丑下丄三() { }

	}

	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丌丆丏丆丙且丞丟一> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丏不万丙丒丙丒与丑> Events; //Field offset: 0x18
	[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丑七丛三专世三丑丐> Mechanics; //Field offset: 0x20
	[JsonProperty("tb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丈七丕一丞三丙七丂> TasksBase; //Field offset: 0x28

	public 与丈上丘丆专万与丙() { }

}
