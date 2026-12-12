namespace PGCompany.ShopSystem;

internal class 丁丑与丝业丟丙业丟
{
	[JsonProperty("i")]
	internal int Id; //Field offset: 0x10
	[JsonProperty("t")]
	internal string ShopTab; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> ItemReward; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> ItemPrice; //Field offset: 0x28
	[JsonProperty("ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(一与业丙丛三万丁一))]
	internal List<丞与丛丅专丞世丘世> ConditionAttr; //Field offset: 0x30
	[JsonProperty("o")]
	internal int Order; //Field offset: 0x38
	[JsonProperty("im", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Image; //Field offset: 0x40
	[JsonProperty("hb", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideBuyed; //Field offset: 0x48
	[JsonProperty("hl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideLocked; //Field offset: 0x49
	[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 Cooldown; //Field offset: 0x4C
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int ShopOfferGui; //Field offset: 0x54

	public 丁丑与丝业丟丙业丟() { }

}
