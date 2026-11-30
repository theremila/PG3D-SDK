namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::GameModeMechanics (204), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 三专万且东不丏一丛
{
	public sealed class 丙丄不丂业丙丐丟七
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("at")]
		internal 三丂丑丘丌与且丒丝 Type; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业与东丞七丛万且丝 GameMode; //Field offset: 0x30
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丕三丟业丟七专不> Maps; //Field offset: 0x38
		[JsonProperty("ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> IsTournament; //Field offset: 0x40
		[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ItemIndex; //Field offset: 0x44
		[JsonProperty("dr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval DropRange; //Field offset: 0x50
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与上一专且万丟上丑 DropChance; //Field offset: 0x58
		[JsonProperty("pm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PrefabInMatch; //Field offset: 0x70
		[JsonProperty("lo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 LevelOpen; //Field offset: 0x78

		public 丙丄不丂业丙丐丟七() { }

	}

	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丙丄不丂业丙丐丟七> Schedule; //Field offset: 0x10

	public 三专万且东不丏一丛() { }

}
