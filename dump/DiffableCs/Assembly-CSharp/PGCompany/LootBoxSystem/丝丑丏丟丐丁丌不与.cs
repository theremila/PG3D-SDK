namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丝丑丏丟丐丁丌不与
{
	[JsonProperty("r")]
	internal string RateId; //Field offset: 0x10
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 AttributeIndex; //Field offset: 0x18
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 下与东下下丒丙丙万 Type; //Field offset: 0x20
	[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 Value; //Field offset: 0x24

	[JsonIgnore]
	internal 丐丈丐丝与丘下三丈 丐丈丐丝与丘下三丈
	{
		internal get { } //Length: 11
	}

	public 丝丑丏丟丐丁丌不与() { }

	internal 丐丈丐丝与丘下三丈 一丑丁万丝丟丙东丛() { }

}
