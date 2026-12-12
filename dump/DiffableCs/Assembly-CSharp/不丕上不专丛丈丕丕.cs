//Type is in global namespace

internal class 不丕上不专丛丈丕丕
{
	[JsonProperty("max_cnt")]
	internal int MaxChestsCount; //Field offset: 0x10
	[JsonProperty("drop_q")]
	internal List<三丝丕专丛丂丘七丙> DropQueue; //Field offset: 0x18
	[JsonProperty(PropertyName = "drop_m", ItemConverterType = typeof(StringEnumConverter))]
	internal List<与丁东一丛丕不丄丞> DropModes; //Field offset: 0x20
	[JsonProperty("modp_c")]
	internal double CoinsForModulePoint; //Field offset: 0x28
	[JsonProperty("shard_mg")]
	internal double CoinsForCraftCurrency; //Field offset: 0x30

	public 不丕上不专丛丈丕丕() { }

}
