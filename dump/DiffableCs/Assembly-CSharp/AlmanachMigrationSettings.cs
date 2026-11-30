//Type is in global namespace

internal class AlmanachMigrationSettings
{
	[JsonProperty("ic")]
	internal int MaxItemsCount; //Field offset: 0x10
	[JsonProperty("r")]
	internal OfferItem Reward; //Field offset: 0x18

	public AlmanachMigrationSettings() { }

}
