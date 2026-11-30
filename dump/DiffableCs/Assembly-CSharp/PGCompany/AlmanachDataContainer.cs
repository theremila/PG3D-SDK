namespace PGCompany;

internal class AlmanachDataContainer
{
	public class CollectWeaponsStepData
	{
		[JsonProperty("w")]
		internal int WeaponsCount; //Field offset: 0x10
		[JsonProperty("r")]
		internal OfferItem Reward; //Field offset: 0x18

		public CollectWeaponsStepData() { }

	}

	public class PriceContainer
	{
		[JsonProperty("h")]
		internal 丁丕三丟业丟七专不 WeaponReward; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丁丕三丟业丟七专不 WeaponRewardAsCollectionPart; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丁丕三丟业丟七专不 WeaponAlternativePrice; //Field offset: 0x20

		public PriceContainer() { }

	}

	public class 且世不丏上上七丟丘
	{
		[JsonProperty("t")]
		internal string Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "w", ItemConverterType = typeof(丅世丂丁万丁万丟丘))]
		internal List<丁丕三丟业丟七专不> ItemIndexes; //Field offset: 0x18

		public 且世不丏上上七丟丘() { }

	}

	[JsonProperty("c")]
	internal List<且世不丏上上七丟丘> WeaponSetsDataList; //Field offset: 0x10
	[JsonProperty("a")]
	internal Dictionary<ItemRarity, PriceContainer> PriceContainers; //Field offset: 0x18
	[JsonProperty("r")]
	internal List<CollectWeaponsStepData> CollectWeaponsStepDataList; //Field offset: 0x20
	[JsonProperty("m")]
	internal List<AlmanachMigrationSettings> MigrationSettings; //Field offset: 0x28
	[JsonProperty("rb")]
	internal int RecountBudget; //Field offset: 0x30

	public AlmanachDataContainer() { }

	internal int 丗丞万且业丏丆丅下(int 万丅丙下丁丟丐丄与, int 丞万丙与世丝三丄万) { }

}
