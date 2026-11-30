namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Christmas2023MobSpawn (194), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::PumpkinHuntingMobSpawn (191), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丂丛东丐丑且丈不下
{
	public class 一丗丑一丒不丕丝东
	{
		[JsonProperty("p")]
		internal List<丑世不不七丆专与丘> mobs; //Field offset: 0x10

		public 一丗丑一丒不丕丝东() { }

	}

	public class 七丗上专丆丛丌与丁
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18

		public 七丗上专丆丛丌与丁() { }

	}

	public class 万丑世丏专专丝一一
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

		public 万丑世丏专专丝一一() { }

	}

	public class 下且与丁万丄一与专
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

		public 下且与丁万丄一与专() { }

	}

	public class 丑世不不七丆专与丘
	{
		[JsonProperty("m")]
		internal string mobId; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18
		[JsonProperty("p")]
		internal List<七丗上专丆丛丌与丁> powerTypeWeights; //Field offset: 0x20
		[JsonProperty("d")]
		internal List<七丗上专丆丛丌与丁> damageTypeWeights; //Field offset: 0x28

		public 丑世不不七丆专与丘() { }

	}

	public class 丗三丆丗上东不丞与
	{
		[JsonProperty("p")]
		internal string pointId; //Field offset: 0x10
		[JsonProperty("g")]
		internal string groupdId; //Field offset: 0x18
		[JsonProperty("r")]
		internal 丟万七下丌丆专三丒 respawnType; //Field offset: 0x20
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

		public 丗三丆丗上东不丞与() { }

	}

	public class 世且三与丏丙东丝丝
	{
		[JsonProperty("k")]
		internal int kinetic; //Field offset: 0x10
		[JsonProperty("e")]
		internal int energy; //Field offset: 0x14
		[JsonProperty("m")]
		internal int magic; //Field offset: 0x18

		public 世且三与丏丙东丝丝() { }

	}

	public class 业不丘丅丁丄世七丂
	{
		[JsonProperty("n")]
		internal int normal; //Field offset: 0x10
		[JsonProperty("s")]
		internal int strong; //Field offset: 0x14
		[JsonProperty("e")]
		internal int elite; //Field offset: 0x18
		[JsonProperty("b")]
		internal int boss; //Field offset: 0x1C

		public 业不丘丅丁丄世七丂() { }

	}

	public class 丟一丞七三丙丏丏丙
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

		public 丟一丞七三丙丏丏丙() { }

	}

	public enum 丟万七下丌丆专三丒 : int
	{
		Group = 0,
		Single = 1,
		Wave = 2,
	}

	[JsonProperty("m")]
	internal Dictionary<String, 下且与丁万丄一与专> mobsSettings; //Field offset: 0x10
	[JsonProperty("p")]
	internal Dictionary<String, 万丑世丏专专丝一一> mobsPresets; //Field offset: 0x18
	[JsonProperty("a")]
	internal Dictionary<String, 丟一丞七三丙丏丏丙> abilities; //Field offset: 0x20
	[JsonProperty("g")]
	internal Dictionary<String, 一丗丑一丒不丕丝东> groups; //Field offset: 0x28
	[JsonProperty("r")]
	internal List<丗三丆丗上东不丞与> respawns; //Field offset: 0x30

	public 丂丛东丐丑且丈不下() { }

}
