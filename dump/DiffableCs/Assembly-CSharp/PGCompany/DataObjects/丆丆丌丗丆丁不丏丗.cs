namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::GMHTournament (201), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丆丆丌丗丆丁不丏丗
{
	public sealed class 丁丐且丆丕业丛万丁
	{
		[JsonProperty("n")]
		internal string SeasonName; //Field offset: 0x10
		[JsonProperty("o")]
		internal 丑丑丗丂丝丗丕三专 Order; //Field offset: 0x18
		[JsonProperty("s")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("e")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("gm")]
		internal Dictionary<Int32, List`1<String>> GameModeSettings; //Field offset: 0x30
		[JsonProperty("gml", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<Int32, IntInterval> GameModeLevelSettings; //Field offset: 0x38
		[JsonProperty("t")]
		internal List<丑丆下丂三专丐丄一> TrophyRoad; //Field offset: 0x40
		[JsonProperty("sc")]
		internal List<世丄丏丅与丅世丘三> Scores; //Field offset: 0x48
		[JsonProperty("ps")]
		internal List<丕下不万业丙丄丒与> Penalties; //Field offset: 0x50
		[JsonProperty("bre")]
		internal int BonusRewardExp; //Field offset: 0x58
		[JsonProperty("br")]
		internal List<上丕丂业丈丐七丆上> BonusReward; //Field offset: 0x60

		public 丁丐且丆丕业丛万丁() { }

	}

	public sealed class 七丏丁丒丟丂丏丐七
	{
		[JsonProperty("mf", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> MigrationFrom; //Field offset: 0x10
		[JsonProperty("mt", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> MigrationTo; //Field offset: 0x18
		[JsonProperty("ffr", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> FirstFightReward; //Field offset: 0x20
		[JsonProperty("ss")]
		internal int StartScores; //Field offset: 0x28
		[JsonProperty("ps")]
		internal int PercentOfScores; //Field offset: 0x2C
		[JsonProperty("v")]
		internal string Version; //Field offset: 0x30
		[JsonProperty("mp")]
		internal int MinShowPercent; //Field offset: 0x38
		[JsonProperty("lp")]
		internal int LeaderboardPlaceForTop; //Field offset: 0x3C
		[JsonProperty("be", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丈丄丁下三丘丆业丞> NotificationBannerEnabled; //Field offset: 0x40
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("te", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 TimeBeforeEndBanner; //Field offset: 0x48
		[JsonProperty("ms")]
		internal int MinScore; //Field offset: 0x50

		public 七丏丁丒丟丂丏丐七() { }

	}

	public sealed class 丈业丞丙丄丄丅丘业
	{
		[JsonProperty("g")]
		internal 与丁东一丛丕不丄丞 GameMode; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ScoreChoice; //Field offset: 0x14
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ScoreRandom; //Field offset: 0x1C
		[JsonProperty("sl")]
		internal 丑丑丗丂丝丗丕三专 ScoreLocation; //Field offset: 0x24

		public 丈业丞丙丄丄丅丘业() { }

	}

	public sealed class 丑丆下丂三专丐丄一
	{
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 League; //Field offset: 0x10
		[JsonProperty("lv")]
		internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丑丑丗丂丝丗丕三专 Progress; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string CellSize; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Image; //Field offset: 0x38
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("r")]
		internal 上丕丂业丈丐七丆上 Reward; //Field offset: 0x40
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("ar")]
		internal 上丕丂业丈丐七丆上 AlternateReward; //Field offset: 0x80

		public 丑丆下丂三专丐丄一() { }

	}

	public sealed class 丕下不万业丙丄丒与
	{
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 League; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<丈业丞丙丄丄丅丘业> PenaltySettingsList; //Field offset: 0x18

		public 丕下不万业丙丄丒与() { }

	}

	public sealed class 丕下丝一且东丆丈上
	{
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Place; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ScoreChoice; //Field offset: 0x18
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ScoreRandom; //Field offset: 0x20
		[JsonProperty("sl")]
		internal 丑丑丗丂丝丗丕三专 ScoreLocation; //Field offset: 0x28

		public 丕下丝一且东丆丈上() { }

	}

	public sealed class 世丄丏丅与丅世丘三
	{
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 League; //Field offset: 0x10
		[JsonProperty("g")]
		internal List<丘丌丐七丐丝不丟世> GameModeSettings; //Field offset: 0x18

		public 世丄丏丅与丅世丘三() { }

	}

	public sealed class 丘丌丐七丐丝不丟世
	{
		[JsonProperty("g")]
		internal 与丁东一丛丕不丄丞 GameMode; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<丕下丝一且东丆丈上> PlaceSettings; //Field offset: 0x18

		public 丘丌丐七丐丝不丟世() { }

	}

	[JsonProperty("c")]
	internal 七丏丁丒丟丂丏丐七 Common; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丁丐且丆丕业丛万丁> Seasons; //Field offset: 0x18

	public 丆丆丌丗丆丁不丏丗() { }

}
