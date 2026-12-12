namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Ads (1), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::AdsForB (155), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丑业丅丙丟丘丄东七
{
	public class 丅东专一丗丝丄丈丐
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

		public 丅东专一丗丝丄丈丐() { }

	}

	public class 丆万丘七丒万丄上丕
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
		[JsonProperty("r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x60
		[JsonProperty("bs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal float TriggerPointimeoutBetweenShowInMinutes; //Field offset: 0x68

		public 丆万丘七丒万丄上丕() { }

	}

	public class 三丌下丆业七不丗与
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
		internal Dictionary<String, 三丌下丆业七不丗与> overrides; //Field offset: 0x48
		[JsonProperty("n", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> videoPaths; //Field offset: 0x50
		[JsonProperty("z", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Int32> timerForSkip; //Field offset: 0x58

		public 三丌下丆业七不丗与() { }

	}

	public class 上丙三丌丝万东丗下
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

		public 上丙三丌丝万东丗下() { }

	}

	public class 丑丂东丏丏丟丙万丘
	{
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丙与丞丛专丒上且丒 Type; //Field offset: 0x10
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

		public 丑丂东丏丏丟丙万丘() { }

	}

	public class 且丁丞丆丟丅三丄世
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
		internal Dictionary<String, 且丁丞丆丟丅三丄世> overrides; //Field offset: 0x40

		public 且丁丞丆丟丅三丄世() { }

	}

	public class 丘上下丐不上与东丌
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
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丕丂业丈丐七丆上 reward; //Field offset: 0x40
		[JsonProperty("mv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Int32> multipliersValue; //Field offset: 0x80
		[JsonProperty("mss", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Double> multipliersStartTime; //Field offset: 0x88
		[JsonProperty("mse", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Double> multipliersEndTime; //Field offset: 0x90
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<String, 丘上下丐不上与东丌> overrides; //Field offset: 0x98

		public 丘上下丐不上与东丌() { }

		internal void 丌丐丙七丛丆丈上丞(丘上下丐不上与东丌 丂上万丌上丂世丟专) { }

	}

	public class 丛丐丄丟丛不且丝专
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
		internal Dictionary<String, 丛丐丄丟丛不且丝专> overrides; //Field offset: 0x38

		public 丛丐丄丟丛不且丝专() { }

	}

	public class 东丆丏不丑丏丐万下
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabled; //Field offset: 0x10
		[JsonProperty("ev", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> enabledWithVip; //Field offset: 0x12
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> simplifiedInterface; //Field offset: 0x14
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Int32> rewards; //Field offset: 0x18
		[JsonProperty("ri", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> rewardsInItemParams; //Field offset: 0x20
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
		internal Dictionary<String, 东丆丏不丑丏丐万下> overrides; //Field offset: 0x60
		[JsonProperty("dvd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> disableRewardedVideoDelay; //Field offset: 0x68

		public 东丆丏不丑丏丐万下() { }

	}

	public class 丟丕丂丞丘七丒业上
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
		internal Dictionary<String, 丟丕丂丞丘七丒业上> overrides; //Field offset: 0x30
		[JsonProperty("x", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> excludeList; //Field offset: 0x38

		public 丟丕丂丞丘七丒业上() { }

	}

	[JsonProperty("s")]
	internal Dictionary<String, 丅东专一丗丝丄丈丐> playerStates; //Field offset: 0x10
	[JsonProperty("i")]
	internal 丟丕丂丞丘七丒业上 interstitials; //Field offset: 0x18
	[JsonProperty("fi")]
	internal 三丌下丆业七不丗与 FakeInterstitialses; //Field offset: 0x20
	[JsonProperty("ip")]
	internal Dictionary<String, 丛丐丄丟丛不且丝专> interstitialPoints; //Field offset: 0x28
	[JsonProperty("v")]
	internal 且丁丞丆丟丅三丄世 rewardedVideoSettings; //Field offset: 0x30
	[JsonProperty("vp")]
	internal Dictionary<String, 东丆丏不丑丏丐万下> rewardedVideoPoints; //Field offset: 0x38
	[JsonProperty("ow")]
	internal 丘上下丐不上与东丌 offerWallSettings; //Field offset: 0x40
	[JsonProperty("tpd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal float TriggerPointDelay; //Field offset: 0x48
	[JsonProperty("ri")]
	internal List<丆万丘七丒万丄上丕> rewardedInterstitialPoints; //Field offset: 0x50
	[JsonProperty("ows")]
	internal List<丑丂东丏丏丟丙万丘> offerWallViewSettings; //Field offset: 0x58
	[JsonProperty("owps")]
	internal List<上丙三丌丝万东丗下> offerWallPlacementSchedule; //Field offset: 0x60

	public 丑业丅丙丟丘丄东七() { }

}
