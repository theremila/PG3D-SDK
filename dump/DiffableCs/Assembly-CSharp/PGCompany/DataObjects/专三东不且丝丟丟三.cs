namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Extraction (183), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 专三东不且丝丟丟三
{
	public class 丁丒丞上丂丟一世七
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("c")]
		internal string category; //Field offset: 0x18
		[JsonProperty("p")]
		internal int price; //Field offset: 0x20
		[JsonProperty("a")]
		internal int altPrice; //Field offset: 0x24

		public 丁丒丞上丂丟一世七() { }

	}

	public class 丅万丕世丂专丄丞三
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("h")]
		internal int healthPoints; //Field offset: 0x18
		[JsonProperty("d")]
		internal int damage; //Field offset: 0x1C
		[JsonProperty("s")]
		internal int speed; //Field offset: 0x20
		[JsonProperty("a")]
		internal int aggroRadius; //Field offset: 0x24
		[JsonProperty("r")]
		internal int reward; //Field offset: 0x28
		[JsonProperty("dr")]
		internal int detectRadius; //Field offset: 0x2C
		[JsonProperty("ar")]
		internal int attackSpeed; //Field offset: 0x30
		[JsonProperty("ad")]
		internal double attackDistance; //Field offset: 0x38

		public 丅万丕世丂专丄丞三() { }

	}

	public class 下丘下业丛丝丅且丏
	{
		[JsonProperty("mn")]
		internal int min; //Field offset: 0x10
		[JsonProperty("mx")]
		internal int max; //Field offset: 0x14
		[JsonProperty("r")]
		internal int reward; //Field offset: 0x18

		public 下丘下业丛丝丅且丏() { }

	}

	public class 世丗丞七东丟专东七
	{
		[JsonProperty("d")]
		internal int damage; //Field offset: 0x10
		[JsonProperty("h")]
		internal double headshotCoef; //Field offset: 0x18
		[JsonProperty("ac")]
		internal int ammoInClip; //Field offset: 0x20
		[JsonProperty("a")]
		internal int ammo; //Field offset: 0x24
		[JsonProperty("s")]
		internal double shootingSpeed; //Field offset: 0x28
		[JsonProperty("sm")]
		internal double speedModif; //Field offset: 0x30
		[JsonProperty("m")]
		internal int shopMobility; //Field offset: 0x38
		[JsonProperty("r")]
		internal double reloadSpeed; //Field offset: 0x40
		[JsonProperty("sr")]
		internal int shootingRange; //Field offset: 0x48
		[JsonProperty("rs")]
		internal double rocketSpeed; //Field offset: 0x50

		public 世丗丞七东丟专东七() { }

	}

	public class 丛丏丑丑业丌丞且丕
	{
		[JsonProperty("d")]
		internal double damageCoef; //Field offset: 0x10
		[JsonProperty("h")]
		internal double hpCoef; //Field offset: 0x18

		public 丛丏丑丑业丌丞且丕() { }

	}

	[JsonProperty("e")]
	internal int evacuationStart; //Field offset: 0x10
	[JsonProperty("md")]
	internal int matchDuration; //Field offset: 0x14
	[JsonProperty("b")]
	internal int bossSpawn; //Field offset: 0x18
	[JsonProperty("i")]
	internal int invinciblityTime; //Field offset: 0x1C
	[JsonProperty("rb")]
	internal int respawnBan; //Field offset: 0x20
	[JsonProperty("rp")]
	internal List<Int32> respawnPrice; //Field offset: 0x28
	[JsonProperty("mp")]
	internal int minPointsForReward; //Field offset: 0x30
	[JsonProperty("si")]
	internal 万丕专丏三丞丌丐丐 shopData; //Field offset: 0x38
	[JsonProperty("m")]
	internal List<丅万丕世丂专丄丞三> monsters; //Field offset: 0x40
	[JsonProperty("sd")]
	internal DateTime startDate; //Field offset: 0x48
	[JsonProperty("ed")]
	internal DateTime endDate; //Field offset: 0x50
	[JsonProperty("l")]
	internal string lastRewardDate; //Field offset: 0x58
	[JsonProperty("p")]
	internal string participationReward; //Field offset: 0x60
	[JsonProperty("ie")]
	internal bool isEnabled; //Field offset: 0x68
	[JsonProperty("pr")]
	internal List<下丘下业丛丝丅且丏> pointsRewards; //Field offset: 0x70
	[JsonProperty("ws")]
	internal Dictionary<Int32, 世丗丞七东丟专东七> extractionWeaponSettings; //Field offset: 0x78
	[JsonProperty("h")]
	internal int playerHealth; //Field offset: 0x80
	[JsonProperty("ps")]
	internal Dictionary<Int32, 丛丏丑丑业丌丞且丕> multiplicatorPointSettings; //Field offset: 0x88
	[JsonProperty("tr")]
	internal int timeToRegen; //Field offset: 0x90
	[JsonProperty("hrp")]
	internal double healthRegenPercent; //Field offset: 0x98
	[JsonProperty("hrt")]
	internal double healthRegenTime; //Field offset: 0xA0
	[JsonProperty("me")]
	internal int minPointsForEvacuation; //Field offset: 0xA8
	[JsonProperty("te")]
	internal int timeToEvacuation; //Field offset: 0xAC

	public 专三东不且丝丟丟三() { }

}
