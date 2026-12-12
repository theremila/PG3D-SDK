namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::PumpkinHuntingMobSpawn (191), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::Christmas2023MobSpawn (194), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丑专三丞丏世世万丌
{
	public class 丂丗东下丏专世丟丅
	{
		[JsonProperty("n")]
		internal int normal; //Field offset: 0x10
		[JsonProperty("s")]
		internal int strong; //Field offset: 0x14
		[JsonProperty("e")]
		internal int elite; //Field offset: 0x18
		[JsonProperty("b")]
		internal int boss; //Field offset: 0x1C

		public 丂丗东下丏专世丟丅() { }

	}

	public class 丈万与丞丕丁三丘丐
	{
		[JsonProperty("p")]
		internal string pointId; //Field offset: 0x10
		[JsonProperty("g")]
		internal string groupdId; //Field offset: 0x18
		[JsonProperty("r")]
		internal 专东丕丘丌东业丄丟 respawnType; //Field offset: 0x20
		[JsonProperty("cn")]
		internal string startCondition; //Field offset: 0x28
		[JsonProperty("sc")]
		internal Nullable<Int32> singleCountMob; //Field offset: 0x30
		[JsonProperty("c")]
		internal int countMob; //Field offset: 0x38
		[JsonProperty("sd")]
		internal int spawnDelay; //Field offset: 0x3C
		[JsonProperty("rd")]
		internal int roundDelay; //Field offset: 0x40
		[JsonProperty("cr")]
		internal Nullable<Int32> countRound; //Field offset: 0x44
		[JsonProperty("ec")]
		internal string endCondition; //Field offset: 0x50

		public 丈万与丞丕丁三丘丐() { }

	}

	public class 三丄丛且东七丗丄丄
	{
		[JsonProperty("k")]
		internal int kinetic; //Field offset: 0x10
		[JsonProperty("e")]
		internal int energy; //Field offset: 0x14
		[JsonProperty("m")]
		internal int magic; //Field offset: 0x18

		public 三丄丛且东七丗丄丄() { }

	}

	public class 上下上丕丑丐丛丕且
	{
		[JsonProperty("m")]
		internal string mobId; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18
		[JsonProperty("p")]
		internal List<丝丌丁丐丒丑丄丝东> powerTypeWeights; //Field offset: 0x20
		[JsonProperty("d")]
		internal List<丝丌丁丐丒丑丄丝东> damageTypeWeights; //Field offset: 0x28

		public 上下上丕丑丐丛丕且() { }

	}

	public class 上丌丌丄专丛丁一丄
	{
		[JsonProperty("v")]
		internal float value; //Field offset: 0x10
		[JsonProperty("r")]
		internal int radius; //Field offset: 0x14
		[JsonProperty("cd")]
		internal int cooldown; //Field offset: 0x18
		[JsonProperty("d")]
		internal int duration; //Field offset: 0x1C
		[JsonProperty("c")]
		internal int chance; //Field offset: 0x20

		public 上丌丌丄专丛丁一丄() { }

	}

	public class 与专丏丒与与丕不丛
	{
		[JsonProperty("h")]
		internal float hpCoeff; //Field offset: 0x10
		[JsonProperty("b")]
		internal float attackCoeff; //Field offset: 0x14
		[JsonProperty("s")]
		internal int amountAbility; //Field offset: 0x18
		[JsonProperty("o")]
		internal float rewardCoeff; //Field offset: 0x1C
		[JsonProperty("sc")]
		internal float scaleCoeff; //Field offset: 0x20

		public 与专丏丒与与丕不丛() { }

	}

	public enum 专东丕丘丌东业丄丟 : int
	{
		Group = 0,
		Single = 1,
		Wave = 2,
	}

	public class 丕丌丝丆丒与丑且丗
	{
		[JsonProperty("p")]
		internal List<上下上丕丑丐丛丕且> mobs; //Field offset: 0x10

		public 丕丌丝丆丒与丑且丗() { }

	}

	public class 丝丌丁丐丒丑丄丝东
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18

		public 丝丌丁丐丒丑丄丝东() { }

	}

	public class 丞专丁丒丒专丈业业
	{
		[JsonProperty("h")]
		internal int hp; //Field offset: 0x10
		[JsonProperty("b")]
		internal int baseDamage; //Field offset: 0x14
		[JsonProperty("s")]
		internal int speed; //Field offset: 0x18
		[JsonProperty("o")]
		internal int objectAttackRange; //Field offset: 0x1C
		[JsonProperty("a")]
		internal int aggroRadius; //Field offset: 0x20
		[JsonProperty("d")]
		internal int detectRadius; //Field offset: 0x24
		[JsonProperty("as")]
		internal int attackSpeed; //Field offset: 0x28
		[JsonProperty("ad")]
		internal int attackDistance; //Field offset: 0x2C
		[JsonProperty("rw")]
		internal int reward; //Field offset: 0x30
		[JsonProperty("ab")]
		internal List<String> abilities; //Field offset: 0x38

		public 丞专丁丒丒专丈业业() { }

	}

	[JsonProperty("m")]
	internal Dictionary<String, 丞专丁丒丒专丈业业> mobsSettings; //Field offset: 0x10
	[JsonProperty("p")]
	internal Dictionary<String, 与专丏丒与与丕不丛> mobsPresets; //Field offset: 0x18
	[JsonProperty("a")]
	internal Dictionary<String, 上丌丌丄专丛丁一丄> abilities; //Field offset: 0x20
	[JsonProperty("g")]
	internal Dictionary<String, 丕丌丝丆丒与丑且丗> groups; //Field offset: 0x28
	[JsonProperty("r")]
	internal List<丈万与丞丕丁三丘丐> respawns; //Field offset: 0x30

	public 丑专三丞丏世世万丌() { }

}
