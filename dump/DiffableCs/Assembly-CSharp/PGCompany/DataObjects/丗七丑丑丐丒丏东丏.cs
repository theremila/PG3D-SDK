namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::DefendTheTower (174), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丗七丑丑丐丒丏东丏
{
	public enum 丂丄丆丘丆丘三丈丗 : byte
	{
		Normal = 0,
		Strong = 1,
		Elite = 2,
	}

	public class 丄丂一丄专丆丈上专
	{
		[JsonProperty("h")]
		internal float hp; //Field offset: 0x10
		[JsonProperty("a")]
		internal float armor; //Field offset: 0x14
		[JsonProperty("d")]
		internal float departureTimer; //Field offset: 0x18

		public 丄丂一丄专丆丈上专() { }

	}

	public class 丈七丟世丌丅且丌东
	{
		[JsonProperty("h")]
		internal float hpCoef; //Field offset: 0x10
		[JsonProperty("d")]
		internal float damageCoef; //Field offset: 0x14
		[JsonProperty("a")]
		internal int abilityAmount; //Field offset: 0x18

		public 丈七丟世丌丅且丌东() { }

	}

	public class 上丁不丌丗不不不丅
	{
		[JsonProperty("c")]
		internal int mobCount; //Field offset: 0x10
		[JsonProperty("ch")]
		internal int mobChance; //Field offset: 0x14
		[JsonProperty("p")]
		internal List<Int32> mobPresetsChance; //Field offset: 0x18
		[JsonProperty("m")]
		internal List<Int32> mobModuleChance; //Field offset: 0x20

		public 上丁不丌丗不不不丅() { }

	}

	public class 上丆丕丛丘丑丂三丐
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

		public 上丆丕丛丘丑丂三丐() { }

	}

	public class 下丟丌丑丐丑一丒七
	{
		[JsonProperty("n")]
		internal 丄丒丙不丞丁丆丅丗 nameEvent; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x14
		[JsonProperty("r")]
		internal int row; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 下丟丌丑丐丑一丒七() { }

	}

	public class 丐世丘丘业丒丝丐丏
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
		internal 丑丑丗丂丝丗丕三专 reward; //Field offset: 0x30
		[JsonProperty("ra")]
		internal bool randomize; //Field offset: 0x38
		[JsonProperty("ab")]
		internal List<东丄丛丒丘丈丆丒丏> abilities; //Field offset: 0x40

		public 丐世丘丘业丒丝丐丏() { }

	}

	public class 丑丏丞丝丈丁业不丙
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("r")]
		internal bool reselected; //Field offset: 0x18
		[JsonProperty("c")]
		internal int count; //Field offset: 0x1C
		[JsonProperty("g")]
		internal string gadgetName; //Field offset: 0x20

		public 丑丏丞丝丈丁业不丙() { }

	}

	public class 专丑七丘丕丕丟万上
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

		public 专丑七丘丕丕丟万上() { }

	}

	public class 丗丕丘丑丌丙万下丕
	{
		[JsonProperty("sp")]
		internal List<丗丙丟丒丅与与专且> spawnPoints; //Field offset: 0x10
		[JsonProperty("b")]
		internal string bossId; //Field offset: 0x18
		[JsonProperty("pd")]
		internal float playerDamageCoef; //Field offset: 0x20

		public 丗丕丘丑丌丙万下丕() { }

	}

	public class 丗丙丟丒丅与与专且
	{
		[JsonProperty("m")]
		internal Dictionary<String, 上丁不丌丗不不不丅> mobs; //Field offset: 0x10
		[JsonProperty("i")]
		internal int interval; //Field offset: 0x18
		[JsonProperty("d")]
		internal int spawnDelay; //Field offset: 0x1C
		[JsonProperty("s")]
		internal int squadCount; //Field offset: 0x20

		public 丗丙丟丒丅与与专且() { }

	}

	[JsonProperty("wb")]
	internal List<丑丏丞丝丈丁业不丙> waveBonuses; //Field offset: 0x10
	[JsonProperty("m")]
	internal Dictionary<String, 丐世丘丘业丒丝丐丏> mobsSettings; //Field offset: 0x18
	[JsonProperty("p")]
	internal List<丈七丟世丌丅且丌东> mobsPresets; //Field offset: 0x20
	[JsonProperty("a")]
	internal Dictionary<Byte, 上丆丕丛丘丑丂三丐> abilitySettings; //Field offset: 0x28
	[JsonProperty("tp")]
	internal 丄丂一丄专丆丈上专 trainParams; //Field offset: 0x30
	[JsonProperty("ws")]
	internal List<丗丕丘丑丌丙万下丕> waves; //Field offset: 0x38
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
	internal List<下丟丌丑丐丑一丒七> scoreEvents; //Field offset: 0x68
	[JsonProperty("md")]
	internal 专丑七丘丕丕丟万上 modeData; //Field offset: 0x70
	[JsonProperty("wr")]
	internal List<String> waveRewards; //Field offset: 0x78
	[JsonProperty("jw")]
	internal float waitForPlayersTime; //Field offset: 0x80
	[JsonProperty("mp")]
	internal int minPlayers; //Field offset: 0x84
	[JsonProperty("wsc")]
	internal float waveScaling; //Field offset: 0x88

	public 丗七丑丑丐丒丏东丏() { }

	internal static List<上丕丂业丈丐七丆上> 三东丝丙丙丙丕专丒(string 丁丅七专东上丗丁与) { }

}
