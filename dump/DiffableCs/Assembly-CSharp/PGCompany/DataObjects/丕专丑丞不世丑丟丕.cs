namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Ads (1), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::AdsForB (155), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丕专丑丞不世丑丟丕
{
	public class 七业丙三丅丙且丈东
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabled; //Field offset: 0x10
		[JsonProperty("ev", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabledWithVip; //Field offset: 0x12
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> simplifiedInterface; //Field offset: 0x14
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Int32> rewards; //Field offset: 0x18
		[JsonProperty("ri", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> rewardsInItemParams; //Field offset: 0x20
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Single> rewardedVideoDelayMinutes; //Field offset: 0x28
		[JsonProperty("ds", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> delayBetweenSeriesInHours; //Field offset: 0x30
		[JsonProperty("mc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> maxShowCount; //Field offset: 0x38
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> minShowLevel; //Field offset: 0x40
		[JsonProperty("dm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> delayAfterMaxCountMinutes; //Field offset: 0x48
		[JsonProperty("bm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Double> boostDurationInMinutes; //Field offset: 0x50
		[JsonProperty("dbm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Double> delayBeforeBoostInMinutes; //Field offset: 0x58
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<String, 七业丙三丅丙且丈东> overrides; //Field offset: 0x60
		[JsonProperty("dvd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> disableRewardedVideoDelay; //Field offset: 0x68

		public 七业丙三丅丙且丈东() { }

	}

	public class 丄不丄且丑世丕丗丈
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabled; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> disableDevices; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> timeoutWaitSeconds; //Field offset: 0x20
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> delayBetweenSeriesInHours; //Field offset: 0x28
		[JsonProperty("nl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> maxLevelToStartNoviceSeries; //Field offset: 0x30
		[JsonProperty("tri", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> rewardedInterstitialtimeoutBetweenShowInMinutes; //Field offset: 0x38
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<String, 丄不丄且丑世丕丗丈> overrides; //Field offset: 0x40

		public 丄不丄且丑世丕丗丈() { }

	}

	public class 万丈丄丆业丝上七与
	{
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏七专一下丗丟丝世 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Enable; //Field offset: 0x14
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x20
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x28
		[JsonProperty("bc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BannerCooldown; //Field offset: 0x30

		public 万丈丄丆业丝上七与() { }

	}

	public class 不东丑世丂丑下下丞
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabled; //Field offset: 0x10
		[JsonProperty("er", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabledInRotation; //Field offset: 0x12
		[JsonProperty("eb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabledBunner; //Field offset: 0x14
		[JsonProperty("ei", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabledIcon; //Field offset: 0x16
		[JsonProperty("ev", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabledInVideoInterface; //Field offset: 0x18
		[JsonProperty("u", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> unlockLevel; //Field offset: 0x1C
		[JsonProperty("np", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> nonPaidPeriod; //Field offset: 0x24
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> priorityInRotation; //Field offset: 0x2C
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Single> delayMinutes; //Field offset: 0x38
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂七丙丟丛东丄丑丑 reward; //Field offset: 0x40
		[JsonProperty("mv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Int32> multipliersValue; //Field offset: 0x80
		[JsonProperty("mss", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Double> multipliersStartTime; //Field offset: 0x88
		[JsonProperty("mse", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Double> multipliersEndTime; //Field offset: 0x90
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<String, 不东丑世丂丑下下丞> overrides; //Field offset: 0x98

		public 不东丑世丂丑下下丞() { }

		internal void 丕丕丑丝丘丐丏业丛(不东丑世丂丑下下丞 丑丄丐丝丛与丑丂丄) { }

	}

	public class 丏一不与丑丕丈上丑
	{
		[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime Start; //Field offset: 0x10
		[JsonProperty("ed", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime End; //Field offset: 0x18
		[JsonProperty("pni", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PlacementNameIos; //Field offset: 0x20
		[JsonProperty("pna", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PlacementNameAndroid; //Field offset: 0x28
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int ItemIndex; //Field offset: 0x30

		public 丏一不与丑丕丈上丑() { }

	}

	public class 丐丌丒丆且且业丏上
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabled; //Field offset: 0x10
		[JsonProperty("minl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> minLevel; //Field offset: 0x14
		[JsonProperty("maxl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> maxLevel; //Field offset: 0x1C
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> imageUrls; //Field offset: 0x28
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> redirectUrls; //Field offset: 0x30
		[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> showFrequency; //Field offset: 0x38
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> MaxShowCountDuringSessionKey; //Field offset: 0x40
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<String, 丐丌丒丆且且业丏上> overrides; //Field offset: 0x48
		[JsonProperty("n", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> videoPaths; //Field offset: 0x50
		[JsonProperty("z", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> timerForSkip; //Field offset: 0x58

		public 丐丌丒丆且且业丏上() { }

	}

	public class 丐丕东专七丕且七丑
	{
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int RewardId; //Field offset: 0x10
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Label; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TriggerPoint; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PrefabName; //Field offset: 0x28
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x30
		[JsonProperty("ri", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string RewardImage; //Field offset: 0x38
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool enabled; //Field offset: 0x40
		[JsonProperty("ev", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool enabledWithVip; //Field offset: 0x41
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string CohortName; //Field offset: 0x48
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int minShowLevel; //Field offset: 0x50
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int RewardTimeoutWaitSeconds; //Field offset: 0x54
		[JsonProperty("ce", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ConditionExpression; //Field offset: 0x58
		[JsonProperty("r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x60
		[JsonProperty("bs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal float TriggerPointimeoutBetweenShowInMinutes; //Field offset: 0x68

		public 丐丕东专七丕且七丑() { }

	}

	public class 丒专丟丌丒丄丝与上
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabled; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> disableDevices; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> timeoutBetweenShowInMinutes; //Field offset: 0x20
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> minLevel; //Field offset: 0x28
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<String, 丒专丟丌丒丄丝与上> overrides; //Field offset: 0x30
		[JsonProperty("x", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> excludeList; //Field offset: 0x38

		public 丒专丟丌丒丄丝与上() { }

	}

	public class 丕丕丙丛丕不丈世丐
	{
		[JsonProperty("min", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> minDay; //Field offset: 0x10
		[JsonProperty("max", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> maxDay; //Field offset: 0x18
		[JsonProperty("minG", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> minInGameMinutes; //Field offset: 0x20
		[JsonProperty("maxG", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> maxInGameMinutes; //Field offset: 0x28
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> paying; //Field offset: 0x30
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> countries; //Field offset: 0x38

		public 丕丕丙丛丕不丈世丐() { }

	}

	public class 丟丟丌丐不丟丁丗丗
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabled; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> delaySeconds; //Field offset: 0x14
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Single> minInGameTimePerDayMinutes; //Field offset: 0x1C
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> impressionMaxCountPerDay; //Field offset: 0x24
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> waveMinCount; //Field offset: 0x2C
		[JsonProperty("q", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> quit; //Field offset: 0x34
		[JsonProperty("k", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> death; //Field offset: 0x36
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<String, 丟丟丌丐不丟丁丗丗> overrides; //Field offset: 0x38

		public 丟丟丌丐不丟丁丗丗() { }

	}

	[JsonProperty("s")]
	internal Dictionary<String, 丕丕丙丛丕不丈世丐> playerStates; //Field offset: 0x10
	[JsonProperty("i")]
	internal 丒专丟丌丒丄丝与上 interstitials; //Field offset: 0x18
	[JsonProperty("fi")]
	internal 丐丌丒丆且且业丏上 FakeInterstitialses; //Field offset: 0x20
	[JsonProperty("ip")]
	internal Dictionary<String, 丟丟丌丐不丟丁丗丗> interstitialPoints; //Field offset: 0x28
	[JsonProperty("v")]
	internal 丄不丄且丑世丕丗丈 rewardedVideoSettings; //Field offset: 0x30
	[JsonProperty("vp")]
	internal Dictionary<String, 七业丙三丅丙且丈东> rewardedVideoPoints; //Field offset: 0x38
	[JsonProperty("ow")]
	internal 不东丑世丂丑下下丞 offerWallSettings; //Field offset: 0x40
	[JsonProperty("tpd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal float TriggerPointDelay; //Field offset: 0x48
	[JsonProperty("ri")]
	internal List<丐丕东专七丕且七丑> rewardedInterstitialPoints; //Field offset: 0x50
	[JsonProperty("ows")]
	internal List<万丈丄丆业丝上七与> offerWallViewSettings; //Field offset: 0x58
	[JsonProperty("owps")]
	internal List<丏一不与丑丕丈上丑> offerWallPlacementSchedule; //Field offset: 0x60

	public 丕专丑丞不世丑丟丕() { }

}
