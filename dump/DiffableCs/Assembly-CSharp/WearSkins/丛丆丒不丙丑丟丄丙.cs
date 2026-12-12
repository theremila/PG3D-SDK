namespace WearSkins;

internal sealed class 丛丆丒不丙丑丟丄丙
{
	[JsonProperty("t")]
	internal string Tag; //Field offset: 0x10
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x18
	[JsonProperty("ie")]
	internal bool IsEnable; //Field offset: 0x20
	[JsonProperty("pi")]
	internal 丑丑丗丂丝丗丕三专 ParentItemIndex; //Field offset: 0x24
	[JsonProperty("ni")]
	internal 丑丑丗丂丝丗丕三专 NotificationIndex; //Field offset: 0x2C
	[JsonProperty("c")]
	internal CategoryNames Category; //Field offset: 0x34
	[JsonProperty("r")]
	internal ItemRarity Rarity; //Field offset: 0x38
	[JsonProperty("l")]
	internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0x3C
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("p")]
	internal 上丕丂业丈丐七丆上 Price; //Field offset: 0x48
	[JsonProperty("tt")]
	internal string TextTitle; //Field offset: 0x88
	[JsonProperty("ti")]
	internal string TextInfo; //Field offset: 0x90

	public 丛丆丒不丙丑丟丄丙() { }

}
