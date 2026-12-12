namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Christmas2023 (193), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丝丟丞丞丏且丑业丁
{
	public class 三丁专丈一与三丙丂
	{
		[JsonProperty("k")]
		internal int kill; //Field offset: 0x10
		[JsonProperty("b")]
		internal int bonus; //Field offset: 0x14
		[JsonProperty("p")]
		internal int penalty; //Field offset: 0x18

		public 三丁专丈一与三丙丂() { }

	}

	public class 上丐丌丛丏丏丈下丁
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("d")]
		internal int duration; //Field offset: 0x18
		[JsonProperty("l")]
		internal List<三丁专丈一与三丙丂> levels; //Field offset: 0x20

		public 上丐丌丛丏丏丈下丁() { }

	}

	public class 丐丘丛丘上且丘上上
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

		public 丐丘丛丘上且丘上上() { }

	}

	public class 且丝且丑丛丕丈三丄
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 且丝且丑丛丕丈三丄() { }

	}

	public class 丞不万丞丈丄丆丅且
	{
		[JsonProperty("an")]
		internal int activation; //Field offset: 0x10
		[JsonProperty("a")]
		internal int active; //Field offset: 0x14
		[JsonProperty("r")]
		internal int reload; //Field offset: 0x18

		public 丞不万丞丈丄丆丅且() { }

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
	internal 丐丘丛丘上且丘上上 modeData; //Field offset: 0x30
	[JsonProperty("lb")]
	internal List<且丝且丑丛丕丈三丄> leaderboards; //Field offset: 0x38
	[JsonProperty("st")]
	internal List<上丐丌丛丏丏丈下丁> statuses; //Field offset: 0x40
	[JsonProperty("o")]
	internal 丞不万丞丈丄丆丅且 objectsStateTimesData; //Field offset: 0x48

	public 丝丟丞丞丏且丑业丁() { }

}
