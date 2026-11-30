namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丘三丁七丆丂丅丛丒
{
	[JsonProperty("i")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("in")]
	internal 丁丕三丟业丟七专不 LootBoxIndex; //Field offset: 0x18
	[JsonProperty("ri")]
	internal 丁丕三丟业丟七专不 LootRateIndex; //Field offset: 0x20
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[丘不丁丐丟一丑丐七(1)]
	internal 丁丕三丟业丟七专不 Count; //Field offset: 0x28
	[JsonProperty("ch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 与上一专且万丟上丑 Chance; //Field offset: 0x30
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 LootGroup; //Field offset: 0x44
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x4C

	public 丘三丁七丆丂丅丛丒() { }

}
