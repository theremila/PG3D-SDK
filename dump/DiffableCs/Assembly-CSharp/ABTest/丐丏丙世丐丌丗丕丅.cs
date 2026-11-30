namespace ABTest;

internal sealed class 丐丏丙世丐丌丗丕丅
{
	[JsonProperty("e")]
	internal bool enabled; //Field offset: 0x10
	[JsonProperty("f")]
	internal bool frozen; //Field offset: 0x11
	[JsonProperty("n")]
	internal string cohortName; //Field offset: 0x18
	[JsonProperty("p")]
	internal List<String> platforms; //Field offset: 0x20
	[JsonProperty("ic")]
	internal List<String> includedCountries; //Field offset: 0x28
	[JsonProperty("ec")]
	internal List<String> excludedCountries; //Field offset: 0x30
	[JsonProperty("rp")]
	internal int rolloutPercent; //Field offset: 0x38
	[JsonProperty("pt")]
	internal int probability_test; //Field offset: 0x3C
	[JsonProperty("pb")]
	internal int probability_b; //Field offset: 0x40
	[JsonProperty("pc")]
	internal int probability_c; //Field offset: 0x44
	[JsonProperty("mn")]
	internal Nullable<Int32> minLevel; //Field offset: 0x48
	[JsonProperty("mx")]
	internal Nullable<Int32> maxLevel; //Field offset: 0x50
	[JsonProperty("ex")]
	internal string expression; //Field offset: 0x58

	public 丐丏丙世丐丌丗丕丅() { }

}
