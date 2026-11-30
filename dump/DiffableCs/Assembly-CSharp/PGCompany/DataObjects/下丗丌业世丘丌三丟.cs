namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::DefendTheTower (174), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 下丗丌业世丘丌三丟
{
	public class 一丄专丕世丏且专东
	{
		[JsonProperty("h")]
		internal float hp; //Field offset: 0x10
		[JsonProperty("a")]
		internal float armor; //Field offset: 0x14
		[JsonProperty("d")]
		internal float departureTimer; //Field offset: 0x18

		public 一丄专丕世丏且专东() { }

	}

	public class 七上且丂丝业丆丌与
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("r")]
		internal bool reselected; //Field offset: 0x18
		[JsonProperty("c")]
		internal int count; //Field offset: 0x1C
		[JsonProperty("g")]
		internal string gadgetName; //Field offset: 0x20

		public 七上且丂丝业丆丌与() { }

	}

	public class 丆丙丛丝丈上丗丈丞
	{
		[JsonProperty("sp")]
		internal List<丌丂不丗丁丂且丏下> spawnPoints; //Field offset: 0x10
		[JsonProperty("b")]
		internal string bossId; //Field offset: 0x18
		[JsonProperty("pd")]
		internal float playerDamageCoef; //Field offset: 0x20

		public 丆丙丛丝丈上丗丈丞() { }

	}

	public class 丈丈丗丆丙丏丂丆丌
	{
		[JsonProperty("v", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> value; //Field offset: 0x10
		[JsonProperty("r", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> radius; //Field offset: 0x18
		[JsonProperty("c", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> cooldown; //Field offset: 0x20
		[JsonProperty("d", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> duration; //Field offset: 0x28
		[JsonProperty("ch", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> chance; //Field offset: 0x30

		public 丈丈丗丆丙丏丂丆丌() { }

	}

	public class 丌丂不丗丁丂且丏下
	{
		[JsonProperty("m")]
		internal Dictionary<String, 丘丈不丛七丗丕上业> mobs; //Field offset: 0x10
		[JsonProperty("i")]
		internal int interval; //Field offset: 0x18
		[JsonProperty("d")]
		internal int spawnDelay; //Field offset: 0x1C
		[JsonProperty("s")]
		internal int squadCount; //Field offset: 0x20

		public 丌丂不丗丁丂且丏下() { }

	}

	public class 与丂丈丗丘下丛丝且
	{
		[JsonProperty("n")]
		internal 万专世七丙丅与丙丂 nameEvent; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x14
		[JsonProperty("r")]
		internal int row; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 与丂丈丗丘下丛丝且() { }

	}

	public enum 丕丕丗丌丙且丆万一 : byte
	{
		Normal = 0,
		Strong = 1,
		Elite = 2,
	}

	public class 丘丈不丛七丗丕上业
	{
		[JsonProperty("c")]
		internal int mobCount; //Field offset: 0x10
		[JsonProperty("ch")]
		internal int mobChance; //Field offset: 0x14
		[JsonProperty("p")]
		internal List<Int32> mobPresetsChance; //Field offset: 0x18
		[JsonProperty("m")]
		internal List<Int32> mobModuleChance; //Field offset: 0x20

		public 丘丈不丛七丗丕上业() { }

	}

	public class 丙丟丏东丈上丐与丞
	{
		[JsonProperty("h")]
		internal float hp; //Field offset: 0x10
		[JsonProperty("d")]
		internal float baseDamage; //Field offset: 0x14
		[JsonProperty("s")]
		internal float speed; //Field offset: 0x18
		[JsonProperty("ar")]
		internal float objectAttackRange; //Field offset: 0x1C
		[JsonProperty("agr")]
		internal float aggroRadius; //Field offset: 0x20
		[JsonProperty("dr")]
		internal float detectRadius; //Field offset: 0x24
		[JsonProperty("ats")]
		internal float attackSpeed; //Field offset: 0x28
		[JsonProperty("atd")]
		internal float attackDistance; //Field offset: 0x2C
		[JsonProperty("re")]
		internal 丁丕三丟业丟七专不 reward; //Field offset: 0x30
		[JsonProperty("ra")]
		internal bool randomize; //Field offset: 0x38
		[JsonProperty("ab")]
		internal List<上丐丄丁万丄丞丁万> abilities; //Field offset: 0x40

		public 丙丟丏东丈上丐与丞() { }

	}

	public class 业专丈三丗上下一与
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
		[JsonProperty("sm")]
		internal int matchScoreLimit; //Field offset: 0x48
		[JsonProperty("li")]
		internal int leaderboardInterval; //Field offset: 0x4C

		public 业专丈三丗上下一与() { }

	}

	public class 丝业丙上丏上丛下下
	{
		[JsonProperty("h")]
		internal float hpCoef; //Field offset: 0x10
		[JsonProperty("d")]
		internal float damageCoef; //Field offset: 0x14
		[JsonProperty("a")]
		internal int abilityAmount; //Field offset: 0x18

		public 丝业丙上丏上丛下下() { }

	}

	[JsonProperty("wb")]
	internal List<七上且丂丝业丆丌与> waveBonuses; //Field offset: 0x10
	[JsonProperty("m")]
	internal Dictionary<String, 丙丟丏东丈上丐与丞> mobsSettings; //Field offset: 0x18
	[JsonProperty("p")]
	internal List<丝业丙上丏上丛下下> mobsPresets; //Field offset: 0x20
	[JsonProperty("a")]
	internal Dictionary<Byte, 丈丈丗丆丙丏丂丆丌> abilitySettings; //Field offset: 0x28
	[JsonProperty("tp")]
	internal 一丄专丕世丏且专东 trainParams; //Field offset: 0x30
	[JsonProperty("ws")]
	internal List<丆丙丛丝丈上丗丈丞> waves; //Field offset: 0x38
	[JsonProperty("rp")]
	internal float respawnTimer; //Field offset: 0x40
	[JsonProperty("arp")]
	internal float autoRespawnTimer; //Field offset: 0x44
	[JsonProperty("la")]
	internal int livesAmount; //Field offset: 0x48
	[JsonProperty("lr")]
	internal int livesRestoration; //Field offset: 0x4C
	[JsonProperty("kt")]
	internal float knockoutTime; //Field offset: 0x50
	[JsonProperty("rv")]
	internal float revivingTime; //Field offset: 0x54
	[JsonProperty("f")]
	internal int firstWaveDelay; //Field offset: 0x58
	[JsonProperty("w")]
	internal int waveDelay; //Field offset: 0x5C
	[JsonProperty("msk")]
	internal int mobSelfKillTimer; //Field offset: 0x60
	[JsonProperty("tr")]
	internal int timerToResetRow; //Field offset: 0x64
	[JsonProperty("se")]
	internal List<与丂丈丗丘下丛丝且> scoreEvents; //Field offset: 0x68
	[JsonProperty("md")]
	internal 业专丈三丗上下一与 modeData; //Field offset: 0x70
	[JsonProperty("wr")]
	internal List<String> waveRewards; //Field offset: 0x78
	[JsonProperty("jw")]
	internal float waitForPlayersTime; //Field offset: 0x80
	[JsonProperty("mp")]
	internal int minPlayers; //Field offset: 0x84
	[JsonProperty("wsc")]
	internal float waveScaling; //Field offset: 0x88

	public 下丗丌业世丘丌三丟() { }

	internal static List<丂七丙丟丛东丄丑丑> 丄一丗丗丐丄丁且丂(string 丛丁且不丏丑七丛丁) { }

}
