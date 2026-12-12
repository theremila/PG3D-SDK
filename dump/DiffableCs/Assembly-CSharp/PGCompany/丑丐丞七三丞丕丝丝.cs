namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[一七七丙丕丘丏东下(ConfigId::Tournament_1 (37), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::Tournament_0 (36), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丑丐丞七三丞丕丝丝
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 丌丑上丕三丑丞业且
	{
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 LeagueId; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丑丑丗丂丝丗丕三专 Place; //Field offset: 0x18
		[JsonProperty("r")]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x20
		[JsonProperty("a")]
		internal List<丑业丑一丆丑三丗丑> AttributeDatas; //Field offset: 0x28

		public 丌丑上丕三丑丞业且() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 丑业丑一丆丑三丗丑
	{
		[JsonProperty("a")]
		internal 丑丑丗丂丝丗丕三专 AttributeIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal 不丗丁且与丞上丐丒 Type; //Field offset: 0x18
		[JsonProperty("v")]
		internal 丑丑丗丂丝丗丕三专 Value; //Field offset: 0x1C

		[JsonIgnore]
		internal 丐丈丐丝与丘下三丈 丐丈丐丝与丘下三丈
		{
			internal get { } //Length: 11
		}

		public 丑业丑一丆丑三丗丑() { }

		internal 丐丈丐丝与丘下三丈 一丑丁万丝丟丙东丛() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 丗丌丅丐丒丈上丈不
	{
		[JsonProperty("id")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("r")]
		internal RatingLeague Rating; //Field offset: 0x18
		[JsonProperty("i")]
		internal string Info; //Field offset: 0x20
		[JsonProperty("t")]
		internal 丑丑丗丂丝丗丕三专 TotalPlayer; //Field offset: 0x28
		[JsonProperty("ds")]
		internal 丑丑丗丂丝丗丕三专 DropScore; //Field offset: 0x30
		[JsonProperty("dt")]
		internal 丑丑丗丂丝丗丕三专 DropThreshold; //Field offset: 0x38
		[JsonProperty("lt")]
		internal 丑丑丗丂丝丗丕三专 LiftThreshold; //Field offset: 0x40

		public 丗丌丅丐丒丈上丈不() { }

	}

	[JsonProperty("l")]
	internal List<丗丌丅丐丒丈上丈不> LeaguesSettings; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<丌丑上丕三丑丞业且> RewardsSettings; //Field offset: 0x18

	public 丑丐丞七三丞丕丝丝() { }

}
