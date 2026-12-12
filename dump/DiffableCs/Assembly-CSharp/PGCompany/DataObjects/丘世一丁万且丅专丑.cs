namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::ArmRace (120), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丘世一丁万且丅专丑
{
	public class 与丑丈世三丒东丙丌
	{
		[JsonProperty("p")]
		internal int points; //Field offset: 0x10
		[JsonProperty("r")]
		internal 上丕丂业丈丐七丆上 reward; //Field offset: 0x18

		public 与丑丈世三丒东丙丌() { }

	}

	public class 丏丟下世丄不丄业上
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
		internal List<且专业丆东丝专丈专> weapons; //Field offset: 0x28

		public 丏丟下世丄不丄业上() { }

	}

	public class 且专业丆东丝专丈专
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

		public 且专业丆东丝专丈专(string 丂一丁且丏丘东丟丗, Nullable<ItemRarity> 下丐丆且丆与丝丁上, bool 丝丛三下丅丁丞丐丁, int 东丛三丌丆丈不丏丑) { }

		public 且专业丆东丝专丈专() { }

	}

	public class 东七一专三丁业专丌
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

		public 东七一专三丁业专丌() { }

	}

	[JsonProperty("l")]
	internal List<丏丟下世丄不丄业上> loadouts; //Field offset: 0x10
	[JsonProperty("md")]
	internal 东七一专三丁业专丌 modeData; //Field offset: 0x18
	[JsonProperty("rd")]
	internal List<与丑丈世三丒东丙丌> road; //Field offset: 0x20

	public 丘世一丁万且丅专丑() { }

}
