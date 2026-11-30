namespace PGCompany.ShopSystem;

internal class 丄丈丒万丒丁丟丑丁
{
	[JsonProperty("id")]
	internal int Id; //Field offset: 0x10
	[JsonProperty("l")]
	internal string Label; //Field offset: 0x18
	[JsonProperty("p")]
	internal string Prefab; //Field offset: 0x20
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string GuiApplyer; //Field offset: 0x28
	[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ImagePattern; //Field offset: 0x30

	public 丄丈丒万丒丁丟丑丁() { }

}
