namespace PGCompany.Experiments;

internal sealed class 丘丞丄且丘丟丏丅丒
{
	[JsonProperty("id")]
	internal string id; //Field offset: 0x10
	[JsonProperty("r")]
	internal string run; //Field offset: 0x18
	[JsonProperty("e")]
	internal bool enabled; //Field offset: 0x20
	[JsonProperty("f")]
	internal bool frozen; //Field offset: 0x21
	[JsonProperty("g")]
	internal string group; //Field offset: 0x28
	[JsonProperty("pr")]
	internal int priority; //Field offset: 0x30
	[JsonProperty("s")]
	internal long startUtc; //Field offset: 0x38
	[JsonProperty("ee")]
	internal long enrollEndUtc; //Field offset: 0x40
	[JsonProperty("en")]
	internal long endUtc; //Field offset: 0x48
	[JsonProperty("p")]
	internal List<String> platforms; //Field offset: 0x50
	[JsonProperty("ic")]
	internal List<String> includedCountries; //Field offset: 0x58
	[JsonProperty("ec")]
	internal List<String> excludedCountries; //Field offset: 0x60
	[JsonProperty("mn")]
	internal Nullable<Int32> minLevel; //Field offset: 0x68
	[JsonProperty("mx")]
	internal Nullable<Int32> maxLevel; //Field offset: 0x70
	[JsonProperty("ex")]
	internal string expression; //Field offset: 0x78
	[JsonProperty("xp")]
	internal int exposure; //Field offset: 0x80
	[JsonProperty("v")]
	internal List<丂丝七丄丑丁不丞丛> variants; //Field offset: 0x88

	public 丘丞丄且丘丟丏丅丒() { }

}
