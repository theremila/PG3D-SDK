namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 世丏业七丄丁东丈丑
{
	[JsonProperty("ri")]
	internal 丁丕三丟业丟七专不 LootRateIndex; //Field offset: 0x10
	[DefaultValue("Default001")]
	[JsonProperty("rg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string LootGroup; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 与上一专且万丟上丑 Chance; //Field offset: 0x20
	[JsonProperty("r", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x38
	[DefaultValue(1)]
	[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Order; //Field offset: 0x40
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x44

	public 世丏业七丄丁东丈丑() { }

	public virtual string ToString() { }

}
