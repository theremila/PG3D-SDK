namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::PumpkinHunting (190), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丑丐东一丐丟且不专
{
	public class 与不下三丘丒丌上三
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

		public 与不下三丘丒丌上三() { }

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
	internal 与不下三丘丒丌上三 modeData; //Field offset: 0x28

	public 丑丐东一丐丟且不专() { }

}
