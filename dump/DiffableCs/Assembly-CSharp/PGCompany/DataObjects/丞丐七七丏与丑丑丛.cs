namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::ContentPool (237), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丞丐七七丏与丑丑丛
{
	public sealed class 丄不丆与丑丌丄丛丞
	{
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("i")]
		internal 丂七丙丟丛东丄丑丑 Item; //Field offset: 0x10

		public 丄不丆与丑丌丄丛丞() { }

	}

	public sealed class 专丄东不丗一丈丆一
	{
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("m")]
		internal 万丏七丌下丌丄丆丞 Mode; //Field offset: 0x10
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("oe")]
		internal 一丁且三丂丏丁丈丁 OnExhausted; //Field offset: 0x14
		[JsonProperty("fp")]
		internal string FallbackPoolId; //Field offset: 0x18
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool LockSubstitution; //Field offset: 0x20
		[JsonProperty("it")]
		internal List<丄不丆与丑丌丄丛丞> Items; //Field offset: 0x28

		public 专丄东不丗一丈丆一() { }

	}

	[JsonProperty("p")]
	internal Dictionary<String, 专丄东不丗一丈丆一> Pools; //Field offset: 0x10

	public 丞丐七七丏与丑丑丛() { }

}
