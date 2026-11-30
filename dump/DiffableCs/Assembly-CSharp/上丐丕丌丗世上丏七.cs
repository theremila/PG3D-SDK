//Type is in global namespace

internal class 上丐丕丌丗世上丏七
{
	[JsonProperty("max_cnt")]
	internal int MaxChestsCount; //Field offset: 0x10
	[JsonProperty("drop_q")]
	internal List<丛专上东业丐与丐丙> DropQueue; //Field offset: 0x18
	[JsonProperty(PropertyName = "drop_m", ItemConverterType = typeof(StringEnumConverter))]
	internal List<业与东丞七丛万且丝> DropModes; //Field offset: 0x20
	[JsonProperty("modp_c")]
	internal double CoinsForModulePoint; //Field offset: 0x28
	[JsonProperty("shard_mg")]
	internal double CoinsForCraftCurrency; //Field offset: 0x30

	public 上丐丕丌丗世上丏七() { }

}
