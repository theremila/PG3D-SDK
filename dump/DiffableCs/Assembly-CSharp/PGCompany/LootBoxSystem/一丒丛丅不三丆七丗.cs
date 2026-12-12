namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 一丒丛丅不三丆七丗
{
	[JsonProperty("ri")]
	internal 丑丑丗丂丝丗丕三专 LootRateIndex; //Field offset: 0x10
	[DefaultValue("Default001")]
	[JsonProperty("rg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string LootGroup; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 不专七丛上丆丛丄专 Chance; //Field offset: 0x20
	[JsonProperty("r", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x38
	[DefaultValue(1)]
	[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Order; //Field offset: 0x40
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x44

	public 一丒丛丅不三丆七丗() { }

	public virtual string ToString() { }

}
