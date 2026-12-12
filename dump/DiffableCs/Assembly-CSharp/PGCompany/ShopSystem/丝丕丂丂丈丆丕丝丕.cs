namespace PGCompany.ShopSystem;

internal class 丝丕丂丂丈丆丕丝丕
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	internal string Shop; //Field offset: 0x18
	[JsonProperty("t")]
	internal string TextTitle; //Field offset: 0x20
	[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ImageIcon; //Field offset: 0x28
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string GuiApplyer; //Field offset: 0x30
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string TabParent; //Field offset: 0x38

	public 丝丕丂丂丈丆丕丝丕() { }

}
