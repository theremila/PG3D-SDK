namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 一丐不丛丕丂丂丒丑
{
	[JsonProperty("r")]
	internal string RateId; //Field offset: 0x10
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 AttributeIndex; //Field offset: 0x18
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丐丂丝丘业不专丂上 Type; //Field offset: 0x20
	[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 Value; //Field offset: 0x24

	[JsonIgnore]
	internal 上世丐下丞丈下丛丄 上世丐下丞丈下丛丄
	{
		internal get { } //Length: 11
	}

	public 一丐不丛丕丂丂丒丑() { }

	internal 上世丐下丞丈下丛丄 丟丟东丂丗丟下东专() { }

}
