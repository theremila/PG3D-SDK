namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::ArmRace (120), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丒丝丞世一丄下丒专
{
	public class 丁丙丄万一丑万丘上
	{
		[JsonProperty("w")]
		internal string weaponId; //Field offset: 0x10
		[JsonProperty("r")]
		public Nullable<ItemRarity> rare; //Field offset: 0x18
		[JsonProperty("g")]
		internal bool eventGun; //Field offset: 0x20
		[JsonProperty("k")]
		internal int killsToUpgrade; //Field offset: 0x24
		[JsonProperty("sp")]
		internal int StepPoints; //Field offset: 0x28

		public 丁丙丄万一丑万丘上(string 丆业丛东丄与世丛与, Nullable<ItemRarity> 丟不世丕丗七丟丘丕, bool 丞三丞丐丟丌丞丅丑, int 丘丗上下丙丝丄且丕) { }

		public 丁丙丄万一丑万丘上() { }

	}

	public class 丆丕且三丈丗丘一丌
	{
		[JsonProperty("n")]
		internal string presetName; //Field offset: 0x10
		[JsonProperty("ro")]
		internal int roundTime; //Field offset: 0x18
		[JsonProperty("l")]
		internal int loadingTime; //Field offset: 0x1C
		[JsonProperty("re")]
		internal int respawnTime; //Field offset: 0x20
		[JsonProperty("w")]
		internal List<丁丙丄万一丑万丘上> weapons; //Field offset: 0x28

		public 丆丕且三丈丗丘一丌() { }

	}

	public class 丝丑一丌丅业丐丆丑
	{
		[JsonProperty("p")]
		internal int points; //Field offset: 0x10
		[JsonProperty("r")]
		internal 丂七丙丟丛东丄丑丑 reward; //Field offset: 0x18

		public 丝丑一丌丅业丐丆丑() { }

	}

	public class 丟丏丄丆世丕七丐一
	{
		[JsonProperty("s")]
		internal DateTime startDate; //Field offset: 0x10
		[JsonProperty("ed")]
		internal DateTime endDate; //Field offset: 0x18
		[JsonProperty("lr")]
		internal DateTime lastTimeRewardDate; //Field offset: 0x20
		[JsonProperty("li")]
		internal int leaderboardIntervalSeconds; //Field offset: 0x28
		[JsonProperty("sn")]
		internal int season; //Field offset: 0x2C

		public 丟丏丄丆世丕七丐一() { }

	}

	[JsonProperty("l")]
	internal List<丆丕且三丈丗丘一丌> loadouts; //Field offset: 0x10
	[JsonProperty("md")]
	internal 丟丏丄丆世丕七丐一 modeData; //Field offset: 0x18
	[JsonProperty("rd")]
	internal List<丝丑一丌丅业丐丆丑> road; //Field offset: 0x20

	public 丒丝丞世一丄下丒专() { }

}
