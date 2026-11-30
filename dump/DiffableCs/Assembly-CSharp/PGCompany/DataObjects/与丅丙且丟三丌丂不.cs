namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::GMHTournament (201), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 与丅丙且丟三丌丂不
{
	public sealed class 万东丅丌丁丂三丂下
	{
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 League; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<丞丈丝丘一丞丏丑业> PenaltySettingsList; //Field offset: 0x18

		public 万东丅丌丁丂三丂下() { }

	}

	public sealed class 下丁世世丘东丟业东
	{
		[JsonProperty("mf", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> MigrationFrom; //Field offset: 0x10
		[JsonProperty("mt", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> MigrationTo; //Field offset: 0x18
		[JsonProperty("ffr", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> FirstFightReward; //Field offset: 0x20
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
		internal List<丐丈丘世丟丑丗丞丐> NotificationBannerEnabled; //Field offset: 0x40
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("te", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 TimeBeforeEndBanner; //Field offset: 0x48
		[JsonProperty("ms")]
		internal int MinScore; //Field offset: 0x50

		public 下丁世世丘东丟业东() { }

	}

	public sealed class 不东丄东丕丁丝丕丈
	{
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 League; //Field offset: 0x10
		[JsonProperty("lv")]
		internal 丁丕三丟业丟七专不 Level; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丁丕三丟业丟七专不 Progress; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string CellSize; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Image; //Field offset: 0x38
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("r")]
		internal 丂七丙丟丛东丄丑丑 Reward; //Field offset: 0x40
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("ar")]
		internal 丂七丙丟丛东丄丑丑 AlternateReward; //Field offset: 0x80

		public 不东丄东丕丁丝丕丈() { }

	}

	public sealed class 专丂一且东东丟丅丝
	{
		[JsonProperty("g")]
		internal 业与东丞七丛万且丝 GameMode; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<业三七丌丟丒七丟丒> PlaceSettings; //Field offset: 0x18

		public 专丂一且东东丟丅丝() { }

	}

	public sealed class 业三七丌丟丒七丟丒
	{
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Place; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ScoreChoice; //Field offset: 0x18
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ScoreRandom; //Field offset: 0x20
		[JsonProperty("sl")]
		internal 丁丕三丟业丟七专不 ScoreLocation; //Field offset: 0x28

		public 业三七丌丟丒七丟丒() { }

	}

	public sealed class 丛业东丗丑不一下丏
	{
		[JsonProperty("n")]
		internal string SeasonName; //Field offset: 0x10
		[JsonProperty("o")]
		internal 丁丕三丟业丟七专不 Order; //Field offset: 0x18
		[JsonProperty("s")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("e")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("gm")]
		internal Dictionary<Int32, List`1<String>> GameModeSettings; //Field offset: 0x30
		[JsonProperty("gml", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<Int32, IntInterval> GameModeLevelSettings; //Field offset: 0x38
		[JsonProperty("t")]
		internal List<不东丄东丕丁丝丕丈> TrophyRoad; //Field offset: 0x40
		[JsonProperty("sc")]
		internal List<丟丄丑丌丏业丅东三> Scores; //Field offset: 0x48
		[JsonProperty("ps")]
		internal List<万东丅丌丁丂三丂下> Penalties; //Field offset: 0x50
		[JsonProperty("bre")]
		internal int BonusRewardExp; //Field offset: 0x58
		[JsonProperty("br")]
		internal List<丂七丙丟丛东丄丑丑> BonusReward; //Field offset: 0x60

		public 丛业东丗丑不一下丏() { }

	}

	public sealed class 丞丈丝丘一丞丏丑业
	{
		[JsonProperty("g")]
		internal 业与东丞七丛万且丝 GameMode; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ScoreChoice; //Field offset: 0x14
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ScoreRandom; //Field offset: 0x1C
		[JsonProperty("sl")]
		internal 丁丕三丟业丟七专不 ScoreLocation; //Field offset: 0x24

		public 丞丈丝丘一丞丏丑业() { }

	}

	public sealed class 丟丄丑丌丏业丅东三
	{
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 League; //Field offset: 0x10
		[JsonProperty("g")]
		internal List<专丂一且东东丟丅丝> GameModeSettings; //Field offset: 0x18

		public 丟丄丑丌丏业丅东三() { }

	}

	[JsonProperty("c")]
	internal 下丁世世丘东丟业东 Common; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丛业东丗丑不一下丏> Seasons; //Field offset: 0x18

	public 与丅丙且丟三丌丂不() { }

}
