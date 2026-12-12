namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丅丗丏一与丁东丄丁
{
	[JsonProperty("i")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("in")]
	internal 丑丑丗丂丝丗丕三专 LootBoxIndex; //Field offset: 0x18
	[JsonProperty("ri")]
	internal 丑丑丗丂丝丗丕三专 LootRateIndex; //Field offset: 0x20
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[一万丏丅专丂丕丘丏(1)]
	internal 丑丑丗丂丝丗丕三专 Count; //Field offset: 0x28
	[JsonProperty("ch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 不专七丛上丆丛丄专 Chance; //Field offset: 0x30
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 LootGroup; //Field offset: 0x44
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x4C

	public 丅丗丏一与丁东丄丁() { }

}
