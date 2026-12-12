namespace PGCompany;

internal sealed class 丟丒丟世丅丄上丘丅
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "sl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 StartLimit; //Field offset: 0x18
	[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
	[JsonProperty(PropertyName = "cd", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 Cooldown; //Field offset: 0x20
	[JsonProperty(PropertyName = "ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丞与丛丅专丞世丘世> ConditionAttributeDatas; //Field offset: 0x28
	[JsonProperty(PropertyName = "ci", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<七丂万下丛丆东世丝> ConditionItemDatas; //Field offset: 0x30
	[JsonProperty(PropertyName = "sc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool SkipCooldownOnBuy; //Field offset: 0x38
	[JsonProperty(PropertyName = "pa", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 PopupAmount; //Field offset: 0x3C
	[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
	[JsonProperty(PropertyName = "pc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 PopupCooldown; //Field offset: 0x44
	[JsonProperty(PropertyName = "al", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 ActiveLimit; //Field offset: 0x4C

	public 丟丒丟世丅丄上丘丅() { }

}
