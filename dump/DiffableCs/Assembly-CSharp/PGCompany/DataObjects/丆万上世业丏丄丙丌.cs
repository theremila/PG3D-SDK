namespace PGCompany.DataObjects;

internal sealed class 丆万上世业丏丄丙丌
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "d", ItemConverterType = typeof(一丂丗万丗丅丈丘丈), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丑丑丗丂丝丗丕三专> AdsDelay; //Field offset: 0x18
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> Slots; //Field offset: 0x20

	public 丆万上世业丏丄丙丌() { }

}
