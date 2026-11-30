namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Campaign (172), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丁东丁丄丟世与上不
{
	public class 丂上不丁三丟且丞丂
	{
		[JsonProperty("d")]
		internal 专七上丄七丐丕不丟 Difficulty; //Field offset: 0x10
		[JsonProperty("dmg")]
		internal float MobDMGCoeff; //Field offset: 0x14
		[JsonProperty("hp")]
		internal float MobHPCoeff; //Field offset: 0x18
		[JsonProperty("sp")]
		internal float MobSpeedCoeff; //Field offset: 0x1C

		public 丂上不丁三丟且丞丂() { }

	}

	public class 七丒丅丌丏丙与丛不
	{
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 LevelIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal string Title; //Field offset: 0x18
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x20
		[JsonProperty("me")]
		internal 丁丕三丟业丟七专不 MaxEfficiency; //Field offset: 0x28
		[JsonProperty(PropertyName = "re", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> RecommendedEquipment; //Field offset: 0x30

		public 七丒丅丌丏丙与丛不() { }

	}

	public class 丅丞丑丁丒丛丞丑上
	{
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 Level; //Field offset: 0x10
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("r1")]
		internal 丂七丙丟丛东丄丑丑 Reward1; //Field offset: 0x18
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("r2")]
		internal 丂七丙丟丛东丄丑丑 Reward2; //Field offset: 0x58
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("r3")]
		internal 丂七丙丟丛东丄丑丑 Reward3; //Field offset: 0x98
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("a1")]
		internal 丂七丙丟丛东丄丑丑 AlternativeReward1; //Field offset: 0xD8
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("a2")]
		internal 丂七丙丟丛东丄丑丑 AlternativeReward2; //Field offset: 0x118
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("a3")]
		internal 丂七丙丟丛东丄丑丑 AlternativeReward3; //Field offset: 0x158

		public 丅丞丑丁丒丛丞丑上() { }

		internal 丂七丙丟丛东丄丑丑 丒七七丑丐且业丐七(int 丝下丙丁丒下丛下丁) { }

		internal 丂七丙丟丛东丄丑丑 业丛不丅丆丌丘世且(int 丝下丙丁丒下丛下丁) { }

	}

	public class 丒丂丁丐丁不丏丅三
	{
		[JsonProperty("d")]
		internal 专七上丄七丐丕不丟 Difficulty; //Field offset: 0x10
		[JsonProperty("mn")]
		internal 丁丕三丟业丟七专不 Min; //Field offset: 0x14
		[JsonProperty("mx")]
		internal 丁丕三丟业丟七专不 Max; //Field offset: 0x1C
		[JsonProperty("c")]
		internal string Color; //Field offset: 0x28

		public 丒丂丁丐丁不丏丅三() { }

		public virtual string ToString() { }

	}

	[JsonProperty("sws")]
	internal List<七丒丅丌丏丙与丛不> StartWindowSettings; //Field offset: 0x10
	[JsonProperty("lds")]
	internal List<丒丂丁丐丁不丏丅三> LevelDiffSettings; //Field offset: 0x18
	[JsonProperty("ds")]
	internal List<丂上不丁三丟且丞丂> DifficultSettings; //Field offset: 0x20
	[JsonProperty("srs")]
	internal List<丅丞丑丁丒丛丞丑上> StarsRewardsSettings; //Field offset: 0x28

	public 丁东丁丄丟世与上不() { }

}
