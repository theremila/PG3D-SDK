namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::ContentPool (237), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丈世三一丁丛丑三东
{
	public sealed class 不七丂东丆万丐丄丅
	{
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("i")]
		internal 上丕丂业丈丐七丆上 Item; //Field offset: 0x10

		public 不七丂东丆万丐丄丅() { }

	}

	public sealed class 丝专丗丈丐丌丟丅丟
	{
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("m")]
		internal 丝业且丞不专丑业一 Mode; //Field offset: 0x10
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("oe")]
		internal 下专三丌丐三丁丆一 OnExhausted; //Field offset: 0x14
		[JsonProperty("fp")]
		internal string FallbackPoolId; //Field offset: 0x18
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool LockSubstitution; //Field offset: 0x20
		[JsonProperty("it")]
		internal List<不七丂东丆万丐丄丅> Items; //Field offset: 0x28

		public 丝专丗丈丐丌丟丅丟() { }

	}

	[JsonProperty("p")]
	internal Dictionary<String, 丝专丗丈丐丌丟丅丟> Pools; //Field offset: 0x10

	public 丈世三一丁丛丑三东() { }

}
