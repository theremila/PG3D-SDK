namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::PumpkinHunting (190), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丈下丒丆东与丂丙丗
{
	public class 丅万丕丞七丁世一与
	{
		[JsonProperty("e")]
		internal bool isEnable; //Field offset: 0x10
		[JsonProperty("s")]
		internal DateTime startDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime endDate; //Field offset: 0x20
		[JsonProperty("pe")]
		internal DateTime popupEnd; //Field offset: 0x28
		[JsonProperty("lr")]
		internal DateTime lastTimeRewardDate; //Field offset: 0x30
		[JsonProperty("pr")]
		internal string participationRewards; //Field offset: 0x38
		[JsonProperty("br")]
		internal string bonusRerollPrice; //Field offset: 0x40
		[JsonProperty("li")]
		internal int leaderboardIntervalSeconds; //Field offset: 0x48

		public 丅万丕丞七丁世一与() { }

	}

	[JsonProperty("s")]
	internal int startMatchDelay; //Field offset: 0x10
	[JsonProperty("m")]
	internal int matchTime; //Field offset: 0x14
	[JsonProperty("a")]
	internal int autoRespawnTimer; //Field offset: 0x18
	[JsonProperty("v")]
	internal int pumpkinsForVictory; //Field offset: 0x1C
	[JsonProperty("l")]
	internal int pumpkinLimit; //Field offset: 0x20
	[JsonProperty("lt")]
	internal int pumpkinLifetime; //Field offset: 0x24
	[JsonProperty("md")]
	internal 丅万丕丞七丁世一与 modeData; //Field offset: 0x28

	public 丈下丒丆东与丂丙丗() { }

}
