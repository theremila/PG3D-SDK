namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::MatchmakingV3 (248), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丄上丕丌丁丞与丏专
{
	public sealed class 三不专丝丝丗专丝与
	{
		[JsonProperty("baseMMR")]
		internal int BaseMMR; //Field offset: 0x10
		[JsonProperty("winRate")]
		internal 丑丄东丙丏丅不世丑 WinRate; //Field offset: 0x18
		[JsonProperty("kd")]
		internal 丑丄东丙丏丅不世丑 Kd; //Field offset: 0x20
		[JsonProperty("startMMR")]
		internal int StartMMR; //Field offset: 0x28
		[JsonProperty("minMMR")]
		internal int MinMMR; //Field offset: 0x2C
		[JsonProperty("maxRoomMMRSpread")]
		internal float MaxRoomMMRSpread; //Field offset: 0x30
		[JsonProperty("experienceProtectionMatches")]
		internal int ExperienceProtectionMatches; //Field offset: 0x34
		[JsonProperty("experienceProtectionRange")]
		internal int ExperienceProtectionRange; //Field offset: 0x38
		[JsonProperty("matchmakingLaunchLevel")]
		internal int MatchmakingLaunchLevel; //Field offset: 0x3C

		public 三不专丝丝丗专丝与() { }

	}

	public sealed class 丐丏上丘丐丒丑丞七
	{
		[JsonProperty("backfillMinTimeRemainingSec")]
		internal int BackfillMinTimeRemainingSec; //Field offset: 0x10

		public 丐丏上丘丐丒丑丞七() { }

	}

	public sealed class 丑丄东丙丏丅不世丑
	{
		[JsonProperty("weight")]
		internal float Weight; //Field offset: 0x10
		[JsonProperty("norm")]
		internal float Norm; //Field offset: 0x14

		public 丑丄东丙丏丅不世丑() { }

	}

	public sealed class 丕丕丙不丙丆丈丕丄
	{
		[JsonProperty("searchType")]
		internal string SearchType; //Field offset: 0x10
		[JsonProperty("stage")]
		internal int Stage; //Field offset: 0x18
		[JsonProperty("levelDeviation")]
		internal int LevelDeviation; //Field offset: 0x1C
		[JsonProperty("mmrDeviation")]
		internal float MmrDeviation; //Field offset: 0x20
		[JsonProperty("searchTimeSec")]
		internal int SearchTimeSec; //Field offset: 0x24

		public 丕丕丙不丙丆丈丕丄() { }

	}

	public sealed class 丙丄丛丈丛丘丄丐七
	{
		[JsonProperty("pcPlatformCorrection")]
		internal float PcPlatformCorrection; //Field offset: 0x10
		[JsonProperty("searchStages")]
		internal List<丕丕丙不丙丆丈丕丄> SearchStages; //Field offset: 0x18

		public 丙丄丛丈丛丘丄丐七() { }

	}

	public sealed class 丛丐丈且丕丌万万丘
	{
		[JsonProperty("matchesFrom")]
		internal int MatchesFrom; //Field offset: 0x10
		[JsonProperty("matchesTo")]
		internal int MatchesTo; //Field offset: 0x14
		[JsonProperty("correctionRate")]
		internal float CorrectionRate; //Field offset: 0x18

		public 丛丐丈且丕丌万万丘() { }

	}

	internal const string 专丏丄且三丟世业不; //Field offset: 0x0
	internal const string 丏丟丆丄丈七丁丐不; //Field offset: 0x0
	internal const string 丘专丕且三万三丘业; //Field offset: 0x0
	internal const int 丘不万丘丙一上丘丘; //Field offset: 0x0
	[JsonProperty("configId")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("mmrCalculation")]
	internal 三不专丝丝丗专丝与 MmrCalculation; //Field offset: 0x18
	[JsonProperty("mmrCorrection")]
	internal List<丛丐丈且丕丌万万丘> MmrCorrection; //Field offset: 0x20
	[JsonProperty("matchmaking")]
	internal 丙丄丛丈丛丘丄丐七 Matchmaking; //Field offset: 0x28
	[JsonProperty("matchSettings")]
	internal 丐丏上丘丐丒丑丞七 MatchSettings; //Field offset: 0x30

	public 丄上丕丌丁丞与丏专() { }

}
