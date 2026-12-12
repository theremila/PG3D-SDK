namespace PGCompany.DataObjects;

internal sealed class 丕丏丛丌丏下不东丈
{
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TimeRefresh; //Field offset: 0x10
	[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0x18
	[JsonProperty("ip", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丕丂业丈丐七丆上> ItemParams; //Field offset: 0x20

	public 丕丏丛丌丏下不东丈() { }

}
