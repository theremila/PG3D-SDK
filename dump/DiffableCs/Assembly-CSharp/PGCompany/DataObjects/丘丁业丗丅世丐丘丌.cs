namespace PGCompany.DataObjects;

internal sealed class 丘丁业丗丅世丐丘丌
{
	[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int InappPaying; //Field offset: 0x10
	[JsonProperty("inp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int InappNonPaying; //Field offset: 0x14
	[DefaultValue("grid")]
	[JsonProperty("vp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ViewVariantPaying; //Field offset: 0x18
	[DefaultValue("grid")]
	[JsonProperty("vnp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ViewVariantNonPaying; //Field offset: 0x20

	public 丘丁业丗丅世丐丘丌() { }

}
