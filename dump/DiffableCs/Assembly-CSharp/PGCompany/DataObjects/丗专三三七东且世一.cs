namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Christmas2023 (193), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丗专三三七东且世一
{
	public class 三业丒万丕丌业丘丏
	{
		[JsonProperty("e")]
		internal bool isEnable; //Field offset: 0x10
		[JsonProperty("s")]
		internal DateTime startDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime endDate; //Field offset: 0x20
		[JsonProperty("pe")]
		internal DateTime popupEnd; //Field offset: 0x28
		[JsonProperty("pr")]
		internal string participationRewards; //Field offset: 0x30
		[JsonProperty("br")]
		internal string bonusRerollPrice; //Field offset: 0x38
		[JsonProperty("li")]
		internal int leaderboardIntervalSeconds; //Field offset: 0x40

		public 三业丒万丕丌业丘丏() { }

	}

	public class 丌丟专七丙丒丄七不
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("d")]
		internal int duration; //Field offset: 0x18
		[JsonProperty("l")]
		internal List<丏丅一不七丗丞七东> levels; //Field offset: 0x20

		public 丌丟专七丙丒丄七不() { }

	}

	public class 丏丅一不七丗丞七东
	{
		[JsonProperty("k")]
		internal int kill; //Field offset: 0x10
		[JsonProperty("b")]
		internal int bonus; //Field offset: 0x14
		[JsonProperty("p")]
		internal int penalty; //Field offset: 0x18

		public 丏丅一不七丗丞七东() { }

	}

	public class 丑丂且丝业专丛丏丟
	{
		[JsonProperty("an")]
		internal int activation; //Field offset: 0x10
		[JsonProperty("a")]
		internal int active; //Field offset: 0x14
		[JsonProperty("r")]
		internal int reload; //Field offset: 0x18

		public 丑丂且丝业专丛丏丟() { }

	}

	public class 丛且丝丘丌下丕万万
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 丛且丝丘丌下丕万万() { }

	}

	[JsonProperty("m")]
	internal int mapTime; //Field offset: 0x10
	[JsonProperty("a")]
	internal int autoRespawnTimer; //Field offset: 0x14
	[JsonProperty("s")]
	internal int shardLimit; //Field offset: 0x18
	[JsonProperty("l")]
	internal int lootLifeTime; //Field offset: 0x1C
	[JsonProperty("pl")]
	internal int playerLimit; //Field offset: 0x20
	[JsonProperty("ps")]
	internal int playerStartLimit; //Field offset: 0x24
	[JsonProperty("b")]
	internal int blockingEntry; //Field offset: 0x28
	[JsonProperty("md")]
	internal 三业丒万丕丌业丘丏 modeData; //Field offset: 0x30
	[JsonProperty("lb")]
	internal List<丛且丝丘丌下丕万万> leaderboards; //Field offset: 0x38
	[JsonProperty("st")]
	internal List<丌丟专七丙丒丄七不> statuses; //Field offset: 0x40
	[JsonProperty("o")]
	internal 丑丂且丝业专丛丏丟 objectsStateTimesData; //Field offset: 0x48

	public 丗专三三七东且世一() { }

}
