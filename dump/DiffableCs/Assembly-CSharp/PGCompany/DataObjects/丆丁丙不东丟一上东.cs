namespace PGCompany.DataObjects;

internal sealed class 丆丁丙不东丟一上东
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
	[JsonProperty("tag")]
	internal string TagDisplay; //Field offset: 0x18
	[JsonProperty(PropertyName = "m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Map; //Field offset: 0x20
	[JsonProperty(PropertyName = "gm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 与丁东一丛丕不丄丞 GameMode; //Field offset: 0x28
	[JsonProperty(PropertyName = "l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string LocKey; //Field offset: 0x30
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 上丕丂业丈丐七丆上 RewardFromMap; //Field offset: 0x38

	public 丆丁丙不东丟一上东() { }

}
