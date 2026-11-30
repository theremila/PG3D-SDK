namespace PGCompany.ShopSystem;

internal class 丁丕丅丏丙丒丛丏丐
{
	[JsonProperty("i")]
	internal int Id; //Field offset: 0x10
	[JsonProperty("t")]
	internal string ShopTab; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> ItemReward; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	internal List<丂七丙丟丛东丄丑丑> ItemPrice; //Field offset: 0x28
	[JsonProperty("ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丝不丒丛丑丑丅世丆))]
	internal List<丞专万与丕丅与专且> ConditionAttr; //Field offset: 0x30
	[JsonProperty("o")]
	internal int Order; //Field offset: 0x38
	[JsonProperty("im", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Image; //Field offset: 0x40
	[JsonProperty("hb", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideBuyed; //Field offset: 0x48
	[JsonProperty("hl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideLocked; //Field offset: 0x49
	[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丁丕三丟业丟七专不 Cooldown; //Field offset: 0x4C
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int ShopOfferGui; //Field offset: 0x54

	public 丁丕丅丏丙丒丛丏丐() { }

}
