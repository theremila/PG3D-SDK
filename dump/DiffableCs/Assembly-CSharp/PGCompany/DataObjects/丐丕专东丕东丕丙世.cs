namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::GameModeMechanics (204), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丐丕专东丕东丕丙世
{
	public sealed class 丕丁与丅七丝丂世不
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("at")]
		internal 丐丅丄丝丝专业丂丟 Type; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与丁东一丛丕不丄丞 GameMode; //Field offset: 0x30
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丑丑丗丂丝丗丕三专> Maps; //Field offset: 0x38
		[JsonProperty("ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> IsTournament; //Field offset: 0x40
		[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ItemIndex; //Field offset: 0x44
		[JsonProperty("dr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval DropRange; //Field offset: 0x50
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不专七丛上丆丛丄专 DropChance; //Field offset: 0x58
		[JsonProperty("pm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PrefabInMatch; //Field offset: 0x70
		[JsonProperty("lo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 LevelOpen; //Field offset: 0x78

		public 丕丁与丅七丝丂世不() { }

	}

	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丕丁与丅七丝丂世不> Schedule; //Field offset: 0x10

	public 丐丕专东丕东丕丙世() { }

}
