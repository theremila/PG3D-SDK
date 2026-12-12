namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Campaign (172), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 东丌丞丁不三东丕东
{
	public class 丅丌三丆万且丏三东
	{
		[JsonProperty("d")]
		internal 丗三丛丒丁丝丅专一 Difficulty; //Field offset: 0x10
		[JsonProperty("dmg")]
		internal float MobDMGCoeff; //Field offset: 0x14
		[JsonProperty("hp")]
		internal float MobHPCoeff; //Field offset: 0x18
		[JsonProperty("sp")]
		internal float MobSpeedCoeff; //Field offset: 0x1C

		public 丅丌三丆万且丏三东() { }

	}

	public class 丆丛丏下丏丆专且业
	{
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 LevelIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal string Title; //Field offset: 0x18
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x20
		[JsonProperty("me")]
		internal 丑丑丗丂丝丗丕三专 MaxEfficiency; //Field offset: 0x28
		[JsonProperty(PropertyName = "re", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> RecommendedEquipment; //Field offset: 0x30

		public 丆丛丏下丏丆专且业() { }

	}

	public class 丏丑上丑一丒丑丆丙
	{
		[JsonProperty("d")]
		internal 丗三丛丒丁丝丅专一 Difficulty; //Field offset: 0x10
		[JsonProperty("mn")]
		internal 丑丑丗丂丝丗丕三专 Min; //Field offset: 0x14
		[JsonProperty("mx")]
		internal 丑丑丗丂丝丗丕三专 Max; //Field offset: 0x1C
		[JsonProperty("c")]
		internal string Color; //Field offset: 0x28

		public 丏丑上丑一丒丑丆丙() { }

		public virtual string ToString() { }

	}

	public class 丒丛丘丛丛丐东丑且
	{
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0x10
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("r1")]
		internal 上丕丂业丈丐七丆上 Reward1; //Field offset: 0x18
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("r2")]
		internal 上丕丂业丈丐七丆上 Reward2; //Field offset: 0x58
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("r3")]
		internal 上丕丂业丈丐七丆上 Reward3; //Field offset: 0x98
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("a1")]
		internal 上丕丂业丈丐七丆上 AlternativeReward1; //Field offset: 0xD8
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("a2")]
		internal 上丕丂业丈丐七丆上 AlternativeReward2; //Field offset: 0x118
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("a3")]
		internal 上丕丂业丈丐七丆上 AlternativeReward3; //Field offset: 0x158

		public 丒丛丘丛丛丐东丑且() { }

		internal 上丕丂业丈丐七丆上 三万三丘专丟丏丗丁(int 丑万专丟专东不业丈) { }

		internal 上丕丂业丈丐七丆上 不下丂七丁丒下丂丟(int 丑万专丟专东不业丈) { }

	}

	[JsonProperty("sws")]
	internal List<丆丛丏下丏丆专且业> StartWindowSettings; //Field offset: 0x10
	[JsonProperty("lds")]
	internal List<丏丑上丑一丒丑丆丙> LevelDiffSettings; //Field offset: 0x18
	[JsonProperty("ds")]
	internal List<丅丌三丆万且丏三东> DifficultSettings; //Field offset: 0x20
	[JsonProperty("srs")]
	internal List<丒丛丘丛丛丐东丑且> StarsRewardsSettings; //Field offset: 0x28

	public 东丌丞丁不三东丕东() { }

}
