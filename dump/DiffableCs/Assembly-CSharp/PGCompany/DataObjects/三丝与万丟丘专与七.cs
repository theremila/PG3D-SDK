namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::MatchmakingV3 (248), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 三丝与万丟丘专与七
{
	public sealed class 丄丗丙丆丁三世丏丑
	{
		[JsonProperty("baseMMR")]
		internal int BaseMMR; //Field offset: 0x10
		[JsonProperty("winRate")]
		internal 丕一万三丒不下丞三 WinRate; //Field offset: 0x18
		[JsonProperty("kd")]
		internal 丕一万三丒不下丞三 Kd; //Field offset: 0x20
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

		public 丄丗丙丆丁三世丏丑() { }

	}

	public sealed class 丅丅一丙三三上丁丌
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

		public 丅丅一丙三三上丁丌() { }

	}

	public sealed class 丌丒上丏丟不东七丅
	{
		[JsonProperty("pcPlatformCorrection")]
		internal float PcPlatformCorrection; //Field offset: 0x10
		[JsonProperty("searchStages")]
		internal List<丅丅一丙三三上丁丌> SearchStages; //Field offset: 0x18

		public 丌丒上丏丟不东七丅() { }

	}

	public sealed class 丏丌上丝上上不与丞
	{
		[JsonProperty("backfillMinTimeRemainingSec")]
		internal int BackfillMinTimeRemainingSec; //Field offset: 0x10

		public 丏丌上丝上上不与丞() { }

	}

	public sealed class 丗业丆与丂丝丙丘丆
	{
		[JsonProperty("matchesFrom")]
		internal int MatchesFrom; //Field offset: 0x10
		[JsonProperty("matchesTo")]
		internal int MatchesTo; //Field offset: 0x14
		[JsonProperty("correctionRate")]
		internal float CorrectionRate; //Field offset: 0x18

		public 丗业丆与丂丝丙丘丆() { }

	}

	public sealed class 丕一万三丒不下丞三
	{
		[JsonProperty("weight")]
		internal float Weight; //Field offset: 0x10
		[JsonProperty("norm")]
		internal float Norm; //Field offset: 0x14

		public 丕一万三丒不下丞三() { }

	}

	internal const string 丘丒丘专上与业三与; //Field offset: 0x0
	internal const string 业丌丂三一三丌丌丄; //Field offset: 0x0
	internal const string 丆丛世丐丁丕且丗丄; //Field offset: 0x0
	internal const int 丙一七丁丞丛世丟不; //Field offset: 0x0
	[JsonProperty("configId")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("mmrCalculation")]
	internal 丄丗丙丆丁三世丏丑 MmrCalculation; //Field offset: 0x18
	[JsonProperty("mmrCorrection")]
	internal List<丗业丆与丂丝丙丘丆> MmrCorrection; //Field offset: 0x20
	[JsonProperty("matchmaking")]
	internal 丌丒上丏丟不东七丅 Matchmaking; //Field offset: 0x28
	[JsonProperty("matchSettings")]
	internal 丏丌上丝上上不与丞 MatchSettings; //Field offset: 0x30

	public 三丝与万丟丘专与七() { }

}
