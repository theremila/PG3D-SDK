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
		internal 丑丑丗丂丝丗丕三专 WeaponReward; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丑丑丗丂丝丗丕三专 WeaponRewardAsCollectionPart; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丑丑丗丂丝丗丕三专 WeaponAlternativePrice; //Field offset: 0x20

		public PriceContainer() { }

	}

	public class 世专三三不万三丗丛
	{
		[JsonProperty("t")]
		internal string Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "w", ItemConverterType = typeof(世七丟丘丙丞丒丞丝))]
		internal List<丑丑丗丂丝丗丕三专> ItemIndexes; //Field offset: 0x18

		public 世专三三不万三丗丛() { }

	}

	[JsonProperty("c")]
	internal List<世专三三不万三丗丛> WeaponSetsDataList; //Field offset: 0x10
	[JsonProperty("a")]
	internal Dictionary<ItemRarity, PriceContainer> PriceContainers; //Field offset: 0x18
	[JsonProperty("r")]
	internal List<CollectWeaponsStepData> CollectWeaponsStepDataList; //Field offset: 0x20
	[JsonProperty("m")]
	internal List<AlmanachMigrationSettings> MigrationSettings; //Field offset: 0x28
	[JsonProperty("rb")]
	internal int RecountBudget; //Field offset: 0x30

	public AlmanachDataContainer() { }

	internal int 三一丏丙丝丅丞下丒(int 丛且且三业丕业世丞, int 丏丁丒丑世丄与业丂) { }

}
