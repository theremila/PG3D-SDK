namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::Tournament_1 (37), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::Tournament_0 (36), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 且丌专丗七丈专万不
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 专丞东七丄丑丂丙且
	{
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 LeagueId; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丁丕三丟业丟七专不 Place; //Field offset: 0x18
		[JsonProperty("r")]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x20
		[JsonProperty("a")]
		internal List<丕丅丄七不专万上丘> AttributeDatas; //Field offset: 0x28

		public 专丞东七丄丑丂丙且() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 丕丅丄七不专万上丘
	{
		[JsonProperty("a")]
		internal 丁丕三丟业丟七专不 AttributeIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal 丐丂丝丘业不专丂上 Type; //Field offset: 0x18
		[JsonProperty("v")]
		internal 丁丕三丟业丟七专不 Value; //Field offset: 0x1C

		[JsonIgnore]
		internal 上世丐下丞丈下丛丄 上世丐下丞丈下丛丄
		{
			internal get { } //Length: 11
		}

		public 丕丅丄七不专万上丘() { }

		internal 上世丐下丞丈下丛丄 丟丟东丂丗丟下东专() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 丝丁一世丅丙万万世
	{
		[JsonProperty("id")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("r")]
		internal RatingLeague Rating; //Field offset: 0x18
		[JsonProperty("i")]
		internal string Info; //Field offset: 0x20
		[JsonProperty("t")]
		internal 丁丕三丟业丟七专不 TotalPlayer; //Field offset: 0x28
		[JsonProperty("ds")]
		internal 丁丕三丟业丟七专不 DropScore; //Field offset: 0x30
		[JsonProperty("dt")]
		internal 丁丕三丟业丟七专不 DropThreshold; //Field offset: 0x38
		[JsonProperty("lt")]
		internal 丁丕三丟业丟七专不 LiftThreshold; //Field offset: 0x40

		public 丝丁一世丅丙万万世() { }

	}

	[JsonProperty("l")]
	internal List<丝丁一世丅丙万万世> LeaguesSettings; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<专丞东七丄丑丂丙且> RewardsSettings; //Field offset: 0x18

	public 且丌专丗七丈专万不() { }

}
